using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class ImcPage : ContentPage
{
    public ImcPage() => InitializeComponent();

    void Atualizar(object sender, TextChangedEventArgs e)
    {
        if (Calculos.TryNum(peso.Text, out var p) && Calculos.TryNum(altura.Text, out var a) && p > 0 && a > 0)
        {
            var imc = Calculos.Imc(p, a);
            resultado.Text = $"{imc:0.0}";
            classe.Text = Calculos.ClassificarImc(imc);
            classe.TextColor = App.Cor(imc is >= 18.5 and < 25 ? "Success" : "Warning");
        }
        else
        {
            resultado.Text = "—";
            classe.Text = "";
        }
    }
}
