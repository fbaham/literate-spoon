using System.Globalization;
using AliquaLab.Domain.Common;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Domain.Services;

/// <summary>Qué valores de una fecha se usan cuando se agrupa por día (<c>RBTd</c>, <c>RBPd</c>, <c>RBUd</c>, <c>RBXd</c>).</summary>
public enum AgrupacionDiaria
{
    /// <summary>Todas las mediciones.</summary>
    Todas,

    /// <summary>La primera del día.</summary>
    Primera,

    /// <summary>La última del día.</summary>
    Ultima,

    /// <summary>El promedio del día (con un decimal).</summary>
    Promedio,
}

/// <summary>Con qué media y desviación se evalúan las reglas (<c>RBP</c>, <c>RBF</c>, <c>RBM</c>).</summary>
public enum ReferenciaEstadistica
{
    /// <summary>La del proveedor del control.</summary>
    Proveedor,

    /// <summary>La del límite fijo del laboratorio.</summary>
    Limite,

    /// <summary>La calculada con las mediciones del período.</summary>
    Medidas,
}

/// <summary>Estado del error total calculado contra el máximo aceptado.</summary>
public enum EstadoErrorTotal
{
    /// <summary>Falta el error máximo, el sesgo o el coeficiente analítico.</summary>
    NoDisponible,

    /// <summary>Excede el máximo (naranjo en el legacy).</summary>
    Excede,

    /// <summary>Igual al máximo (amarillo).</summary>
    Igual,

    /// <summary>Menor que el máximo (verde).</summary>
    Dentro,
}

/// <summary>Media, desviación y límites de ±1, ±2 y ±3 desviaciones, tal como se muestran (texto con punto decimal).</summary>
public sealed record LimitesReferencia(
    string Media,
    string Desviacion,
    string Superior1,
    string Inferior1,
    string Superior2,
    string Inferior2,
    string Superior3,
    string Inferior3);

/// <summary>Fila de la estadística: una medición o un resumen del día.</summary>
/// <param name="Numero">Posición desde 1.</param>
/// <param name="Linea">Número de línea de la medición mostrada; "0" en el promedio de varias.</param>
/// <param name="Westgard">"normal" o "excede " seguido de las reglas rotas, cada una con un espacio al final.</param>
/// <param name="CuSum">Vacío o un texto como <c>(1.250) cusum inicial</c>.</param>
public sealed record FilaControl(
    int Numero, int Fecha, string Valor, string Obs, string Linea, string Westgard, string CuSum);

/// <summary>Datos que alimentan la estadística de un examen y un lote.</summary>
public sealed record EstadisticaControlInput
{
    /// <summary>Mediciones habilitadas del período, por fecha y línea.</summary>
    public IReadOnlyList<MedicionControl> Mediciones { get; init; } = [];

    public AgrupacionDiaria Agrupacion { get; init; } = AgrupacionDiaria.Todas;

    public ReferenciaEstadistica Referencia { get; init; } = ReferenciaEstadistica.Proveedor;

    public PreferenciaControl Preferencia { get; init; } = PreferenciaControl.Default;

    /// <summary><c>controlesdefL.media</c> (proveedor).</summary>
    public string? MediaProveedor { get; init; }

    /// <summary><c>controlesdefL.desviacion</c> (proveedor).</summary>
    public string? DesviacionProveedor { get; init; }

    /// <summary>Media del límite fijo elegido; nula si no hay.</summary>
    public string? MediaLimite { get; init; }

    /// <summary>Desviación del límite fijo elegido; nula si no hay.</summary>
    public string? DesviacionLimite { get; init; }

    /// <summary>Variación aceptada (<c>controlesrefL</c> tipo <c>R</c>) del examen.</summary>
    public ReferenciaVariacion? Variacion { get; init; }

    /// <summary>Sesgo aceptado vigente a la fecha de inicio.</summary>
    public string? Sesgo { get; init; }
}

