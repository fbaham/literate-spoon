using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Configuration;

/// <summary>Valida la configuración de base de datos sin exponer valores sensibles en los mensajes.</summary>
internal sealed class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions>
{
    public ValidateOptionsResult Validate(string? name, DatabaseOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return ValidateOptionsResult.Success;
        }

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.Server))
        {
            errors.Add("Falta el servidor de base de datos (Database:Server).");
        }

        if (string.IsNullOrWhiteSpace(options.Database))
        {
            errors.Add("Falta el nombre de la base de datos (Database:Database).");
        }

        if (!options.IntegratedSecurity)
        {
            if (string.IsNullOrWhiteSpace(options.User))
            {
                errors.Add("Falta el usuario de base de datos (Database:User).");
            }

            if (string.IsNullOrEmpty(options.Password))
            {
                errors.Add("Falta la clave de base de datos (Database:Password); debe entregarse por user secrets o variable de entorno.");
            }
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}