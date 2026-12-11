using AliquaLab.Presentation.Common.Dialogs;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Texto informativo sobre las reglas de Westgard, el CuSum y la clasificación 6 Sigma (reemplaza
/// <c>Ventana_Reglas</c>). No tiene datos ni lógica. El legacy dejaba el contenido en un recurso que no vino con el
/// código fuente; este texto describe lo que la estadística de AliquaLab realmente evalúa.
/// </summary>
public class ReglasDialog : DialogBase
{
    public const string WestgardText =
        "1/3s: un valor fuera de la media ± 3 desviaciones."
        + "\r\n2/2s: dos valores seguidos sobre +2 desviaciones o bajo -2 desviaciones."
        + "\r\nr/4s: un valor sobre +2 desviaciones justo después de uno bajo -2 desviaciones, o al revés."
        + "\r\n4/1s: el cuarto valor seguido sobre +1 desviación o bajo -1 desviación."
        + "\r\n10/x: el décimo valor seguido a un mismo lado de la media."
        + "\r\n4/1s y 10/x avisan solo en el cuarto y el décimo valor exactos, no en los siguientes.";

    public const string CusumText =
        "Acumula la desviación de los valores fuera de la banda ±1 desviación; un valor dentro de la banda no cambia la suma."
        + "\r\nLa suma se cierra (cusum final) cuando cambia de signo y se reinicia (control fuera) cuando su valor absoluto "
        + "supera 2,7 veces la desviación del proveedor.";

    public const string SigmaText =
        "Se clasifica el coeficiente de variación relativo (C. V. A. / C. V. B.):"
        + "\r\nmayor que 2: no conforme"
        + "\r\nde 1 a 2: alerta"
        + "\r\nde 0,25 a 1: aceptable"
        + "\r\nmenor que 0,25: Tonks"
        + "\r\nmenor que 0,12: Aspen"
        + "\r\nmenor que 0,04: 6 Sigma";

    public ReglasDialog()
    {
        SuspendLayout();
        Name = "ReglasDialog";
        Text = "Control de Calidad - Reglas";
        ClientSize = new Size(560, 440);

        AddSection("Reglas de Westgard", WestgardText, 12, 140);
        AddSection("Cusum", CusumText, 160, 80);
        AddSection("6 Sigma", SigmaText, 250, 130);

        var close = new Button { Name = "_closeButton", Text = "Cerrar", Bounds = new Rectangle(458, 400, 90, 27) };
        close.Click += (_, _) => Close();
        Controls.Add(close);
        AcceptButton = close;
        CancelButton = close;

        ResumeLayout(false);
        PerformLayout();
    }

    private void AddSection(string title, string text, int top, int height)
    {
        Controls.Add(new Label { Text = title, Bounds = new Rectangle(12, top + 3, 110, 20) });
        Controls.Add(new TextBox
        {
            Name = "_text" + title.Replace(" ", string.Empty),
            Bounds = new Rectangle(128, top, 420, height),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Text = text,
        });
    }
}
