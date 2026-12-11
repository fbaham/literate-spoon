namespace AliquaLab.Application.Features.Parametrizacion.Dtos;

/// <summary>Numeración de órdenes (<c>parametrosgloL</c>: numeracion, orden, compuesto, tipobloqueo).</summary>
public sealed record NumeracionOrdenes
{
    /// <summary><c>sistema</c> (automática) o <c>manual</c>.</summary>
    public string Numeracion { get; init; } = "sistema";

    /// <summary>diario, semanal, mensual, anual, unico, o por grupo (gdiario, gsemanal, gmensual, ganual, gunico).</summary>
    public string Orden { get; init; } = "unico";

    /// <summary>Número inicial (<c>compuesto</c>). Vacío se guarda como 1.</summary>
    public string Inicial { get; init; } = "1";

    public BloqueoOrdenes Bloqueo { get; init; }
}

public enum BloqueoOrdenes { SinBloqueo = 0, Global = 1, Grupal = 2 }

public enum DigitoVerificador { No = 0, Exigir = 1, PermitirInvalido = 2 }

public enum ModoValor { No = 0, Valor = 1, Separado = 2, Dual = 3 }

[Flags]
public enum OpcionesRevision { Ninguna = 0, Revision = 1, Digitado = 2 }

[Flags]
public enum OpcionesIniciales { Ninguna = 0, Iniciales = 1, Dual = 2, Pab = 4 }

public enum IdentificadorAlternativo { No = 0, CuentaCorriente = 1, IdAlternativo = 2 }

public enum Redundantes { Mantener = 0, DescartarPorModulo = 1, DescartarPorPrestacion = 2 }

[Flags]
public enum OpcionesAcumulativo { Ninguna = 0, TextoAcumulativo = 1, SeleccionPorCodigo = 2 }

[Flags]
public enum OpcionesPosiciones { Ninguna = 0, UltimoValor = 1, UltimoIngreso = 2 }

public enum ContenidoInforme { PorOrden = 0, Unico = 1, Dividido = 2 }

[Flags]
public enum OpcionesCentral { Ninguna = 0, Central = 1, Extendido = 2 }

public enum Subcarpetas { No = 0, Division = 1, Mes = 2 }

public enum Incorporacion { OR = 0, OC = 1, OS = 2, ON = 3 }

public enum InformePendientes { No = 0, EnPrimeraPagina = 1, Incluidos = 2, Aparte = 3 }

/// <summary>Pestaña de especificaciones de <c>Menu51</c>. Cada propiedad es una columna de <c>parametrosgloL</c>.</summary>
public sealed record OpcionesSistema
{
    /// <summary>Referencia de prestación.</summary>
    public string Generico { get; init; } = "";

    /// <summary>Definición de prestación.</summary>
    public string Prestacion { get; init; } = "";

    public string DocPago { get; init; } = "";

    public string DocIngreso { get; init; } = "";

    /// <summary>Mensaje de confirmado.</summary>
    public string Confirmado { get; init; } = "";

    public string Exclusiones { get; init; } = "";

    public DigitoVerificador Digito { get; init; }

    public ModoValor Valor { get; init; }

    public bool PagoDirecto { get; init; }

    public OpcionesRevision Revision { get; init; }

    public bool Mayusculas { get; init; }

    public OpcionesIniciales Iniciales { get; init; }

    public IdentificadorAlternativo Alternativo { get; init; }

    public bool NoPagos { get; init; }

    public Redundantes Redundantes { get; init; }

    public bool SinExamenes { get; init; }

    public OpcionesAcumulativo Acumulativo { get; init; }

    public OpcionesPosiciones Posiciones { get; init; }

    // Las seis partes de la columna "marcas", separadas por '|'.
    public string MarcaSeparador { get; init; } = "";

    public string MarcaPosicion { get; init; } = "";

    public string MarcaAlteradoInferior { get; init; } = "";

    public string MarcaAlteradoSuperior { get; init; } = "";

    public string MarcaCriticoInferior { get; init; } = "";

    public string MarcaCriticoSuperior { get; init; } = "";

    public ContenidoInforme Contenido { get; init; }

    public bool Automatico { get; init; }

    public OpcionesCentral Central { get; init; }

    public Subcarpetas Subcarpetas { get; init; }

    public Incorporacion Incorporacion { get; init; }

    /// <summary>Código de las tres casillas VIH: 1 (1ª), 2 (ninguna), 3 (1ª y 2ª), 4 (2ª), 5 (1ª y 3ª), 6 (3ª); 0 sin definir.</summary>
    public int Vih { get; init; }

    public bool Origen { get; init; }

    public bool Modo { get; init; }

    public bool Criticos { get; init; }

    public InformePendientes Pendientes { get; init; }

    public bool Recepcion { get; init; }

    public bool ResultadosIguales { get; init; }

    public bool EliminacionDefinitiva { get; init; }

    public bool NombresSeparados { get; init; }

    public bool Pre { get; init; }
}

