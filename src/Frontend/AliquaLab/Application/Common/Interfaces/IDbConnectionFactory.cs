using System.Data.Common;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Crea conexiones abiertas a la base de datos del laboratorio.</summary>
public interface IDbConnectionFactory
{
    /// <summary>Abre una conexión nueva; quien la recibe debe liberarla.</summary>
    Task<DbConnection> OpenAsync(CancellationToken cancellationToken = default);
}