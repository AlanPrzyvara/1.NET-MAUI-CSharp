using TrabalhoTaffeV2.Logic;

namespace TrabalhoTaffeV2.Pages;

public partial class CalculadoraPage : ContentPage
{
    string op = "+";

    public CalculadoraPage()
    {
        InitializeComponent();
        Atualizar(null, null);
    }

    void Operacao_Clicked(object sender, EventArgs e)
    {
        op = ((Button)sender).Text;
        Atualizar(null, null);
    }

    void Atualizar(object sender, TextChangedEventArgs e)
    {
        foreach (Button botao in operacoes.Children)
        {
            bool marcado = botao.Text == op;
            botao.BackgroundColor = App.Cor(marcado ? "Accent" : "SurfaceAlt");
            botao.TextColor = App.Cor(marcado ? "OnAccent" : "Text");
        }

        if (!Calculos.TryNum(a.Text, out var x) || !Calculos.TryNum(b.Text, out var y))
            resultado.Text = "—";
        else
            resultado.Text = Calculos.Calcular(op, x, y) is double r ? $"{r:0.######}" : "Não dá para dividir por zero";
    }
}
