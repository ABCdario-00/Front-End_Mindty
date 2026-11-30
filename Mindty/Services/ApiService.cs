using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Mindty.Models;
using CommunityToolkit.Maui.Storage;

namespace Mindty.Services;

public class ApiService
{
    private const string AccessTokenKey = "mindty_access_token";
    private const string RefreshTokenKey = "mindty_refresh_token";

    private readonly HttpClient _http;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true
        };

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<AuthResponse> CadastroAsync(CadastroRequest dto)
    {
        var resposta = await EnviarSemAuthAsync<AuthResponse>(
            HttpMethod.Post, "Auth/Cadastro", dto);
        await SalvarSessaoAsync(resposta);
        App.ReavaliarMonitoramentoSOS();
        return resposta;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest dto)
    {
        var resposta = await EnviarSemAuthAsync<AuthResponse>(
            HttpMethod.Post, "Auth/Login", dto);
        await SalvarSessaoAsync(resposta);
        App.ReavaliarMonitoramentoSOS();
        return resposta;
    }

    public static void LimparSessao()
    {
        SecureStorage.Default.Remove(AccessTokenKey);
        SecureStorage.Default.Remove(RefreshTokenKey);
        App.ReavaliarMonitoramentoSOS();
    }

    public async Task<AcionarEmergenciaResponse?> AcionarEmergenciaAsync(
        AcionarEmergenciaRequest dto)
    {
        var resposta = await PostAsync<
            AcionarEmergenciaRequest, AcionarEmergenciaResponse>(
            "Emergencias/Acionar", dto);
        App.ReavaliarMonitoramentoSOS();
        return resposta;
    }

    public async Task EncerrarEmergenciaAsync(int emergenciaId)
    {
        await PutAsync($"Emergencias/{emergenciaId}/Encerrar", new { });
        App.ReavaliarMonitoramentoSOS();
    }

    public Task<UsuarioAtualResponse?> GetUsuarioAtualAsync()
    {
        return GetAsync<UsuarioAtualResponse>("Auth/Me");
    }

    public async Task VincularEmailAsync(VincularEmailRequest dto)
    {
        await PostAsync("Auth/VincularEmail", dto);
    }

    public Task<PermissoesEstatisticas?> GetPermissoesEstatisticasAsync()
    {
        return GetAsync<PermissoesEstatisticas>(
            "Usuarios/PermissoesEstatisticas");
    }

    public async Task AtualizarPermissoesEstatisticasAsync(
        PermissoesEstatisticas dto)
    {
        await PutAsync(
            "Usuarios/PermissoesEstatisticas",
            dto);
    }

    public async Task<bool> TemSessaoAsync()
    {
        var refresh = await SecureStorage.Default.GetAsync(RefreshTokenKey);
        return !string.IsNullOrWhiteSpace(refresh);
    }

    public async Task LogoutAsync()
    {
        var refresh = await SecureStorage.Default.GetAsync(RefreshTokenKey);

        try
        {
            if (!string.IsNullOrWhiteSpace(refresh))
            {
                await EnviarSemAuthAsync<string?>(
                    HttpMethod.Post,
                    "Auth/Logout",
                    new RefreshRequest { RefreshToken = refresh });
            }
        }
        catch
        {
        }
        finally
        {
            LimparSessao();
        }
    }

    public Task<T?> GetAsync<T>(string rota)
        => EnviarAutenticadoAsync<T>(HttpMethod.Get, rota, null);

    public Task<T?> PostAsync<TRequest, T>(
        string rota,
        TRequest dto)
        => EnviarAutenticadoAsync<T>(HttpMethod.Post, rota, dto);

    public Task<T?> PutAsync<TRequest, T>(
        string rota,
        TRequest dto)
        => EnviarAutenticadoAsync<T>(HttpMethod.Put, rota, dto);

    public async Task PostAsync<TRequest>(
        string rota,
        TRequest dto)
    {
        await EnviarAutenticadoAsync<object>(
            HttpMethod.Post, rota, dto);
    }

    public async Task PutAsync<TRequest>(
        string rota,
        TRequest dto)
    {
        await EnviarAutenticadoAsync<object>(
            HttpMethod.Put, rota, dto);
    }

    public async Task DeleteAsync(string rota)
    {
        await EnviarAutenticadoAsync<object>(
            HttpMethod.Delete, rota, null);
    }

    private async Task<T?> GetOpcional404Async<T>(
    string rota,
    bool tentarRefresh = true)
    {
        var token = await SecureStorage.Default.GetAsync(
            AccessTokenKey);

        var response = await EnviarBrutoAsync(
            HttpMethod.Get,
            rota,
            null,
            token);

        if (response.StatusCode == HttpStatusCode.Unauthorized &&
            tentarRefresh)
        {
            if (await RenovarTokenAsync())
            {
                response.Dispose();

                return await GetOpcional404Async<T>(
                    rota,
                    false);
            }
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            response.Dispose();
            return default;
        }

        return await ProcessarRespostaAsync<T>(
            response);
    }

    private async Task<T?> EnviarAutenticadoAsync<T>(
        HttpMethod metodo,
        string rota,
        object? corpo,
        bool tentarRefresh = true)
    {
        var token = await SecureStorage.Default.GetAsync(AccessTokenKey);

        var response = await EnviarBrutoAsync(
            metodo, rota, corpo, token);

        if (response.StatusCode == HttpStatusCode.Unauthorized &&
        tentarRefresh)
        {
            if (await RenovarTokenAsync())
            {
                response.Dispose();

                return await EnviarAutenticadoAsync<T>(
                    metodo, rota, corpo, false);
            }
        }

        return await ProcessarRespostaAsync<T>(response);
    }

    private async Task<T> EnviarSemAuthAsync<T>(
        HttpMethod metodo,
        string rota,
        object? corpo)
    {
        using var response = await EnviarBrutoAsync(
            metodo, rota, corpo, null);

        var resultado = await ProcessarRespostaAsync<T>(response);

        if (resultado == null)
            throw new InvalidOperationException(
                "A API retornou uma resposta vazia.");

        return resultado;
    }

    private async Task<bool> RenovarTokenAsync()
    {
        await _refreshLock.WaitAsync();

        try
        {
            var refresh =
                await SecureStorage.Default.GetAsync(RefreshTokenKey);

            if (string.IsNullOrWhiteSpace(refresh))
                return false;

            using var response = await EnviarBrutoAsync(
                HttpMethod.Post,
                "Auth/Refresh",
                new RefreshRequest { RefreshToken = refresh },
                null);

            if (!response.IsSuccessStatusCode)
            {
                LimparSessao();
                return false;
            }

            var json = await response.Content.ReadAsStringAsync();

            var auth = JsonSerializer.Deserialize<AuthResponse>(
                json, JsonOptions);

            if (auth == null)
                return false;

            await SalvarSessaoAsync(auth);
            return true;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task<HttpResponseMessage> EnviarBrutoAsync(
        HttpMethod metodo,
        string rota,
        object? corpo,
        string? accessToken)
    {
        using var request = new HttpRequestMessage(metodo, rota);

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", accessToken);
        }

        if (corpo != null)
        {
            var json = JsonSerializer.Serialize(
                corpo,
                corpo.GetType(),
                JsonOptions);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");
        }

        return await _http.SendAsync(request);
    }

    private static async Task<T?> ProcessarRespostaAsync<T>(
    HttpResponseMessage response)
    {
        using (response)
        {
            var conteudo =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    ObterMensagemErro(
                        conteudo,
                        (int)response.StatusCode));
            }

            if (typeof(T) == typeof(object))
                return default;

            if (string.IsNullOrWhiteSpace(conteudo))
                return default;

            if (typeof(T) == typeof(string))
            {
                var texto = conteudo.Trim('"');
                return (T)(object)texto;
            }

            return JsonSerializer.Deserialize<T>(
                conteudo,
                JsonOptions);
        }
    }

    private static string ObterMensagemErro(
        string conteudo,
        int statusCode)
    {
        if (string.IsNullOrWhiteSpace(conteudo))
            return $"Erro HTTP {statusCode}.";

        try
        {
            var texto =
                JsonSerializer.Deserialize<string>(conteudo);

            if (!string.IsNullOrWhiteSpace(texto))
                return texto;
        }
        catch
        {
        }

        return conteudo;
    }

    private static async Task SalvarSessaoAsync(
        AuthResponse auth)
    {
        await SecureStorage.Default.SetAsync(
            AccessTokenKey,
            auth.AccessToken);

        await SecureStorage.Default.SetAsync(
            RefreshTokenKey,
            auth.RefreshToken);
    }

    public async Task DesvincularEmailAsync(
        DesvincularEmailRequest dto)
    {
        await PutAsync("Auth/DesvincularEmail", dto);
    }

    public Task<List<Contato>?> GetContatosAsync()
    {
        return GetAsync<List<Contato>>("Contatos");
    }

    public async Task AdicionarContatoAsync(
        AdicionarContatoRequest dto)
    {
        await PostAsync("Contatos", dto);
    }

    public async Task AtualizarContatoAsync(
        int contatoId,
        AtualizarContatoRequest dto)
    {
        await PutAsync(
            $"Contatos/{contatoId}",
            dto);
    }

    public async Task RemoverContatoAsync(
        int contatoId)
    {
        await DeleteAsync(
            $"Contatos/{contatoId}");
    }

    public async Task SolicitarVinculoAsync(
    SolicitarVinculoRequest dto)
    {
        await PostAsync(
            "Acompanhamentos/Solicitar",
            dto);
    }

    public Task<List<SolicitacaoVinculoPendente>?>
        GetSolicitacoesPendentesAsync()
    {
        return GetAsync<List<SolicitacaoVinculoPendente>>(
            "Acompanhamentos/Pendentes");
    }

    public Task<List<SolicitacaoVinculoEnviada>?>
        GetSolicitacoesEnviadasAsync()
    {
        return GetAsync<List<SolicitacaoVinculoEnviada>>(
            "Acompanhamentos/Enviadas");
    }

    public Task<List<VinculoAceitoResponse>?>
        GetAcompanhandoAsync()
    {
        return GetAsync<List<VinculoAceitoResponse>>(
            "Acompanhamentos/Acompanhando");
    }

    public Task<List<VinculoAceitoResponse>?>
        GetSendoAcompanhadoAsync()
    {
        return GetAsync<List<VinculoAceitoResponse>>(
            "Acompanhamentos/SendoAcompanhado");
    }

    public async Task AceitarVinculoAsync(int id)
    {
        await PutAsync(
            $"Acompanhamentos/{id}/Aceitar",
            new { });
    }

    public async Task RecusarVinculoAsync(int id)
    {
        await PutAsync(
            $"Acompanhamentos/{id}/Recusar",
            new { });
    }

    public async Task RemoverVinculoAsync(int id)
    {
        await DeleteAsync(
            $"Acompanhamentos/{id}");
    }

    public Task<List<Nota>?> GetMinhasNotasAsync()
    {
        return GetAsync<List<Nota>>(
            "Notas/Minhas");
    }

    public Task<List<Nota>?> GetNotasCompartilhadasAsync(
        int acompanhadoId)
    {
        return GetAsync<List<Nota>>(
            $"Notas/Compartilhadas/{acompanhadoId}");
    }

    public async Task CriarNotaAsync(Nota nota)
    {
        await PostAsync(
            "Notas",
            nota);
    }

    public async Task AtualizarNotaAsync(
        int id,
        Nota nota)
    {
        await PutAsync(
            $"Notas/{id}",
            nota);
    }

    public async Task RemoverNotaAsync(int id)
    {
        await DeleteAsync(
            $"Notas/{id}");
    }

    public async Task RegistrarRespiracaoAsync()
    {
        await PostAsync(
            "TecnicasRespiracao/Registrar",
            new { });
    }

    public Task<List<TecnicaRespiracao>?>
        GetHistoricoRespiracaoAsync()
    {
        return GetAsync<List<TecnicaRespiracao>>(
            "TecnicasRespiracao/Historico");
    }

    public async Task RegistrarRespiracaoAsync(
    RegistrarRespiracaoRequest dto)
    {
        await PostAsync(
            "TecnicasRespiracao/Registrar",
            dto);
    }

    public Task<EstatisticasAcompanhadoResponse?>
    GetEstatisticasAcompanhadoAsync(
        int acompanhadoId)
    {
        return GetAsync<EstatisticasAcompanhadoResponse>(
            $"Estatisticas/Acompanhado/{acompanhadoId}");
    }

    public Task<byte[]> BaixarRelatorioEstatisticasAsync(
    int acompanhadoId)
    {
        return BaixarArquivoAutenticadoAsync(
            $"Estatisticas/Acompanhado/{acompanhadoId}/Relatorio");
    }

    private async Task<byte[]> BaixarArquivoAutenticadoAsync(
        string rota,
        bool tentarRefresh = true)
    {
        var token = await SecureStorage.Default.GetAsync(
            AccessTokenKey);

        var response = await EnviarBrutoAsync(
            HttpMethod.Get,
            rota,
            null,
            token);

        if (response.StatusCode == HttpStatusCode.Unauthorized &&
            tentarRefresh)
        {
            response.Dispose();

            if (await RenovarTokenAsync())
            {
                return await BaixarArquivoAutenticadoAsync(
                    rota,
                    false);
            }

            throw new InvalidOperationException(
                "Sua sessão expirou. Faça login novamente.");
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var conteudo =
                    await response.Content.ReadAsStringAsync();

                throw new InvalidOperationException(
                    ObterMensagemErro(
                        conteudo,
                        (int)response.StatusCode));
            }

            return await response.Content.ReadAsByteArrayAsync();
        }
    }

    public Task<List<Notificacao>?>
    GetNotificacoesAsync()
    {
        return GetAsync<List<Notificacao>>(
            "Notificacoes");
    }

    public Task<List<Notificacao>?>
        GetNotificacoesNaoLidasAsync()
    {
        return GetAsync<List<Notificacao>>(
            "Notificacoes/NaoLidas");
    }

    public async Task MarcarNotificacaoLidaAsync(
        int notificacaoId)
    {
        await PutAsync(
            $"Notificacoes/{notificacaoId}/Ler",
            new { });
    }

    public async Task MarcarTodasNotificacoesLidasAsync()
    {
        await PutAsync(
            "Notificacoes/LerTodas",
            new { });
    }

    public async Task ExcluirNotificacaoAsync(
    int notificacaoId)
    {
        await DeleteAsync(
            $"Notificacoes/{notificacaoId}");
    }

    public async Task RegistrarFirebaseInstallationAsync(
    string firebaseInstallationId)
    {
        await PutAsync(
            "Auth/FirebaseInstallation",
            new RegistrarFirebaseInstallationRequest
            {
                FirebaseInstallationId =
                    firebaseInstallationId
            });
    }

    public async Task TestarPushAsync()
    {
        await PostAsync(
            "FirebaseTeste",
            new { });
    }

    public Task<EmergenciaResponse?>
        GetMinhaEmergenciaAtivaAsync()
    {
        return GetOpcional404Async<EmergenciaResponse>(
            "Emergencias/MinhaAtiva");
    }

    public Task<EmergenciaDetalheResponse?>
    GetEmergenciaAsync(int emergenciaId)
    {
        return GetAsync<EmergenciaDetalheResponse>(
            $"Emergencias/{emergenciaId}");
    }

    public async Task AtualizarLocalizacaoEmergenciaAsync(
    int emergenciaId, decimal latitude, decimal longitude)
    {
        await PutAsync(
            $"Emergencias/{emergenciaId}/Localizacao",
            new
            {
                Latitude = latitude,
                Longitude = longitude
            });
    }


    public Task<List<Pasta>?> ObterPastasAsync()
    {
        return GetAsync<List<Pasta>>(
            "Pastas/GetPastas");
    }

    public async Task CriarPastaAsync(Pasta pasta)
    {
        await PostAsync("Pastas", new { pasta.Nome });
    }

    public async Task RenomearPastaAsync(int id, Pasta pasta)
    {
        await PutAsync($"Pastas/{id}", new { pasta.Nome });
    }

    public async Task ExcluirPastaAsync(int id)
    {
        await DeleteAsync($"Pastas/{id}");
    }


    public async Task EnviarFeedbackAsync(
        int tipoFeedback,
        string mensagem)
    {
        await PostAsync(
            "Feedbacks",
            new
            {
                TipoFeedback = tipoFeedback,
                Mensagem = mensagem
            });
    }


    public async Task RecuperarSenhaAsync(string email)
    {
        await EnviarSemAuthAsync<string>(
            HttpMethod.Post,
            "Auth/RecuperarSenha",
            new
            {
                Email = email
            });
    }

    public async Task VerificarCodigoAsync(
        string email,
        string codigo)
    {
        await EnviarSemAuthAsync<string>(
            HttpMethod.Post,
            "Auth/VerificarCodigo",
            new
            {
                Email = email,
                Codigo = codigo
            });
    }

    public async Task RedefinirSenhaAsync(
        string email,
        string codigo,
        string novaSenha)
    {
        await EnviarSemAuthAsync<string>(
            HttpMethod.Post,
            "Auth/RedefinirSenha",
            new
            {
                Email = email,
                Codigo = codigo,
                NovaSenha = novaSenha
            });
    }


}