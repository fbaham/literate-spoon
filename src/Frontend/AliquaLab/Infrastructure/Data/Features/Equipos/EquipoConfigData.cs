using System.Data;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Equipos.Dtos;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Equipos;

/// <summary>
/// Equipos sobre <c>labocenter</c>, con SQL parametrizado. Los datos de conexión se guardan repetidos como en el
/// legacy: en <c>protocolo</c>/<c>puerto</c>/<c>parametros</c>/<c>ubicacion</c> y resumidos en <c>conexion</c>.
/// </summary>
public sealed class EquipoConfigData : IEquipoConfigData
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EquipoConfigData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(int Instancia, string Analizador, int Numero)>(new CommandDefinition(
            """
            SELECT CAST(instancia AS int), ISNULL(analizador, ''), CAST(ISNULL(numero, 1) AS int)
            FROM [dbo].[instanciasdefL] WHERE instancia IS NOT NULL ORDER BY instancia
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new InstanciaResumen(r.Instancia, r.Analizador, r.Numero)).ToList();
    }

    public async Task<InstanciaEquipo?> FindInstanceAsync(int instance, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<InstanceRow>(new CommandDefinition(
            """
            SELECT TOP (1) ISNULL(analizador, '') AS Analizador, CAST(ISNULL(numero, 1) AS int) AS Numero,
                CAST(ISNULL(digitos, 6) AS int) AS Digitos, CAST(ISNULL(registro, 0) AS int) AS Registro,
                CAST(ISNULL(carga, 0) AS int) AS Carga, CAST(ISNULL(protocolo, 0) AS int) AS Protocolo,
                CAST(ISNULL(puerto, 0) AS bigint) AS Puerto, ISNULL(parametros, '') AS Parametros,
                ISNULL(ubicacion, '') AS Ubicacion, ISNULL(posicion, '') AS Posicion,
                ISNULL(control1, '') AS Control1, ISNULL(control2, '') AS Control2, ISNULL(control3, '') AS Control3
            FROM [dbo].[instanciasdefL] WHERE instancia = @instance
            """,
            new { instance },
            cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        var lines = await connection.QueryAsync<ParametroEquipo>(new CommandDefinition(
            """
            SELECT CAST(ISNULL(linea, 0) AS int) AS Linea, ISNULL(parametro, '') AS Parametro,
                ISNULL(examen, '') AS Examen, ISNULL(posicion, 0) AS Posicion,
                CAST(ISNULL(caracteres, 0) AS int) AS Caracteres, ISNULL(idtec, '') AS IdTecnica,
                ISNULL(carga, '') AS Salida, ISNULL(resultado, '') AS Llegada, ISNULL(formato, '') AS Formato,
                ISNULL(tipo, '') AS Muestra, ISNULL(categoria, '') AS Categoria,
                CAST(CASE WHEN validable = 0 THEN 0 ELSE 1 END AS bit) AS Validable,
                CAST(CASE WHEN habilitado = 0 THEN 0 ELSE 1 END AS bit) AS Habilitado,
                ISNULL(subcategoria, '') AS Subcategoria, ISNULL(pertenencia, '') AS Pertenencia
            FROM [dbo].[instanciasdetL] WHERE instancia = @instance ORDER BY linea
            """,
            new { instance },
            cancellationToken: cancellationToken));

        var position = row.Posicion.Split(';');

        return new InstanciaEquipo
        {
            Instancia = instance,
            Analizador = row.Analizador,
            Numero = row.Numero,
            Conexion = ReadConnection(row),
            DigitosOrden = row.Digitos,
            Registro = (NivelRegistro)row.Registro,
            Carga = (ModoCarga)row.Carga,
            InicioId = position[0].Trim(),
            DigitosId = position.Length > 1 ? position[1].Trim() : string.Empty,
            Control1 = row.Control1.Trim(),
            Control2 = row.Control2.Trim(),
            Control3 = row.Control3.Trim(),
            Parametros = lines.AsList(),
        };
    }

    public async Task SaveInstanceAsync(
        InstanciaEquipo value, int? original, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // El bloqueo de rango impide que dos estaciones tomen el mismo número a la vez.
        string? current = null;

        if (original is { } number)
        {
            current = await AnalyzerOfAsync(number)
                ?? throw new NotFoundException($"La instancia {InstanciaEquipo.NombreDe(number)} ya no existe.");
        }

        if (value.Instancia != original && await AnalyzerOfAsync(value.Instancia) is not null)
        {
            throw new ConflictException($"La instancia {InstanciaEquipo.NombreDe(value.Instancia)} ya está asignada.");
        }

        // Una definición antigua puede nombrar un analizador que no está en la lista: se acepta si no cambia.
        if (!string.Equals(value.Analizador, current, StringComparison.OrdinalIgnoreCase)
            && await connection.ExecuteScalarAsync<int>(Command(
                "SELECT COUNT(*) FROM [dbo].[analizadoresL] WHERE nombre = @Analizador",
                new { value.Analizador })) == 0)
        {
            throw new NotFoundException($"El analizador \"{value.Analizador}\" no está definido.");
        }

        var link = value.Conexion;
        var serial = link.Tipo == TipoConexion.Serie;
        var parameters = new
        {
            value.Instancia,
            Original = original,
            value.Analizador,
            value.Numero,
            Conexion = Summary(link),
            Digitos = value.DigitosOrden,
            Registro = (int)value.Registro,
            Carga = (int)value.Carga,
            Protocolo = (int)link.Tipo,
            Puerto = serial || link.Tipo == TipoConexion.Tcp ? (long)link.Puerto : 0L,
            Parametros = serial
                ? string.Create(
                    CultureInfo.InvariantCulture,
                    $"{link.Velocidad},{ParityCode(link.Paridad, "n")},{link.BitsDatos},{link.BitsParada}")
                : string.Empty,
            Ubicacion = link.Direccion,
            Posicion = value.InicioId + ";" + value.DigitosId,
            value.Control1,
            value.Control2,
            value.Control3,
        };

        await connection.ExecuteAsync(Command(
            original is null
                ? """
                  INSERT INTO [dbo].[instanciasdefL] (instancia, estacion, analizador, numero, conexion, digitos,
                      registro, carga, protocolo, puerto, parametros, ubicacion, posicion, control1, control2, control3,
                      adicional, perfil)
                  VALUES (@Instancia, N'00', @Analizador, @Numero, @Conexion, @Digitos, @Registro, @Carga, @Protocolo,
                      @Puerto, @Parametros, @Ubicacion, @Posicion, @Control1, @Control2, @Control3, N'', N'')
                  """
                : """
                  UPDATE [dbo].[instanciasdefL]
                  SET instancia = @Instancia, estacion = N'00', analizador = @Analizador, numero = @Numero,
                      conexion = @Conexion, digitos = @Digitos, registro = @Registro, carga = @Carga,
                      protocolo = @Protocolo, puerto = @Puerto, parametros = @Parametros, ubicacion = @Ubicacion,
                      posicion = @Posicion, control1 = @Control1, control2 = @Control2, control3 = @Control3
                  WHERE instancia = @Original
                  """,
            parameters));

        // Incluye líneas huérfanas que hubiera con el número nuevo.
        await connection.ExecuteAsync(Command(
            "DELETE FROM [dbo].[instanciasdetL] WHERE instancia = @Instancia OR instancia = @Original",
            new { value.Instancia, Original = original ?? value.Instancia }));

        foreach (var line in value.Parametros)
        {
            // codigo es "1|tipo|examen a 15|"; vacío si el examen no existe.
            await connection.ExecuteAsync(Command(
                """
                INSERT INTO [dbo].[instanciasdetL] (instancia, estacion, linea, parametro, codigo, posicion, caracteres,
                    idtec, carga, resultado, formato, tipo, categoria, habilitado, examen, validable, subcategoria,
                    pertenencia)
                VALUES (@Instancia, N'00', @Linea, @Parametro,
                    ISNULL((SELECT TOP (1) N'1|' + ISNULL(tipo, N'') + N'|' + LEFT(codigo + REPLICATE(N' ', 15), 15) + N'|'
                            FROM [dbo].[examenesdefL] WHERE codigo = @Examen), N''),
                    @Posicion, @Caracteres, @IdTecnica, @Salida, @Llegada, @Formato, @Muestra, @Categoria, @Habilitado,
                    @Examen, @Validable, @Subcategoria, @Pertenencia)
                """,
                new
                {
                    value.Instancia,
                    line.Linea,
                    line.Parametro,
                    line.Examen,
                    line.Posicion,
                    line.Caracteres,
                    line.IdTecnica,
                    line.Salida,
                    line.Llegada,
                    line.Formato,
                    line.Muestra,
                    line.Categoria,
                    Habilitado = line.Habilitado ? 1 : 0,
                    Validable = line.Validable ? 1 : 0,
                    line.Subcategoria,
                    line.Pertenencia,
                }));
        }

        await transaction.CommitAsync(cancellationToken);

        CommandDefinition Command(string sql, object values) =>
            new(sql, values, transaction, cancellationToken: cancellationToken);

        Task<string?> AnalyzerOfAsync(int instance) => connection.QueryFirstOrDefaultAsync<string?>(Command(
            """
            SELECT TOP (1) ISNULL(analizador, '') FROM [dbo].[instanciasdefL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
            WHERE instancia = @instance
            """,
            new { instance }));
    }

    public async Task<bool> DeleteInstanceAsync(int instance, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var deleted = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[instanciasdefL] WHERE instancia = @instance",
            new { instance }, transaction, cancellationToken: cancellationToken));

        if (deleted == 0)
        {
            return false;
        }

        await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[instanciasdetL] WHERE instancia = @instance",
            new { instance }, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<IReadOnlyList<ExamenComunicable>> GetExamsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Codigo, string Nombre, string Categoria)>(new CommandDefinition(
            """
            SELECT codigo, ISNULL(compacto, ''), ISNULL(categoria, '')
            FROM [dbo].[examenesdefL] WHERE comunicable > 0 ORDER BY compacto, codigo
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new ExamenComunicable(r.Codigo, r.Nombre, r.Categoria)).ToList();
    }

    public async Task<IReadOnlyList<Analizador>> GetAnalyzersAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Nombre, string Sigla)>(new CommandDefinition(
            "SELECT nombre, ISNULL(sigla, '') FROM [dbo].[analizadoresL] WHERE nombre IS NOT NULL ORDER BY nombre",
            cancellationToken: cancellationToken));

        return rows.Select(r => new Analizador(r.Nombre, r.Sigla)).ToList();
    }

    public async Task SaveAnalyzerAsync(
        Analizador value, string? originalName, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // La comparación de la base no distingue mayúsculas: cambiar solo eso no es un duplicado.
        var renamed = !string.Equals(value.Nombre, originalName, StringComparison.OrdinalIgnoreCase);

        if (renamed && await connection.ExecuteScalarAsync<int>(Command(
                "SELECT COUNT(*) FROM [dbo].[analizadoresL] WITH (TABLOCK, UPDLOCK, HOLDLOCK) WHERE nombre = @Nombre")) > 0)
        {
            throw new ConflictException($"Ya existe el analizador \"{value.Nombre}\".");
        }

        if (originalName is null)
        {
            await connection.ExecuteAsync(Command(
                "INSERT INTO [dbo].[analizadoresL] (nombre, sigla) VALUES (@Nombre, @Sigla)"));
        }
        else
        {
            if (await connection.ExecuteAsync(Command(
                    "UPDATE [dbo].[analizadoresL] SET nombre = @Nombre, sigla = @Sigla WHERE nombre = @Original")) == 0)
            {
                throw new NotFoundException("El analizador ya no existe.");
            }

            await connection.ExecuteAsync(Command(
                "UPDATE [dbo].[instanciasdefL] SET analizador = @Nombre WHERE analizador = @Original"));
        }

        await transaction.CommitAsync(cancellationToken);

        CommandDefinition Command(string sql) => new(
            sql, new { value.Nombre, value.Sigla, Original = originalName }, transaction,
            cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteAnalyzerAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        if (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[instanciasdefL] WITH (TABLOCK, UPDLOCK, HOLDLOCK) WHERE analizador = @name",
                new { name }, transaction, cancellationToken: cancellationToken)) > 0)
        {
            throw new ConflictException("El analizador tiene instancias definidas; elimínelas primero.");
        }

        var deleted = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[analizadoresL] WHERE nombre = @name",
            new { name }, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);

        return deleted > 0;
    }

    public async Task<IReadOnlyList<Equivalencia>> GetEquivalencesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Codigo, int Linea, string Recepcion, string Interpretacion)>(
            new CommandDefinition(
                """
                SELECT ISNULL(codigo, ''), CAST(ISNULL(linea, 0) AS int), ISNULL(recepcion, ''),
                    ISNULL(interpretacion, '')
                FROM [dbo].[equivalenciasL] ORDER BY codigo, linea
                """,
                cancellationToken: cancellationToken));

        return rows.Select(r => new Equivalencia(r.Codigo, r.Linea, r.Recepcion, r.Interpretacion)).ToList();
    }

    public async Task<int> SaveEquivalenceAsync(Equivalencia value, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var line = value.Linea;

        if (line == 0)
        {
            line = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                """
                SELECT CAST(ISNULL(MAX(linea), 0) + 1 AS int)
                FROM [dbo].[equivalenciasL] WITH (TABLOCK, UPDLOCK, HOLDLOCK) WHERE codigo = @Codigo
                """,
                new { value.Codigo }, transaction, cancellationToken: cancellationToken));
        }

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            value.Linea == 0
                ? """
                  INSERT INTO [dbo].[equivalenciasL] (codigo, linea, recepcion, interpretacion)
                  VALUES (@Codigo, @line, @Recepcion, @Interpretacion)
                  """
                : """
                  UPDATE [dbo].[equivalenciasL] SET recepcion = @Recepcion, interpretacion = @Interpretacion
                  WHERE codigo = @Codigo AND linea = @line
                  """,
            new { value.Codigo, line, value.Recepcion, value.Interpretacion },
            transaction,
            cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException("La equivalencia ya no existe.");
        }

        await transaction.CommitAsync(cancellationToken);

        return line;
    }

    public async Task<bool> DeleteEquivalenceAsync(string code, int line, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[equivalenciasL] WHERE codigo = @code AND linea = @line",
            new { code, line },
            cancellationToken: cancellationToken)) > 0;
    }

    private static ConexionEquipo ReadConnection(InstanceRow row)
    {
        // "9600,n,8,1"; lo que falte queda con el valor habitual.
        var parts = row.Parametros.Split(',').Select(p => p.Trim()).ToArray();
        var defaults = new ConexionEquipo();

        return new ConexionEquipo
        {
            Tipo = (TipoConexion)row.Protocolo,
            Puerto = row.Puerto is >= 0 and <= int.MaxValue ? (int)row.Puerto : 0,
            Velocidad = Number(0, defaults.Velocidad),
            Paridad = parts.Length > 1
                ? parts[1] switch { "e" => Paridad.Par, "o" => Paridad.Impar, _ => Paridad.Ninguna }
                : Paridad.Ninguna,
            BitsDatos = Number(2, defaults.BitsDatos),
            BitsParada = Number(3, defaults.BitsParada),
            Direccion = row.Ubicacion.Trim(),
        };

        int Number(int index, int fallback) =>
            index < parts.Length
            && int.TryParse(parts[index], NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                ? n
                : fallback;
    }

    /// <summary>
    /// Cadena <c>conexion</c> del legacy. Serie: "1", último dígito del puerto, los 5 primeros de la velocidad,
    /// paridad (s, e, o), bits de datos y de parada. TCP: "4" y el puerto.
    /// </summary>
    private static string Summary(ConexionEquipo link)
    {
        var port = link.Puerto.ToString(CultureInfo.InvariantCulture);

        return link.Tipo switch
        {
            TipoConexion.Serie => string.Create(
                CultureInfo.InvariantCulture,
                $"1{port[^1]}{link.Velocidad.ToString("00000", CultureInfo.InvariantCulture)[..5]}{ParityCode(link.Paridad, "s")}{link.BitsDatos}{link.BitsParada}"),
            TipoConexion.Tcp => "4" + port,
            _ => ((int)link.Tipo).ToString(CultureInfo.InvariantCulture),
        };
    }

    private static string ParityCode(Paridad parity, string none)
    {
        return parity switch { Paridad.Par => "e", Paridad.Impar => "o", _ => none };
    }

    private sealed class InstanceRow
    {
        public string Analizador { get; set; } = string.Empty;

        public int Numero { get; set; }

        public int Digitos { get; set; }

        public int Registro { get; set; }

        public int Carga { get; set; }

        public int Protocolo { get; set; }

        public long Puerto { get; set; }

        public string Parametros { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public string Posicion { get; set; } = string.Empty;

        public string Control1 { get; set; } = string.Empty;

        public string Control2 { get; set; } = string.Empty;

        public string Control3 { get; set; } = string.Empty;
    }
}
