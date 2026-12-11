using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Infrastructure.Configuration;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Parametrizacion;

/// <summary>
/// Parametrización sobre <c>labocenter</c>. <c>parametrosgloL</c> tiene una sola fila con muchas columnas que usan
/// otras funciones: cada <c>UPDATE</c> nombra solo las suyas.
/// </summary>
/// <remarks>
/// Pendiente de seguridad: Neolab guarda las claves FTP y de base web en claro dentro de <c>bdweb*</c> y
/// <c>ftpweb*</c> (<c>servidor;nombre;usuario;clave</c>). Aquí se leen para convivir, nunca se escriben claves nuevas
/// en la base y la que ya está se conserva mientras Neolab la necesite.
/// </remarks>
public sealed partial class ParametrizacionData : IParametrizacionData
{
    private const string LegacyDateFormat = "dd.MM.yyyy";
    private const string NoParameters = "No hay parámetros globales en la base.";

    private const string RemoteSelect =
        """
        ISNULL(bdweb, '') AS bdweb, ISNULL(bdweb2, '') AS bdweb2, ISNULL(bdweb0, '') AS bdweb0,
        ISNULL(ftpweb, '') AS ftpweb, ISNULL(ftpweb2, '') AS ftpweb2, ISNULL(ftpweb0, '') AS ftpweb0,
        ISNULL(frecuencias, '') AS frecuencias
        """;

    private static readonly RemoteColumn[] RemoteColumns =
    [
        new(TipoAccesoRemoto.BaseDatos, DestinoRemoto.Principal, "bdweb", 50, "WebDb:web"),
        new(TipoAccesoRemoto.BaseDatos, DestinoRemoto.Secundario, "bdweb2", 50, "WebDb:web2"),
        new(TipoAccesoRemoto.BaseDatos, DestinoRemoto.Tercero, "bdweb0", 100, "WebDb:web0"),
        // "Ftp:<destino>" es el nombre con el que IFileTransfer busca la clave.
        new(TipoAccesoRemoto.Ftp, DestinoRemoto.Principal, "ftpweb", 75, "Ftp:web"),
        new(TipoAccesoRemoto.Ftp, DestinoRemoto.Secundario, "ftpweb2", 75, "Ftp:web2"),
        new(TipoAccesoRemoto.Ftp, DestinoRemoto.Tercero, "ftpweb0", 100, "Ftp:web0"),
    ];

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IProtectedCredentialStore _credentials;

    public ParametrizacionData(IDbConnectionFactory connectionFactory, IProtectedCredentialStore credentials)
    {
        _connectionFactory = connectionFactory;
        _credentials = credentials;
    }

    public Task<NumeracionOrdenes> GetNumberingAsync(CancellationToken cancellationToken = default) =>
        ReadParametersAsync<NumeracionOrdenes>(
            """
            ISNULL(numeracion, '') AS Numeracion, ISNULL(orden, '') AS Orden, ISNULL(compuesto, '') AS Inicial,
            CAST(ISNULL(tipobloqueo, 0) AS int) AS Bloqueo
            """,
            cancellationToken);

    public Task UpdateNumberingAsync(NumeracionOrdenes numbering, CancellationToken cancellationToken = default) =>
        UpdateParametersAsync(
            "numeracion = @Numeracion, orden = @Orden, compuesto = @Inicial, tipobloqueo = @Bloqueo",
            numbering,
            cancellationToken);

