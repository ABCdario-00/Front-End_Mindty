using Mindity_front.Services;
using Mindity_front.Views;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Networking;
using System.Diagnostics;

namespace Mindity_front;

public partial class AppShell : Shell
{
    private bool _firebaseConfigurado;
    private bool _carregando;
    private bool _observandoRede;

    public AppShell()
    {
        InitializeComponent();

        Routing.UnRegisterRoute(nameof(ConfigPage));
        Routing.UnRegisterRoute(nameof(VinculosPage));
        Routing.UnRegisterRoute(nameof(NotificacoesPage));
        Routing.UnRegisterRoute(nameof(ContaPage));
        Routing.UnRegisterRoute(nameof(EstatisticasPage));

        Routing.RegisterRoute(nameof(NotaDetalhePage), typeof(NotaDetalhePage));
        Routing.RegisterRoute(nameof(ContatoDetalhePage), typeof(ContatoDetalhePage));
        Routing.RegisterRoute(nameof(FeedbackPage), typeof(FeedbackPage));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_observandoRede)
        {
            Connectivity.Current.ConnectivityChanged += AoMudarConexao;
            _observandoRede = true;
        }

        try
        {
            await PermissoesService.SolicitarPermissoesIniciaisAsync();

            // A navegação de notificações não espera o cadastro no Firebase.
            await NotificacaoNavigationService.PrepararAsync(this);
            await AtualizarServicosOnlineAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/AppShell] {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        if (_observandoRede)
        {
            Connectivity.Current.ConnectivityChanged -= AoMudarConexao;
            _observandoRede = false;
        }

        base.OnDisappearing();
    }

    private void AoMudarConexao(
        object? sender, ConnectivityChangedEventArgs e)
    {
        if (e.NetworkAccess != NetworkAccess.Internet &&
            e.NetworkAccess != NetworkAccess.Local)
            return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                var pagina = Application.Current?
                    .Windows.FirstOrDefault()?.Page;

                if (!_observandoRede || pagina != this)
                    return;

                App.ReavaliarMonitoramentoSOS();
                await AtualizarServicosOnlineAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Mindity/Reconexao] {ex}");
            }
        });
    }

    private async Task AtualizarServicosOnlineAsync()
    {
        if (_carregando || ConexaoApiHandler.SemRede)
            return;

        _carregando = true;
        try
        {
            await AtualizarVisibilidadeEstatisticasAsync();

            // Firebase exige acesso à internet; a API de testes pode ser local.
            if (!_firebaseConfigurado &&
                Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                _firebaseConfigurado =
                    await FirebaseInstallationService.RegistrarDispositivoAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/ServicosOnline] {ex}");
        }
        finally
        {
            _carregando = false;
        }
    }

    public async Task AtualizarVisibilidadeEstatisticasAsync()
    {
        if (ConexaoApiHandler.SemRede)
            return;

        try
        {
            var acompanhados = await App.Api.GetAcompanhandoAsync()
                ?? new List<Models.VinculoAceitoResponse>();

            EstatisticasTab.IsVisible = acompanhados.Count > 0;
        }
        catch (Exception ex)
        {
            // Mantém a visibilidade atual se não conseguir consultar.
            Debug.WriteLine($"[Mindity/EstatisticasTab] {ex.Message}");
        }
    }

    public void DefinirVisibilidadeEstatisticas(bool visivel)
    {
        EstatisticasTab.IsVisible = visivel;
    }
}