/// <summary>Resultado de la estadística de control.</summary>
public sealed record EstadisticaControl
{
    /// <summary>Cantidad de filas (con agrupación por día, de días).</summary>
    public int N { get; init; }

    public LimitesReferencia Proveedor { get; init; } = null!;

    public LimitesReferencia Limite { get; init; } = null!;

    /// <summary>Nula si no hay mediciones.</summary>
    public LimitesReferencia? Medidas { get; init; }

    /// <summary>Coeficiente de variación analítico (%), con 3 decimales; nulo si la media de la referencia es 0.</summary>
    public string? CvAnalitico { get; init; }

    /// <summary>Coeficiente de variación biológico (%), con 3 decimales; nulo si no hay rango.</summary>
    public string? CvBiologico { get; init; }

    /// <summary><c>CVA / CVB</c> con 3 decimales; nulo si no hay CVB.</summary>
    public string? CvRelativo { get; init; }

    /// <summary>Clasificación del CV relativo; vacío si no hay o si es exactamente 0.25 (ver <see cref="ControlCalidadEstadistica.ClasificarRelativo"/>).</summary>
    public string Sigma { get; init; } = string.Empty;

    /// <summary><c>controlesrefL.cvamax</c> tal como está guardado.</summary>
    public string CvAnaliticoMaximo { get; init; } = string.Empty;

    /// <summary>Sesgo aceptado tal como está guardado.</summary>
    public string SesgoAceptado { get; init; } = string.Empty;

    /// <summary><c>controlesrefL.errormax</c> tal como está guardado.</summary>
    public string ErrorTotalMaximo { get; init; } = string.Empty;

    /// <summary><c>CVA * 1.65 + sesgo</c> con 2 decimales; nulo si falta alguno.</summary>
    public string? ErrorTotal { get; init; }

    public EstadoErrorTotal EstadoErrorTotal { get; init; }

    public IReadOnlyList<FilaControl> Filas { get; init; } = [];
}

/// <summary>Resultado de buscar el último día de un límite.</summary>
/// <param name="Termino">Fecha <c>AAAAMMDD</c> del último día.</param>
/// <param name="Insuficiente">Había menos días con resultados que muestras pedidas.</param>
public sealed record TerminoLimite(int Termino, bool Insuficiente);

/// <summary>Valores calculados para un límite nuevo (<c>Ventana_Limites</c>).</summary>
public sealed record LimiteCalculado(string Media, string Desviacion, string Superior, string Inferior, int Muestras);

/// <summary>Partes del nombre de un límite (<c>N05-ABC(01.02.2026-28.02.2026)</c>).</summary>
public sealed record NombreLimiteInfo(string Muestras, string Desde, string Hasta);

/// <summary>
/// Reglas estadísticas del control de calidad (Westgard, CuSum, límites, coeficientes de variación y error total) de
/// <c>Menu44_ControldeCalidad</c> y <c>Ventana_Limites</c>, portadas tal como están en el legacy, incluidos sus
/// redondeos: los límites se calculan sobre la media y la desviación ya redondeadas a la preferencia de decimales, y
/// las reglas comparan contra esos límites redondeados. Son funciones puras sobre texto, sin acceso a datos.
/// </summary>
public static class ControlCalidadEstadistica
{
    /// <summary>
    /// <c>Conversion.Val</c>: lee el número que hay al inicio del texto (signo, dígitos, un punto y exponente), ignorando
    /// espacios y tabulaciones, y se detiene en el primer carácter que no reconoce; si no hay número, 0. La coma no es
    /// decimal ("1,5" da 1).
    /// </summary>
    public static double Val(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        var buffer = new List<char>(text.Length);
        foreach (char c in text)
        {
            if (c is not (' ' or '\t' or '\n' or '\r'))
            {
                buffer.Add(c);
            }
        }

        int i = 0;
        var number = new System.Text.StringBuilder();

        if (i < buffer.Count && buffer[i] is '+' or '-')
        {
            number.Append(buffer[i]);
            i++;
        }

        bool digits = false;
        while (i < buffer.Count && LegacyText.IsAsciiDigit(buffer[i]))
        {
            number.Append(buffer[i]);
            digits = true;
            i++;
        }

        if (i < buffer.Count && buffer[i] == '.')
        {
            number.Append('.');
            i++;
            while (i < buffer.Count && LegacyText.IsAsciiDigit(buffer[i]))
            {
                number.Append(buffer[i]);
                digits = true;
                i++;
            }
        }

        if (!digits)
        {
            return 0;
        }

        if (i < buffer.Count && buffer[i] is 'e' or 'E' or 'd' or 'D')
        {
            var exponent = new System.Text.StringBuilder("E");
            int j = i + 1;
            if (j < buffer.Count && buffer[j] is '+' or '-')
            {
                exponent.Append(buffer[j]);
                j++;
            }

            int start = exponent.Length;
            while (j < buffer.Count && LegacyText.IsAsciiDigit(buffer[j]))
            {
                exponent.Append(buffer[j]);
                j++;
            }

            if (exponent.Length > start)
            {
                number.Append(exponent);
            }
        }

        return double.TryParse(
            number.ToString(),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double value) && double.IsFinite(value)
                ? value
                : 0;
    }

