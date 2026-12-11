using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Data;
using AliquaLab.Infrastructure.Data.Features.Auditoria;
using AliquaLab.Infrastructure.Data.Features.Authentication;
using AliquaLab.Infrastructure.Data.Features.Definiciones;
using AliquaLab.Infrastructure.Data.Features.Equipos;
using AliquaLab.Infrastructure.Data.Features.Formatos;
using AliquaLab.Infrastructure.Data.Features.Intercambios;
using AliquaLab.Infrastructure.Data.Features.Labels;
using AliquaLab.Infrastructure.Data.Features.Lookups;
using AliquaLab.Infrastructure.Data.Features.Cotizaciones;
using AliquaLab.Infrastructure.Data.Features.Ordenes;
using AliquaLab.Infrastructure.Data.Features.Pacientes;
using AliquaLab.Infrastructure.Data.Features.Parametrizacion;
using AliquaLab.Infrastructure.Data.Features.ControlCalidad;
using AliquaLab.Infrastructure.Data.Features.Prestaciones;
using AliquaLab.Infrastructure.Data.Features.Soporte;
using AliquaLab.Infrastructure.Data.Features.Usuarios;
using AliquaLab.Infrastructure.Data.Features.Workstation;
using AliquaLab.Infrastructure.Data.Legacy;
using AliquaLab.Infrastructure.Documents;
using AliquaLab.Infrastructure.Documents.Labels;
using AliquaLab.Infrastructure.Documents.Pdf;
using AliquaLab.Infrastructure.Documents.Printing;
using AliquaLab.Infrastructure.Documents.Spreadsheets;
using AliquaLab.Infrastructure.Integrations.Devices;
using AliquaLab.Infrastructure.Integrations.Ftp;
using AliquaLab.Infrastructure.Integrations.Mail;
using AliquaLab.Infrastructure.Integrations.Soap;
using AliquaLab.Infrastructure.Integrations.Soap.EnvioInformes;
using AliquaLab.Infrastructure.Integrations.Soap.HospitalCastro;
using AliquaLab.Infrastructure.Integrations.Soap.IntercambiosLocales;
using AliquaLab.Infrastructure.Integrations.Soap.Rayen;
using AliquaLab.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure;

