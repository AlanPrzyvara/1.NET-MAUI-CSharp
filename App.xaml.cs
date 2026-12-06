namespace TrabalhoTaffeV2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Dark; // o tema é escuro; deixa teclado e diálogos nativos combinando
        }

        protected override Window CreateWindow(IActivationState activationState) => new(new AppShell());

        public static Color Cor(string chave) => (Color)Current.Resources[chave];
    }
}
