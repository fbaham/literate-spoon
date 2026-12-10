using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure;

/// <summary>Registro de servicios de la capa Infrastructure.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var store = new ProtectedSettingsStore();
        builder.Services.AddSingleton<IProtectedSettingsStore>(store);

        // Prioridad: archivo protegido (DPAPI) > configuración (user secrets / variables de entorno).
        // Se agrega al final para que pise a las demás fuentes.
        var protectedConnectionString = store.ReadConnectionString();
        if (protectedConnectionString is not null)
        {
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{DatabaseOptions.ConnectionStringName}"] = protectedConnectionString,
            });
        }

        builder.Services
            .AddOptions<DatabaseOptions>()
            .Bind(builder.Configuration.GetSection(DatabaseOptions.SectionName))
            .PostConfigure<IConfiguration>((options, configuration) =>
                options.ConnectionString = configuration.GetConnectionString(DatabaseOptions.ConnectionStringName))
            .ValidateOnStart();
        builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>());

        builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        builder.Services.AddSingleton<DatabaseHealthCheck>();

        return builder;
    }
}