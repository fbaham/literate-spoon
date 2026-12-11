using System.Globalization;

namespace AliquaLab.Application.Features.Formatos.Dtos;

/// <summary>Parte del informe a la que pertenece un elemento (<c>elementosinfL.seccion</c>).</summary>
public static class SeccionInforme
{
    public const string Membrete = "I";
    public const string Encabezado = "E";
    public const string Pie = "P";

    public static IReadOnlyList<string> Todas { get; } = [Membrete, Encabezado, Pie];

    /// <summary>Posiciones horizontales y verticales de la grilla de cada sección.</summary>
    public static (int Columnas, int Filas) Grilla(string seccion)
    {
        return seccion switch
        {
            Membrete => (5, 6),
            Encabezado => (10, 9),
            _ => (7, 10),
        };
    }
}

/// <summary>Letra de un texto: estilo (<c>normal</c>, <c>negrita</c>, <c>cursiva</c>, <c>cursiva+n</c>), tipo y tamaño.</summary>
public sealed record EstiloTexto
{
    public string Estilo { get; init; } = string.Empty;

    public string Fuente { get; init; } = string.Empty;

    public int Tamano { get; init; }

    public bool Centrado { get; init; }

    public bool Subrayado { get; init; }
}

/// <summary>
/// Un elemento del formato. <see cref="Tipo"/>: <c>T</c> texto, <c>D</c> dato de la firma, <c>I</c> imagen,
/// <c>F</c> firma, <c>R</c> campo (rótulo y valor) y <c>L</c> marco. Qué propiedades se usan depende del tipo.
/// </summary>
public sealed record ElementoInforme
{
    public string Seccion { get; init; } = string.Empty;

    public int Elemento { get; init; }

    public string Tipo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>En un campo, el elemento (<c>elementosdefL.numero</c>) que lo llena; en un dato de firma, la línea.</summary>
    public int Numero { get; init; }

    public int PosicionX { get; init; }

    public int PosicionY { get; init; }

    public int AjusteX { get; init; }

    public int AjusteY { get; init; }

    /// <summary>
    /// 0 oculto, 1 visible. En un campo, 1 es el rótulo y 2 el valor; en el pie, 2 es la marca de preferencia. 3 son
    /// ambos.
    /// </summary>
    public int Habilitado { get; init; }

    public string Contenido { get; init; } = string.Empty;

    /// <summary>Letra del texto o del rótulo.</summary>
    public EstiloTexto Letra { get; init; } = new();

    /// <summary>Letra del valor de un campo.</summary>
    public EstiloTexto LetraValor { get; init; } = new();

    /// <summary>Distancia entre rótulo y valor, en decenas de puntos.</summary>
    public int Separacion { get; init; }

    /// <summary>Máximo de caracteres del valor; 0 sin límite.</summary>
    public int MaxCaracteres { get; init; }

    public int Ancho { get; init; }

    public int Alto { get; init; }

    /// <summary>Tamaño de una imagen en porcentaje; 0 equivale a 100.</summary>
    public int Escala { get; init; }

    /// <summary><c>#id</c> de la imagen en <c>imagenesL</c>; vacío sin imagen.</summary>
    public string Ubicacion { get; init; } = string.Empty;

    public bool EsImagen => Tipo is "I" or "F";

    public long? ImagenId =>
        Ubicacion.Length > 1 && long.TryParse(Ubicacion.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;
}

/// <summary>Posiciones del informe, guardadas como una cadena de 33 dígitos en <c>distribucion</c>.</summary>
public sealed record DistribucionInforme
{
    public int PosicionEncabezado { get; init; } = 120;

    public int PosicionCuerpo { get; init; } = 252;

    public int PosicionPie { get; init; } = 670;

    public int SeparacionLineas { get; init; } = 2;

    public int MaximoLineas { get; init; } = 35;

    public bool LineaMembrete { get; init; }

