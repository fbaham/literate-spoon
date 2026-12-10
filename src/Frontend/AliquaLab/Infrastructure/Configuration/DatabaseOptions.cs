namespace AliquaLab.Infrastructure.Configuration;

/// <summary>
/// Opciones de conexión a SQL Server (sección <c>Database</c>). La clave nunca va en appsettings.json:
/// se entrega por user secrets o variables de entorno. Alternativamente, <c>ConnectionStrings:LabDb</c>
/// (o el archivo protegido con DPAPI) aporta la cadena completa y tiene prioridad.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public const string ConnectionStringName = "LabDb";

    public string? Server { get; set; }

    public string? Database { get; set; }

    /// <summary>Autenticación integrada de Windows (true) o autenticación SQL (false).</summary>
    public bool IntegratedSecurity { get; set; } = true;

    public string? User { get; set; }

    public string? Password { get; set; }

    /// <summary>Solo debe activarse en desarrollo con certificados autofirmados.</summary>
    public bool TrustServerCertificate { get; set; }

    public bool Encrypt { get; set; } = true;

    /// <summary>Cadena completa resuelta (archivo protegido o <c>ConnectionStrings:LabDb</c>); no se enlaza desde la sección.</summary>
    public string? ConnectionString { get; set; }
}