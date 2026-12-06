using TrabalhoTaffeV2.Controls;
using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class TemperaturaPage : ContentPage
{
    bool sincronizando; // evita que um campo atualize o outro em loop

    public TemperaturaPage() => InitializeComponent();

    void Celsius_Changed(object sender, TextChangedEventArgs e) =>
        Converter(celsius, fahrenheit, Calculos.CelsiusParaFahrenheit);

    void Fahrenheit_Changed(object sender, TextChangedEventArgs e) =>
        Converter(fahrenheit, celsius, Calculos.FahrenheitParaCelsius);

    void Converter(Campo origem, Campo destino, Func<double, double> conversao)
    {
        if (sincronizando) return;
        sincronizando = true;
        destino.Text = Calculos.TryNum(origem.Text, out var v) ? $"{conversao(v):0.##}" : "";
        sincronizando = false;
    }
}
