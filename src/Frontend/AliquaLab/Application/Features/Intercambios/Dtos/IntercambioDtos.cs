namespace AliquaLab.Application.Features.Intercambios.Dtos;

/// <summary>Órdenes a transferir: por fecha de atención y, opcionalmente, por número visible y centro.</summary>
/// <param name="NumeroDesde">Si solo se indica un extremo del rango, vale para ambos.</param>
/// <param name="Centro">Código del centro; <c>null</c> o vacío para todos.</param>
public sealed record TransferenciaFiltro(
    DateOnly Desde,
    DateOnly Hasta,
    long? NumeroDesde = null,
    long? NumeroHasta = null,
    string? Centro = null);

/// <summary>Orden seleccionada para exportar.</summary>
public sealed record OrdenTransferible(
    long Unico, string Periodo, long Numero, string Fecha, string Paciente, int Examenes);

/// <summary>
/// Una orden del archivo de transferencia, como columnas y valores en texto de las cuatro tablas que viajan.
/// </summary>
public sealed record OrdenTransferida(
    IReadOnlyDictionary<string, string> Paciente,
    IReadOnlyDictionary<string, string> Indice,
    IReadOnlyDictionary<string, string> Orden,
    IReadOnlyList<IReadOnlyDictionary<string, string>> Peticiones);

/// <param name="Importadas">Órdenes nuevas grabadas.</param>
/// <param name="Existentes">Órdenes que ya estaban y no se tocaron.</param>
/// <param name="Rechazadas">Motivo por cada orden que no se pudo grabar (sin datos de pacientes).</param>
public sealed record ResultadoTransferencia(int Importadas, int Existentes, IReadOnlyList<string> Rechazadas);

/// <summary>Grupos de definiciones que se pueden exportar a una carpeta.</summary>
public enum CategoriaExportacion
{
    Prestaciones,
    Centros,
    Elementos2y3,
    Elemento4,
    ElementosAdicionales,
    FormatosEtiqueta,
}

/// <summary>Contenido que se puede incorporar desde una planilla.</summary>
public enum CategoriaImportacion
{
    Prestaciones,
    Pacientes,
    Elemento2,
    Elemento7,
}

/// <summary>Filas de un archivo de definiciones; cada fila trae los valores en el orden del formato legacy.</summary>
public sealed record ArchivoDefiniciones(string Nombre, IReadOnlyList<IReadOnlyList<string>> Filas);

/// <param name="Incorporados">Registros nuevos.</param>
/// <param name="Existentes">Registros que ya estaban y no se tocaron.</param>
/// <param name="Invalidos">Filas de la planilla (número de fila) que no se pudieron usar.</param>
public sealed record ResultadoImportacion(int Incorporados, int Existentes, IReadOnlyList<int> Invalidos);
