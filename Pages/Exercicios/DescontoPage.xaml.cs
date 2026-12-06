using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class DescontoPage : ContentPage
{
    public DescontoPage() => InitializeComponent();

    void Atualizar(object sender, TextChangedEventArgs e)
    {
        if (Calculos.TryNum(valor.Text, out var v) && Calculos.TryNum(porcentagem.Text, out var p) && v >= 0 && p is >= 0 and <= 100)
        {
            var (desconto, total) = Calculos.Desconto(v, p);
            final.Text = $"R$ {total:N2}";
            economia.Text = $"Economia de R$ {desconto:N2}";
        }
        else
        {
            final.Text = "—";
            economia.Text = Calculos.TryNum(porcentagem.Text, out var x) && x > 100 ? "O desconto vai de 0 a 100%" : "";
        }
    }
}
