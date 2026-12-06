namespace TrabalhoTaffeV2.Pages;

public partial class MediaIdadePage : ContentPage
{
    readonly List<int> idades = new();

    public MediaIdadePage()
    {
        InitializeComponent();
        idade.Completed += Adicionar_Clicked; // "Enter" no teclado já adiciona e mantém o foco
    }

    void Adicionar_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(idade.Text, out var n) || n is < 0 or > 130)
        {
            erro.Text = "Digite uma idade entre 0 e 130.";
            erro.IsVisible = true;
            return;
        }
        erro.IsVisible = false;
        idades.Add(n);
        idade.Text = "";
        idade.Focus();
        Exibir();
    }

    void Limpar_Clicked(object sender, EventArgs e)
    {
        idades.Clear();
        Exibir();
    }

    void Exibir()
    {
        media.Text = idades.Count == 0 ? "—" : $"{idades.Average():0.#} anos";
        detalhes.Text = idades.Count == 0 ? "" : $"{idades.Count} {(idades.Count == 1 ? "pessoa" : "pessoas")}: {string.Join(", ", idades)}";
        limpar.IsVisible = idades.Count > 0;
    }
}