/// <summary>Registro de servicios de la capa Infrastructure.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var store = new ProtectedSettingsStore();
        builder.Services.AddSingleton<IProtectedSettingsStore>(store);
        builder.Services.AddSingleton<IProtectedCredentialStore>(store);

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

        // La pantalla de soporte necesita saber si la conexión activa salió del archivo protegido.
        builder.Services.AddSingleton<IConnectionSettingsStore>(services => new ConnectionSettingsStore(
            services.GetRequiredService<IProtectedSettingsStore>(),
            services.GetRequiredService<IOptions<DatabaseOptions>>(),
            protectedConnectionString is not null,
            services.GetRequiredService<ILogger<ConnectionSettingsStore>>()));

        builder.Services
            .AddOptions<DatabaseOptions>()
            .Bind(builder.Configuration.GetSection(DatabaseOptions.SectionName))
            .PostConfigure<IConfiguration>((options, configuration) =>
                options.ConnectionString = configuration.GetConnectionString(DatabaseOptions.ConnectionStringName))
            .ValidateOnStart();
        builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>());

        builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        builder.Services.AddSingleton<DatabaseHealthCheck>();
        builder.Services.AddSingleton<IMonthlyTableResolver, MonthlyTableResolver>();
        builder.Services.AddSingleton<LegacySchemaCatalog>();
        builder.Services.AddSingleton<ILookupData, LookupData>();
        builder.Services.AddSingleton<IPacienteData, PacienteData>();
        builder.Services.AddSingleton<ICotizacionData, CotizacionData>();
        builder.Services.AddSingleton<IOrdenData, OrdenData>();
        builder.Services.AddSingleton<ITomaMuestrasData, OrdenData>();
        builder.Services.AddSingleton<IRecepcionData, OrdenData>();
        builder.Services.AddSingleton<ITransferenciaData, OrdenData>();
        builder.Services.AddSingleton<IIntercambioData, IntercambioData>();
        builder.Services.AddSingleton<IAuditoriaData, AuditoriaData>();
        builder.Services.AddSingleton<IUsuarioData, UsuarioData>();
        builder.Services.AddSingleton<IPrestacionData, PrestacionData>();
        builder.Services.AddSingleton<IControlCalidadData, ControlCalidadData>();
        builder.Services.AddSingleton<IDefinicionesData, DefinicionesData>();
        builder.Services.AddSingleton<IParametrizacionData, ParametrizacionData>();
        builder.Services.AddSingleton<IParametrizacionLocalData, ParametrizacionData>();
        builder.Services.AddSingleton<ISoporteData, SoporteData>();
        builder.Services.AddSingleton<IFormatoInformeData, FormatoInformeData>();
        builder.Services.AddSingleton<IFormatoHojaData, FormatoHojaData>();
        builder.Services.AddSingleton<IFormatoEtiquetaData, FormatoEtiquetaData>();
        builder.Services.AddSingleton<IFormatoComprobanteData, FormatoComprobanteData>();
        builder.Services.AddSingleton<IEquipoConfigData, EquipoConfigData>();
        builder.Services.AddSingleton<IEquipoCommunicationData, EquipoCommunicationData>();
        // Cola en disco de lo recibido de los equipos; sobrevive al cierre de la aplicación.
        builder.Services.AddSingleton<IEquipoInbox>(services => new FileEquipoInbox(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AliquaLab", "cola-equipos"),
            services.GetRequiredService<ILogger<FileEquipoInbox>>()));
        builder.Services.AddSingleton<IEquipoChannelProvider, EquipoChannelProvider>();
        builder.Services.AddSingleton<ISerialPortCatalog, SerialPortCatalog>();
        builder.Services.AddSingleton<IAuthenticationData, AuthenticationData>();
        builder.Services.AddSingleton<IPasswordHasher, LegacyPasswordHasher>();
        builder.Services.AddSingleton<IWorkstationData, WorkstationData>();
        builder.Services.AddSingleton<ISpreadsheetService, ClosedXmlSpreadsheetService>();
        builder.Services.AddSingleton<TemporaryDocumentStore>();
        builder.Services.AddSingleton<IPdfService, PdfSharpService>();
        builder.Services.AddSingleton<IDocumentViewer, ShellDocumentViewer>();
        builder.Services.AddSingleton<IPrinterService, WinFormsPrinterService>();
        builder.Services.AddSingleton<ILabelData, LabelData>();
        builder.Services.AddSingleton<ILabelPortChannel, SerialPortChannel>();
        builder.Services.AddSingleton<ILabelPortChannel, PrinterPortChannel>();
        builder.Services.AddSingleton<ILabelPrinter, LabelPrinter>();

        builder.Services.AddOptions<IntegrationOptions>()
            .Bind(builder.Configuration.GetSection(IntegrationOptions.SectionName));
        builder.Services.AddSingleton<SoapTransport>();
        builder.Services.AddSingleton<ILabExchangeClient, IntercambiosLocalesClient>();
        builder.Services.AddSingleton<IReportDeliveryClient, EnvioInformesClient>();
        builder.Services.AddSingleton<IRayenClient, RayenClient>();
        builder.Services.AddSingleton<IHospitalCastroClient, HospitalCastroClient>();
        builder.Services.AddSingleton<IFileTransfer, FluentFtpFileTransfer>();
        builder.Services.AddSingleton<IMailSender, MailKitMailSender>();
        // Crea canales TCP a pedido: nada escucha ni se conecta al iniciar; al liberar el host se cierran.
        builder.Services.AddSingleton<IDeviceChannelFactory, TcpDeviceChannelFactory>();

        return builder;
    }
}