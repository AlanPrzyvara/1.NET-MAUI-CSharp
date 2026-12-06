using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class FaixaEtariaPage : ContentPage
{
    public FaixaEtariaPage() => InitializeComponent();

    void Atualizar(object sender, TextChangedEventArgs e) =>
        resultado.Text = int.TryParse(idade.Text, out var n) ? Calculos.FaixaEtaria(n) : "—";
}
