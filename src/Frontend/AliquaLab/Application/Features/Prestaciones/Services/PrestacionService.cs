using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Enums;
using FluentValidation;

namespace AliquaLab.Application.Features.Prestaciones.Services;

/// <summary>Definición de prestaciones (<c>Menu71_PrestacionesDefinicion</c>): lectura.</summary>
public sealed partial class PrestacionService : IPrestacionService
{
    private static readonly Modulo[] ReaderModules =
    [
        Modulo.PrestacionesDefinicion,
        Modulo.PrestacionesValorizacion,
        Modulo.Citaciones,
        Modulo.Cotizaciones,
        Modulo.TomaMuestras,
        Modulo.RecepcionMuestras,
        Modulo.Atencion,
    ];

    private readonly IPrestacionData _data;
    private readonly ILookupService _lookups;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<ExamenListRequest> _listValidator;

    public PrestacionService(
        IPrestacionData data,
        ILookupService lookups,
        IAuthorizationService authorization,
        IValidator<ExamenListRequest> listValidator)
    {
        _data = data;
        _lookups = lookups;
        _authorization = authorization;
        _listValidator = listValidator;
    }

    public async Task<ExamenDto> GetAsync(string code, CancellationToken cancellationToken = default)
    {
        EnsureCanRead();

        var exam = string.IsNullOrWhiteSpace(code)
            ? null
            : await _data.FindAsync(code, cancellationToken);

        if (exam is null)
        {
            throw new NotFoundException("No se encontró el examen.");
        }

        var statistics = new List<ExamenEstadisticaDto>();

        foreach (var item in exam.PrestacionesEstadistica)
        {
            statistics.Add(new ExamenEstadisticaDto(
                item.Cantidad, item.Codigo, await CompactNameAsync(item.Codigo, cancellationToken)));
        }

        return new ExamenDto
        {
            Definicion = exam,
            SeccionNombre = await _lookups.GetNameAsync(
                TipoElemento.Seccion, exam.Seccion, cancellationToken: cancellationToken),
            SubSeccionNombre = await _lookups.GetNameAsync(
                TipoElemento.SubSeccion, exam.SubSeccion, cancellationToken: cancellationToken),
            CategoriaNombre = await _lookups.GetNameAsync(
                TipoElemento.Categoria, exam.Categoria, cancellationToken: cancellationToken),
            MuestraNombre = await _lookups.GetNameAsync(
                Catalogo.Muestra, exam.Muestra, cancellationToken: cancellationToken),
            GrupoNombre = await _lookups.GetNameAsync(
                Catalogo.GrupoExamen, exam.Grupo, cancellationToken: cancellationToken),
            SubGrupoNombre = await _lookups.GetNameAsync(
                Catalogo.SubGrupoExamen, exam.SubGrupo, cancellationToken: cancellationToken),
            AdjuntoNombre = await CompactNameAsync(exam.Adjunto, cancellationToken),
            Estadistica = statistics,
        };
    }

    public async Task<PaginatedList<ExamenListItemDto>> ListAsync(
        ExamenListRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureCanRead();
        await _listValidator.ValidateRequestAsync(request, cancellationToken);

        var (exams, total) = await _data.ListAsync(
            request.Tipo,
            request.SoloHabilitados,
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize,
            cancellationToken);

        var items = exams
            .Select(e => new ExamenListItemDto
            {
                Codigo = e.Codigo,
                Nombre = e.Nombre,
                Compacto = e.Compacto,
                Sigla = e.Sigla,
                Tipo = e.Tipo,
                Habilitado = e.Habilitado,
                Urgente = e.Urgente,
            })
            .ToList();

        return PaginatedList<ExamenListItemDto>.Create(items, total, request.PageNumber, request.PageSize);
    }

    private Task<string> CompactNameAsync(string code, CancellationToken cancellationToken)
    {
        return _lookups.GetNameAsync(Catalogo.Examen, code, CampoLookup.Compacto, cancellationToken);
    }

    private void EnsureCanRead()
    {
        if (!ReaderModules.Any(_authorization.CanAccess))
        {
            throw new ForbiddenAccessException("No tiene permiso para consultar las prestaciones.");
        }
    }
}