    /// <summary>
    /// <c>Class4.PuntoDe(Strings.Format(value, "####.00"))</c> (o <c>"####.000"</c>): redondea con el mismo criterio que
    /// el legacy (a 15 cifras significativas y la mitad se aleja del cero), sin separador de miles, con punto decimal
    /// y un cero delante si empieza con punto. Un resultado que redondea a cero no lleva signo.
    /// </summary>
    public static string Format(double value, int decimals)
    {
        string pattern = decimals switch
        {
            2 => "####.00",
            3 => "####.000",
            _ => throw new ArgumentOutOfRangeException(nameof(decimals), "Los decimales deben ser 2 o 3."),
        };

        string text = value.ToString(pattern, CultureInfo.InvariantCulture);

        if (text.Length > 0 && text[0] == '-' && text.All(c => c is '-' or '.' or '0'))
        {
            text = text[1..];
        }

        return DecimalLegacy.NormalizeDecimalPoint(text);
    }

    /// <summary>
    /// <c>Desviacion2P</c>: desviación de dos valores (la mitad de su diferencia, dividida otra vez por 2), con los
    /// decimales indicados.
    /// </summary>
    public static string Desviacion2P(string? first, string? second, int decimals)
    {
        double a = Val(first);
        double b = Val(second);
        double mean = (a + b) / 2.0;
        double deviation = Math.Sqrt((Math.Pow(a - mean, 2.0) + Math.Pow(b - mean, 2.0)) / 2.0) / 2.0;

        return Format(deviation, decimals);
    }

    /// <summary>
    /// Límites (±1, ±2, ±3 desviaciones) a partir de la media y la desviación ya redondeadas. Cada límite se
    /// vuelve a redondear.
    /// </summary>
    public static LimitesReferencia BuildLimits(string media, string desviacion, int decimals)
    {
        double mean = Val(media);
        double deviation = Val(desviacion);

        return new LimitesReferencia(
            media,
            desviacion,
            Format(mean + deviation, decimals),
            Format(mean - deviation, decimals),
            Format(mean + 2.0 * deviation, decimals),
            Format(mean - 2.0 * deviation, decimals),
            Format(mean + 3.0 * deviation, decimals),
            Format(mean - 3.0 * deviation, decimals));
    }

    /// <summary>
    /// Clasificación del coeficiente de variación relativo. Se evalúan los umbrales en orden y gana el último que
    /// cumple, de modo que el resultado es: mayor que 2 "no conforme"; hasta 2 "alerta"; hasta 1 "aceptable"; menor
    /// que 0.25 "Tonks"; menor que 0.12 "Aspen"; menor que 0.04 "6 Sigma". Con exactamente 0.25 ningún umbral cumple y
    /// queda vacío (defecto del legacy que se conserva).
    /// </summary>
    public static string ClasificarRelativo(double relativo)
    {
        string result = string.Empty;

        if (relativo > 2.0)
        {
            result = "no conforme";
        }

        if (relativo > 1.0 && relativo <= 2.0)
        {
            result = "alerta";
        }

        if (relativo > 0.25 && relativo <= 1.0)
        {
            result = "aceptable";
        }

        if (relativo < 0.25)
        {
            result = "Tonks";
        }

        if (relativo < 0.12)
        {
            result = "Aspen";
        }

        if (relativo < 0.04)
        {
            result = "6 Sigma";
        }

        return result;
    }

