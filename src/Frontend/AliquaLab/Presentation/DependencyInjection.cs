using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AliquaLab.Presentation;

/// <summary>Registro de formularios y servicios de la capa Presentation.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddPresentation(this IHostApplicationBuilder builder)
    {
        builder.Services.AddTransient<Form1>();

        return builder;
    }
}
