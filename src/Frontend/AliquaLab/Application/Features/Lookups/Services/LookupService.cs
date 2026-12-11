using System.Collections.Concurrent;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Enums;

namespace AliquaLab.Application.Features.Lookups.Services;

/// <summary><see cref="ILookupService"/> con caché en memoria. Se registra como singleton.</summary>
public sealed class LookupService : ILookupService
{
    // El legacy usa 320 para el dígito verificador del elemento 32.
    private const int CheckDigitNumber = 320;
    private const int CheckDigitElement = 32;
    private const string CheckDigitLabel = "DV";

    private readonly ILookupData _data;

    // Se reemplaza entero al invalidar: una consulta en curso escribe en el diccionario descartado, no en el nuevo.
    private volatile ConcurrentDictionary<CacheKey, string> _cache = new();

    public LookupService(ILookupData data)
    {
        _data = data;
    }

    public Task<string> GetNameAsync(
        TipoElemento type, string? code, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default)
    {
        var number = NumberOf(type);

        return CachedAsync(
            Query.ElementValue, number, field, code,
            key => _data.FindElementValueAsync(number, key, field, cancellationToken));
    }

    public Task<string> GetNameAsync(
        Catalogo catalog, string? code, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default)
    {
        return CachedAsync(
            Query.CatalogValue, (int)catalog, field, code,
            key => _data.FindCatalogValueAsync(catalog, key, field, cancellationToken));
    }

    public Task<string> GetCodeAsync(
        TipoElemento type, string? value, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default)
    {
        var number = NumberOf(type);

        return CachedAsync(
            Query.ElementCode, number, field, value,
            key => _data.FindElementCodeAsync(number, key, field, cancellationToken));
    }

    public Task<string> GetCodeAsync(
        Catalogo catalog, string? value, CampoLookup field = CampoLookup.Nombre, CancellationToken cancellationToken = default)
    {
        return CachedAsync(
            Query.CatalogCode, (int)catalog, field, value,
            key => _data.FindCatalogCodeAsync(catalog, key, field, cancellationToken));
    }

    public async Task<string> GetElementLabelAsync(int number, CancellationToken cancellationToken = default)
    {
        var isCheckDigit = number == CheckDigitNumber;
        var element = isCheckDigit ? CheckDigitElement : number;

        var label = await FindCachedAsync(
            new CacheKey(Query.ElementLabel, element, CampoLookup.Nombre, string.Empty),
            () => _data.FindElementLabelAsync(element, cancellationToken));

        if (label is null)
        {
            return string.Empty;
        }

        return isCheckDigit ? CheckDigitLabel : label;
    }

    public async Task<string> GetUserNameAsync(string? code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return string.Empty;
        }

        var name = await FindCachedAsync(
            new CacheKey(Query.UserName, 0, CampoLookup.Nombre, Normalize(code)),
            () => _data.FindUserNameAsync(code, cancellationToken));

        return name ?? code;
    }

    public Task<string> GetUserCodeAsync(string? name, CancellationToken cancellationToken = default)
    {
        return CachedAsync(
            Query.UserCode, 0, CampoLookup.Nombre, name,
            key => _data.FindUserCodeAsync(key, cancellationToken));
    }

    public async Task<string> GetPatientNameAsync(string? id, CancellationToken cancellationToken = default)
    {
        return string.IsNullOrWhiteSpace(id)
            ? string.Empty
            : await _data.FindPatientNameAsync(id, cancellationToken) ?? string.Empty;
    }

    public async Task<long> GetOrderNumberAsync(
        CorrelativoOrden number, long unico, CancellationToken cancellationToken = default)
    {
        return await _data.FindOrderNumberAsync(number, unico, cancellationToken) ?? 0;
    }

    public void Invalidate()
    {
        _cache = new ConcurrentDictionary<CacheKey, string>();
    }

    private static int NumberOf(TipoElemento type)
    {
        return Enum.IsDefined(type)
            ? (int)type
            : throw new ArgumentOutOfRangeException(nameof(type), type, "El tipo de elemento no existe.");
    }

    // La base compara sin distinguir mayúsculas ni espacios finales.
    private static string Normalize(string text)
    {
        return text.TrimEnd(' ').ToUpperInvariant();
    }

    private async Task<string> CachedAsync(
        Query query, int source, CampoLookup field, string? text, Func<string, Task<string?>> find)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        return await FindCachedAsync(new CacheKey(query, source, field, Normalize(text)), () => find(text)) ?? string.Empty;
    }

    private async Task<string?> FindCachedAsync(CacheKey key, Func<Task<string?>> find)
    {
        var cache = _cache;

        if (cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var found = await find();

        // Lo que no existe no se cachea: Neolab puede crearlo en cualquier momento sobre la misma base.
        if (found is not null)
        {
            cache[key] = found;
        }

        return found;
    }

    private enum Query
    {
        ElementValue,
        ElementCode,
        CatalogValue,
        CatalogCode,
        ElementLabel,
        UserName,
        UserCode,
    }

    private readonly record struct CacheKey(Query Query, int Source, CampoLookup Field, string Text);
}