    /// <summary>
    /// Calcula la estadística completa: límites de las tres referencias, coeficientes de variación, error total y, por
    /// fila, las reglas de Westgard y el CuSum.
    /// </summary>
    public static EstadisticaControl Analyze(EstadisticaControlInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        int decimals = input.Preferencia.Decimales;

        string providerMean = Format(Val(input.MediaProveedor), decimals);
        string providerDeviation = Format(Val(input.DesviacionProveedor), decimals);
        var provider = BuildLimits(providerMean, providerDeviation, decimals);
        var fixedLimits = BuildLimits(input.MediaLimite ?? string.Empty, input.DesviacionLimite ?? string.Empty, decimals);

        // El legacy toma el coeficiente biológico y el máximo aunque no haya mediciones, pero solo muestra la estadística
        // si las hay; sin mediciones aquí también queda vacía.
        var rows = BuildRows(input.Mediciones, input.Agrupacion);

        if (rows.Count == 0)
        {
            return new EstadisticaControl
            {
                N = 0,
                Proveedor = provider,
                Limite = fixedLimits,
                Medidas = null,
                CvAnaliticoMaximo = input.Variacion?.CvaMax ?? string.Empty,
                ErrorTotalMaximo = input.Variacion?.ErrorMax ?? string.Empty,
                SesgoAceptado = input.Sesgo ?? string.Empty,
            };
        }

        double sum = 0.0;
        foreach (var row in rows)
        {
            sum += Val(row.Valor);
        }

        double mean = sum / rows.Count;
        double squares = 0.0;
        foreach (var row in rows)
        {
            squares += Math.Pow(Val(row.Valor) - mean, 2.0);
        }

        string measuredMean = Format(mean, decimals);
        string measuredDeviation = Format(Math.Sqrt(squares / rows.Count), decimals);
        var measured = BuildLimits(measuredMean, measuredDeviation, decimals);

        var chosen = input.Referencia switch
        {
            ReferenciaEstadistica.Proveedor => provider,
            ReferenciaEstadistica.Limite => fixedLimits,
            _ => measured,
        };

        double chosenMean = Val(chosen.Media);
        double chosenDeviation = Val(chosen.Desviacion);

        string? cva = chosenMean != 0.0 ? Format3(chosenDeviation / chosenMean * 100.0) : null;
        string? cvb = null;

        if (input.Variacion is { } variation
            && LegacyText.TryParseNumeric(variation.CvbMin, out _)
            && LegacyText.TryParseNumeric(variation.CvbMax, out _))
        {
            double middle = (Val(variation.CvbMin) + Val(variation.CvbMax)) / 2.0;
            double biologicalDeviation = Val(Desviacion2P(variation.CvbMin, variation.CvbMax, decimals));

            if (middle > 0.0)
            {
                cvb = Format3(biologicalDeviation / middle * 100.0);
            }
        }

        string? totalError = null;
        string sesgo = input.Sesgo ?? string.Empty;

        if (cva is not null && LegacyText.TryParseNumeric(cva, out _) && LegacyText.TryParseNumeric(sesgo, out _))
        {
            totalError = Format(Val(cva) * 1.65 + Val(sesgo), 2);
        }

        string maxError = input.Variacion?.ErrorMax ?? string.Empty;
        var errorState = EstadoErrorTotal.NoDisponible;

        if (LegacyText.TryParseNumeric(maxError, out _) && totalError is not null)
        {
            double calculated = Val(totalError);
            double accepted = Val(maxError);
            errorState = calculated > accepted
                ? EstadoErrorTotal.Excede
                : calculated == accepted ? EstadoErrorTotal.Igual : EstadoErrorTotal.Dentro;
        }

        string? relative = null;
        string sigma = string.Empty;

        if (!string.IsNullOrEmpty(cvb) && Val(cvb) != 0.0)
        {
            relative = Format3(Val(cva) / Val(cvb));
            sigma = ClasificarRelativo(Val(relative));
        }

        var evaluated = Evaluate(rows, chosen, provider);

        return new EstadisticaControl
        {
            N = rows.Count,
            Proveedor = provider,
            Limite = fixedLimits,
            Medidas = measured,
            CvAnalitico = cva,
            CvBiologico = cvb,
            CvRelativo = relative,
            Sigma = sigma,
            CvAnaliticoMaximo = input.Variacion?.CvaMax ?? string.Empty,
            SesgoAceptado = sesgo,
            ErrorTotalMaximo = maxError,
            ErrorTotal = totalError,
            EstadoErrorTotal = errorState,
            Filas = evaluated,
        };
    }

