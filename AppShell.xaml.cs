using TrabalhoTaffeV2.Pages;

namespace TrabalhoTaffeV2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            foreach (var ex in HomePage.Exercicios)
                Routing.RegisterRoute(ex.Pagina.Name, ex.Pagina);
        }
    }
}
