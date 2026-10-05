namespace Mindity_front.Models;

public class CadastroRequest
{
    public string Nome { get; set; } = string.Empty;
    public string Genero { get; set; } = string.Empty;
    public string? FotoPerfil { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class RefreshRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class AuthResponse
{
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodCompartilhamento { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiraEm { get; set; }
}

public class UsuarioAtualResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Genero { get; set; } = string.Empty;
    public string CodCompartilhamento { get; set; } = string.Empty;
    public string? FotoPerfil { get; set; }
    public string? Email { get; set; }
    public bool EmailVinculado { get; set; }
}