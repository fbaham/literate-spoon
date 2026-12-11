namespace AliquaLab.Infrastructure.Configuration;

/// <summary>Integraciones externas (sección <c>Integrations</c>). Los servicios web no usan claves.</summary>
public sealed class IntegrationOptions
{
    public const string SectionName = "Integrations";

    /// <summary>Tiempo máximo de cada intento. 100 s es el valor por omisión de los proxies legacy.</summary>
    public int TimeoutSeconds { get; set; } = 100;

    /// <summary>Reintentos adicionales, solo en operaciones de lectura.</summary>
    public int MaxRetries { get; set; } = 2;

    public int RetryDelayMilliseconds { get; set; } = 1000;

    /// <summary>Destinos de <c>IntercambiosLocales</c> por nombre.</summary>
    public Dictionary<string, SoapDestinationOptions> Exchanges { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Destinos de <c>EnvioInformes</c> por nombre.</summary>
    public Dictionary<string, SoapDestinationOptions> Reports { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public RayenOptions Rayen { get; set; } = new();

    public HospitalCastroOptions HospitalCastro { get; set; } = new();

    /// <summary>Servidores FTP por nombre.</summary>
    public Dictionary<string, FtpDestinationOptions> Ftp { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public MailOptions Mail { get; set; } = new();

    public DeviceOptions Devices { get; set; } = new();
}

/// <summary>Comunicación TCP con equipos y estaciones (<c>Integrations:Devices</c>).</summary>
public sealed class DeviceOptions
{
    /// <summary>
    /// Dirección IP en la que escucha el servidor. Por omisión solo la propia máquina; el legacy escuchaba en todas
    /// las interfaces (<c>0.0.0.0</c>), que hay que configurar para recibir equipos de la red.
    /// </summary>
    public string BindAddress { get; set; } = "127.0.0.1";

    /// <summary>Clientes simultáneos del servidor; los que exceden se rechazan.</summary>
    public int MaxConnections { get; set; } = 10;

    /// <summary>
    /// Máximo por envío y máximo que se recibe de una conexión sin haberle respondido (el protocolo no delimita
    /// mensajes). Al excederlo en recepción se cierra la conexión.
    /// </summary>
    public int MaxMessageBytes { get; set; } = 1024 * 1024;

    /// <summary>Tiempo máximo para conectar y para cada envío.</summary>
    public int TimeoutSeconds { get; set; } = 10;
}

/// <summary>Cifrado de las conexiones FTP y SMTP. Nunca se aceptan certificados inválidos.</summary>
public enum TransportSecurity
{
    /// <summary>Usa TLS si el servidor lo ofrece.</summary>
    Auto,

    /// <summary>Exige TLS negociado sobre el puerto normal (AUTH TLS / STARTTLS).</summary>
    RequireTls,

    /// <summary>TLS desde el inicio de la conexión (puertos 990 / 465).</summary>
    ImplicitTls,
}

/// <summary>
/// Servidor FTP (<c>Integrations:Ftp:&lt;nombre&gt;</c>). La clave se lee del almacén protegido (<c>Ftp:&lt;nombre&gt;</c>)
/// y, si no está, de user secrets o variables de entorno; nunca de appsettings.
/// </summary>
public sealed class FtpDestinationOptions
{
    public string? Host { get; set; }

    public int Port { get; set; } = 21;

    /// <summary>Carpeta base, relativa a la de inicio de sesión (el subdominio del legacy).</summary>
    public string BaseDirectory { get; set; } = "";

    public TransportSecurity Security { get; set; } = TransportSecurity.Auto;

    public string? UserName { get; set; }

    public string? Password { get; set; }
}

/// <summary>
/// Servidor SMTP (<c>Integrations:Mail</c>). La clave se lee del almacén protegido (<c>Mail</c>) y, si no está, de
/// user secrets o variables de entorno; nunca de appsettings. Sin usuario se envía sin autenticar.
/// </summary>
public sealed class MailOptions
{
    public string? Host { get; set; }

    /// <summary>Con <see cref="TransportSecurity.Auto"/>, el puerto 465 usa TLS implícito.</summary>
    public int Port { get; set; } = 587;

    public TransportSecurity Security { get; set; } = TransportSecurity.Auto;

    /// <summary>Remitente. Sin valor se usa el usuario, si es una dirección de correo.</summary>
    public string? FromAddress { get; set; }

    public string? FromName { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }
}

/// <summary>Rayen / Salud en Red (<c>Integrations:Rayen</c>).</summary>
public sealed class RayenOptions
{
    /// <summary>Nombre del ambiente activo en <see cref="Environments"/>. Sin valor no se envía nada.</summary>
    public string? Environment { get; set; }

    public Dictionary<string, RayenEnvironmentOptions> Environments { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class RayenEnvironmentOptions
{
    /// <summary>Dirección del servicio <c>Laboratorio.svc</c>, sin usuario ni clave.</summary>
    public string? Url { get; set; }

    /// <summary>Namespace de los tipos de datos; la plataforma de integraciones usa uno distinto.</summary>
    public string DataNamespace { get; set; } = "http://Laboratorio.Saydex.cl";

    /// <summary>El contrato incluye <c>FechaHoraTomaExamen</c> en cada resultado.</summary>
    public bool SendsSampleDateTime { get; set; } = true;
}

/// <summary>Hospital de Castro (<c>Integrations:HospitalCastro</c>).</summary>
public sealed class HospitalCastroOptions
{
    /// <summary>Servicios <c>Admission</c>, <c>BkLab</c> y <c>Fonasa</c>.</summary>
    public Dictionary<string, SoapDestinationOptions> Services { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Usuario que se declara al consultar admisión. No viene en appsettings: user secrets o entorno.</summary>
    public string? AdmissionUser { get; set; }

    public string AdmissionIpAddress { get; set; } = "0.0.0.0";

    public string AdmissionSystem { get; set; } = "Laboratorio";
}

public sealed class SoapDestinationOptions
{
    /// <summary>Dirección del servicio <c>.asmx</c>, sin usuario ni clave.</summary>
    public string? Url { get; set; }

    /// <summary>Namespace SOAP del servicio (termina en <c>/</c>); cada dominio publica el suyo.</summary>
    public string? Namespace { get; set; }

    /// <summary><c>EnviarDesdeLab</c> y <c>TraerDesdeLab</c> reciben además el parámetro <c>subdominio</c>.</summary>
    public bool SendsSubdomain { get; set; }
}
