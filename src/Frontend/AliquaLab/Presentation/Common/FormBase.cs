using AliquaLab.Application.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Presentation.Common;

/// <summary>
/// Base de los formularios: carga asíncrona al mostrarse, indicador de ocupado, cancelación al cerrar y traducción en
/// un solo lugar de las excepciones de Application a mensajes en español.
/// </summary>
public class FormBase : Form
{
    public const string UnexpectedErrorMessage =
        "No se pudo completar la operación. Revise la conexión con el servidor; los detalles quedaron en la bitácora.";

    private readonly CancellationTokenSource _closing = new();
    private readonly ILogger _logger;
    private ProgressBar? _busyIndicator;

    public FormBase()
        : this(NullLogger.Instance)
    {
    }

    protected FormBase(ILogger logger)
    {
        _logger = logger;
        ClosingToken = _closing.Token;
    }

    /// <summary>Hay una operación de <see cref="RunAsync"/> en curso.</summary>
    public bool IsBusy { get; private set; }

    /// <summary>Se cancela cuando el formulario se cierra o se desecha.</summary>
    protected CancellationToken ClosingToken { get; }

    /// <summary>Mensaje para el usuario que corresponde a una excepción.</summary>
    public static string DescribeError(Exception exception)
    {
        return exception switch
        {
            ValidationException { Errors.Count: > 0 } validation =>
                string.Join(Environment.NewLine, validation.Errors.Select(error => error.Message)),
            ValidationException or NotFoundException or ForbiddenAccessException or ConflictException =>
                exception.Message,
            _ => UnexpectedErrorMessage,
        };
    }

    /// <summary>
    /// Carga inicial de datos; corre una vez, cuando el formulario se muestra. Después de cada <c>await</c> hay que
    /// pasar o revisar el token antes de tocar controles: el usuario pudo cerrar la ventana.
    /// </summary>
    protected virtual Task LoadAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Ejecuta una operación mostrando el indicador de ocupado. Los errores se informan al usuario y no se propagan.
    /// Devuelve <c>false</c> si la operación falló, se canceló o no se ejecutó porque ya había otra en curso.
    /// </summary>
    protected async Task<bool> RunAsync(Func<CancellationToken, Task> operation)
    {
        if (IsBusy || ClosingToken.IsCancellationRequested)
        {
            return false;
        }

        SetBusy(true);

        try
        {
            await operation(ClosingToken);
            return !ClosingToken.IsCancellationRequested;
        }
        catch (Exception ex) when (ClosingToken.IsCancellationRequested)
        {
            // La ventana ya se cerró: no hay a quién avisar.
            if (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Falló una operación de {Form} después de cerrarse.", GetType().Name);
            }

            return false;
        }
        catch (Exception ex)
        {
            var message = DescribeError(ex);

            if (message == UnexpectedErrorMessage)
            {
                _logger.LogError(ex, "Falló una operación de {Form}.", GetType().Name);
            }

            SetBusy(false);
            ShowError(message);
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Permite a cada formulario deshabilitar sus controles mientras está ocupado.</summary>
    protected virtual void OnBusyChanged(bool busy)
    {
    }

    protected virtual void ShowError(string message)
    {
        MessageBox.Show(this, message, "AliquaLab", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await RunAsync(LoadAsync);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        // Aquí y no en FormClosing: un cierre todavía se puede anular.
        _closing.Cancel();
        base.OnFormClosed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // No se desecha la fuente: una operación en curso aún puede usar el token.
            _closing.Cancel();
        }

        base.Dispose(disposing);
    }

    private void SetBusy(bool busy)
    {
        if (IsBusy == busy)
        {
            return;
        }

        IsBusy = busy;

        if (IsDisposed)
        {
            return;
        }

        UseWaitCursor = busy;

        if (busy && _busyIndicator is null)
        {
            // Superpuesto en el borde inferior para no mover el contenido del formulario.
            _busyIndicator = new ProgressBar
            {
                Name = "_busyIndicator",
                Style = ProgressBarStyle.Marquee,
                Bounds = new Rectangle(0, ClientSize.Height - 4, ClientSize.Width, 4),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            Controls.Add(_busyIndicator);
        }

        if (_busyIndicator is not null)
        {
            _busyIndicator.Visible = busy;
            _busyIndicator.BringToFront();
        }

        OnBusyChanged(busy);
    }
}
