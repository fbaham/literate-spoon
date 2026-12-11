using AliquaLab.Domain.Enums;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Traduce códigos a nombres y viceversa (reemplaza <c>Class4.NombreDe</c>, <c>CodigoDe</c>, <c>OrdenDe</c>,
/// <c>NombreDeUsuario</c> y <c>CodigoDeUsuario</c>). Un código o nombre vacío, o que no existe, da cadena vacía salvo
/// que se indique otra cosa. La comparación no distingue mayúsculas, igual que la base.
/// </summary>
/// <remarks>
/// Los maestros encontrados quedan en caché: todo servicio que los edite debe llamar a <see cref="Invalidate"/>.
/// Lo que no se encuentra, los pacientes y las órdenes no se cachean.
/// </remarks>
public interface ILookupService
{
    /// <summary>Nombre (u otro campo) del elemento con ese código.</summary>
    Task<string> GetNameAsync(
        TipoElemento type, string? code, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default);

    /// <summary>Nombre (u otro campo) del registro del catálogo con ese código.</summary>
    Task<string> GetNameAsync(
        Catalogo catalog, string? code, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default);

    /// <summary>Código del elemento cuyo <paramref name="field"/> es <paramref name="value"/>.</summary>
    Task<string> GetCodeAsync(
        TipoElemento type, string? value, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default);

    /// <summary>Código del registro del catálogo cuyo <paramref name="field"/> es <paramref name="value"/>.</summary>
    Task<string> GetCodeAsync(
        Catalogo catalog, string? value, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default);

    /// <summary>
    /// Nombre que el laboratorio le dio al elemento número <paramref name="number"/> (<c>elementosdefL</c>). Como en el
    /// legacy, 320 devuelve <c>DV</c> (dígito verificador) si existe el elemento 32.
    /// </summary>
    Task<string> GetElementLabelAsync(int number, CancellationToken cancellationToken = default);

    /// <summary>Nombre del usuario. Si el código no existe devuelve el mismo código.</summary>
    Task<string> GetUserNameAsync(string? code, CancellationToken cancellationToken = default);

    /// <summary>Código del usuario con ese nombre.</summary>
    Task<string> GetUserCodeAsync(string? name, CancellationToken cancellationToken = default);

    /// <summary>Nombre del paciente con ese identificador.</summary>
    Task<string> GetPatientNameAsync(string? id, CancellationToken cancellationToken = default);

    /// <summary>Correlativo de la orden con número único <paramref name="unico"/>; 0 si no existe.</summary>
    Task<long> GetOrderNumberAsync(CorrelativoOrden number, long unico, CancellationToken cancellationToken = default);

    /// <summary>Descarta la caché. Llamar después de crear, modificar o eliminar un maestro o un usuario.</summary>
    void Invalidate();
}
