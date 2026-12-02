using System.Globalization;

namespace DistanciaApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Coordenada_HandlerChanged(object? sender, EventArgs e)
        {
#if IOS
            // O teclado decimal do iPhone não tem sinal de menos.
            if (sender is Entry entry && entry.Handler?.PlatformView is UIKit.UITextField campo)
            {
                campo.KeyboardType = UIKit.UIKeyboardType.NumbersAndPunctuation;
            }
#endif
        }

        private async void btCalcular_Clicked(object? sender, EventArgs e)
        {
            txX1.Unfocus();
            txY1.Unfocus();
            txX2.Unfocus();
            txY2.Unfocus();

            lbResultado.Text = string.Empty;

            if (!LerCoordenada(txX1.Text, out double x1) ||
                !LerCoordenada(txY1.Text, out double y1) ||
                !LerCoordenada(txX2.Text, out double x2) ||
                !LerCoordenada(txY2.Text, out double y2))
            {
                await DisplayAlertAsync("ERRO", "Digite números válidos nas quatro coordenadas.", "OK");
                return;
            }

            double diferencaX = x2 - x1;
            double diferencaY = y2 - y1;
            double distancia = Math.Sqrt(diferencaX * diferencaX + diferencaY * diferencaY);

            lbResultado.Text = distancia.ToString("G15", CultureInfo.CurrentCulture);
        }

        private static bool LerCoordenada(string? texto, out double coordenada)
        {
            const NumberStyles formato = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            return double.TryParse(texto?.Trim(), formato, CultureInfo.CurrentCulture, out coordenada)
                && double.IsFinite(coordenada);
        }
    }
}
