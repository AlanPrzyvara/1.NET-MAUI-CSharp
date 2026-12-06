namespace TrabalhoTaffeV2.Pages;

public partial class SorteioPage : ContentPage
{
    const int Tentativas = 3;
    int alvo, restantes;

    public SorteioPage()
    {
        InitializeComponent();
        chute.Completed += Chutar_Clicked;
        Reiniciar_Clicked(null, null);
    }

    void Reiniciar_Clicked(object sender, EventArgs e)
    {
        alvo = Random.Shared.Next(0, 10); // 0 a 9 (o original sorteava só até 8)
        restantes = Tentativas;
        status.Text = "Pensei em um número de 0 a 9. Consegue adivinhar?";
        Exibir(jogando: true);
    }

    void Chutar_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(chute.Text, out var n))
        {
            status.Text = "Digite um número de 0 a 9.";
            return;
        }
        chute.Text = "";

        if (n == alvo)
        {
            status.Text = $"🎉 Acertou! Era {alvo}.";
            Exibir(jogando: false);
        }
        else if (--restantes == 0)
        {
            status.Text = $"Acabaram as tentativas. Era {alvo}.";
            Exibir(jogando: false);
        }
        else
        {
            status.Text = $"{n}? Errou! O número é {(n < alvo ? "maior" : "menor")}.";
            Exibir(jogando: true);
        }
    }

    void Exibir(bool jogando)
    {
        vidas.Text = string.Concat(Enumerable.Repeat("❤️", restantes)) + string.Concat(Enumerable.Repeat("🤍", Tentativas - restantes));
        chute.IsEnabled = chutar.IsVisible = jogando;
        reiniciar.IsVisible = !jogando;
    }
}
