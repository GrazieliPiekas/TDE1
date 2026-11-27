# Exercício Prático 01 — Desenvolvimento de Aplicativos Mobile

Dois projetos **.NET MAUI**, feitos na mesma estrutura do `DescontoApp01` do professor
(mesmo template, mesmo `TargetFramework`, mesma organização de pastas).

| Pasta | App | Solução para abrir |
|---|---|---|
| `DistanciaApp01/` | Calculadora de Distância entre Dois Pontos | `DistanciaApp01.slnx` |
| `BhaskaraApp01/` | Calculadora da Fórmula de Bhaskara | `BhaskaraApp01.slnx` |

Cada projeto é **independente** — abra um de cada vez.

---

## 1. O que precisa estar instalado

Os projetos usam **.NET 10** com destino **Android** (e Windows, quando você está no Windows),
exatamente como o projeto do professor.

### Opção A — Visual Studio 2022/2026 (mais fácil, é o que o professor usa)

1. No **Visual Studio Installer**, marque a carga de trabalho
   **"Desenvolvimento para dispositivos móveis com .NET"** (.NET MAUI).
2. Confirme que o **.NET 10 SDK** está instalado (a carga de trabalho já traz).
3. Dê duplo clique em `DistanciaApp01.slnx` (ou `BhaskaraApp01.slnx`).
4. Na barra superior, escolha o destino: **Windows Machine** (mais rápido para testar)
   ou um **emulador Android**.
5. Aperte **F5**.

### Opção B — Visual Studio Code

O VS Code funciona, mas exige alguns passos a mais:

1. Instale o **.NET 10 SDK**: https://dotnet.microsoft.com/download
2. No VS Code, aba de extensões (`Ctrl+Shift+X`), instale a extensão **.NET MAUI**
   (ela instala junto o **C# Dev Kit** e o **C#**).
3. Abra um terminal (`Ctrl+'`) e instale o workload:
   ```
   dotnet workload install maui
   ```
   Confira com:
   ```
   dotnet workload list
   ```
4. **Para rodar no Android** você ainda precisa de:
   - **Microsoft OpenJDK 17**
   - **Android SDK** — dentro da pasta do projeto, rode:
     ```
     dotnet build -t:InstallAndroidDependencies -f:net10.0-android -p:AcceptAndroidSDKLicenses=True
     ```
5. No VS Code use **Arquivo > Abrir Pasta** e escolha a pasta `DistanciaApp01`
   (a pasta que contém o `.slnx`, não a de dentro).
6. Na barra de status (canto inferior direito) selecione o **dispositivo/destino** e aperte **F5**.

> Dica: se você só quer conferir se compila, sem emulador:
> ```
> cd DistanciaApp01\DistanciaApp01
> dotnet build -f:net10.0-windows10.0.19041.0
> ```

---

## 2. Como testar cada app

### App 1 — Distância entre Dois Pontos
Fórmula: `d = √((x2-x1)² + (y2-y1)²)`

| X1 | Y1 | X2 | Y2 | Resultado esperado |
|---|---|---|---|---|
| 0 | 0 | 3 | 4 | Distância = 5,00 |
| 1 | 1 | 4 | 5 | Distância = 5,00 |
| -2 | 3 | 2 | 0 | Distância = 5,00 |
| (vazio) | | | | mensagem de aviso, **sem fechar o app** |

### App 2 — Fórmula de Bhaskara
Delta: `Δ = b² - 4ac`

| A | B | C | Resultado esperado |
|---|---|---|---|
| 1 | -5 | 6 | Δ = 1,00 → X1 = 3,00 e X2 = 2,00 |
| 1 | -4 | 4 | Δ = 0,00 → raiz única X = 2,00 |
| 1 | 2 | 5 | Δ = -16,00 → "A equação não possui raízes reais" |
| 0 | 2 | 3 | aviso: A não pode ser zero |
| (vazio) | | | mensagem de aviso, **sem fechar o app** |

---

## 3. Onde está o código que importa

Em cada projeto, só dois arquivos foram escritos do zero — o resto é o template padrão:

- `MainPage.xaml` → a tela (Labels, Entrys, Button, Image)
- `MainPage.xaml.cs` → a lógica do botão (o cálculo e as validações)

### Detalhes que valem comentar na entrega

- **Tratamento de campo vazio**: o método `LerNumero()` usa `double.TryParse`.
  Se o campo estiver vazio ou tiver texto inválido, ele devolve `false` e o app
  mostra um aviso em vez de travar. É o que atende o critério
  *"Tratamento de campos vazios para o app não fechar sozinho (crash)"*.
- **Vírgula ou ponto**: `LerNumero()` troca `,` por `.` antes de converter,
  então tanto `2,5` quanto `2.5` funcionam.
- **Sem `Keyboard="Numeric"`**: no Android, o teclado numérico do MAUI **não tem o
  sinal de menos**, e o Bhaskara precisa de coeficientes negativos (ex.: B = -5).
  Por isso os `Entry` usam o teclado padrão. Se o professor pedir o teclado numérico,
  é só adicionar `Keyboard="Numeric"` nas tags `<Entry>`.
- **Imagens**: ficam em `Resources/Images/` e são referenciadas no XAML só pelo nome
  do arquivo (`Source="dist.png"`), sem caminho — é assim que o MAUI funciona.

---

## 4. Se der erro ao abrir

- **"SDK não encontrado" / erro no `.slnx`**: o formato `.slnx` é novo. Se sua versão
  do Visual Studio não abrir, crie uma solução nova em branco e use
  *Adicionar > Projeto Existente* apontando para o `.csproj`.
- **Erro de workload**: rode `dotnet workload update` e depois `dotnet workload install maui`.
- **Primeiro build demorado**: é normal, o MAUI baixa bastante coisa na primeira vez.
