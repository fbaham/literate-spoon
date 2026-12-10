using AliquaLab.Application.Common.Time;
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

        return builder;
    }
}
