using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Parametrización del sistema (<c>Menu51_ParametrizacionSistema</c> y sus ventanas). Todo exige ser administrador.
/// Cada operación escribe solo las columnas que expone.
/// </summary>
public interface IParametrizacionSistemaService
{
    Task<NumeracionOrdenes> GetNumberingAsync(CancellationToken cancellationToken = default);

    Task SaveNumberingAsync(NumeracionOrdenes numbering, CancellationToken cancellationToken = default);

    Task<OpcionesSistema> GetOptionsAsync(CancellationToken cancellationToken = default);

    Task SaveOptionsAsync(OpcionesSistema options, CancellationToken cancellationToken = default);

    Task<ConexionWeb> GetWebConnectionAsync(CancellationToken cancellationToken = default);

    Task SaveWebConnectionAsync(ConexionWeb connection, CancellationToken cancellationToken = default);

    Task<VigenciaSistema> GetValidityAsync(CancellationToken cancellationToken = default);

    Task SaveValidityAsync(VigenciaSistema validity, CancellationToken cancellationToken = default);

    /// <summary>Accesos a las bases web y servidores FTP, sin las claves.</summary>
    Task<ConfiguracionRemota> GetRemoteSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Las claves nuevas quedan solo en el almacén protegido de esta máquina; la que Neolab haya escrito en la base
    /// no se modifica. Los accesos que no vengan en la lista no se tocan.
    /// </summary>
    Task SaveRemoteSettingsAsync(ConfiguracionRemotaInput settings, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DatoSistema>> GetPatientFieldsAsync(CancellationToken cancellationToken = default);

    /// <summary>Recibe todos los datos, con los fijos primero; el orden de los demás es su nueva posición.</summary>
    Task SavePatientFieldsAsync(IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DatoSistema>> GetOrderFieldsAsync(CancellationToken cancellationToken = default);

    /// <inheritdoc cref="SavePatientFieldsAsync"/>
    Task SaveOrderFieldsAsync(IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Correlativo>> GetCountersAsync(CancellationToken cancellationToken = default);

    /// <summary>Cambia el valor de un correlativo, solo si nadie lo movió desde que se leyó.</summary>
    Task UpdateCounterAsync(Correlativo current, long newValue, CancellationToken cancellationToken = default);

    /// <summary>Estaciones en red.</summary>
    Task<IReadOnlyList<Estacion>> GetStationsAsync(CancellationToken cancellationToken = default);

    Task RenameStationAsync(string station, string description, CancellationToken cancellationToken = default);

    Task SaveStationAsync(
        string station, ConfiguracionEstacion configuration, CancellationToken cancellationToken = default);

    /// <summary>Define la estación servidor. Las estaciones abiertas deben reiniciarse.</summary>
    Task SetServerStationAsync(string station, CancellationToken cancellationToken = default);

    /// <summary>Elimina una estación en red que no sea el servidor ni la de la sesión.</summary>
    Task DeleteStationAsync(string station, CancellationToken cancellationToken = default);

    /// <summary>Meses con tabla de órdenes, en orden ascendente.</summary>
    Task<IReadOnlyList<PeriodoMensual>> GetPeriodsAsync(CancellationToken cancellationToken = default);

    /// <summary>El mes que sigue al último creado, o el actual si no hay ninguno.</summary>
    Task<PeriodoMensual> GetNextPeriodAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea las tablas del mes. Devuelve <c>false</c> si ya existían.</summary>
    Task<bool> CreatePeriodAsync(PeriodoMensual period, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImagenPropia>> GetImagesAsync(CancellationToken cancellationToken = default);

    /// <summary>Bytes de la imagen; vacío si la fila no tiene contenido.</summary>
    Task<byte[]> GetImageContentAsync(long id, CancellationToken cancellationToken = default);

    Task<UsoImagen> GetImageUsageAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Elimina una imagen que no esté en uso.</summary>
    Task DeleteImageAsync(long id, CancellationToken cancellationToken = default);
}
