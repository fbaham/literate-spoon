using System.Data;
using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Usuarios;

/// <summary>
/// Usuarios sobre <c>labocenter</c>, con SQL parametrizado. La firma se guarda como el legacy: en <c>imagenesL</c>
/// (<c>tipo = 'usuario'</c>, <c>descripcion</c> = código) con un id del correlativo <c>'I'</c>, y
/// <c>usuariosL.ubicacion = '#id'</c>. La columna <c>usuariosL.imagen</c> no se usa.
/// </summary>
public sealed class UsuarioData : IUsuarioData
{
    // Ni acceso ni clave salen de la base: solo el largo y si existe.
    private const string Columns =
        """
        ISNULL(codigo, '') AS Codigo, ISNULL(nombre, '') AS Nombre, ISNULL(perfil, '') AS Perfil,
        CAST(ISNULL(admin, 0) AS int) AS NivelAdministrador,
        CAST(CASE WHEN habilitado = 1 THEN 1 ELSE 0 END AS bit) AS Habilitado,
        ISNULL(funcion, '') AS Funcion, ISNULL(correo, '') AS Correo, ISNULL(registro1, '') AS Registro1,
        ISNULL(registro2, '') AS Registro2, ISNULL(registro3, '') AS Registro3, ISNULL(formato, '') AS Formato,
        CAST(ISNULL(ingresos, 0) AS int) AS Ingresos, CAST(predeterminado AS int) AS Predeterminado,
        ISNULL(ubicacion, '') AS Ubicacion, CAST(ISNULL(DATALENGTH(acceso), 0) / 2 AS int) AS LargoClave,
        CAST(CASE WHEN ISNULL(clave, '') <> '' THEN 1 ELSE 0 END AS bit) AS TieneClaveCorreo
        """;

    private const string NotSupport = "ISNULL(admin, 0) < 2";
    private const string DuplicateCode = "Este código ya está asignado.";
    private const string DuplicateName = "Este nombre ya está asignado.";

    private readonly IDbConnectionFactory _connectionFactory;

