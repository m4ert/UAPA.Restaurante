using Restaurant.Shared.DTOs.Auth;
using Restaurant.Shared.Enums;

namespace Restaurant.Client.Services;

/// <summary>
/// Almacena los datos del usuario autenticado durante la sesión activa.
/// Registrar como Singleton en el contenedor DI para que sea compartido
/// por todos los formularios durante el ciclo de vida de la aplicación.
/// </summary>
public class SessionContext
{
    private AuthResponseDto? _currentSession;

    /// <summary>Respuesta completa del login, incluyendo token y datos de usuario.</summary>
    public AuthResponseDto? CurrentSession => _currentSession;

    /// <summary>Indica si hay un usuario autenticado actualmente.</summary>
    public bool IsAuthenticated => _currentSession is not null;

    /// <summary>Nombre completo del usuario autenticado.</summary>
    public string UserFullName => _currentSession?.User.FullName ?? "—";

    /// <summary>Nombre de usuario (username) del usuario autenticado.</summary>
    public string Username => _currentSession?.User.Username ?? "—";

    /// <summary>Rol del usuario autenticado.</summary>
    public UserRole? UserRole => _currentSession?.User.Role;

    /// <summary>JWT token para adjuntar en cabeceras Authorization.</summary>
    public string Token => _currentSession?.Token ?? string.Empty;

    /// <summary>Guarda los datos de sesión tras un login exitoso.</summary>
    public void SetSession(AuthResponseDto response) => _currentSession = response;

    /// <summary>Limpia la sesión activa (logout).</summary>
    public void ClearSession() => _currentSession = null;

    /// <summary>
    /// Verifica si el usuario tiene uno de los roles permitidos.
    /// Útil para controlar acceso a formularios o funciones sensibles.
    /// </summary>
    public bool HasRole(params UserRole[] allowedRoles)
        => UserRole.HasValue && allowedRoles.Contains(UserRole.Value);
}
