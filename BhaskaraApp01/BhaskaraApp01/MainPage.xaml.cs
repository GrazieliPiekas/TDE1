using System.Globalization;

namespace BhaskaraApp01
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            double a, b, c;

            // Valida os 3 campos antes de calcular (evita que o app feche sozinho)
            if (!LerNumero(txA, out a) ||
                !LerNumero(txB, out b) ||
                !LerNumero(txC, out c))
            {
                lbDelta.Text = "Delta: -";
                lbRaizes.TextColor = Colors.Orange;
                lbRaizes.Text = "Preencha A, B e C com números válidos!";
                return;
            }

            // Se A for zero a equação não é do segundo grau (e daria divisão por zero)
            if (a == 0)
            {
                lbDelta.Text = "Delta: -";
                lbRaizes.TextColor = Colors.Orange;
                lbRaizes.Text = "O coeficiente A não pode ser zero!";
                return;
            }

            // 1) Calcula o Delta: Δ = b² - 4ac
            double delta = (b * b) - (4 * a * c);
            lbDelta.Text = String.Format("Delta (Δ) = {0:f2}", delta);

            lbRaizes.TextColor = Colors.Yellow;

            // 2) Delta negativo: não existem raízes reais
            if (delta < 0)
            {
                lbRaizes.Text = "A equação não possui raízes reais";
            }
            // 3) Delta igual a zero: existe apenas uma raiz real
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                lbRaizes.Text = String.Format("Raiz única: X = {0:f2}", x);
            }
            // 4) Delta positivo: duas raízes reais
            else
            {
                double raizDelta = Math.Sqrt(delta);
                double x1 = (-b + raizDelta) / (2 * a);
                double x2 = (-b - raizDelta) / (2 * a);

                lbRaizes.Text = String.Format("X1 = {0:f2}{1}X2 = {2:f2}",
                                              x1, Environment.NewLine, x2);
            }
        }

        /// <summary>
        /// Lê o texto de um Entry e tenta converter para número.
        /// Retorna false se estiver vazio ou não for um número.
        /// Aceita tanto vírgula (2,5) quanto ponto (2.5).
        /// </summary>
        private bool LerNumero(Entry campo, out double valor)
        {
            valor = 0;

            if (String.IsNullOrWhiteSpace(campo.Text))
                return false;

            string texto = campo.Text.Trim().Replace(',', '.');

            return double.TryParse(texto,
                                   NumberStyles.Any,
                                   CultureInfo.InvariantCulture,
                                   out valor);
        }
    }
}