    /// <summary>
    /// Mediciones que se muestran según la agrupación. Con "todas", una fila por medición. Con las demás, una por día:
    /// el valor es el de la primera medición del día, o el de la última, o el promedio con un decimal (un día con una
    /// sola medición conserva su valor tal cual). El comentario es el de la última medición del día. El promedio
    /// divide por todas las mediciones del día aunque alguna no sea numérica (cuenta como 0).
    /// </summary>
    public static IReadOnlyList<FilaControl> BuildRows(IReadOnlyList<MedicionControl> measurements, AgrupacionDiaria grouping)
    {
        ArgumentNullException.ThrowIfNull(measurements);

        if (measurements.Count == 0)
        {
            return [];
        }

        var rows = new List<FilaControl>();

        if (grouping == AgrupacionDiaria.Todas)
        {
            foreach (var m in measurements)
            {
                rows.Add(new FilaControl(
                    rows.Count + 1, m.Fecha, m.Valor, m.Obs, m.Linea.ToString(CultureInfo.InvariantCulture), string.Empty, string.Empty));
            }

            return rows;
        }

        int count = 0;
        double sum = 0.0;
        int? previous = null;
        string firstValue = string.Empty;
        string firstLine = string.Empty;

        // El legacy recorre una posición de más (un centinela) para emitir el último día.
        for (int i = 0; i <= measurements.Count; i++)
        {
            int? current = i < measurements.Count ? measurements[i].Fecha : null;

            if (current != previous && previous is not null)
            {
                var last = measurements[i - 1];
                string value = firstValue;
                string line = firstLine;

                if (grouping == AgrupacionDiaria.Ultima && count > 1)
                {
                    value = last.Valor;
                    line = last.Linea.ToString(CultureInfo.InvariantCulture);
                }

                if (grouping == AgrupacionDiaria.Promedio && count > 1)
                {
                    value = DecimalLegacy.NormalizeDecimalPoint((sum / count).ToString("####0.0", CultureInfo.InvariantCulture));
                    line = "0";
                }

                rows.Add(new FilaControl(rows.Count + 1, previous.Value, value, last.Obs, line, string.Empty, string.Empty));
                sum = 0.0;
                count = 0;
            }

            if (i < measurements.Count && LegacyText.TryParseNumeric(measurements[i].Valor, out _))
            {
                sum += Val(measurements[i].Valor);
            }

            count++;
            previous = current;

            if (count == 1 && i < measurements.Count)
            {
                firstValue = measurements[i].Valor;
                firstLine = measurements[i].Linea.ToString(CultureInfo.InvariantCulture);
            }
        }

        return rows;
    }