    public async Task<OpcionesSistema> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        var row = await ReadParametersAsync<OptionsRow>(
            """
            ISNULL(generico, '') AS Generico, ISNULL(prestacion, '') AS Prestacion, ISNULL(docpago, '') AS DocPago,
            ISNULL(docingreso, '') AS DocIngreso, ISNULL(confirmado, '') AS Confirmado, exclusiones AS Exclusiones,
            CAST(ISNULL(digito, 0) AS int) AS Digito, CAST(ISNULL(valor, 0) AS int) AS Valor,
            CAST(ISNULL(pagodirecto, 0) AS int) AS PagoDirecto, CAST(ISNULL(revision, 0) AS int) AS Revision,
            CAST(ISNULL(mayusculas, 0) AS int) AS Mayusculas, CAST(ISNULL(iniciales, 0) AS int) AS Iniciales,
            CAST(ISNULL(alternativo, 0) AS int) AS Alternativo, CAST(ISNULL(nopagos, 0) AS int) AS NoPagos,
            CAST(ISNULL(redundantes, 0) AS int) AS Redundantes, CAST(ISNULL(sinexs, 0) AS int) AS SinExamenes,
            CAST(ISNULL(acumulativo, 0) AS int) AS Acumulativo, CAST(ISNULL(posiciones, 0) AS int) AS Posiciones,
            ISNULL(marcas, '') AS Marcas, CAST(contenido AS int) AS Contenido,
            CAST(ISNULL([auto], 0) AS int) AS Automatico, CAST(ISNULL(central, 0) AS int) AS Central,
            CAST(ISNULL(subcarpetas, 0) AS int) AS Subcarpetas, CAST(ISNULL(incorporacion, 0) AS int) AS Incorporacion,
            CAST(ISNULL(vih, 0) AS int) AS Vih, CAST(ISNULL(origen, 0) AS int) AS Origen,
            CAST(ISNULL(modo, 0) AS int) AS Modo, CAST(critico AS int) AS Criticos,
            CAST(pendientes AS int) AS Pendientes, CAST(ISNULL(recepcion, 0) AS int) AS Recepcion,
            CAST(resiguales AS int) AS ResultadosIguales, CAST(eliminacion AS int) AS EliminacionDefinitiva,
            CAST(separados AS int) AS NombresSeparados, CAST(ISNULL(pre, 0) AS int) AS Pre
            """,
            cancellationToken);

        var marks = row.Marcas.Split('|');
        string Mark(int index) => index < marks.Length ? marks[index] : "";

