namespace AliquaLab.Infrastructure.Configuration;

/// <summary>Almacén local protegido para la cadena de conexión de producción.</summary>
public interface IProtectedSettingsStore
{
    /// <summary>Devuelve la cadena de conexión guardada, o null si no existe o no se puede leer.</summary>
    string? ReadConnectionString();

    void SaveConnectionString(string connectionString);

    void Clear();
}