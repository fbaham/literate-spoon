using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Auditoria.Services;
using AliquaLab.Application.Features.Ayuda.Models;
using AliquaLab.Application.Features.Ayuda.Services;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Authentication.Validation;
using AliquaLab.Application.Features.Cotizaciones.Dtos;
using AliquaLab.Application.Features.Cotizaciones.Services;
using AliquaLab.Application.Features.Cotizaciones.Validation;
using AliquaLab.Application.Features.Definiciones.Services;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Application.Features.Equipos.Services;
using AliquaLab.Application.Features.Equipos.Validation;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Application.Features.Formatos.Services;
using AliquaLab.Application.Features.Formatos.Validation;
using AliquaLab.Application.Features.Intercambios.Services;
using AliquaLab.Application.Features.Lookups.Services;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Application.Features.Pacientes.Services;
using AliquaLab.Application.Features.Pacientes.Validation;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Application.Features.Parametrizacion.Services;
using AliquaLab.Application.Features.Parametrizacion.Validation;
using AliquaLab.Application.Features.ControlCalidad.Services;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Application.Features.Prestaciones.Services;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Application.Features.Soporte.Services;
using AliquaLab.Application.Features.Soporte.Validation;
using AliquaLab.Application.Features.Prestaciones.Validation;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Application.Features.Recepcion.Services;
using AliquaLab.Application.Features.Recepcion.Validation;
using AliquaLab.Application.Features.TomaMuestras.Dtos;
using AliquaLab.Application.Features.TomaMuestras.Services;
using AliquaLab.Application.Features.TomaMuestras.Validation;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Application.Features.Usuarios.Services;
using AliquaLab.Application.Features.Usuarios.Validation;
using AliquaLab.Application.Features.Workstation.Services;
using AliquaLab.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AliquaLab.Application;

