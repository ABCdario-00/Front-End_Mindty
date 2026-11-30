using System.Net;
using System.Net.Http;
using Microsoft.Maui.Networking;
using System.Runtime.InteropServices;

namespace Mindty.Services;

public sealed class ConexaoIndisponivelException : Exception
{
    public ConexaoIndisponivelException(string mensagem, Exception? inner = null)
        : base(mensagem, inner)
    {
    }
}

public sealed class ConexaoApiHandler : DelegatingHandler
{
    public static bool SemRede
    {
        get
        {
            try
            {
                return Connectivity.Current.NetworkAccess ==
                       NetworkAccess.None;
            }
            catch (COMException)
            {
                return false;
            }
        }
    }

    public ConexaoApiHandler() : base(new HttpClientHandler())
    {
    }

    public static void VerificarRede()
    {
        if (SemRede)
        {
            throw new ConexaoIndisponivelException(
                "Você está sem conexão. Este recurso precisa de rede. " +
                "A navegação e os exercícios de respiração continuam disponíveis.");
        }
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        VerificarRede();

        using var prazo =
            CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        prazo.CancelAfter(TimeSpan.FromSeconds(15));

        HttpResponseMessage? resposta = null;
        try
        {
            resposta = await base.SendAsync(request, prazo.Token)
                .ConfigureAwait(false);

            var status = (int)resposta.StatusCode;

            // Não trata indisponibilidade temporária como sessão inválida.
            if (status >= 500 || status == 408 || status == 429)
            {
                throw new ConexaoIndisponivelException(
                    MensagemFalha(request,
                        "O serviço está temporariamente indisponível."));
            }

            // Inclui a leitura da resposta no prazo da requisição.
            await resposta.Content.LoadIntoBufferAsync(prazo.Token)
                .ConfigureAwait(false);

            var resultado = resposta;
            resposta = null;
            return resultado;
        }
        catch (OperationCanceledException ex)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new ConexaoIndisponivelException(
                MensagemFalha(request,
                    "O serviço demorou para responder."), ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ConexaoIndisponivelException(
                MensagemFalha(request,
                    "Não foi possível conectar ao serviço."), ex);
        }
        catch (WebException ex)
        {
            throw new ConexaoIndisponivelException(
                MensagemFalha(request,
                    "A conexão com o serviço foi interrompida."), ex);
        }
        catch (IOException ex)
        {
            throw new ConexaoIndisponivelException(
                MensagemFalha(request,
                    "Não foi possível receber a resposta do serviço."), ex);
        }
        finally
        {
            resposta?.Dispose();
        }
    }

    private static string MensagemFalha(
        HttpRequestMessage request, string motivo)
    {
        if (request.Method == HttpMethod.Get ||
            request.Method == HttpMethod.Head)
        {
            return motivo + " Confira a conexão e tente novamente.";
        }

        return motivo +
            " Não foi possível confirmar a operação. " +
            "Confira o estado atualizado antes de repetir.";
    }
}