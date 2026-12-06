using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class VogalPage : ContentPage
{
    public VogalPage() => InitializeComponent();

    void Atualizar(object sender, TextChangedEventArgs e) => resultado.Text = Calculos.TipoCaractere(letra.Text);
}
