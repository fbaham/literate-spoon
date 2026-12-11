namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Maestros con código y nombre que no son uno de los 10 tipos de elemento.</summary>
public enum Catalogo
{
    /// <summary>Exámenes, características, antibióticos e insumos (<c>examenesdefL</c>).</summary>
    Examen,

    /// <summary>Grupos de exámenes (<c>examenesgruL</c>, tipo <c>G</c>). Solo tiene nombre.</summary>
    GrupoExamen,

    /// <summary>Subgrupos de exámenes (<c>examenesgruL</c>, tipo <c>SG</c>). Solo tiene nombre.</summary>
    SubGrupoExamen,

    /// <summary>Condiciones (<c>condicionesL</c>). Solo tiene <see cref="CampoLookup.Descripcion"/>.</summary>
    Condicion,

    /// <summary>Elemento 16 (<c>elementosdetL</c>).</summary>
    Elemento16,

    /// <summary>Tipos de muestra (elemento 17).</summary>
    Muestra,

    /// <summary>Bacterias (elemento 20).</summary>
    Bacteria,

    /// <summary>Prestadores (elemento 21).</summary>
    Prestador,

    /// <summary>Formas de pago (elemento 22).</summary>
    Forma,

    /// <summary>Grupos etarios (elemento 45).</summary>
    GrupoEtario,
}

/// <summary>Columna de texto de un maestro. No todos los maestros tienen todas.</summary>
public enum CampoLookup
{
    Nombre,
    Compacto,
    Sigla,
    Descripcion,
}

/// <summary>Correlativos de una orden en <c>ordenesL</c>. Los que empiezan con G son los del grupo.</summary>
public enum CorrelativoOrden
{
    Diario,
    Mensual,
    Anual,
    Unico,
    GDiario,
    GMensual,
    GAnual,
    GUnico,
}

/// <summary>
/// Consultas puntuales de códigos y nombres, sin caché. Los métodos de texto devuelven <c>null</c> si no hay fila y
/// cadena vacía si la fila existe pero la columna es nula. Pedir un campo que el maestro no tiene lanza
/// <see cref="ArgumentException"/>.
/// </summary>
public interface ILookupData
{
    /// <summary>Valor de <paramref name="field"/> del elemento <paramref name="number"/> con ese código.</summary>
    Task<string?> FindElementValueAsync(int number, string code, CampoLookup field, CancellationToken cancellationToken = default);

    /// <summary>Código del elemento <paramref name="number"/> cuyo <paramref name="field"/> es <paramref name="value"/>.</summary>
    Task<string?> FindElementCodeAsync(int number, string value, CampoLookup field, CancellationToken cancellationToken = default);

    Task<string?> FindCatalogValueAsync(Catalogo catalog, string code, CampoLookup field, CancellationToken cancellationToken = default);

    Task<string?> FindCatalogCodeAsync(Catalogo catalog, string value, CampoLookup field, CancellationToken cancellationToken = default);

    /// <summary>Nombre configurado del elemento <paramref name="number"/> en <c>elementosdefL</c>.</summary>
    Task<string?> FindElementLabelAsync(int number, CancellationToken cancellationToken = default);

    Task<string?> FindUserNameAsync(string code, CancellationToken cancellationToken = default);

    Task<string?> FindUserCodeAsync(string name, CancellationToken cancellationToken = default);

    Task<string?> FindPatientNameAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>Correlativo de la orden, o <c>null</c> si no hay orden o el valor es nulo.</summary>
    Task<long?> FindOrderNumberAsync(CorrelativoOrden number, long unico, CancellationToken cancellationToken = default);
}
