namespace AliquaLab.Application.Features.Workstation.Dtos;

/// <summary>Columnas de <c>parametrosgloL</c> que usa la aplicación.</summary>
/// <param name="ClientName">Nombre del laboratorio (<c>laboratorio</c>).</param>
/// <param name="ServerStation">Código de la estación definida como servidor (<c>servidor</c>).</param>
/// <param name="ConsultationOnly">Modo solo consultas (<c>alcance = 1</c>).</param>
public sealed record GlobalParameters(string ClientName, string ServerStation, bool ConsultationOnly);

/// <summary>Cliente de la instalación y su modo de operación.</summary>
/// <param name="ClientName">Nombre del laboratorio; vacío si no está configurado.</param>
/// <param name="ConsultationOnly">Indica que la instalación está en modo solo consultas.</param>
public sealed record ClientState(string ClientName, bool ConsultationOnly)
{
    /// <summary>Texto del estado, como lo muestra el legacy.</summary>
    public string Description => ConsultationOnly ? "Solo Consultas" : "Operación Completa";
}

/// <summary>Estación en la que corre la aplicación.</summary>
/// <param name="HostName">Nombre del equipo.</param>
/// <param name="StationCode">Código de la estación, o <c>null</c> si el equipo no está registrado.</param>
/// <param name="IsServer">La estación es la definida como servidor (el legacy muestra <c>(S)</c>).</param>
/// <param name="ServerName">Servidor de base de datos al que se conecta.</param>
/// <param name="Client">Cliente y modo de operación.</param>
public sealed record WorkstationInfo(
    string HostName, string? StationCode, bool IsServer, string ServerName, ClientState Client);