    public UsuarioData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<UsuarioRecord>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<UsuarioRecord>(new CommandDefinition(
            $"SELECT {Columns} FROM [dbo].[usuariosL] WHERE {NotSupport} ORDER BY nombre, codigo",
            cancellationToken: cancellationToken))).AsList();
    }

    public async Task<UsuarioRecord?> FindAsync(string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // Con códigos repetidos manda el de mayor nivel, para no tratar como editable a una cuenta de soporte.
        return await connection.QueryFirstOrDefaultAsync<UsuarioRecord>(new CommandDefinition(
            $"SELECT TOP (1) {Columns} FROM [dbo].[usuariosL] WHERE codigo = @codigo ORDER BY ISNULL(admin, 0) DESC",
            new { codigo },
            cancellationToken: cancellationToken));
    }

    public async Task CreateAsync(UsuarioWrite user, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // La tabla no tiene claves únicas: se bloquea para que nadie cree el mismo código o nombre entretanto.
        if (await CountAsync(connection, transaction, "codigo = @Codigo", user.User, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateCode);
        }

        if (await CountAsync(connection, transaction, "nombre = @Nombre", user.User, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateName);
        }

        var location = user.Signature is { } image
            ? await SaveSignatureAsync(connection, transaction, user.User.Codigo, image, cancellationToken)
            : string.Empty;

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[usuariosL]
                (codigo, nombre, acceso, perfil, registro1, registro2, registro3, formato, admin, ingresos,
                 habilitado, ubicacion, funcion, correo, clave, predeterminado)
            VALUES
                (@Codigo, @Nombre, @Password, @Perfil, @Registro1, @Registro2, @Registro3, @Formato,
                 @NivelAdministrador, @Ingresos, @Habilitado, @Location, @Funcion, @Correo,
                 ISNULL(@MailPassword, N''), @Predeterminado)
            """,
            Parameters(user, location),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdateAsync(UsuarioWrite user, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleAsync(connection, transaction, user.User, cancellationToken);

        if (await CountAsync(
                connection, transaction, "nombre = @Nombre AND ISNULL(codigo, '') <> @Codigo", user.User,
                cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateName);
        }

        string? location = user.RemoveSignature ? string.Empty : null;

        if (user.Signature is { } image)
        {
            location = await SaveSignatureAsync(connection, transaction, user.User.Codigo, image, cancellationToken);
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            UPDATE [dbo].[usuariosL]
            SET nombre = @Nombre, acceso = ISNULL(@Password, acceso), perfil = @Perfil, registro1 = @Registro1,
                registro2 = @Registro2, registro3 = @Registro3, formato = @Formato, admin = @NivelAdministrador,
                ingresos = @Ingresos, habilitado = @Habilitado, ubicacion = ISNULL(@Location, ubicacion),
                funcion = @Funcion, correo = @Correo, clave = ISNULL(@MailPassword, clave),
                predeterminado = @Predeterminado
            WHERE codigo = @Codigo AND {NotSupport}
            """,
            Parameters(user, location),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteAsync(string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleAsync(connection, transaction, new UsuarioRecord { Codigo = codigo }, cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            $"DELETE FROM [dbo].[usuariosL] WHERE codigo = @codigo AND {NotSupport}",
            new { codigo },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<byte[]?> FindSignatureAsync(long imageId, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<byte[]?>(new CommandDefinition(
            "SELECT TOP (1) CAST(imagen AS varbinary(max)) FROM [dbo].[imagenesL] WHERE id = @imageId",
            new { imageId },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> UsesPricingAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<int?>(new CommandDefinition(
            "SELECT TOP (1) CAST(valor AS int) FROM [dbo].[parametrosgloL]",
            cancellationToken: cancellationToken)) == 1;
    }

    public async Task<IReadOnlyList<(string Codigo, string Nombre)>> GetProcedenciasAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<(string, string)>(new CommandDefinition(
            "SELECT ISNULL(codigo, ''), ISNULL(nombre, '') FROM [dbo].[elementos1L] ORDER BY nombre",
            cancellationToken: cancellationToken))).AsList();
    }

    private static Task<int> CountAsync(
        DbConnection connection, DbTransaction transaction, string filter, UsuarioRecord user,
        CancellationToken cancellationToken)
    {
        return connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT COUNT(*) FROM [dbo].[usuariosL] WITH (TABLOCK, UPDLOCK, HOLDLOCK) WHERE {filter}",
            new { user.Codigo, user.Nombre },
            transaction,
            cancellationToken: cancellationToken));
    }

    /// <summary>Sin clave única, un código repetido haría que el cambio alcance a varios usuarios.</summary>
    private static async Task EnsureSingleAsync(
        DbConnection connection, DbTransaction transaction, UsuarioRecord user, CancellationToken cancellationToken)
    {
        var count = await CountAsync(connection, transaction, "codigo = @Codigo", user, cancellationToken);

        if (count == 0)
        {
            throw new NotFoundException("No se encontró el usuario.");
        }

        if (count > 1)
        {
            throw new ConflictException("Hay más de un usuario con ese código; corríjalo en la base antes de modificarlo.");
        }
    }

    /// <summary>Guarda la imagen con un id nuevo y devuelve el valor para <c>ubicacion</c>.</summary>
    private static async Task<string> SaveSignatureAsync(
        DbConnection connection, DbTransaction transaction, string code, byte[] image,
        CancellationToken cancellationToken)
    {
        var current = await connection.QueryFirstOrDefaultAsync<long?>(new CommandDefinition(
            """
            SELECT TOP (1) ISNULL(correlativo, 0)
            FROM [dbo].[correlativosL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
            WHERE tipo = N'I'
            ORDER BY correlativo DESC
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));

        // Salta ids ya usados: la imagen se lee solo por id.
        var id = (current ?? 0) + 1;

        while (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                   "SELECT COUNT(*) FROM [dbo].[imagenesL] WHERE id = @id",
                   new { id }, transaction, cancellationToken: cancellationToken)) > 0)
        {
            id++;
        }

        await connection.ExecuteAsync(new CommandDefinition(
            current is null
                ? "INSERT INTO [dbo].[correlativosL] (tipo, correlativo, dd, mm, aa, elemento) VALUES (N'I', @id, 0, 0, 0, N'')"
                : "UPDATE [dbo].[correlativosL] SET correlativo = @id WHERE tipo = N'I'",
            new { id },
            transaction,
            cancellationToken: cancellationToken));

        var parameters = new DynamicParameters();
        parameters.Add("id", id);
        parameters.Add("code", code);
        parameters.Add("image", image, DbType.Binary, size: -1);

        await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[imagenesL] SET id = @id, imagen = @image WHERE tipo = N'usuario' AND descripcion = @code;
            IF @@ROWCOUNT = 0
                INSERT INTO [dbo].[imagenesL] (id, tipo, descripcion, imagen) VALUES (@id, N'usuario', @code, @image);
            """,
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        return "#" + id.ToString(CultureInfo.InvariantCulture);
    }

    private static object Parameters(UsuarioWrite write, string? location)
    {
        var user = write.User;

        return new
        {
            user.Codigo,
            user.Nombre,
            Password = write.StoredPassword,
            user.Perfil,
            user.Registro1,
            user.Registro2,
            user.Registro3,
            user.Formato,
            user.NivelAdministrador,
            user.Ingresos,
            Habilitado = user.Habilitado ? 1 : 0,
            Location = location,
            user.Funcion,
            user.Correo,
            write.MailPassword,
            user.Predeterminado,
        };
    }
}