    /// <summary>
    /// Reglas de Westgard y CuSum sobre las filas, contra los límites de la referencia elegida. Reglas (cada una agrega su
    /// nombre y un espacio al texto): <c>1/3s</c> un valor fuera de ±3s; <c>2/2s+</c> y <c>2/2s-</c> dos seguidos sobre
    /// +2s o bajo −2s; <c>r/4s+</c> y <c>r/4s-</c> un valor sobre +2s justo después de uno bajo −2s, y al revés (el nombre
    /// lleva el signo del valor actual); <c>4/1s+</c> y <c>4/1s-</c> exactamente el cuarto seguido sobre +1s o bajo −1s
    /// (no se repite en el quinto); <c>10/x+</c> y <c>10/x-</c> exactamente el décimo seguido sobre o bajo la media (un
    /// valor igual a la media corta la racha). El CuSum acumula la desviación respecto de ±1s de los valores fuera de
    /// esa banda; un valor dentro no lo cambia. Se cierra ("cusum final") cuando la suma cambia de signo y se reinicia
    /// ("control fuera") cuando supera 2.7 veces la desviación <b>del proveedor</b> (no la de la referencia elegida).
    /// </summary>
    private static List<FilaControl> Evaluate(
        IReadOnlyList<FilaControl> rows, LimitesReferencia reference, LimitesReferencia provider)
    {
        double inf1 = Val(reference.Inferior1);
        double sup1 = Val(reference.Superior1);
        double inf2 = Val(reference.Inferior2);
        double sup2 = Val(reference.Superior2);
        double inf3 = Val(reference.Inferior3);
        double sup3 = Val(reference.Superior3);
        double mean = Val(reference.Media);
        double cusumLimit = Val(provider.Desviacion) * 2.7;

        // Las variables conservan los nombres de rol del legacy: último índice (base 1) en que se dio la condición y
        // largo de la racha.
        int upper2Last = 0;
        int lower2Last = 0;
        int upperOutlier = 0;
        int lowerOutlier = 0;
        int upper1Last = 0;
        int lower1Last = 0;
        int upperMeanLast = 0;
        int lowerMeanLast = 0;
        int upper1Run = 0;
        int lower1Run = 0;
        int upperMeanRun = 0;
        int lowerMeanRun = 0;
        double cusum = 0.0;
        double deviationOutside = 0.0;
        var result = new List<FilaControl>(rows.Count);

        for (int n = 1; n <= rows.Count; n++)
        {
            double v = Val(rows[n - 1].Valor);
            string rules = string.Empty;

            if (v > sup3 || v < inf3)
            {
                rules = "1/3s ";
            }

            if (v > sup2)
            {
                if (upper2Last > 0 && upper2Last == n - 1)
                {
                    rules += "2/2s+ ";
                }

                upper2Last = n;
            }

            if (v < inf2)
            {
                if (lower2Last > 0 && lower2Last == n - 1)
                {
                    rules += "2/2s- ";
                }

                lower2Last = n;
            }

            if (v > sup2 || v < inf2)
            {
                if (v > sup2)
                {
                    if (lowerOutlier > 0 && lowerOutlier == n - 1)
                    {
                        rules += "r/4s+ ";
                    }

                    upperOutlier = n;
                }

                if (v < inf2)
                {
                    if (upperOutlier > 0 && upperOutlier == n - 1)
                    {
                        rules += "r/4s- ";
                    }

                    lowerOutlier = n;
                }
            }

            if (v > sup1)
            {
                if (upper1Last == n - 1)
                {
                    upper1Run++;
                    if (upper1Run == 4)
                    {
                        rules += "4/1s+ ";
                    }
                }
                else
                {
                    upper1Run = 1;
                }

                upper1Last = n;
            }

            if (v < inf1)
            {
                if (lower1Last == n - 1)
                {
                    lower1Run++;
                    if (lower1Run == 4)
                    {
                        rules += "4/1s- ";
                    }
                }
                else
                {
                    lower1Run = 1;
                }

                lower1Last = n;
            }

            if (v > mean)
            {
                if (upperMeanLast == n - 1)
                {
                    upperMeanRun++;
                    if (upperMeanRun == 10)
                    {
                        rules += "10/x+ ";
                    }
                }
                else
                {
                    upperMeanRun = 1;
                }

                upperMeanLast = n;
            }

            if (v < mean)
            {
                if (lowerMeanLast == n - 1)
                {
                    lowerMeanRun++;
                    if (lowerMeanRun == 10)
                    {
                        rules += "10/x- ";
                    }
                }
                else
                {
                    lowerMeanRun = 1;
                }

                lowerMeanLast = n;
            }

            string cusumText = string.Empty;

            if (v < inf1 || v > sup1)
            {
                if (v < inf1)
                {
                    deviationOutside = v - inf1;
                }

                if (v > sup1)
                {
                    deviationOutside = v - sup1;
                }

                if (cusum == 0.0)
                {
                    cusum = deviationOutside;
                    cusumText = "(" + Format(cusum, 3) + ") cusum inicial";
                }
                else if ((cusum < 0.0 && cusum + deviationOutside > 0.0) || (cusum > 0.0 && cusum + deviationOutside < 0.0))
                {
                    cusumText = "(" + Format(cusum + deviationOutside, 3) + ") cusum final";
                    cusum = 0.0;
                }
                else
                {
                    cusum += deviationOutside;
                    if (Math.Abs(cusum) > cusumLimit)
                    {
                        cusumText = "(" + Format(cusum, 3) + ") control fuera";
                        cusum = 0.0;
                    }
                }
            }

            result.Add(rows[n - 1] with
            {
                Westgard = rules.Length == 0 ? "normal" : "excede " + rules,
                CuSum = cusumText,
            });
        }

        return result;
    }

