using Mindity_front.Views;

namespace Mindity_front
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registra a rota da página de configurações
            Routing.RegisterRoute(nameof(ConfigPage), typeof(ConfigPage));
            Routing.RegisterRoute(nameof(NotaDetalhePage), typeof(NotaDetalhePage));
            Routing.RegisterRoute(nameof(ContatoDetalhePage), typeof(ContatoDetalhePage));
            Routing.RegisterRoute(nameof(VinculosPage), typeof(VinculosPage));
        }
    }
}
