using Mindity_front.Views;
using Mindity_front.Services;

namespace Mindity_front
{
    public partial class AppShell : Shell
    {
        private bool _firebaseConfigurado;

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

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await PermissoesService
                .SolicitarPermissoesIniciaisAsync();

            await AtualizarVisibilidadeEstatisticasAsync();

            if (!_firebaseConfigurado)
            {
                _firebaseConfigurado =
                    await FirebaseInstallationService
                        .RegistrarDispositivoAsync();
            }
        }

        public async Task AtualizarVisibilidadeEstatisticasAsync()
        {
            try
            {
                var acompanhados =
                    await App.Api.GetAcompanhandoAsync()
                    ?? new List<Models.VinculoAceitoResponse>();

                EstatisticasTab.IsVisible =
                    acompanhados.Count > 0;
            }
            catch
            {
                EstatisticasTab.IsVisible =
                    false;
            }
        }

        public void DefinirVisibilidadeEstatisticas(
            bool visivel)
        {
            EstatisticasTab.IsVisible =
                visivel;
        }
    }
}
