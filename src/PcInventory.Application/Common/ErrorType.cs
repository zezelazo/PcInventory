namespace PcInventory.Application.Common;

/// <summary>
/// Tipos de error de negocio agnósticos de HTTP.
/// </summary>
public enum ErrorType
{
    None = 0,
    Validation,
    NotFound,
    Unauthorized,
    Forbidden,
    Conflict,
    Unexpected
}
