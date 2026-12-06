namespace TrabalhoTaffeV2.Pages;

public partial class LoginPage : ContentPage
{
    // shortcut: contas só em memória (como no app original), somem ao fechar; persistir exigiria guardar senha com hash.
    static readonly Dictionary<string, string> contas = new();

    public static string Usuario { get; private set; } = "visitante";

    public LoginPage()
    {
        InitializeComponent();
        usuario.Completed += (_, _) => senha.Focus();
        senha.Completed += Entrar_Clicked;
    }

    void Entrar_Clicked(object sender, EventArgs e)
    {
        var nome = usuario.Text?.Trim() ?? "";
        if (contas.TryGetValue(nome, out var senhaSalva) && senhaSalva == senha.Text)
            Entrar(nome);
        else
            MostrarErro(contas.Count == 0
                ? "Nenhuma conta criada ainda. Preencha os campos e toque em “Criar conta”."
                : "Usuário ou senha incorretos.");
    }

    void Cadastrar_Clicked(object sender, EventArgs e)
    {
        var nome = usuario.Text?.Trim() ?? "";
        var novaSenha = senha.Text ?? "";

        if (nome.Length < 3 || nome.Contains(' '))
            MostrarErro("O usuário precisa ter 3 ou mais caracteres, sem espaços.");
        else if (novaSenha.Length < 6)
            MostrarErro("A senha precisa ter 6 ou mais caracteres.");
        else if (contas.ContainsKey(nome))
            MostrarErro("Esse usuário já existe. Toque em “Entrar”.");
        else
        {
            contas[nome] = novaSenha;
            Entrar(nome); // cadastrou, já entra
        }
    }

    void Visitante_Clicked(object sender, EventArgs e) => Entrar("visitante");

    void MostrarErro(string msg)
    {
        erro.Text = msg;
        erro.IsVisible = true;
    }

    async void Entrar(string nome)
    {
        Usuario = nome;
        erro.IsVisible = false;
        usuario.Text = senha.Text = "";
        await Shell.Current.GoToAsync("//home");
    }
}
