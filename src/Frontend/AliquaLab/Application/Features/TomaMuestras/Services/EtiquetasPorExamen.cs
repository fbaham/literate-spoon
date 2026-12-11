using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.TomaMuestras.Services;

/// <summary>Reparto de códigos de barras entre los exámenes de una orden, compartido por toma y recepción.</summary>
internal static class EtiquetasPorExamen
{
    /// <summary>
    /// A cada examen le toca la etiqueta de su categoría y, si esa ya la aporta otro examen (o no tiene), las de las
    /// prestaciones que contiene. Devuelve las líneas a las que les corresponde alguna.
    /// </summary>
    /// <param name="requests">Exámenes no eliminados de la orden, en su orden.</param>
    /// <param name="exams">Definiciones por código.</param>
    /// <param name="codeFor">Código de barras de una categoría para esta orden.</param>
    public static IReadOnlyDictionary<int, IReadOnlyList<string>> Generar(
        IEnumerable<Peticion> requests,
        IReadOnlyDictionary<string, ExamenMuestra> exams,
        Func<string, string> codeFor)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var labels = new Dictionary<int, IReadOnlyList<string>>();

        foreach (var request in requests)
        {
            if (!exams.TryGetValue(request.Examen, out var exam))
            {
                continue;
            }

            var generated = new List<string>();
            var isNew = false;

            if (exam.Categoria.Length > 0)
            {
                isNew = seen.Add(exam.Categoria);
                generated.Add(codeFor(exam.Categoria));
            }

            if (!isNew)
            {
                foreach (var category in exam.CategoriasIncluidas)
                {
                    seen.Add(category);
                    generated.Add(codeFor(category));
                }
            }

            if (generated.Count > 0)
            {
                labels[request.Linea] = generated;
            }
        }

        return labels;
    }
}
