namespace AliquaLab.Application.Features.Pacientes.Dtos;

/// <summary>Criterios de búsqueda; los indicados se combinan con "y" y debe haber al menos uno.</summary>
public sealed record PacienteSearchRequest
{
    /// <summary>
    /// RUT o documento completo, con o sin formato. Cada '?' reemplaza un dígito que no se conoce
    /// (reemplaza a <c>Ventana_BusquedaC</c>).
    /// </summary>
    public string? Documento { get; init; }

    /// <summary>Palabras del nombre, en cualquier orden; deben estar todas.</summary>
    public string? Nombre { get; init; }

    /// <summary>
    /// El nombre debe comenzar con el texto escrito (en ese orden), en vez de contener cada palabra. Es la única
    /// búsqueda por nombre que podría aprovechar un índice.
    /// </summary>
    public bool NombreDesdeElInicio { get; init; }

    public string? Pasaporte { get; init; }

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 50;
}

public sealed record PacienteListItemDto
{
    public required string Id { get; init; }

    public required string Cedula { get; init; }

    public required string Pasaporte { get; init; }

    public required string Nombre { get; init; }

    public required string Sexo { get; init; }

    /// <summary>Texto guardado (<c>dd.MM.aaaa</c>).</summary>
    public required string FechaNacimiento { get; init; }
}

public sealed record PacienteDto
{
    public required string Id { get; init; }

    public required string Cedula { get; init; }

    public required string Pasaporte { get; init; }

    public required string Nombre { get; init; }

    public required string Sexo { get; init; }

    /// <summary>Nulo si no tiene o si el texto guardado no es una fecha.</summary>
    public DateOnly? FechaNacimiento { get; init; }

    /// <summary>Edad a la fecha de hoy; sin fecha de nacimiento, la que está guardada.</summary>
    public required string Edad { get; init; }

    public required string GrupoEtario { get; init; }

    public required string Elemento11 { get; init; }

    public required string Elemento12 { get; init; }

    public required string Elemento13 { get; init; }

    public required string Elemento14 { get; init; }

    public required string Elemento15 { get; init; }

    public required string FechaIngreso { get; init; }
}

/// <summary>Datos que se pueden escribir al crear o modificar un paciente.</summary>
public sealed record PacienteInput
{
    public string Cedula { get; init; } = string.Empty;

    public string Pasaporte { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public string Sexo { get; init; } = string.Empty;

    public DateOnly? FechaNacimiento { get; init; }

    /// <summary>Solo se usa si no hay fecha de nacimiento; con ella la edad se calcula.</summary>
    public string Edad { get; init; } = string.Empty;

    public string Elemento11 { get; init; } = string.Empty;

    public string Elemento12 { get; init; } = string.Empty;

    public string Elemento13 { get; init; } = string.Empty;

    public string Elemento14 { get; init; } = string.Empty;

    public string Elemento15 { get; init; } = string.Empty;
}

/// <summary>Reglas del laboratorio para el formulario de pacientes (<c>parametrosgloL</c> y <c>elementosdefL</c>).</summary>
public sealed record PacienteFormSettings
{
    public bool ValidaRut { get; init; } = true;

    public bool CedulaObligatoria { get; init; }

    public bool SexoObligatorio { get; init; }

    public bool EdadObligatoria { get; init; }

    /// <summary>Campos adicionales que el laboratorio usa, en el orden en que se muestran.</summary>
    public IReadOnlyList<CampoAdicionalDto> CamposAdicionales { get; init; } = [];
}

/// <summary>Campo adicional: <paramref name="Numero"/> (11 a 15) indica la propiedad <c>ElementoNN</c>.</summary>
public sealed record CampoAdicionalDto(int Numero, string Etiqueta, int Posicion);

/// <summary>Cómo armar el nombre al importar una planilla (formatos 1 a 4 de Neolab).</summary>
public enum FormatoNombre
{
    NombreCompleto = 1,
    NombresApellidos = 2,
    ApellidosNombres = 3,
    ApellidosComaNombres = 4,
}

/// <summary>Resultado de una importación.</summary>
/// <param name="Leidos">Filas con datos en la planilla.</param>
/// <param name="Incorporados">Pacientes creados.</param>
/// <param name="Existentes">Filas omitidas porque el documento ya estaba (en la base o antes en la planilla).</param>
/// <param name="Rechazados">Filas que no se pudieron importar.</param>
public sealed record PacienteImportResult(
    int Leidos, int Incorporados, int Existentes, IReadOnlyList<FilaRechazada> Rechazados);

/// <summary>Fila rechazada, identificada solo por su número en la planilla (sin datos del paciente).</summary>
public sealed record FilaRechazada(int Fila, string Motivo);

/// <summary>Orden del histórico de un paciente, con sus exámenes no eliminados.</summary>
public sealed record HistorialOrdenDto
{
    /// <summary>Número interno de la orden.</summary>
    public required long Unico { get; init; }

    /// <summary>Número visible, según la numeración que usa el laboratorio.</summary>
    public required long Numero { get; init; }

    public DateOnly? Fecha { get; init; }

    /// <summary>Sufijo <c>AAAAMM</c> de las tablas mensuales donde está la orden.</summary>
    public required string Periodo { get; init; }

    public required string Cuenta { get; init; }

    public required IReadOnlyList<HistorialExamenDto> Examenes { get; init; }
}

public sealed record HistorialExamenDto(
    string Codigo, string Nombre, string Estado, IReadOnlyList<HistorialResultadoDto> Resultados);

public sealed record HistorialResultadoDto(string Codigo, string Nombre, string Valor);
