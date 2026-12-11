using System.Data;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Parametrizacion;

/// <summary>Configuración por estación (<c>parametroslocL</c> e <c>impresorasL</c>).</summary>
public sealed partial class ParametrizacionData : IParametrizacionLocalData
{
    public async Task<IReadOnlyList<LookupItem>> GetLocalStationsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Code, string Name)>(new CommandDefinition(
            """
            SELECT ISNULL(estacion, ''), ISNULL(descripcion, '')
            FROM [dbo].[parametroslocL] WHERE red = 1 ORDER BY estacion
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new LookupItem(r.Code, r.Name)).ToList();
    }

    public async Task<EstacionLocal?> FindLocalStationAsync(
        string station, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<LocalStationRow>(new CommandDefinition(
            """
            SELECT TOP (1) ISNULL(estacion, '') AS Codigo, ISNULL(nombre, '') AS Nombre, ISNULL(version, '') AS Version,
                ISNULL(serie, '') AS Serie,
                CASE WHEN estacion = (SELECT TOP (1) servidor FROM [dbo].[parametrosgloL]) THEN 1 ELSE 0 END
                    AS EsServidor,
                ISNULL(descripcion, '') AS Descripcion, ISNULL(dedicado, '') AS Dedicado,
                CAST(ISNULL(parcial, 0) AS int) AS Parcial, ISNULL(propio, '') AS Propio,
                ISNULL(puerto, '') AS Puerto, ISNULL([virtual], '') AS PuertoVirtual,
                CAST(ISNULL(formato, 0) AS int) AS Formato, ISNULL(ancho, 0) AS Ancho,
                CAST(ISNULL(margen1, 0) AS int) AS Margen, ISNULL(puerto2, '') AS Puerto2,
                CAST(ISNULL(impretiq, 0) AS int) AS ImpresoraEtiquetas,
                CAST(ISNULL(selmultiple, 0) AS int) AS SeleccionMultiple,
                CAST(ISNULL(bonounico, 0) AS int) AS Recibo, CAST(ISNULL(ingunico, 0) AS int) AS SiguientePaciente,
                ISNULL(interaccion, '') AS Interaccion, CAST(ISNULL(ingreso, 0) AS int) AS Ingreso,
                ISNULL(externo, '') AS Externo, CAST(ISNULL(recepcion, 0) AS int) AS Recepcion,
                ISNULL(margen2, 0) AS SinSiguienteOrden, ISNULL(margen3, 0) AS CitacionesWeb,
                CAST(historico AS int) AS Historico, CAST(ISNULL(predeterminado, 0) AS int) AS Predeterminado
            FROM [dbo].[parametroslocL]
            WHERE estacion = @station AND red = 1
            """,
            new { station },
            cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        return new EstacionLocal(
            row.Codigo,
            row.Nombre,
            row.Version,
            row.Serie,
            row.EsServidor == 1,
            new RegistroEstacion
            {
                Descripcion = row.Descripcion,
                Dedicado = row.Dedicado,
                Parcial = row.Parcial,
                Propio = row.Propio,
            },
            new PuertoEtiquetas
            {
                Puerto = row.Puerto,
                Virtual = row.PuertoVirtual,
                Formato = row.Formato,
                Ancho = row.Ancho,
                Margen = row.Margen,
            },
            new PuertoRecibos { Puerto = row.Puerto2 },
            new ComportamientoEstacion
            {
                ImpresoraEtiquetas = row.ImpresoraEtiquetas,
                SeleccionMultiple = row.SeleccionMultiple,
                Recibo = row.Recibo,
                SiguientePaciente = row.SiguientePaciente,
                Interaccion = row.Interaccion,
                Ingreso = row.Ingreso,
                Externo = row.Externo,
                Recepcion = row.Recepcion,
                SinSiguienteOrden = row.SinSiguienteOrden,
                CitacionesWeb = row.CitacionesWeb,
                Historico = row.Historico,
            },
            row.Predeterminado);
    }

    public async Task<IReadOnlyList<LookupItem>> GetOriginsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Code, string Name)>(new CommandDefinition(
            """
            SELECT ISNULL(codigo, ''), ISNULL(nombre, '')
            FROM [dbo].[elementos1L] WHERE ISNULL(codigo, '') <> '' ORDER BY nombre
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new LookupItem(r.Code, r.Name)).ToList();
    }

    public async Task<IReadOnlyList<int>> GetLabelFormatsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var numbers = await connection.QueryAsync<int>(new CommandDefinition(
            """
            SELECT DISTINCT CAST(numero AS int) FROM [dbo].[formatosL]
            WHERE tipo = 'etiquetas' AND numero IS NOT NULL ORDER BY 1
            """,
            cancellationToken: cancellationToken));

        return numbers.ToList();
    }

    public async Task<bool> CreateStationAsync(NuevaEstacion station, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // Valores iniciales del legacy: etiquetas por la cola "R" y sin marcas de interacción. El rango se bloquea
        // para que dos equipos no creen el mismo número.
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            INSERT INTO [dbo].[parametroslocL]
                (version, estacion, nombre, descripcion, serie, servidor, selmultiple, bonounico, impretiq, puerto,
                 formato, ancho, margen1, margen2, margen3, separacion, ingunico, satelite, [auto], dedicado, ingreso,
                 red, parcial, predeterminado, interaccion, propio, externo, recepcion, puerto2, historico, [virtual])
            SELECT '', @Codigo, @Nombre, @Descripcion, '', 0, 1, 0, 0, 'R', 1, 0, 0, 0, 0, 0, 0, 0, 0, '', 0,
                 1, 0, 0, '000000000000000000000000000000', '', '', 0, '', 0, ''
            WHERE NOT EXISTS (
                SELECT 1 FROM [dbo].[parametroslocL] WITH (UPDLOCK, HOLDLOCK) WHERE estacion = @Codigo);
            DECLARE @created int = @@ROWCOUNT;
            COMMIT TRANSACTION;
            SELECT @created;
            """,
            station,
            cancellationToken: cancellationToken)) > 0;
    }

    public Task<bool> UpdateRegistrationAsync(
        string station, RegistroEstacion registration, CancellationToken cancellationToken = default) =>
        UpdateLocalAsync(
            "descripcion = @Descripcion, dedicado = @Dedicado, parcial = @Parcial, propio = @Propio",
            station, registration, cancellationToken);

    public Task<bool> UpdateLabelPortAsync(
        string station, PuertoEtiquetas labels, CancellationToken cancellationToken = default) =>
        UpdateLocalAsync(
            "puerto = @Puerto, [virtual] = @Virtual, formato = @Formato, ancho = @Ancho, margen1 = @Margen",
            station, labels, cancellationToken);

    public Task<bool> UpdateReceiptPortAsync(
        string station, PuertoRecibos receipts, CancellationToken cancellationToken = default) =>
        UpdateLocalAsync("puerto2 = @Puerto", station, receipts, cancellationToken);

    public Task<bool> UpdateBehaviorAsync(
        string station, ComportamientoEstacion behavior, CancellationToken cancellationToken = default) =>
        UpdateLocalAsync(
            """
            impretiq = @ImpresoraEtiquetas, selmultiple = @SeleccionMultiple, bonounico = @Recibo,
            ingunico = @SiguientePaciente, interaccion = @Interaccion, ingreso = @Ingreso, externo = @Externo,
            recepcion = @Recepcion, margen2 = @SinSiguienteOrden, margen3 = @CitacionesWeb, historico = @Historico
            """,
            station,
            // Sin Marca/ConMarca: Dapper solo toma las propiedades.
            behavior,
            cancellationToken);

    public Task<bool> UpdateStartupModuleAsync(
        string station, int module, CancellationToken cancellationToken = default) =>
        UpdateLocalAsync("predeterminado = @module", station, new { module }, cancellationToken);

    public async Task<IReadOnlyList<AsignacionImpresora>> GetPrinterAssignmentsAsync(
        string station, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Nombre, string Funcion, string Puerto)>(new CommandDefinition(
            """
            SELECT ISNULL(nombre, ''), ISNULL(funcion, ''), ISNULL(puerto, '')
            FROM [dbo].[impresorasL] WHERE estacion = @station ORDER BY nombre
            """,
            new { station },
            cancellationToken: cancellationToken));

        return rows.Select(r => new AsignacionImpresora(r.Nombre, r.Funcion, r.Puerto)).ToList();
    }

    public async Task SavePrinterAssignmentsAsync(
        string station, IReadOnlyList<AsignacionImpresora> assignments, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction =
            await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        foreach (var assignment in assignments)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE [dbo].[impresorasL] SET funcion = @Funcion, puerto = @Puerto
                WHERE estacion = @station AND nombre = @Nombre;
                IF @@ROWCOUNT = 0
                    INSERT INTO [dbo].[impresorasL] (estacion, nombre, funcion, puerto)
                    VALUES (@station, @Nombre, @Funcion, @Puerto);
                """,
                new { station, assignment.Nombre, assignment.Funcion, assignment.Puerto },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    // Las asignaciones son constantes de esta clase.
    private async Task<bool> UpdateLocalAsync(
        string assignments, string station, object values, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var parameters = new DynamicParameters(values);
        parameters.Add("station", station);

        return await connection.ExecuteAsync(new CommandDefinition(
            $"UPDATE [dbo].[parametroslocL] SET {assignments} WHERE estacion = @station AND red = 1",
            parameters,
            cancellationToken: cancellationToken)) > 0;
    }

    private sealed class LocalStationRow
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Version { get; set; } = "";
        public string Serie { get; set; } = "";
        public int EsServidor { get; set; }
        public string Descripcion { get; set; } = "";
        public string Dedicado { get; set; } = "";
        public int Parcial { get; set; }
        public string Propio { get; set; } = "";
        public string Puerto { get; set; } = "";
        public string PuertoVirtual { get; set; } = "";
        public int Formato { get; set; }
        public int Ancho { get; set; }
        public int Margen { get; set; }
        public string Puerto2 { get; set; } = "";
        public int ImpresoraEtiquetas { get; set; }
        public int SeleccionMultiple { get; set; }
        public int Recibo { get; set; }
        public int SiguientePaciente { get; set; }
        public string Interaccion { get; set; } = "";
        public int Ingreso { get; set; }
        public string Externo { get; set; } = "";
        public int Recepcion { get; set; }
        public int SinSiguienteOrden { get; set; }
        public int CitacionesWeb { get; set; }
        public int Historico { get; set; }
        public int Predeterminado { get; set; }
    }
}
