using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class EmergenciaPage : ContentPage
{
    private readonly EmergenciaViewModel _viewModel;
    private Window? _janela;
    private bool _visivel;

    public int EmergenciaId { get; }

    public EmergenciaPage(int emergenciaId)
    {
        InitializeComponent();
        EmergenciaId = emergenciaId;
        _viewModel = new EmergenciaViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _visivel = true;
        ConectarJanela();
        _viewModel.IniciarMonitoramento(EmergenciaId);
    }

    protected override void OnDisappearing()
    {
        _visivel = false;
        _viewModel.PararMonitoramento();
        DesconectarJanela();
        base.OnDisappearing();
    }

    private void ConectarJanela()
    {
        DesconectarJanela();
        _janela = Window ?? Application.Current?.Windows.FirstOrDefault();
        if (_janela == null)
            return;

        _janela.Stopped += Janela_Stopped;
        _janela.Resumed += Janela_Resumed;
        _janela.Destroying += Janela_Destroying;
    }

    private void DesconectarJanela()
    {
        if (_janela == null)
            return;

        _janela.Stopped -= Janela_Stopped;
        _janela.Resumed -= Janela_Resumed;
        _janela.Destroying -= Janela_Destroying;
        _janela = null;
    }

    private void Janela_Stopped(object? sender, EventArgs e)
    {
        _viewModel.PararMonitoramento();
    }

    private void Janela_Resumed(object? sender, EventArgs e)
    {
        if (_visivel)
            _viewModel.IniciarMonitoramento(EmergenciaId);
    }

    private void Janela_Destroying(object? sender, EventArgs e)
    {
        _visivel = false;
        _viewModel.PararMonitoramento();
        DesconectarJanela();
    }
}