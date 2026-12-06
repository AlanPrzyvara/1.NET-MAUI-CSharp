using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class MediaNotasPage : ContentPage
{
    public MediaNotasPage() => InitializeComponent();

    void Atualizar(object sender, TextChangedEventArgs e)
    {
        var notas = new List<double>();
        foreach (var campo in new[] { n1, n2, n3, n4 })
            if (Calculos.TryNum(campo.Text, out var v)) notas.Add(v);

        var media = notas.Count == 4 ? Calculos.MediaNotas(notas.ToArray()) : null;
        resultado.Text = media is double m ? $"{m:0.##}" : "—";
        aviso.Text = notas.Count == 4 && media is null ? "Todas as notas devem ficar entre 0 e 10." : "";
    }
}
