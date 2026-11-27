using System.Globalization;

namespace DistanciaApp01
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            double x1, y1, x2, y2;

            // Valida os 4 campos antes de calcular (evita que o app feche sozinho)
            if (!LerNumero(txX1, out x1) ||
                !LerNumero(txY1, out y1) ||
                !LerNumero(txX2, out x2) ||
                !LerNumero(txY2, out y2))
            {
                lbResultado.TextColor = Colors.Orange;
                lbResultado.Text = "Preencha os 4 campos com números válidos!";
                return;
            }

            // fórmula da  bomba da distância:
            // d = raiz( (x2 - x1)² + (y2 - y1)² )
            double difX = x2 - x1;
            double difY = y2 - y1;
            double distancia = Math.Sqrt((difX * difX) + (difY * difY));

            lbResultado.TextColor = Colors.Yellow;
            lbResultado.Text = String.Format("Distância = {0:f2}", distancia);
        }

        /// <sumario>
        /// Lê o texto e tenta converter para número
        /// Retorna false se estiver vazio ou não for um número
        /// Aceita tanto vírgula (2,5) quanto ponto (2.5)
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
