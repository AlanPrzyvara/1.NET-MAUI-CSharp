namespace TrabalhoTaffeV2.Pages;

public record Exercicio(string Icone, string Titulo, string Descricao, Type Pagina);

public partial class HomePage : ContentPage
{
    // Fonte única: a grade da home e as rotas do Shell (AppShell) saem daqui.
    public static readonly Exercicio[] Exercicios =
    {
        new("🎂", "Faixa etária", "Descubra a faixa etária pela idade", typeof(FaixaEtariaPage)),
        new("🧮", "Calculadora", "Seis operações, resultado na hora", typeof(CalculadoraPage)),
        new("🌡️", "Temperatura", "Converta entre °C e °F", typeof(TemperaturaPage)),
        new("⚖️", "IMC", "Índice de massa corporal", typeof(ImcPage)),
        new("🔤", "Vogal ou consoante", "Classifique uma letra", typeof(VogalPage)),
        new("🏷️", "Descontos", "Quanto você paga e economiza", typeof(DescontoPage)),
        new("🎲", "Adivinhe o número", "3 chances, de 0 a 9", typeof(SorteioPage)),
        new("👥", "Média de idade", "Adicione idades e veja a média", typeof(MediaIdadePage)),
        new("✖️", "Tabuada", "De 1 a 10, de qualquer número", typeof(TabuadaPage)),
        new("📝", "Média de notas", "Média de 4 notas de 0 a 10", typeof(MediaNotasPage)),
    };

    public HomePage()
    {
        InitializeComponent();
        lista.ItemsSource = Exercicios;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        saudacao.Text = $"Olá, {LoginPage.Usuario}!";
    }

    async void Abrir(object sender, TappedEventArgs e)
    {
        if (Shell.Current.Navigation.NavigationStack.Count > 1) return; // toque duplo não abre duas vezes
        var ex = (Exercicio)((BindableObject)sender).BindingContext;
        await Shell.Current.GoToAsync(ex.Pagina.Name);
    }

    async void Sobre_Clicked(object sender, EventArgs e) =>
        await DisplayAlertAsync("Sobre este programa",
            "Este programa foi desenvolvido por Alan Przyvara, estudante de Análise e Desenvolvimento de Sistemas, " +
            "para praticar o desenvolvimento de programas com interface visual usando .NET MAUI, durante o 2º período da faculdade.",
            "Ok");

    async void Sair_Clicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("//login");
}
