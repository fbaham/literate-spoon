using AliquaLab.Application.Common.Security;
using Microsoft.Extensions.DependencyInjection;

namespace AliquaLab.Presentation.Shell;

/// <summary>Formulario que implementa un módulo ya migrado. Los módulos sin registro se muestran como pendientes.</summary>
public sealed record ModuleRegistration(Modulo Module, Type FormType);

public static class ModuleRegistrationExtensions
{
    /// <summary>Registra el formulario de un módulo para que el menú principal lo habilite.</summary>
    public static IServiceCollection AddModuleForm<TForm>(this IServiceCollection services, Modulo module)
        where TForm : Form
    {
        services.AddTransient<TForm>();
        services.AddSingleton(new ModuleRegistration(module, typeof(TForm)));

        return services;
    }
}
