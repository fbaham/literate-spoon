namespace AliquaLab.Domain.Enums;

/// <summary>
/// Los 10 tipos de elemento de <c>Menu00_Base</c>. El valor es el <c>numero</c> con que se guardan en
/// <c>elementosdefL</c> y <c>elementosdetL</c> (los centros viven en <c>elementos1L</c>). El nombre visible de cada tipo
/// es configurable por laboratorio.
/// </summary>
public enum TipoElemento
{
    Centro = 1,
    Seccion = 2,
    SubSeccion = 3,
    Categoria = 4,
    Programa = 5,
    Prevision = 6,
    Medico = 7,
    Servicio = 8,
    TomaDeMuestra = 9,
    Convenio = 10,
}