/// <summary>Pestaña web de <c>Menu51</c>.</summary>
public sealed record ConexionWeb
{
    public string IdWeb { get; init; } = "";

    /// <summary>Identificador de red (<c>instancia2</c>).</summary>
    public int IdRed { get; init; }

    public string Id { get; init; } = "";

    /// <summary>0 sin integración; 1 Barnafi, 11 Barnafi PDF, 2 H.C., 3 Kopland, 4 Rayen, 14 Rayen PreP., 5 Trakcare,
    /// 6 Sismeden, 7 Labocenter, 8 planilla local.</summary>
    public int Integracion { get; init; }

    /// <summary>0 a 3: bit 1 múltiple, bit 2 dual.</summary>
    public int Multiple { get; init; }

    public bool ConBaseDatos { get; init; }

    /// <summary>Solo puede estar activa si hay base de datos web.</summary>
    public bool Activa { get; init; }

    public bool AccesoWebAlternativo { get; init; }

    /// <summary>Destino externo (<c>externo</c>).</summary>
    public int Destino { get; init; }
}

/// <summary>Fechas de inicio y término del sistema (<c>finicio</c>, <c>ftermino</c>).</summary>
public sealed record VigenciaSistema(DateOnly? Inicio, DateOnly? Termino);

public enum TipoAccesoRemoto { BaseDatos, Ftp }

/// <summary>Los tres destinos del legacy: columnas sin sufijo, con sufijo 2 y con sufijo 0.</summary>
public enum DestinoRemoto { Principal, Secundario, Tercero }

/// <summary>Dónde está la clave de un acceso remoto. La clave en sí nunca sale de Infrastructure.</summary>
public enum OrigenClave
{
    SinClave,

    /// <summary>Almacén protegido de esta máquina.</summary>
    Protegida,

    /// <summary>Solo en la columna en claro que escribió Neolab.</summary>
    ColumnaLegacy,
}

/// <param name="Nombre">Nombre de la base de datos, o subdominio en FTP.</param>
public sealed record AccesoRemoto(
    TipoAccesoRemoto Tipo, DestinoRemoto Destino, string Servidor, string Nombre, string Usuario, OrigenClave Clave);

/// <param name="NuevaClave">Vacío conserva la clave actual.</param>
public sealed record AccesoRemotoInput(
    TipoAccesoRemoto Tipo, DestinoRemoto Destino, string Servidor, string Nombre, string Usuario,
    string? NuevaClave = null)
{
    // Nunca incluir la clave en logs.
    public override string ToString() => $"{Tipo} {Destino}";
}

/// <summary>Cada frecuencia es vacío (no se ejecuta), minutos (<c>15</c>) o una hora diaria (<c>08:30</c>).</summary>
public sealed record ConfiguracionRemota(IReadOnlyList<AccesoRemoto> Accesos, IReadOnlyList<string> Frecuencias);

public sealed record ConfiguracionRemotaInput(
    IReadOnlyList<AccesoRemotoInput> Accesos, IReadOnlyList<string> Frecuencias);

/// <summary>Dato del paciente o de la orden (<c>elementosdefL</c>). El orden en la lista es el de pantalla.</summary>
/// <param name="Fijo">No se reordena ni se desactiva.</param>
public sealed record DatoSistema(
    int Numero, string Nombre, bool Fijo, bool Activo, bool Obligatorio, bool EnResultados = false,
    bool EnIngresos = false);

/// <summary>Fila de <c>correlativosL</c>. Todo menos <see cref="Valor"/> la identifica.</summary>
public sealed record Correlativo(string Tipo, int Dia, int Semana, int Mes, int Anio, string Elemento, long Valor);

/// <summary>Estación en red.</summary>
/// <param name="UltimoIngreso">Fecha <c>dd.MM.aaaa</c> del último ingreso, o vacío.</param>
public sealed record Estacion(
    string Codigo, string Descripcion, bool EsServidor, string Version, string UltimoIngreso,
    ConfiguracionEstacion Configuracion);

/// <summary>Columnas de <c>parametroslocL</c> que edita <c>Ventana_Configuracion</c>.</summary>
public sealed record ConfiguracionEstacion
{
    public string Dedicado { get; init; } = "";

    public int ImpresoraEtiquetas { get; init; }

    public string Puerto { get; init; } = "";

    public int Formato { get; init; }

    public int Ancho { get; init; }

    public int Margen { get; init; }

    public int Separacion { get; init; }

    public int IngresoUnico { get; init; }

    public int Ingreso { get; init; }
}

public sealed record ImagenPropia(long Id, string Tipo, string Descripcion);

/// <param name="Formatos">Formatos de informe que usan la imagen.</param>
/// <param name="Usuarios">Nombres de usuarios que la tienen como firma.</param>
public sealed record UsoImagen(IReadOnlyList<int> Formatos, IReadOnlyList<string> Usuarios)
{
    public bool EnUso => Formatos.Count > 0 || Usuarios.Count > 0;
}
