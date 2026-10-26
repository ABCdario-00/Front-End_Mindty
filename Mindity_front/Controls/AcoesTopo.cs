using Mindity_front.Views;

namespace Mindity_front.Controls;

public sealed class AcoesTopo : ContentView
{
    private bool _abrindo;

    public AcoesTopo()
    {
        var caixaEntrada = CriarBotao(
            "ic_sino_notificacao.png", "Abrir caixa de entrada");
        var configuracoes = CriarBotao(
            "ic_config.png", "Abrir configurações");

        caixaEntrada.Clicked += async (_, _) =>
            await AbrirAsync(() => new NotificacoesPage());
        configuracoes.Clicked += async (_, _) =>
            await AbrirAsync(() => new ConfigPage());

        Content = new HorizontalStackLayout
        {
            Spacing = 8,
            Children = { caixaEntrada, configuracoes }
        };
        HorizontalOptions = LayoutOptions.End;
        VerticalOptions = LayoutOptions.Start;
    }

    private static ImageButton CriarBotao(string imagem, string descricao)
    {
        var botao = new ImageButton
        {
            Source = imagem,
            WidthRequest = 48,
            HeightRequest = 48,
            Padding = new Thickness(12),
            CornerRadius = 24,
            BackgroundColor = Color.FromArgb("#FFFEFB"),
            BorderColor = Color.FromArgb("#CFDDD6"),
            BorderWidth = 1,
            Aspect = Aspect.AspectFit
        };
        SemanticProperties.SetDescription(botao, descricao);
        return botao;
    }

    private async Task AbrirAsync(Func<Page> criarPagina)
    {
        if (_abrindo || Shell.Current == null)
            return;

        _abrindo = true;
        try
        {
            await Shell.Current.Navigation.PushModalAsync(criarPagina());
        }
        catch (Exception ex)
        {
            var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (pagina != null)
                await pagina.DisplayAlertAsync(
                    "Navegação", $"Não foi possível abrir a tela: {ex.Message}", "OK");
        }
        finally
        {
            _abrindo = false;
        }
    }
}