        return new OpcionesSistema
        {
            Generico = row.Generico,
            Prestacion = row.Prestacion,
            DocPago = row.DocPago,
            DocIngreso = row.DocIngreso,
            Confirmado = row.Confirmado,
            Exclusiones = row.Exclusiones,
            Digito = (DigitoVerificador)row.Digito,
            Valor = (ModoValor)row.Valor,
            PagoDirecto = row.PagoDirecto == 1,
            Revision = (OpcionesRevision)row.Revision,
            Mayusculas = row.Mayusculas == 1,
            Iniciales = (OpcionesIniciales)row.Iniciales,
            Alternativo = (IdentificadorAlternativo)row.Alternativo,
            NoPagos = row.NoPagos == 1,
            Redundantes = (Redundantes)row.Redundantes,
            SinExamenes = row.SinExamenes == 1,
            Acumulativo = (OpcionesAcumulativo)row.Acumulativo,
            Posiciones = (OpcionesPosiciones)row.Posiciones,
            MarcaSeparador = Mark(0),
            MarcaPosicion = Mark(1),
            MarcaAlteradoInferior = Mark(2),
            MarcaAlteradoSuperior = Mark(3),
            MarcaCriticoInferior = Mark(4),
            MarcaCriticoSuperior = Mark(5),
            Contenido = (ContenidoInforme)row.Contenido,
            Automatico = row.Automatico == 1,
            Central = (OpcionesCentral)row.Central,
            Subcarpetas = (Subcarpetas)row.Subcarpetas,
            Incorporacion = (Incorporacion)row.Incorporacion,
            Vih = row.Vih,
            Origen = row.Origen == 1,
            Modo = row.Modo == 1,
            Criticos = row.Criticos == 1,
            Pendientes = (InformePendientes)row.Pendientes,
            Recepcion = row.Recepcion == 1,
            ResultadosIguales = row.ResultadosIguales == 1,
            EliminacionDefinitiva = row.EliminacionDefinitiva == 1,
            NombresSeparados = row.NombresSeparados == 1,
            Pre = row.Pre == 1,
        };
    }

    public Task UpdateOptionsAsync(OpcionesSistema options, CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters(options);
        parameters.Add(
            "Marcas",
            string.Join(
                '|',
                options.MarcaSeparador, options.MarcaPosicion, options.MarcaAlteradoInferior,
                options.MarcaAlteradoSuperior, options.MarcaCriticoInferior, options.MarcaCriticoSuperior));

        return UpdateParametersAsync(
            """
            generico = @Generico, prestacion = @Prestacion, docpago = @DocPago, docingreso = @DocIngreso,
            confirmado = @Confirmado, exclusiones = @Exclusiones, digito = @Digito, valor = @Valor,
            pagodirecto = @PagoDirecto, revision = @Revision, mayusculas = @Mayusculas, iniciales = @Iniciales,
            alternativo = @Alternativo, nopagos = @NoPagos, redundantes = @Redundantes, sinexs = @SinExamenes,
            acumulativo = @Acumulativo, posiciones = @Posiciones, marcas = @Marcas, contenido = @Contenido,
            [auto] = @Automatico, central = @Central, subcarpetas = @Subcarpetas, incorporacion = @Incorporacion,
            vih = @Vih, origen = @Origen, modo = @Modo, critico = @Criticos, pendientes = @Pendientes,
            recepcion = @Recepcion, resiguales = @ResultadosIguales, eliminacion = @EliminacionDefinitiva,
            separados = @NombresSeparados, pre = @Pre
            """,
            parameters,
            cancellationToken);
    }

    public async Task<ConexionWeb> GetWebConnectionAsync(CancellationToken cancellationToken = default)
    {
        var row = await ReadParametersAsync<WebRow>(
            """
            ISNULL(idweb, '') AS IdWeb, CAST(ISNULL(instancia2, 0) AS int) AS IdRed, id AS Id,
            CAST(ISNULL(integracion, 0) AS int) AS Integracion, CAST(ISNULL(multiple, 0) AS int) AS Multiple,
            CAST(ISNULL(sinbd, 0) AS int) AS SinBd, CAST(ISNULL(web, 0) AS int) AS Web,
            ISNULL(accesowebalt, '') AS AccesoWebAlt, CAST(externo AS int) AS Destino
            """,
            cancellationToken);

        return new ConexionWeb
        {
            IdWeb = row.IdWeb,
            IdRed = row.IdRed,
            Id = row.Id,
            Integracion = row.Integracion,
            Multiple = row.Multiple,
            ConBaseDatos = row.SinBd == 0,
            Activa = row.Web == 1,
            AccesoWebAlternativo = row.AccesoWebAlt == "+",
            Destino = row.Destino,
        };
    }

    public Task UpdateWebConnectionAsync(ConexionWeb connection, CancellationToken cancellationToken = default) =>
        UpdateParametersAsync(
            """
            idweb = @IdWeb, instancia2 = @IdRed, id = @Id, integracion = @Integracion, multiple = @Multiple,
            web = @web, sinbd = @withoutDatabase, accesowebalt = @alternative, externo = @Destino
            """,
            new
            {
                connection.IdWeb,
                connection.IdRed,
                connection.Id,
                connection.Integracion,
                connection.Multiple,
                web = connection.Activa ? 1 : 0,
                withoutDatabase = connection.ConBaseDatos ? 0 : 1,
                alternative = connection.AccesoWebAlternativo ? "+" : "",
                connection.Destino,
            },
            cancellationToken);

    public async Task<VigenciaSistema> GetValidityAsync(CancellationToken cancellationToken = default)
    {
        var row = await ReadParametersAsync<ValidityRow>(
            "ISNULL(finicio, '') AS Inicio, ISNULL(ftermino, '') AS Termino", cancellationToken);

        return new VigenciaSistema(ParseDate(row.Inicio), ParseDate(row.Termino));
    }

    public Task UpdateValidityAsync(VigenciaSistema validity, CancellationToken cancellationToken = default) =>
        UpdateParametersAsync(
            "finicio = @start, ftermino = @end",
            new { start = FormatDate(validity.Inicio), end = FormatDate(validity.Termino) },
            cancellationToken);

    public async Task<ConfiguracionRemota> GetRemoteSettingsAsync(CancellationToken cancellationToken = default)
    {
        var row = await ReadParametersAsync<RemoteRow>(RemoteSelect, cancellationToken);

        var accesses = RemoteColumns.Select(column =>
        {
            var (server, name, user, password) = Split(row[column.Column]);
            var key = _credentials.ReadCredential(column.CredentialName) is not null ? OrigenClave.Protegida
                : password.Length > 0 ? OrigenClave.ColumnaLegacy
                : OrigenClave.SinClave;

            return new AccesoRemoto(column.Type, column.Target, server, name, user, key);
        }).ToList();

        var frequencies = Enumerable.Range(0, 4).Select(i => DecodeFrequency(row.frecuencias, i * 5)).ToList();

        return new ConfiguracionRemota(accesses, frequencies);
    }

    public async Task UpdateRemoteSettingsAsync(
        ConfiguracionRemotaInput settings, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<RemoteRow>(new CommandDefinition(
            $"SELECT TOP (1) {RemoteSelect} FROM [dbo].[parametrosgloL] WITH (UPDLOCK, HOLDLOCK)",
            transaction: transaction,
            cancellationToken: cancellationToken))
            ?? throw new NotFoundException(NoParameters);

        var assignments = new List<string> { "frecuencias = @frecuencias" };
        var parameters = new DynamicParameters();
        parameters.Add("frecuencias", string.Concat(settings.Frecuencias.Select(EncodeFrequency)));

        // Los cambios del almacén se aplican después de confirmar la base.
        var credentialChanges = new List<(string Name, ProtectedCredential? Credential)>();

        foreach (var access in settings.Accesos)
        {
            var column = RemoteColumns.Single(c => c.Type == access.Tipo && c.Target == access.Destino);
            var legacyPassword = Split(row[column.Column]).Password;

            // Sin servidor, usuario ni clave nueva: se quita el acceso, incluida la clave en claro.
            if (access.Servidor.Length == 0 && access.Usuario.Length == 0 && string.IsNullOrEmpty(access.NuevaClave))
            {
                legacyPassword = "";
                credentialChanges.Add((column.CredentialName, null));
            }
            else
            {
                var password = !string.IsNullOrEmpty(access.NuevaClave)
                    ? access.NuevaClave
                    : _credentials.ReadCredential(column.CredentialName)?.Password ?? legacyPassword;

                if (password.Length > 0)
                {
                    credentialChanges.Add((column.CredentialName, new ProtectedCredential(access.Usuario, password)));
                }
            }

            var value = string.Join(';', access.Servidor, access.Nombre, access.Usuario, legacyPassword);

            if (value.Length > column.Length)
            {
                throw new ValidationException(
                [
                    new ValidationError(
                        column.Column,
                        $"Servidor, nombre y usuario de {access.Tipo} {access.Destino} son demasiado largos."),
                ]);
            }

            // El nombre de columna sale de la lista fija.
            assignments.Add($"{column.Column} = @{column.Column}");
            parameters.Add(column.Column, value);
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"UPDATE [dbo].[parametrosgloL] SET {string.Join(", ", assignments)}",
            parameters,
            transaction,
            cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);

        foreach (var (name, credential) in credentialChanges)
        {
            if (credential is null)
            {
                _credentials.DeleteCredential(name);
            }
            else
            {
                _credentials.SaveCredential(name, credential);
            }
        }
    }

    public async Task<IReadOnlyList<DatoSistema>> GetPatientFieldsAsync(CancellationToken cancellationToken = default)
    {
        var fixedFields = await ReadFieldsAsync("numero IN (32, 24, 25, 26)", "numero DESC", cancellationToken);
        var others = await ReadFieldsAsync(
            "tipo = N'P' AND numero NOT IN (32, 24, 25, 26)", "posicion", cancellationToken);

        return
        [
            .. fixedFields.Select(row => row.ToField(isFixed: true, active: true)),
            .. others.Select(row => row.ToField(isFixed: false, row.Activo == 1)),
        ];
    }

    public Task UpdatePatientFieldsAsync(
        IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default) =>
        UpdateFieldsAsync(
            fields,
            field => field.Fijo
                ? "nombre = @Nombre, obligatorio = @required"
                : "nombre = @Nombre, posicion = @position, activo = @active, obligatorio = @required",
            cancellationToken);

    public async Task<IReadOnlyList<DatoSistema>> GetOrderFieldsAsync(CancellationToken cancellationToken = default)
    {
        var fixedFields = await ReadFieldsAsync("numero = 1", "numero", cancellationToken);
        var others = await ReadFieldsAsync("tipo = N'O' AND numero <> 1", "posicion", cancellationToken);

        return
        [
            .. fixedFields.Select(row => row.ToField(isFixed: true, active: true)),
            .. others.Select(row => row.ToField(isFixed: false, row.Activo == 1)),
        ];
    }

    public Task UpdateOrderFieldsAsync(
        IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default) =>
        UpdateFieldsAsync(
            fields,
            field => field.Fijo
                ? "obligatorio = @required, resultados = @results, ingresos = @entries"
                : "posicion = @position, activo = @active, obligatorio = @required, resultados = @results, ingresos = @entries",
            cancellationToken);

    public async Task<IReadOnlyList<Correlativo>> GetCountersAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<CounterRow>(new CommandDefinition(
            """
            SELECT ISNULL(tipo, '') AS Tipo, CAST(ISNULL(dd, 0) AS int) AS Dia, CAST(ISNULL(ss, 0) AS int) AS Semana,
                CAST(ISNULL(mm, 0) AS int) AS Mes, ISNULL(aa, 0) AS Anio, ISNULL(elemento, '') AS Elemento,
                ISNULL(correlativo, 0) AS Valor
            FROM [dbo].[correlativosL]
            ORDER BY tipo, aa DESC, mm DESC, ss DESC, dd DESC, elemento
            """,
            cancellationToken: cancellationToken));

        return rows
            .Select(r => new Correlativo(r.Tipo, r.Dia, r.Semana, r.Mes, r.Anio, r.Elemento, r.Valor))
            .ToList();
    }

    public async Task<bool> UpdateCounterAsync(
        Correlativo current, long newValue, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[correlativosL] SET correlativo = @newValue
            WHERE ISNULL(tipo, '') = @Tipo AND ISNULL(dd, 0) = @Dia AND ISNULL(ss, 0) = @Semana
                AND ISNULL(mm, 0) = @Mes AND ISNULL(aa, 0) = @Anio AND ISNULL(elemento, '') = @Elemento
                AND ISNULL(correlativo, 0) = @Valor
            """,
            new
            {
                newValue,
                current.Tipo,
                current.Dia,
                current.Semana,
                current.Mes,
                current.Anio,
                current.Elemento,
                current.Valor,
            },
            cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<Estacion>> GetStationsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<StationRow>(new CommandDefinition(
            """
            SELECT ISNULL(p.estacion, '') AS Codigo, ISNULL(p.descripcion, '') AS Descripcion,
                CASE WHEN p.estacion = (SELECT TOP (1) servidor FROM [dbo].[parametrosgloL]) THEN 1 ELSE 0 END
                    AS EsServidor,
                COALESCE(NULLIF(i.version, ''), p.version, '') AS Version, ISNULL(i.fechahora, '') AS UltimoIngreso,
                ISNULL(p.dedicado, '') AS Dedicado, CAST(ISNULL(p.impretiq, 0) AS int) AS ImpresoraEtiquetas,
                ISNULL(p.puerto, '') AS Puerto, CAST(ISNULL(p.formato, 0) AS int) AS Formato,
                ISNULL(p.ancho, 0) AS Ancho, CAST(ISNULL(p.margen1, 0) AS int) AS Margen,
                CAST(ISNULL(p.separacion, 0) AS int) AS Separacion,
                CAST(ISNULL(p.ingunico, 0) AS int) AS IngresoUnico, CAST(ISNULL(p.ingreso, 0) AS int) AS Ingreso
            FROM [dbo].[parametroslocL] p
            OUTER APPLY (
                SELECT TOP (1) version, fechahora FROM [dbo].[ingresosL]
                WHERE estacion = p.estacion ORDER BY fechahora DESC) i
            WHERE p.red = 1
            ORDER BY p.estacion
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new Estacion(
            r.Codigo,
            r.Descripcion,
            r.EsServidor == 1,
            r.Version,
            // fechahora es aaMMddHHmm.
            r.UltimoIngreso.Length >= 6
                ? $"{r.UltimoIngreso[4..6]}.{r.UltimoIngreso[2..4]}.20{r.UltimoIngreso[..2]}"
                : "",
            new ConfiguracionEstacion
            {
                Dedicado = r.Dedicado,
                ImpresoraEtiquetas = r.ImpresoraEtiquetas,
                Puerto = r.Puerto,
                Formato = r.Formato,
                Ancho = r.Ancho,
                Margen = r.Margen,
                Separacion = r.Separacion,
                IngresoUnico = r.IngresoUnico,
                Ingreso = r.Ingreso,
            })).ToList();
    }

    public async Task<bool> RenameStationAsync(
        string station, string description, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[parametroslocL] SET descripcion = @description WHERE estacion = @station AND red = 1",
            new { station, description },
            cancellationToken: cancellationToken)) > 0;
    }

    public async Task<bool> UpdateStationAsync(
        string station, ConfiguracionEstacion configuration, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var parameters = new DynamicParameters(configuration);
        parameters.Add("station", station);

        return await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[parametroslocL]
            SET dedicado = @Dedicado, impretiq = @ImpresoraEtiquetas, puerto = @Puerto, formato = @Formato,
                ancho = @Ancho, margen1 = @Margen, separacion = @Separacion, ingunico = @IngresoUnico,
                ingreso = @Ingreso
            WHERE estacion = @station AND red = 1
            """,
            parameters,
            cancellationToken: cancellationToken)) > 0;
    }

    public Task SetServerStationAsync(string station, CancellationToken cancellationToken = default) =>
        // El legacy vacía "serie" al cambiar de servidor.
        UpdateParametersAsync("servidor = @station, serie = ''", new { station }, cancellationToken);

    public async Task DeleteStationAsync(string station, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[parametroslocL] WHERE estacion = @station AND red = 1",
            new { station },
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ImagenPropia>> GetImagesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(long Id, string Tipo, string Descripcion)>(new CommandDefinition(
            """
            SELECT id, ISNULL(tipo, ''), ISNULL(descripcion, '')
            FROM [dbo].[imagenesL] WHERE id IS NOT NULL ORDER BY id
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new ImagenPropia(r.Id, r.Tipo, r.Descripcion)).ToList();
    }

    public async Task<byte[]?> FindImageContentAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<byte[]>(new CommandDefinition(
            """
            SELECT TOP (1) ISNULL(CAST(imagen AS varbinary(max)), 0x)
            FROM [dbo].[imagenesL] WHERE id = @id
            """,
            new { id },
            cancellationToken: cancellationToken));
    }

    public async Task<UsoImagen> GetImageUsageAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        var location = "#" + id.ToString(CultureInfo.InvariantCulture);

        var formats = await connection.QueryAsync<int>(new CommandDefinition(
            """
            SELECT DISTINCT CAST(ISNULL(conjunto, 0) AS int) FROM [dbo].[elementosinfL]
            WHERE ubicacion = @location ORDER BY 1
            """,
            new { location },
            cancellationToken: cancellationToken));
        var users = await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT ISNULL(nombre, '') FROM [dbo].[usuariosL] WHERE ubicacion = @location ORDER BY nombre",
            new { location },
            cancellationToken: cancellationToken));

        return new UsoImagen(formats.ToList(), users.ToList());
    }

    public async Task DeleteImageAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[imagenesL] WHERE id = @id",
            new { id },
            cancellationToken: cancellationToken));
    }

    // Las listas de columnas son constantes de esta clase.
    private async Task<T> ReadParametersAsync<T>(string columns, CancellationToken cancellationToken)
        where T : class
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<T>(new CommandDefinition(
            $"SELECT TOP (1) {columns} FROM [dbo].[parametrosgloL]", cancellationToken: cancellationToken))
            ?? throw new NotFoundException(NoParameters);
    }

    private async Task UpdateParametersAsync(string assignments, object parameters, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            $"UPDATE [dbo].[parametrosgloL] SET {assignments}", parameters, cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException(NoParameters);
        }
    }

    private async Task<IEnumerable<FieldRow>> ReadFieldsAsync(
        string filter, string order, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryAsync<FieldRow>(new CommandDefinition(
            $"""
            SELECT CAST(numero AS int) AS Numero, ISNULL(nombre, '') AS Nombre,
                CAST(ISNULL(activo, 0) AS int) AS Activo, CAST(ISNULL(obligatorio, 0) AS int) AS Obligatorio,
                CAST(ISNULL(resultados, 0) AS int) AS Resultados, CAST(ISNULL(ingresos, 0) AS int) AS Ingresos
            FROM [dbo].[elementosdefL] WHERE {filter} ORDER BY {order}
            """,
            cancellationToken: cancellationToken));
    }

    private async Task UpdateFieldsAsync(
        IReadOnlyList<DatoSistema> fields,
        Func<DatoSistema, string> assignments,
        CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        var position = 0;

        foreach (var field in fields)
        {
            if (!field.Fijo)
            {
                position++;
            }

            await connection.ExecuteAsync(new CommandDefinition(
                $"UPDATE [dbo].[elementosdefL] SET {assignments(field)} WHERE numero = @Numero",
                new
                {
                    field.Numero,
                    field.Nombre,
                    position,
                    active = field.Activo ? 1 : 0,
                    required = field.Obligatorio ? 1 : 0,
                    results = field.EnResultados ? 1 : 0,
                    entries = field.EnIngresos ? 1 : 0,
                },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static DateOnly? ParseDate(string value) =>
        DateOnly.TryParseExact(
            value.Trim(), LegacyDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;

    private static string FormatDate(DateOnly? date) =>
        date?.ToString(LegacyDateFormat, CultureInfo.InvariantCulture) ?? "";

    // La clave es el último tramo y puede contener ';' si la escribió Neolab.
    private static (string Server, string Name, string User, string Password) Split(string value)
    {
        var parts = value.Split(';', 4);
        string Part(int index) => index < parts.Length ? parts[index] : "";

        return (Part(0), Part(1), Part(2), Part(3));
    }

    // Cuatro tramos de cinco caracteres: minutos con ceros a la izquierda, "HH:mm" o "00000".
    private static string DecodeFrequency(string value, int start)
    {
        if (value.Length < start + 5)
        {
            return "";
        }

        var segment = value.Substring(start, 5);

        if (int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out var minutes))
        {
            return minutes == 0 ? "" : minutes.ToString(CultureInfo.InvariantCulture);
        }

        return TimeOnly.TryParseExact(segment, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
            ? segment
            : "";
    }

    private static string EncodeFrequency(string value) =>
        value.Contains(':') ? value : value.PadLeft(5, '0');

    private sealed record RemoteColumn(
        TipoAccesoRemoto Type, DestinoRemoto Target, string Column, int Length, string CredentialName);

    private sealed class RemoteRow
    {
        public string bdweb { get; set; } = "";
        public string bdweb2 { get; set; } = "";
        public string bdweb0 { get; set; } = "";
        public string ftpweb { get; set; } = "";
        public string ftpweb2 { get; set; } = "";
        public string ftpweb0 { get; set; } = "";
        public string frecuencias { get; set; } = "";

        public string this[string column] => column switch
        {
            "bdweb" => bdweb,
            "bdweb2" => bdweb2,
            "bdweb0" => bdweb0,
            "ftpweb" => ftpweb,
            "ftpweb2" => ftpweb2,
            "ftpweb0" => ftpweb0,
            _ => throw new ArgumentOutOfRangeException(nameof(column)),
        };
    }

    private sealed class OptionsRow
    {
        public string Generico { get; set; } = "";
        public string Prestacion { get; set; } = "";
        public string DocPago { get; set; } = "";
        public string DocIngreso { get; set; } = "";
        public string Confirmado { get; set; } = "";
        public string Exclusiones { get; set; } = "";
        public string Marcas { get; set; } = "";
        public int Digito { get; set; }
        public int Valor { get; set; }
        public int PagoDirecto { get; set; }
        public int Revision { get; set; }
        public int Mayusculas { get; set; }
        public int Iniciales { get; set; }
        public int Alternativo { get; set; }
        public int NoPagos { get; set; }
        public int Redundantes { get; set; }
        public int SinExamenes { get; set; }
        public int Acumulativo { get; set; }
        public int Posiciones { get; set; }
        public int Contenido { get; set; }
        public int Automatico { get; set; }
        public int Central { get; set; }
        public int Subcarpetas { get; set; }
        public int Incorporacion { get; set; }
        public int Vih { get; set; }
        public int Origen { get; set; }
        public int Modo { get; set; }
        public int Criticos { get; set; }
        public int Pendientes { get; set; }
        public int Recepcion { get; set; }
        public int ResultadosIguales { get; set; }
        public int EliminacionDefinitiva { get; set; }
        public int NombresSeparados { get; set; }
        public int Pre { get; set; }
    }

    private sealed class WebRow
    {
        public string IdWeb { get; set; } = "";
        public int IdRed { get; set; }
        public string Id { get; set; } = "";
        public int Integracion { get; set; }
        public int Multiple { get; set; }
        public int SinBd { get; set; }
        public int Web { get; set; }
        public string AccesoWebAlt { get; set; } = "";
        public int Destino { get; set; }
    }

    private sealed class ValidityRow
    {
        public string Inicio { get; set; } = "";
        public string Termino { get; set; } = "";
    }

    private sealed class FieldRow
    {
        public int Numero { get; set; }
        public string Nombre { get; set; } = "";
        public int Activo { get; set; }
        public int Obligatorio { get; set; }
        public int Resultados { get; set; }
        public int Ingresos { get; set; }

        public DatoSistema ToField(bool isFixed, bool active) =>
            new(Numero, Nombre, isFixed, active, Obligatorio == 1, Resultados == 1, Ingresos == 1);
    }

    private sealed class CounterRow
    {
        public string Tipo { get; set; } = "";
        public int Dia { get; set; }
        public int Semana { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public string Elemento { get; set; } = "";
        public long Valor { get; set; }
    }

    private sealed class StationRow
    {
        public string Codigo { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public int EsServidor { get; set; }
        public string Version { get; set; } = "";
        public string UltimoIngreso { get; set; } = "";
        public string Dedicado { get; set; } = "";
        public int ImpresoraEtiquetas { get; set; }
        public string Puerto { get; set; } = "";
        public int Formato { get; set; }
        public int Ancho { get; set; }
        public int Margen { get; set; }
        public int Separacion { get; set; }
        public int IngresoUnico { get; set; }
        public int Ingreso { get; set; }
    }
}
