using AliquaLab.Application.Features.Parametrizacion.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Datos de la parametrización del sistema: <c>parametrosgloL</c> (por grupos de columnas), <c>parametroslocL</c>,
/// <c>elementosdefL</c>, <c>correlativosL</c> e <c>imagenesL</c>. Las claves remotas van al almacén protegido.
/// </summary>
public interface IParametrizacionData
{
    Task<NumeracionOrdenes> GetNumberingAsync(CancellationToken cancellationToken = default);

    Task UpdateNumberingAsync(NumeracionOrdenes numbering, CancellationToken cancellationToken = default);

    Task<OpcionesSistema> GetOptionsAsync(CancellationToken cancellationToken = default);

    Task UpdateOptionsAsync(OpcionesSistema options, CancellationToken cancellationToken = default);

    Task<ConexionWeb> GetWebConnectionAsync(CancellationToken cancellationToken = default);

    Task UpdateWebConnectionAsync(ConexionWeb connection, CancellationToken cancellationToken = default);

    Task<VigenciaSistema> GetValidityAsync(CancellationToken cancellationToken = default);

    Task UpdateValidityAsync(VigenciaSistema validity, CancellationToken cancellationToken = default);

    Task<ConfiguracionRemota> GetRemoteSettingsAsync(CancellationToken cancellationToken = default);

    Task UpdateRemoteSettingsAsync(ConfiguracionRemotaInput settings, CancellationToken cancellationToken = default);

    /// <summary>Datos fijos del paciente (32, 26, 25, 24) seguidos de los de tipo <c>P</c> por posición.</summary>
    Task<IReadOnlyList<DatoSistema>> GetPatientFieldsAsync(CancellationToken cancellationToken = default);

    /// <summary>La posición de cada dato no fijo es su orden en la lista. Atómico.</summary>
    Task UpdatePatientFieldsAsync(IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default);

    /// <summary>El dato 1 (fijo) seguido de los de tipo <c>O</c> por posición.</summary>
    Task<IReadOnlyList<DatoSistema>> GetOrderFieldsAsync(CancellationToken cancellationToken = default);

    /// <inheritdoc cref="UpdatePatientFieldsAsync"/>
    Task UpdateOrderFieldsAsync(IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Correlativo>> GetCountersAsync(CancellationToken cancellationToken = default);

    /// <summary><c>false</c> si no hay una fila con esa clave y ese valor.</summary>
    Task<bool> UpdateCounterAsync(Correlativo current, long newValue, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Estacion>> GetStationsAsync(CancellationToken cancellationToken = default);

    Task<bool> RenameStationAsync(string station, string description, CancellationToken cancellationToken = default);

    Task<bool> UpdateStationAsync(
        string station, ConfiguracionEstacion configuration, CancellationToken cancellationToken = default);

    Task SetServerStationAsync(string station, CancellationToken cancellationToken = default);

    Task DeleteStationAsync(string station, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImagenPropia>> GetImagesAsync(CancellationToken cancellationToken = default);

    /// <summary><c>null</c> si la imagen no existe; vacío si no tiene contenido.</summary>
    Task<byte[]?> FindImageContentAsync(long id, CancellationToken cancellationToken = default);

    Task<UsoImagen> GetImageUsageAsync(long id, CancellationToken cancellationToken = default);

    Task DeleteImageAsync(long id, CancellationToken cancellationToken = default);
}
