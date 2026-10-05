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

            Routing.RegisterRoute(nameof(NotificacoesPage), typeof(NotificacoesPage));
            Routing.RegisterRoute(nameof(FeedbackPage), typeof(FeedbackPage));
            Routing.RegisterRoute(nameof(EstatisticasPage), typeof(EstatisticasPage));
            Routing.RegisterRoute(nameof(ContaPage), typeof(ContaPage));
        }
    }
}
