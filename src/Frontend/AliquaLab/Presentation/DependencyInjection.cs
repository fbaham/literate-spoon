using AliquaLab.Application.Common.Security;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Auditoria;
using AliquaLab.Presentation.Features.Ayuda;
using AliquaLab.Presentation.Features.ControlCalidad;
using AliquaLab.Presentation.Features.Cotizaciones;
using AliquaLab.Presentation.Features.Definiciones;
using AliquaLab.Presentation.Features.Equipos;
using AliquaLab.Presentation.Features.Formatos;
using AliquaLab.Presentation.Features.Intercambios;
using AliquaLab.Presentation.Features.Pacientes;
using AliquaLab.Presentation.Features.Parametrizacion;
using AliquaLab.Presentation.Features.Prestaciones;
using AliquaLab.Presentation.Features.Recepcion;
using AliquaLab.Presentation.Features.Soporte;
using AliquaLab.Presentation.Features.TomaMuestras;
using AliquaLab.Presentation.Features.Usuarios;
using AliquaLab.Presentation.Shell;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AliquaLab.Presentation;

/// <summary>Registro de formularios y servicios de la capa Presentation.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddPresentation(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IFormFactory, FormFactory>();
        builder.Services.AddTransient<LoginForm>();
        builder.Services.AddTransient<ShellForm>();
        builder.Services.AddSingleton<IFileDialogService, FileDialogService>();
        builder.Services.AddTransient<DateRangeDialog>();
        builder.Services.AddTransient<PeriodDialog>();
        builder.Services.AddTransient<CalendarDialog>();

        builder.Services.AddTransient<PacienteEditDialog>();
        builder.Services.AddTransient<PacienteSearchDialog>();
        builder.Services.AddTransient<PacienteHistoryDialog>();
        builder.Services.AddTransient<UsuarioEditDialog>();
        builder.Services.AddTransient<ProcedenciasWebDialog>();
        builder.Services.AddTransient<CentroEditDialog>();
        builder.Services.AddTransient<AgrupacionEditDialog>();
        builder.Services.AddTransient<CambiarCodigoDialog>();
        builder.Services.AddTransient<ElementoAdicionalEditDialog>();
        builder.Services.AddTransient<MedicosWebDialog>();
        builder.Services.AddTransient<ConstituyenteEditDialog>();
        builder.Services.AddTransient<ElementoEditDialog>();
        builder.Services.AddTransient<ImagenesDialog>();
        builder.Services.AddTransient<PeriodosDialog>();
        builder.Services.AddTransient<DistribucionDialog>();
        builder.Services.AddTransient<LotesDialog>();
        builder.Services.AddTransient<ControlesDialog>();
        builder.Services.AddTransient<PerfilesDialog>();
        builder.Services.AddTransient<LimitesDialog>();
        builder.Services.AddTransient<SesgosDialog>();
        builder.Services.AddTransient<NumerosControlesDialog>();
        builder.Services.AddTransient<ReglasDialog>();
        builder.Services.AddTransient<ConnectionSettingsDialog>();

        // Cada módulo migrado se agrega aquí con builder.Services.AddModuleForm<TForm>(Modulo.X).
        builder.Services.AddModuleForm<CotizacionesForm>(Modulo.Cotizaciones);
        builder.Services.AddModuleForm<PacientesForm>(Modulo.Pacientes);
        builder.Services.AddModuleForm<TomaMuestrasForm>(Modulo.TomaMuestras);
        builder.Services.AddModuleForm<RecepcionForm>(Modulo.RecepcionMuestras);
        builder.Services.AddModuleForm<TransferenciasForm>(Modulo.Transferencias);
        builder.Services.AddModuleForm<IntercambiosForm>(Modulo.Intercambios);
        builder.Services.AddModuleForm<AuditoriaSesionesForm>(Modulo.AuditoriaSesiones);
        builder.Services.AddModuleForm<UsuariosForm>(Modulo.Usuarios);
        builder.Services.AddModuleForm<DefinicionesBasicasForm>(Modulo.DefinicionesBasicas);
        builder.Services.AddModuleForm<DefinicionesAdicionalesForm>(Modulo.DefinicionesAdicionales);
        builder.Services.AddModuleForm<ConstituyentesForm>(Modulo.DefinicionesConstituyentes);
        builder.Services.AddModuleForm<ComplementariasForm>(Modulo.DefinicionesComplementarias);
        builder.Services.AddModuleForm<CostosForm>(Modulo.DefinicionesCostos);
        builder.Services.AddModuleForm<ValorizacionForm>(Modulo.PrestacionesValorizacion);
        builder.Services.AddModuleForm<ParametrizacionSistemaForm>(Modulo.ParametrizacionSistema);
        builder.Services.AddModuleForm<ParametrizacionLocalForm>(Modulo.ParametrizacionLocal);
        builder.Services.AddModuleForm<SoporteForm>(Modulo.Soporte);
        builder.Services.AddModuleForm<FormatoInformesForm>(Modulo.FormatoInformes);
        builder.Services.AddModuleForm<FormatoPlanillasForm>(Modulo.FormatoPlanillas);
        builder.Services.AddModuleForm<FormatoListadosForm>(Modulo.FormatoListados);
        builder.Services.AddModuleForm<FormatoEtiquetasForm>(Modulo.FormatoEtiquetas);
        builder.Services.AddModuleForm<FormatoComprobantesForm>(Modulo.FormatoComprobantes);
        builder.Services.AddModuleForm<ConexionEquiposForm>(Modulo.ConexionEquipos);
        builder.Services.AddModuleForm<ComunicacionEquiposForm>(Modulo.ComunicacionEquipos);
        builder.Services.AddModuleForm<ControlCalidadForm>(Modulo.ControlCalidad);
        builder.Services.AddModuleForm<AyudaForm>(Modulo.Ayuda);

        return builder;
    }
}