/// <summary>Registro de servicios de la capa Application.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddApplication(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ClinicalCalendar>();
        builder.Services.Configure<AyudaOptions>(builder.Configuration.GetSection(AyudaOptions.SectionName));
        builder.Services.AddSingleton<IAyudaService, AyudaService>();
        // Singleton: guarda la caché de maestros de toda la aplicación.
        builder.Services.AddSingleton<ILookupService, LookupService>();
        // Singleton: la sesión del usuario es una sola para toda la aplicación.
        builder.Services.AddSingleton<CurrentSession>();
        builder.Services.AddSingleton<ICurrentSession>(services => services.GetRequiredService<CurrentSession>());
        builder.Services.AddSingleton<IValidator<SignInRequest>, SignInRequestValidator>();
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
        builder.Services.AddSingleton<IAuthorizationService, AuthorizationService>();
        builder.Services.AddSingleton<IWorkstationService, WorkstationService>();
        builder.Services.AddSingleton<IValidator<PacienteInput>, PacienteInputValidator>();
        builder.Services.AddSingleton<IValidator<PacienteSearchRequest>, PacienteSearchRequestValidator>();
        builder.Services.AddSingleton<IPacienteService, PacienteService>();
        builder.Services.AddSingleton<IValidator<UsuarioInput>, UsuarioInputValidator>();
        builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
        builder.Services.AddSingleton<IValidator<Centro>, CentroValidator>();
        builder.Services.AddSingleton<IValidator<DefinicionElemento>, DefinicionElementoValidator>();
        builder.Services.AddSingleton<IValidator<AgrupacionCentros>, AgrupacionCentrosValidator>();
        builder.Services.AddSingleton<IDefinicionesBasicasService, DefinicionesBasicasService>();
        builder.Services.AddSingleton<IValidator<ElementoDetalleRequest>, ElementoDetalleValidator>();
        builder.Services.AddSingleton<IValidator<DefinicionAdicional>, DefinicionAdicionalValidator>();
        builder.Services.AddSingleton<IDefinicionesAdicionalesService, DefinicionesAdicionalesService>();
        builder.Services.AddSingleton<IConstituyentesService, ConstituyentesService>();
        builder.Services.AddSingleton<ICostosService, CostosService>();
        builder.Services.AddSingleton<IValidator<DefinicionComplementaria>, DefinicionComplementariaValidator>();
        builder.Services.AddSingleton<IComplementariasService, ComplementariasService>();
        builder.Services.AddSingleton<IValidator<ExamenListRequest>, ExamenListRequestValidator>();
        builder.Services.AddSingleton<IPrestacionService, PrestacionService>();
        builder.Services.AddSingleton<IValidator<ListaPrecios>, ListaPreciosValidator>();
        builder.Services.AddSingleton<IValorizacionService, ValorizacionService>();
        builder.Services.AddSingleton<IControlCalidadService, ControlCalidadService>();
        builder.Services.AddSingleton<IValidator<CotizacionCalculoRequest>, CotizacionCalculoRequestValidator>();
        builder.Services.AddSingleton<IValidator<CotizacionInput>, CotizacionInputValidator>();
        builder.Services.AddSingleton<ICotizacionService, CotizacionService>();
        builder.Services.AddSingleton<IValidator<RegistroTomaInput>, RegistroTomaInputValidator>();
        builder.Services.AddSingleton<ITomaMuestrasService, TomaMuestrasService>();
        builder.Services.AddSingleton<IValidator<RecepcionInput>, RecepcionInputValidator>();
        builder.Services.AddSingleton<IValidator<CondicionDto>, CondicionValidator>();
        builder.Services.AddSingleton<IRecepcionService, RecepcionService>();
        builder.Services.AddSingleton<ITransferenciaService, TransferenciaService>();
        builder.Services.AddSingleton<IIntercambioService, IntercambioService>();
        builder.Services.AddSingleton<IAuditoriaService, AuditoriaService>();
        builder.Services.AddSingleton<IValidator<NumeracionOrdenes>, NumeracionOrdenesValidator>();
        builder.Services.AddSingleton<IValidator<OpcionesSistema>, OpcionesSistemaValidator>();
        builder.Services.AddSingleton<IValidator<ConexionWeb>, ConexionWebValidator>();
        builder.Services.AddSingleton<IValidator<ConfiguracionRemotaInput>, ConfiguracionRemotaValidator>();
        builder.Services.AddSingleton<IValidator<ConfiguracionEstacion>, ConfiguracionEstacionValidator>();
        builder.Services.AddSingleton<IParametrizacionSistemaService, ParametrizacionSistemaService>();
        builder.Services.AddSingleton<IValidator<NuevaEstacion>, NuevaEstacionValidator>();
        builder.Services.AddSingleton<IValidator<RegistroEstacion>, RegistroEstacionValidator>();
        builder.Services.AddSingleton<IValidator<PuertoEtiquetas>, PuertoEtiquetasValidator>();
        builder.Services.AddSingleton<IValidator<PuertoRecibos>, PuertoRecibosValidator>();
        builder.Services.AddSingleton<IValidator<ComportamientoEstacion>, ComportamientoEstacionValidator>();
        builder.Services.AddSingleton<IParametrizacionLocalService, ParametrizacionLocalService>();
        builder.Services.AddSingleton<IValidator<ConexionPropuesta>, ConexionPropuestaValidator>();
        builder.Services.AddSingleton<ISoporteService, SoporteService>();
        builder.Services.AddSingleton<IValidator<ElementoInforme>, ElementoInformeValidator>();
        builder.Services.AddSingleton<IValidator<DistribucionInforme>, DistribucionInformeValidator>();
        builder.Services.AddSingleton<IFormatoInformeService, FormatoInformeService>();
        builder.Services.AddSingleton<IValidator<ElementoHoja>, ElementoHojaValidator>();
        builder.Services.AddSingleton<IValidator<ConfiguracionPlanilla>, ConfiguracionPlanillaValidator>();
        builder.Services.AddSingleton<IValidator<ConfiguracionListado>, ConfiguracionListadoValidator>();
        builder.Services.AddSingleton<IFormatoPlanillaService, FormatoPlanillaService>();
        builder.Services.AddSingleton<IFormatoListadoService, FormatoListadoService>();
        builder.Services.AddSingleton<IValidator<ElementoEtiqueta>, ElementoEtiquetaValidator>();
        builder.Services.AddSingleton<IValidator<ElementoComprobante>, ElementoComprobanteValidator>();
        builder.Services.AddSingleton<IValidator<ConfiguracionComprobante>, ConfiguracionComprobanteValidator>();
        builder.Services.AddSingleton<IFormatoEtiquetaService, FormatoEtiquetaService>();
        builder.Services.AddSingleton<IFormatoComprobanteService, FormatoComprobanteService>();
        builder.Services.AddSingleton<IValidator<InstanciaEquipo>, InstanciaEquipoValidator>();
        builder.Services.AddSingleton<IValidator<Analizador>, AnalizadorValidator>();
        builder.Services.AddSingleton<IValidator<Equivalencia>, EquivalenciaValidator>();
        builder.Services.AddSingleton<IEquipoConfigService, EquipoConfigService>();
        // Singleton: la recepción sigue aunque se cierre la ventana. No inicia nada por sí solo.
        builder.Services.AddSingleton<IEquipoCommunicationService, EquipoCommunicationService>();

        return builder;
    }
}