    private static string Format3(double value)
    {
        return Format(value, 3);
    }

    /// <summary>
    /// Último día de un límite nuevo (<c>BTermino</c>): la fecha del día número <paramref name="samples"/> contando
    /// desde <paramref name="start"/> (inclusive) entre los días con mediciones habilitadas. Si <paramref name="start"/>
    /// no es uno de esos días, o hay menos días que muestras, el término es el mismo inicio. <paramref name="days"/>
    /// debe venir sin repetir y ordenado.
    /// </summary>
    public static TerminoLimite FindEndDate(IReadOnlyList<int> days, int start, int samples)
    {
        ArgumentNullException.ThrowIfNull(days);

        int counter = 0;
        int end = start;

        foreach (int day in days)
        {
            if (day == start)
            {
                counter = 1;
            }

            if (counter > 0)
            {
                if (counter == samples)
                {
                    end = day;
                    break;
                }

                counter++;
            }
        }

        return new TerminoLimite(end, end == start && samples > 1);
    }

    /// <summary>
    /// Nombre de un límite: <c>N{muestras de 2 cifras}-{sigla}({dd.MM.aaaa}-{dd.MM.aaaa})</c>. Sin muestras numéricas
    /// usa <c>00</c>.
    /// </summary>
    public static string NombreLimite(string? muestras, string? sigla, DateOnly desde, DateOnly hasta)
    {
        string count = LegacyText.TryParseNumeric(muestras, out _) ? muestras!.Trim() : "00";

        return "N" + count + "-" + sigla + "(" + desde.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + "-"
            + hasta.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ")";
    }

    /// <summary>
    /// Recupera las muestras y las fechas del nombre de un límite como lo hace el legacy: el texto entre la <c>N</c> y
    /// el último <c>-</c> anterior al primer <c>(</c>, y las dos fechas de 10 caracteres que siguen al paréntesis.
    /// Nulo si el nombre no trae fechas.
    /// </summary>
    public static NombreLimiteInfo? ParseNombreLimite(string? name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        string samples = string.Empty;

        for (int position = 2; position <= name.Length; position++)
        {
            string character = LegacyText.Mid(name, position, 1);

            if (character == "-")
            {
                samples = LegacyText.Mid(name, 2, position - 2);
            }

            if (character == "(")
            {
                return new NombreLimiteInfo(
                    samples, LegacyText.Mid(name, position + 1, 10), LegacyText.Mid(name, position + 12, 10));
            }
        }

        return null;
    }

