using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class TabuadaPage : ContentPage
{
    public TabuadaPage() => InitializeComponent();

    void Atualizar(object sender, TextChangedEventArgs e)
    {
        bool valido = int.TryParse(numero.Text, out var n);
        BindableLayout.SetItemsSource(linhas, valido ? Calculos.Tabuada(n) : null);
        cardTabuada.IsVisible = valido;
    }
}
