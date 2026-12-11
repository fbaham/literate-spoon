using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Prestaciones.Services;

/// <summary>Reglas de <c>Menu72_PrestacionesValorizacion</c>.</summary>
public sealed class ValorizacionService : IValorizacionService
{
    /// <summary>El resto de Neolab lee los precios como enteros de 32 bits.</summary>
    public const long MaxPrice = int.MaxValue;

    private const int MaxColumn = 16_384;

    private readonly IPrestacionData _data;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<ListaPrecios> _listValidator;
    private readonly ILogger<ValorizacionService> _logger;

    public ValorizacionService(
        IPrestacionData data,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<ListaPrecios> listValidator,
        ILogger<ValorizacionService> logger)
    {
        _data = data;
        _session = session;
        _authorization = authorization;
        _listValidator = listValidator;
        _logger = logger;
    }

    public Task<IReadOnlyList<ListaPrecios>> GetListsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.ListPriceListsAsync(cancellationToken);
    }

    public async Task CreateListAsync(ListaPrecios list, CancellationToken cancellationToken = default)
    {
        var normalized = await ValidateListAsync(list, cancellationToken);
        await _data.CreatePriceListAsync(normalized, cancellationToken);
        _logger.LogInformation("Lista de precios {List} creada por {Actor}.", normalized.Numero, ActorCode());
    }

    public async Task UpdateListAsync(ListaPrecios list, CancellationToken cancellationToken = default)
    {
        var normalized = await ValidateListAsync(list, cancellationToken);
        await _data.UpdatePriceListAsync(normalized, cancellationToken);
        _logger.LogInformation("Lista de precios {List} modificada por {Actor}.", normalized.Numero, ActorCode());
    }

    public async Task DeleteListAsync(int number, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _data.DeletePriceListAsync(number, cancellationToken);
        _logger.LogInformation("Lista de precios {List} eliminada por {Actor}.", number, ActorCode());
    }

    public async Task<IReadOnlyList<ExamenValorizadoDto>> GetPricesAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var exams = await _data.ListPricedExamsAsync(cancellationToken);
        var prices = await PricesByExamAsync(cancellationToken);

        return exams
            .Select(e => new ExamenValorizadoDto(
                e.Codigo,
                e.Nombre,
                e.Compacto,
                e.Generico,
                prices.GetValueOrDefault(e.Codigo) ?? []))
            .ToList();
    }

    public async Task SavePricesAsync(
        IReadOnlyList<PrecioCambio> changes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(changes);
        EnsureAccess();

        if (changes.Count == 0)
        {
            return;
        }

        var codes = (await _data.ListPricedExamsAsync(cancellationToken))
            .Select(e => e.Codigo)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var lists = (await _data.ListPriceListsAsync(cancellationToken)).Select(l => l.Numero).ToHashSet();
        var errors = new List<ValidationError>();

        foreach (var change in changes)
        {
            if (!codes.Contains(change.Codigo))
            {
                errors.Add(new ValidationError(change.Codigo, $"El examen {change.Codigo} no admite precio."));
            }
            else if (!lists.Contains(change.Lista))
            {
                errors.Add(new ValidationError(change.Codigo, $"No existe la lista {change.Lista}."));
            }
            else if (change.Valor is < 0 or > MaxPrice)
            {
                errors.Add(new ValidationError(
                    change.Codigo, $"El precio de {change.Codigo} en la lista {change.Lista} no es válido."));
            }
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        await _data.SavePricesAsync(changes, cancellationToken);
        _logger.LogInformation("{Count} precios modificados por {Actor}.", changes.Count, ActorCode());
    }

    public async Task<CalculoListaResult> CalculateListAsync(
        int number, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var list = (await _data.ListPriceListsAsync(cancellationToken)).FirstOrDefault(l => l.Numero == number)
            ?? throw new NotFoundException("No se encontró la lista de precios.");

        if (list.Dependencia <= 0)
        {
            throw Invalid(nameof(number), "La lista no depende de otra: no hay desde dónde calcularla.");
        }

        if (!ListaPrecios.TryParsePorcentaje(list.Primario, out var first))
        {
            throw Invalid(nameof(number), "La lista no tiene un porcentaje válido.");
        }

        var second = 100m;

        if (list.Secundario.Trim().Length > 0 && !ListaPrecios.TryParsePorcentaje(list.Secundario, out second))
        {
            throw Invalid(nameof(number), "El segundo porcentaje de la lista no es válido.");
        }

        var prices = await PricesByExamAsync(cancellationToken);
        var changes = new List<PrecioCambio>();
        var skipped = 0;

        // Como el legacy, los insumos no valorizados no se calculan.
        foreach (var exam in (await _data.ListPricedExamsAsync(cancellationToken)).Where(e => e.Valorizado))
        {
            var basePrice = prices.GetValueOrDefault(exam.Codigo)?.GetValueOrDefault(list.Dependencia) ?? 0;
            var price = basePrice is > 0 and <= MaxPrice ? Calculate(basePrice, first, second, list.Decenas) : 0;

            if (price > MaxPrice)
            {
                throw Invalid(nameof(number), $"El precio calculado de {exam.Codigo} es demasiado grande.");
            }

            // El legacy borraba el precio de la lista cuando no había precio base; aquí se conserva.
            if (price <= 0)
            {
                skipped++;
                continue;
            }

            changes.Add(new PrecioCambio(exam.Codigo, number, price));
        }

        await _data.SavePricesAsync(changes, cancellationToken);
        _logger.LogInformation(
            "Lista de precios {List} calculada por {Actor}: {Count} precios.", number, ActorCode(), changes.Count);

        return new CalculoListaResult(changes.Count, skipped);
    }

    public Task<IReadOnlyList<CondicionPreciosDto>> GetConditionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.ListPriceConditionsAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RelacionDto>> GetRelationsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var conditions = (await _data.ListPriceConditionsAsync(cancellationToken)).ToDictionary(c => c.Numero);
        var rows = await _data.ListRelationsAsync(RelacionFila.TipoRelacion, cancellationToken);

        return rows
            .Select(r => new RelacionDto(
                r.Indice,
                new[] { (r.Condicion1, r.Valor1), (r.Condicion2, r.Valor2), (r.Condicion3, r.Valor3) }
                    .Where(c => c.Item1 > 0)
                    .Select(c => Describe(conditions, c.Item1, c.Item2))
                    .ToList(),
                r.Lista))
            .ToList();
    }

    public async Task SaveRelationAsync(RelacionInput relation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(relation);
        EnsureAccess();

        var values = relation.Condiciones;

        if (values.Count is 0 or > 3)
        {
            throw Invalid(nameof(relation.Condiciones), "Indique entre una y tres condiciones.");
        }

        var conditions = (await _data.ListPriceConditionsAsync(cancellationToken)).ToDictionary(c => c.Numero);

        foreach (var value in values)
        {
            if (!conditions.TryGetValue(value.Elemento, out var condition)
                || !condition.Valores.Any(v => v.Codigo.Length > 0
                    && string.Equals(v.Codigo, value.Codigo, StringComparison.OrdinalIgnoreCase)))
            {
                throw Invalid(nameof(relation.Condiciones), "Cada condición necesita un elemento y un valor válidos.");
            }
        }

        if (values.Select(v => v.Elemento).Distinct().Count() != values.Count)
        {
            throw Invalid(nameof(relation.Condiciones), "No repita la misma condición.");
        }

        if (!(await _data.ListPriceListsAsync(cancellationToken)).Any(l => l.Numero == relation.Lista))
        {
            throw Invalid(nameof(relation.Lista), "Elija una lista existente.");
        }

        CondicionValor At(int i) => i < values.Count ? values[i] : new CondicionValor(0, string.Empty);

        var row = new RelacionFila
        {
            Indice = relation.Indice ?? 0,
            Tipo = RelacionFila.TipoRelacion,
            Condicion1 = At(0).Elemento,
            Valor1 = At(0).Codigo,
            Condicion2 = At(1).Elemento,
            Valor2 = At(1).Codigo,
            Condicion3 = At(2).Elemento,
            Valor3 = At(2).Codigo,
            Lista = relation.Lista,
        };

        await SaveRowAsync(relation.Indice, row, cancellationToken);
    }

    public async Task DeleteRelationAsync(int index, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _data.DeleteRelationAsync(index, RelacionFila.TipoRelacion, cancellationToken);
        _logger.LogInformation("Relación de precios {Index} eliminada por {Actor}.", index, ActorCode());
    }

    public async Task<IReadOnlyList<DescuentoDto>> GetDiscountsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var names = (await _data.ListPricedExamsAsync(cancellationToken))
            .ToDictionary(e => e.Codigo, e => e.Compacto, StringComparer.OrdinalIgnoreCase);
        var rows = await _data.ListRelationsAsync(RelacionFila.TipoDescuento, cancellationToken);

        return rows
            .Select(r => new DescuentoDto(
                r.Indice,
                r.Valor1,
                names.GetValueOrDefault(r.Valor1, r.Valor1),
                r.Valor2,
                names.GetValueOrDefault(r.Valor2, r.Valor2),
                r.Costo1,
                r.Costo2))
            .ToList();
    }

    public async Task SaveDiscountAsync(DescuentoInput discount, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(discount);
        EnsureAccess();

        var codes = (await _data.ListPricedExamsAsync(cancellationToken))
            .Select(e => e.Codigo)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!codes.Contains(discount.Codigo1) || !codes.Contains(discount.Codigo2))
        {
            throw Invalid(nameof(discount.Codigo1), "Elija los dos exámenes.");
        }

        if (discount.Inicial is < 0 or > MaxPrice || discount.Final is < 0 or > MaxPrice)
        {
            throw Invalid(nameof(discount.Inicial), "Los valores del descuento no son válidos.");
        }

        var row = new RelacionFila
        {
            Indice = discount.Indice ?? 0,
            Tipo = RelacionFila.TipoDescuento,
            Valor1 = discount.Codigo1,
            Valor2 = discount.Codigo2,
            Costo1 = discount.Inicial,
            Costo2 = discount.Final,
        };

        await SaveRowAsync(discount.Indice, row, cancellationToken);
    }

    public async Task DeleteDiscountAsync(int index, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _data.DeleteRelationAsync(index, RelacionFila.TipoDescuento, cancellationToken);
        _logger.LogInformation("Descuento {Index} eliminado por {Actor}.", index, ActorCode());
    }

    public async Task<ImportacionPreciosResult> ImportAsync(
        SpreadsheetTable table, ImportacionPreciosOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);
        EnsureAccess();

        if (!(await _data.ListPriceListsAsync(cancellationToken)).Any(l => l.Numero == options.Lista))
        {
            throw Invalid(nameof(options.Lista), "Elija una lista existente.");
        }

        if (!Enum.IsDefined(options.Codigo)
            || options.ColumnaCodigo is < 1 or > MaxColumn
            || options.ColumnaPrecio is < 1 or > MaxColumn)
        {
            throw Invalid(nameof(options), "Las columnas indicadas no son válidas.");
        }

        var needed = Math.Max(
            options.ColumnaPrecio,
            Math.Max(options.ColumnaCodigo, options.CodigoEnTresColumnas ? 3 : 1));

        if (table.Headers.Count < needed)
        {
            throw Invalid(nameof(table), $"La planilla tiene menos de {needed} columnas.");
        }

        var exams = await _data.ListPricedExamsAsync(cancellationToken);
        var byKey = exams.ToLookup(
            e => options.Codigo == CodigoImportacion.Generico ? e.Generico : e.Codigo,
            e => e.Codigo,
            StringComparer.OrdinalIgnoreCase);

        var read = 0;
        var rejected = new List<FilaRechazada>();
        var changes = new Dictionary<string, PrecioCambio>(StringComparer.OrdinalIgnoreCase);

        void Process(int number, Func<int, string> cell, bool isHeader)
        {
            var key = cell(options.ColumnaCodigo - 1);

            if (options.CodigoEnTresColumnas)
            {
                key += cell(1) + cell(2);
            }

            // Igual que el legacy, una fila sin código (o con 0) no es un dato.
            if (key.Length == 0 || key == "0")
            {
                return;
            }

            var text = cell(options.ColumnaPrecio - 1);
            var valid = long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var price)
                && price <= MaxPrice;
            var matches = byKey[key].ToList();

            // La primera fila suele ser de títulos: solo cuenta si trae un código conocido y un precio.
            if (isHeader && (!valid || matches.Count == 0))
            {
                return;
            }

            read++;

            if (matches.Count == 0)
            {
                rejected.Add(new FilaRechazada(number, $"No hay un examen valorizable con el código \"{key}\"."));
            }
            else if (!valid)
            {
                rejected.Add(new FilaRechazada(number, $"El precio \"{text}\" no es un número entero válido."));
            }
            else if (matches.Any(changes.ContainsKey))
            {
                rejected.Add(new FilaRechazada(number, $"El código \"{key}\" ya venía en una fila anterior."));
            }
            else
            {
                foreach (var code in matches)
                {
                    changes[code] = new PrecioCambio(code, options.Lista, price);
                }
            }
        }

        Process(
            table.HeaderRowNumber,
            column => column < table.Headers.Count ? table.Headers[column].Trim() : string.Empty,
            isHeader: true);

        for (var row = 0; row < table.Rows.Count; row++)
        {
            var current = row;
            Process(table.HeaderRowNumber + 1 + row, column => table.GetText(current, column).Trim(), isHeader: false);
        }

        if (changes.Count > 0)
        {
            await _data.SavePricesAsync(changes.Values.ToList(), cancellationToken);
        }

        _logger.LogInformation(
            "Importación de precios en la lista {List} por {Actor}: {Count} precios, {Rejected} filas rechazadas.",
            options.Lista, ActorCode(), changes.Count, rejected.Count);

        return new ImportacionPreciosResult(read, changes.Count, rejected);
    }

    public async Task<SpreadsheetTable> BuildExportAsync(
        IReadOnlyList<int> lists, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lists);

        var exams = await GetPricesAsync(cancellationToken);
        var headers = new List<string> { "Código", "Prestación", "Genérico" };
        headers.AddRange(lists.Select(n => $"Lista {n}"));

        var rows = exams
            .Select(e => (IReadOnlyList<object?>)new object?[] { e.Codigo, e.Nombre, e.Generico }
                .Concat(lists.Select(n => e.Precios.TryGetValue(n, out var price) ? (object?)price : null))
                .ToList())
            .ToList();

        return new SpreadsheetTable(headers, rows);
    }

    private static long Calculate(long basePrice, decimal first, decimal second, bool tens)
    {
        try
        {
            return ListaPrecios.CalcularPrecio(basePrice, first, second, tens);
        }
        catch (OverflowException)
        {
            return long.MaxValue;
        }
    }

    private static CondicionRelacionDto Describe(
        Dictionary<int, CondicionPreciosDto> conditions, int element, string code)
    {
        var condition = conditions.GetValueOrDefault(element);
        var value = condition?.Valores
            .FirstOrDefault(v => string.Equals(v.Codigo, code, StringComparison.OrdinalIgnoreCase));

        return new CondicionRelacionDto(element, condition?.Nombre ?? $"Elemento {element}", code, value?.Nombre ?? code);
    }

    private async Task<Dictionary<string, Dictionary<int, long>>> PricesByExamAsync(
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<string, Dictionary<int, long>>(StringComparer.OrdinalIgnoreCase);

        foreach (var price in await _data.ListPricesAsync(cancellationToken))
        {
            if (!result.TryGetValue(price.Codigo, out var byList))
            {
                result[price.Codigo] = byList = [];
            }

            byList.TryAdd(price.Lista, price.Valor);
        }

        return result;
    }

    private async Task<ListaPrecios> ValidateListAsync(ListaPrecios list, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        EnsureAccess();

        var normalized = list with
        {
            Nombre = list.Nombre.Trim(),
            Primario = list.Primario.Trim(),
            Secundario = list.Secundario.Trim(),
        };

        await _listValidator.ValidateRequestAsync(normalized, cancellationToken);

        if (normalized.Dependencia > 0
            && !(await _data.ListPriceListsAsync(cancellationToken)).Any(l => l.Numero == normalized.Dependencia))
        {
            throw Invalid(nameof(list.Dependencia), "La lista base no existe.");
        }

        return normalized;
    }

    private async Task SaveRowAsync(int? index, RelacionFila row, CancellationToken cancellationToken)
    {
        if (index is null)
        {
            await _data.CreateRelationAsync(row, cancellationToken);
        }
        else
        {
            await _data.UpdateRelationAsync(row, cancellationToken);
        }

        _logger.LogInformation("Registro de precios de tipo {Type} grabado por {Actor}.", row.Tipo, ActorCode());
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private string ActorCode()
    {
        return _session.Current?.User.Codigo ?? string.Empty;
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.PrestacionesValorizacion);
    }
}