    /// <summary>
    /// Límite nuevo a partir de los valores del período (<c>BCalcular</c>): media y desviación poblacional (se divide por
    /// N, no por N−1); superior e inferior son la media más y menos <paramref name="sigmas"/> desviaciones sin redondear.
    /// Sin valores no hay nada que calcular.
    /// </summary>
    public static LimiteCalculado? CalculateLimits(IReadOnlyList<string> values, int sigmas, int decimals)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count == 0)
        {
            return null;
        }

        (double mean, double deviation) = MeanAndDeviation(values);

        return new LimiteCalculado(
            Format(mean, decimals),
            Format(deviation, decimals),
            Format(mean + deviation * sigmas, decimals),
            Format(mean - deviation * sigmas, decimals),
            values.Count);
    }

    /// <summary>Media y desviación de los valores del período (<c>BCalcularM</c>), sin límites.</summary>
    public static LimiteCalculado? CalculateMeanAndDeviation(IReadOnlyList<string> values, int decimals)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count == 0)
        {
            return null;
        }

        (double mean, double deviation) = MeanAndDeviation(values);

        return new LimiteCalculado(
            Format(mean, decimals), Format(deviation, decimals), string.Empty, string.Empty, values.Count);
    }

    /// <summary>
    /// Límites a partir de una media y una desviación escritas (<c>BCalcularR</c>): media ± <paramref name="sigmas"/>
    /// desviaciones, sobre los números tal como se escribieron. Nulo si alguna no es numérica.
    /// </summary>
    public static (string Superior, string Inferior)? LimitsFromMeanAndDeviation(
        string? media, string? desviacion, int sigmas, int decimals)
    {
        if (!LegacyText.TryParseNumeric(media, out _) || !LegacyText.TryParseNumeric(desviacion, out _))
        {
            return null;
        }

        double mean = Val(media);
        double deviation = Val(desviacion);

        return (Format(mean + sigmas * deviation, decimals), Format(mean - sigmas * deviation, decimals));
    }

    private static (double Mean, double Deviation) MeanAndDeviation(IReadOnlyList<string> values)
    {
        double sum = 0.0;
        foreach (string value in values)
        {
            sum += Val(value);
        }

        double mean = sum / values.Count;
        double squares = 0.0;
        foreach (string value in values)
        {
            squares += Math.Pow(Val(value) - mean, 2.0);
        }

        return (mean, Math.Sqrt(squares / values.Count));
    }

    /// <summary>
    /// Nombre ordinal de la instancia de un equipo en <c>Ventana_NumerosdeControles.InstanciaDe</c>: 2 "Segunda" hasta 16
    /// "Décimo Sexta"; la primera y cualquier otro número no tienen nombre (vacío).
    /// </summary>
    public static string NombreInstancia(int instancia)
    {
        return instancia switch
        {
            2 => "Segunda",
            3 => "Tercera",
            4 => "Cuarta",
            5 => "Quinta",
            6 => "Sexta",
            7 => "Séptima",
            8 => "Octava",
            9 => "Novena",
            10 => "Décima",
            11 => "Décimo Primera",
            12 => "Décimo Segunda",
            13 => "Décimo Tercera",
            14 => "Décimo Cuarta",
            15 => "Décimo Quinta",
            16 => "Décimo Sexta",
            _ => string.Empty,
        };
    }

    /// <summary>
    /// Prefijo del código de barras del nivel de un lote (<c>Ventana_Perfiles.CBLoteE_TextChanged</c>): Normal 01,
    /// Patológico y Patológico Bajo 02, Patológico Alto 03; otro nivel no cambia el prefijo (nulo).
    /// </summary>
    public static string? PrefijoCodigoBarra(string? nivel)
    {
        return nivel switch
        {
            "Normal" => "01",
            "Patológico" => "02",
            "Patológico Bajo" => "02",
            "Patológico Alto" => "03",
            _ => null,
        };
    }
}
