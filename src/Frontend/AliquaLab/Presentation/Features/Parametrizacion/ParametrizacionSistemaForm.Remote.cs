using AliquaLab.Application.Features.Parametrizacion.Dtos;

namespace AliquaLab.Presentation.Features.Parametrizacion;

// Accesos a las bases web y servidores FTP. Las claves nunca se muestran.
public partial class ParametrizacionSistemaForm
{
    public const string KeyHint =
        "Deje \"Nueva clave\" en blanco para no cambiarla. Atención: vaciar el servidor y el usuario borra la clave guardada. " +
        "Las claves nuevas quedan protegidas solo en este equipo.\n" +
        "Frecuencias: en blanco (no se ejecuta), minutos (15) o una hora diaria (08:30).";

    private const int ServerColumn = 1;
    private const int DatabaseColumn = 2;
    private const int UserColumn = 3;
    private const int NewKeyColumn = 4;

    private static readonly string[] FrequencyTitles =
    [
        "Incorporar desde web", "Subir resultados a web", "Actualizar desde/hacia web", "Enviar rechazos a web",
    ];

    private readonly DataGridView _remoteGrid = CreateGrid("_remoteGrid");
    private readonly TextBox[] _frequencyBoxes = Enumerable.Range(0, FrequencyTitles.Length)
        .Select(i => new TextBox { Name = $"_frequency{i}", MaxLength = 5, Width = 70 })
        .ToArray();

    private static string Describe(AccesoRemoto access)
    {
        var type = access.Tipo == TipoAccesoRemoto.BaseDatos ? "Base de datos" : "FTP";
        var target = access.Destino switch
        {
            DestinoRemoto.Principal => "principal",
            DestinoRemoto.Secundario => "alternativo",
            _ => "común",
        };

        return $"{type} {target}";
    }

    private static string Describe(OrigenClave key)
    {
        return key switch
        {
            OrigenClave.Protegida => "Protegida (este equipo)",
            OrigenClave.ColumnaLegacy => "En la base (Neolab)",
            _ => "Sin clave",
        };
    }

    private static string Cell(DataGridViewRow row, int column)
    {
        return row.Cells[column].Value?.ToString()?.Trim() ?? string.Empty;
    }

    private TabPage CreateRemotePage()
    {
        AddColumn(_remoteGrid, "Acceso", 110);
        AddColumn(_remoteGrid, "Servidor", 110, readOnly: false);
        AddColumn(_remoteGrid, "Base de datos / subdominio", 110, readOnly: false);
        AddColumn(_remoteGrid, "Usuario", 80, readOnly: false);
        AddColumn(_remoteGrid, "Nueva clave", 70, readOnly: false);
        AddColumn(_remoteGrid, "Clave actual", 100);

        _remoteGrid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex == NewKeyColumn && e.Value is string { Length: > 0 } value)
            {
                e.Value = new string('●', value.Length);
                e.FormattingApplied = true;
            }
        };
        _remoteGrid.EditingControlShowing += (_, e) =>
        {
            if (e.Control is TextBox box)
            {
                box.UseSystemPasswordChar = _remoteGrid.CurrentCell?.ColumnIndex == NewKeyColumn;
            }
        };

        var frequencies = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 124, ColumnCount = 2 };
        frequencies.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        frequencies.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (var i = 0; i < FrequencyTitles.Length; i++)
        {
            frequencies.Controls.Add(new Label { Text = FrequencyTitles[i], AutoSize = true, Margin = new Padding(3, 7, 3, 3) });
            frequencies.Controls.Add(_frequencyBoxes[i]);
        }

        var hint = new Label { Name = "_keyHintLabel", Text = KeyHint, Dock = DockStyle.Bottom, Height = 52 };
        var content = new Panel();
        _remoteGrid.Dock = DockStyle.Fill;
        content.Controls.AddRange([_remoteGrid, hint, frequencies]);

        return CreatePage(
            "Accesos remotos", content,
            CreateAction("_saveRemoteButton", "Guardar accesos", 130, SaveRemoteAsync));
    }

    private async Task LoadRemoteAsync(CancellationToken cancellationToken)
    {
        var settings = await _parameters.GetRemoteSettingsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _remoteGrid.Rows.Clear();

        foreach (var access in settings.Accesos)
        {
            var index = _remoteGrid.Rows.Add(
                Describe(access), access.Servidor, access.Nombre, access.Usuario, string.Empty, Describe(access.Clave));
            _remoteGrid.Rows[index].Tag = access;
        }

        for (var i = 0; i < _frequencyBoxes.Length; i++)
        {
            _frequencyBoxes[i].Text = i < settings.Frecuencias.Count ? settings.Frecuencias[i] : string.Empty;
        }
    }

    private async Task SaveRemoteAsync()
    {
        if (!_remoteGrid.EndEdit())
        {
            return;
        }

        // Solo se envían los accesos modificados: los demás no se tocan, ni sus claves.
        var changed = new List<AccesoRemotoInput>();
        var emptied = new List<string>();

        foreach (DataGridViewRow row in _remoteGrid.Rows)
        {
            var current = (AccesoRemoto)row.Tag!;
            var server = Cell(row, ServerColumn);
            var database = Cell(row, DatabaseColumn);
            var user = Cell(row, UserColumn);
            // La clave se toma tal cual: los espacios pueden ser parte de ella.
            var key = row.Cells[NewKeyColumn].Value?.ToString() ?? string.Empty;

            if (key.Length == 0 && server == current.Servidor.Trim() && database == current.Nombre.Trim()
                && user == current.Usuario.Trim())
            {
                continue;
            }

            changed.Add(new AccesoRemotoInput(current.Tipo, current.Destino, server, database, user, key));

            if (server.Length == 0 && user.Length == 0 && key.Length == 0 && current.Clave != OrigenClave.SinClave)
            {
                emptied.Add(Describe(current));
            }
        }

        if (emptied.Count > 0 && !Confirm(
            "Borrar claves",
            $"Al dejar sin servidor ni usuario se borrará la clave guardada de: {string.Join(", ", emptied)}. "
            + "No se puede deshacer. ¿Continuar?"))
        {
            return;
        }

        var frequencies = _frequencyBoxes.Select(b => b.Text.Trim()).ToList();

        await SaveAsync(
            token => _parameters.SaveRemoteSettingsAsync(new ConfiguracionRemotaInput(changed, frequencies), token),
            LoadRemoteAsync,
            "Accesos remotos guardados.");
    }
}