    public int PosicionLineaMembrete { get; init; } = 120;

    public bool LineaEncabezado { get; init; }

    public int PosicionLineaEncabezado { get; init; } = 250;

    public bool LineaPie { get; init; }

    public int PosicionLineaPie { get; init; } = 800;

    public bool LineaFirma1 { get; init; }

    public bool LineaFirma2 { get; init; }

    public int PosicionLineaFirma { get; init; } = 740;

    public int AnchoLineaFirma { get; init; } = 150;

    /// <summary>De -9 a 90; los negativos se guardan como 90 más su valor absoluto.</summary>
    public int SeparacionExamenes { get; init; } = 3;

    /// <summary>Lee la cadena guardada; lo que falte o no sea numérico toma el valor inicial del legacy.</summary>
    public static DistribucionInforme Leer(string? texto)
    {
        var value = texto ?? string.Empty;
        var initial = new DistribucionInforme();
        var signature = Number(24, 1, 0);
        var gap = Number(31, 2, initial.SeparacionExamenes);

        return new DistribucionInforme
        {
            PosicionEncabezado = Number(0, 3, initial.PosicionEncabezado),
            PosicionCuerpo = Number(3, 3, initial.PosicionCuerpo),
            PosicionPie = Number(6, 3, initial.PosicionPie),
            SeparacionLineas = Number(9, 1, initial.SeparacionLineas),
            MaximoLineas = Number(10, 2, initial.MaximoLineas),
            LineaMembrete = Number(12, 1, 0) == 1,
            PosicionLineaMembrete = Number(13, 3, initial.PosicionLineaMembrete),
            LineaEncabezado = Number(16, 1, 0) == 1,
            PosicionLineaEncabezado = Number(17, 3, initial.PosicionLineaEncabezado),
            LineaPie = Number(20, 1, 0) == 1,
            PosicionLineaPie = Number(21, 3, initial.PosicionLineaPie),
            LineaFirma1 = signature is 1 or 3,
            LineaFirma2 = signature is 2 or 3,
            PosicionLineaFirma = Number(25, 3, initial.PosicionLineaFirma),
            AnchoLineaFirma = Number(28, 3, initial.AnchoLineaFirma),
            SeparacionExamenes = gap > 90 ? 90 - gap : gap,
        };

        int Number(int start, int length, int fallback)
        {
            return value.Length >= start + length
                && int.TryParse(value.AsSpan(start, length), NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                    ? n
                    : fallback;
        }
    }

    /// <summary>La cadena de 33 dígitos; los valores deben estar validados.</summary>
    public string ATexto()
    {
        var signature = (LineaFirma1 ? 1 : 0) + (LineaFirma2 ? 2 : 0);
        var gap = SeparacionExamenes < 0 ? 90 - SeparacionExamenes : SeparacionExamenes;

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{PosicionEncabezado:000}{PosicionCuerpo:000}{PosicionPie:000}{SeparacionLineas:0}{MaximoLineas:00}{(LineaMembrete ? 1 : 0)}{PosicionLineaMembrete:000}{(LineaEncabezado ? 1 : 0)}{PosicionLineaEncabezado:000}{(LineaPie ? 1 : 0)}{PosicionLineaPie:000}{signature}{PosicionLineaFirma:000}{AnchoLineaFirma:000}{gap:00}");
    }
}

/// <summary>Elemento que puede llenar un campo del encabezado.</summary>
public sealed record OrigenCampo(int Numero, string Nombre);

public sealed record OpcionesFormatoInforme(IReadOnlyList<int> Formatos, IReadOnlyList<OrigenCampo> Origenes);

/// <summary>Cambios de una sección. Las imágenes nuevas van por número de elemento.</summary>
public sealed record CambiosSeccion(
    int Formato,
    string Seccion,
    IReadOnlyList<ElementoInforme> Elementos,
    IReadOnlyDictionary<int, byte[]> ImagenesNuevas);
