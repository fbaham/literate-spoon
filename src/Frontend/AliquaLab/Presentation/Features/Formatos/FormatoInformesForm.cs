using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>
/// Formatos de informe (reemplaza <c>Menu54_FormatoInformes</c>): se elige el formato y la sección, y cada elemento se
/// edita en el panel de la derecha. En lugar de arrastrar botones, la posición se escribe como columna y fila.
/// </summary>
public class FormatoInformesForm : FormBase
{
    private static readonly (string Code, string Title)[] Sections =
    [
        (SeccionInforme.Membrete, "Membrete"),
        (SeccionInforme.Encabezado, "Encabezado"),
        (SeccionInforme.Pie, "Pie de página"),
    ];

    private readonly IFormatoInformeService _service;
    private readonly IDocumentViewer _viewer;
    private readonly IFileDialogService _files;
    private readonly IFormFactory _forms;
    private readonly ComboBox _formatCombo;
    private readonly ComboBox _sectionCombo;
    private readonly DataGridView _grid;
    private readonly Panel _editor;
    private readonly PictureBox _picture;
    private readonly FlowLayoutPanel _imageActions;
    private readonly Label _messageLabel;
    private readonly List<Button> _buttons = [];
    private readonly Button _pasteButton;
    private readonly Button _noLetterheadButton;
    private readonly Dictionary<int, byte[]> _newImages = [];
    private List<ElementoInforme> _elements = [];
    private List<ElementoInforme> _stored = [];
    private IReadOnlyList<OrigenCampo> _sources = [];
    private FieldPanel<ElementoInforme>? _fields;
    private int _current = -1;
    private int _format;
    private string _section = SeccionInforme.Membrete;
    private int? _copied;
    private bool _loaded;
    private bool _filling;

    public FormatoInformesForm(
        IFormatoInformeService service,
        IDocumentViewer viewer,
        IFileDialogService files,
        IFormFactory forms,
        ILogger<FormatoInformesForm> logger)
        : base(logger)
    {
        _service = service;
        _viewer = viewer;
        _files = files;
        _forms = forms;

        SuspendLayout();
        Name = "FormatoInformesForm";
        Text = "AliquaLab - Formatos de informes";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1040, 620);
        MinimumSize = new Size(1056, 560);
        StartPosition = FormStartPosition.CenterParent;

        _formatCombo = new ComboBox
        {
            Name = "_formatCombo", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(72, 11, 70, 23),
        };
        var top = new FlowLayoutPanel { Bounds = new Rectangle(152, 7, 876, 34), WrapContents = false };
        top.Controls.Add(CreateButton("_newButton", "Nuevo", 80, CreateAsync));
        top.Controls.Add(CreateButton("_deleteButton", "Eliminar", 80, DeleteAsync));
        top.Controls.Add(CreateButton("_copyButton", "Copiar", 80, CopyAsync));
        _pasteButton = CreateButton("_pasteButton", "Pegar", 80, PasteAsync);
        top.Controls.Add(_pasteButton);
        top.Controls.Add(CreateButton("_usageButton", "¿Quién lo usa?", 110, ShowUsageAsync));
        top.Controls.Add(CreateButton("_layoutButton", "Distribución...", 110, EditLayoutAsync));

        _sectionCombo = new ComboBox
        {
            Name = "_sectionCombo", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(72, 47, 160, 23),
        };
        _sectionCombo.Items.AddRange([.. Sections.Select(s => (object)s.Title)]);
        _sectionCombo.SelectedIndex = 0;

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 80, 480, 446),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
        AddColumn("N°", 30);
        AddColumn("Nombre", 90);
        AddColumn("Visible", 50);
        AddColumn("Col.", 35);
        AddColumn("Fila", 35);
        AddColumn("Texto", 140);

        _editor = new Panel
        {
            Name = "_editor",
            Bounds = new Rectangle(504, 80, 524, 340),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        _imageActions = new FlowLayoutPanel
        {
            Name = "_imageActions", Bounds = new Rectangle(504, 424, 180, 102),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left, FlowDirection = FlowDirection.TopDown, Visible = false,
        };
        _imageActions.Controls.Add(CreateButton("_imageButton", "Elegir imagen...", 150, ChooseImageAsync));
        _imageActions.Controls.Add(CreateButton("_removeImageButton", "Quitar imagen", 150, RemoveImageAsync));
        _picture = new PictureBox
        {
            Name = "_picture", Bounds = new Rectangle(690, 424, 338, 102),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left, SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle, Visible = false,
        };

        var bottom = new FlowLayoutPanel
        {
            Bounds = new Rectangle(9, 532, 1019, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            WrapContents = false,
        };
        bottom.Controls.Add(CreateButton("_saveButton", "Guardar sección", 120, SaveAsync));
        bottom.Controls.Add(CreateButton("_discardButton", "Descartar cambios", 130, DiscardAsync));
        bottom.Controls.Add(CreateButton("_previewButton", "Vista previa PDF", 120, PreviewAsync));
        _noLetterheadButton = CreateButton("_noLetterheadButton", "Sin membrete", 110, HideLetterheadAsync);
        bottom.Controls.Add(_noLetterheadButton);

        _messageLabel = new Label
        {
            Name = "_messageLabel", Bounds = new Rectangle(12, 570, 1016, 44),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.Add(new Label { Text = "Formato", AutoSize = true, Location = new Point(12, 15) });
        Controls.Add(new Label { Text = "Sección", AutoSize = true, Location = new Point(12, 51) });
        Controls.AddRange([_formatCombo, top, _sectionCombo, _grid, _editor, _imageActions, _picture, bottom, _messageLabel]);

        _formatCombo.SelectedIndexChanged += async (_, _) => await ChangeSelectionAsync();
        _sectionCombo.SelectedIndexChanged += async (_, _) => await ChangeSelectionAsync();
        // CurrentCellChanged y no SelectionChanged: al cambiar de fila por código, esta última llega con la anterior.
        _grid.CurrentCellChanged += (_, _) =>
        {
            if (!_filling && _grid.CurrentRow is { } row && row.Index != _current)
            {
                CommitEditor();
                ShowEditor(row.Index);
            }
        };

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private bool IsModified => _newImages.Count > 0 || !_elements.SequenceEqual(_stored);

    /// <summary>Pregunta antes de una acción que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    /// <summary>Punto de sustitución para las pruebas.</summary>
    protected virtual void ShowLayoutDialog(DistribucionDialog dialog)
    {
        dialog.ShowDialog(this);
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await ReloadFormatsAsync(0, cancellationToken);
        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(!busy && _loaded);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CommitEditor();

        if (e.CloseReason == CloseReason.UserClosing && IsModified
            && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Cerrar y descartarlos?"))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _picture.Image?.Dispose();
        }

        base.Dispose(disposing);
    }

    private static string DescribeVisibility(ElementoInforme element)
    {
        return (element.Tipo, element.Habilitado) switch
        {
            (_, 0) => "No",
            ("R", 1) => "Rótulo",
            ("R", 2) => "Valor",
            ("R", _) => "Ambos",
            (_, 2) => "Pref.",
            (_, 3) => "Sí, pref.",
            _ => "Sí",
        };
    }

    private static int WithBit(int value, int bit, bool on)
    {
        return on ? value | bit : value & ~bit;
    }

    private void AddColumn(string title, float weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = title, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable,
        });
    }

    private Button CreateButton(string name, string text, int width, Func<Task> action)
    {
        var button = new Button { Name = name, Text = text, Size = new Size(width, 27) };
        button.Click += async (_, _) =>
        {
            _messageLabel.Text = string.Empty;
            await action();
        };
        _buttons.Add(button);

        return button;
    }

    private void SetEnabled(bool enabled)
    {
        _formatCombo.Enabled = enabled;
        _sectionCombo.Enabled = enabled;
        _grid.Enabled = enabled;
        _editor.Enabled = enabled;

        foreach (var button in _buttons)
        {
            button.Enabled = enabled;
        }

        _pasteButton.Enabled = enabled && _copied is not null;
        _noLetterheadButton.Enabled = enabled && _section == SeccionInforme.Membrete;
    }

    private void Inform(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private async Task ReloadFormatsAsync(int selected, CancellationToken cancellationToken)
    {
        var options = await _service.GetOptionsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _sources = options.Origenes;

        _filling = true;
        _formatCombo.Items.Clear();
        _formatCombo.Items.AddRange([.. options.Formatos.Cast<object>()]);
        _formatCombo.SelectedItem = options.Formatos.Contains(selected)
            ? selected
            : options.Formatos.Count > 0 ? options.Formatos[0] : null;
        _filling = false;

        await LoadSectionAsync(cancellationToken);
    }

    private async Task ChangeSelectionAsync()
    {
        if (_filling || _formatCombo.SelectedItem is not int format || _sectionCombo.SelectedIndex < 0)
        {
            return;
        }

        CommitEditor();

        if (IsModified && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Descartarlos?"))
        {
            _filling = true;
            _formatCombo.SelectedItem = _format;
            _sectionCombo.SelectedIndex = Array.FindIndex(Sections, s => s.Code == _section);
            _filling = false;
            return;
        }

        _messageLabel.Text = string.Empty;
        await RunAsync(LoadSectionAsync);
    }

    private async Task LoadSectionAsync(CancellationToken cancellationToken)
    {
        var section = Sections[_sectionCombo.SelectedIndex].Code;
        var format = _formatCombo.SelectedItem as int?;

        // Se vacía antes de leer: si falla, no quedan elementos de otro formato listos para guardar.
        Show([], format ?? 0, section);

        if (format is null)
        {
            Inform("No hay formatos definidos; cree uno con \"Nuevo\".");
            return;
        }

        var elements = await _service.GetElementsAsync(format.Value, section, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        Show(elements, format.Value, section);
    }

    private void Show(IReadOnlyList<ElementoInforme> elements, int format, string section)
    {
        _format = format;
        _section = section;
        _stored = [.. elements];
        _elements = [.. elements];
        _newImages.Clear();
        _current = -1;

        _filling = true;
        _grid.Rows.Clear();

        foreach (var element in _elements)
        {
            FillRow(_grid.Rows[_grid.Rows.Add()], element);
        }

        _filling = false;
        ShowEditor(_elements.Count > 0 ? 0 : -1);
    }

    private static void FillRow(DataGridViewRow row, ElementoInforme element)
    {
        row.SetValues(
            element.Elemento, element.Nombre, DescribeVisibility(element), element.PosicionX, element.PosicionY,
            element.Contenido);
    }

    private void CommitEditor()
    {
        if (_fields is null || _current < 0 || _current >= _elements.Count)
        {
            return;
        }

        _elements[_current] = _fields.Read();
        FillRow(_grid.Rows[_current], _elements[_current]);
    }

    private void ShowEditor(int index)
    {
        _current = index;
        _fields = null;

        foreach (var old in _editor.Controls.Cast<Control>().ToList())
        {
            old.Dispose();
        }

        var element = index >= 0 && index < _elements.Count ? _elements[index] : null;
        _imageActions.Visible = element?.EsImagen == true;
        _picture.Visible = element?.EsImagen == true;

        if (element is null)
        {
            return;
        }

        _fields = BuildFields(element);
        _fields.Dock = DockStyle.Fill;
        _fields.Bind(element);
        _editor.Controls.Add(_fields);

        if (element.EsImagen)
        {
            _ = ShowPictureAsync(element);
        }
    }

    private FieldPanel<ElementoInforme> BuildFields(ElementoInforme element)
    {
        var panel = new FieldPanel<ElementoInforme>("_elementPanel");
        var (columns, rows) = SeccionInforme.Grilla(element.Seccion);
        panel.AddHeader($"Elemento {element.Elemento} - {element.Nombre}");

        if (element.Tipo == "R")
        {
            panel.AddCheck(
                "_visible", "Mostrar rótulo", e => (e.Habilitado & 1) != 0,
                (e, v) => e with { Habilitado = WithBit(e.Habilitado, 1, v) });
            panel.AddCheck(
                "_value", "Mostrar valor", e => (e.Habilitado & 2) != 0,
                (e, v) => e with { Habilitado = WithBit(e.Habilitado, 2, v) });
        }
        else
        {
            panel.AddCheck(
                "_visible", "Visible", e => (e.Habilitado & 1) != 0,
                (e, v) => e with { Habilitado = WithBit(e.Habilitado, 1, v) });

            if (element.Seccion == SeccionInforme.Pie)
            {
                panel.AddCheck(
                    "_preference", "Preferencia", e => (e.Habilitado & 2) != 0,
                    (e, v) => e with { Habilitado = WithBit(e.Habilitado, 2, v) });
            }
        }

        panel.AddNumber("_column", $"Columna (1 a {columns})", e => e.PosicionX, (e, v) => e with { PosicionX = v }, 1, columns);
        panel.AddNumber("_row", $"Fila (1 a {rows})", e => e.PosicionY, (e, v) => e with { PosicionY = v }, 1, rows);
        panel.AddNumber("_adjustX", "Ajuste horizontal (décimas)", e => e.AjusteX, (e, v) => e with { AjusteX = v }, -20, 20);
        panel.AddNumber("_adjustY", "Ajuste vertical (décimas)", e => e.AjusteY, (e, v) => e with { AjusteY = v }, -20, 20);

        switch (element.Tipo)
        {
            case "T" or "D":
                AddContent(panel, "Texto");
                AddFont(panel, string.Empty, e => e.Letra, (e, f) => e with { Letra = f });
                panel.AddCheck(
                    "_centered", "Centrado", e => e.Letra.Centrado,
                    (e, v) => e with { Letra = e.Letra with { Centrado = v } });
                break;
            case "R":
                panel.AddChoice(
                    "_source", "Dato que muestra", e => e.Numero, (e, v) => e with { Numero = v },
                    [.. _sources.Select(s => (s.Numero, s.Nombre))]);
                AddContent(panel, "Rótulo");
                AddFont(panel, string.Empty, e => e.Letra, (e, f) => e with { Letra = f });
                panel.AddHeader("Valor");
                AddFont(panel, "Value", e => e.LetraValor, (e, f) => e with { LetraValor = f });
                panel.AddNumber(
                    "_separation", "Separación del rótulo (x10)", e => e.Separacion,
                    (e, v) => e with { Separacion = v }, 0, 99);
                panel.AddNumber(
                    "_maxChars", "Máximo de caracteres (0: todos)", e => e.MaxCaracteres,
                    (e, v) => e with { MaxCaracteres = v }, 0, 99);
                break;
            case "L":
                panel.AddNumber("_width", "Ancho (puntos)", e => e.Ancho, (e, v) => e with { Ancho = v }, 0, 999);
                panel.AddNumber("_height", "Alto (puntos)", e => e.Alto, (e, v) => e with { Alto = v }, 0, 999);
                break;
            case "I" or "F":
                AddContent(panel, "Nombre de la imagen");
                panel.AddNumber(
                    "_scale", "Tamaño % (0: original)", e => e.Escala, (e, v) => e with { Escala = v }, 0, 100);
                // La ubicación no se escribe a mano: la cambian los botones de imagen.
                break;
        }

        return panel;
    }

    private static void AddContent(FieldPanel<ElementoInforme> panel, string label)
    {
        // Si no se tocó, se conserva el texto guardado con sus espacios.
        panel.AddText(
            "_content", label, e => e.Contenido,
            (e, v) => v == e.Contenido.Trim() ? e : e with { Contenido = v }, 250);
    }

    private static void AddFont(
        FieldPanel<ElementoInforme> panel, string suffix, Func<ElementoInforme, EstiloTexto> get,
        Func<ElementoInforme, EstiloTexto, ElementoInforme> set)
    {
        panel.AddChoice(
            "_font" + suffix, "Tipo de letra", e => get(e).Fuente, (e, v) => set(e, get(e) with { Fuente = v }),
            ("", "(Verdana)"), ("Verdana", "Verdana"), ("New Roman", "Times New Roman"), ("Arial", "Arial"),
            ("Sans Serif", "Sans Serif"));
        panel.AddChoice(
            "_style" + suffix, "Estilo", e => get(e).Estilo, (e, v) => set(e, get(e) with { Estilo = v }),
            ("", "(normal)"), ("normal", "Normal"), ("negrita", "Negrita"), ("cursiva", "Cursiva"),
            ("cursiva+n", "Cursiva y negrita"));
        panel.AddChoice(
            "_size" + suffix, "Tamaño", e => get(e).Tamano, (e, v) => set(e, get(e) with { Tamano = v }),
            (0, "(10)"), (8, "8"), (9, "9"), (10, "10"), (11, "11"), (12, "12"), (14, "14"), (18, "18"), (24, "24"));
        panel.AddCheck(
            "_underline" + suffix, "Subrayado", e => get(e).Subrayado,
            (e, v) => set(e, get(e) with { Subrayado = v }));
    }

    private async Task ShowPictureAsync(ElementoInforme element)
    {
        SetPicture(null);
        var content = _newImages.GetValueOrDefault(element.Elemento);

        if (content is null && element.ImagenId is { } id)
        {
            try
            {
                content = await _service.GetImageAsync(id, ClosingToken);
            }
            catch (Exception ex)
            {
                if (!ClosingToken.IsCancellationRequested)
                {
                    ShowError(DescribeError(ex));
                }

                return;
            }
        }

        // Mientras se leía, el usuario pudo elegir otro elemento o cerrar.
        if (!ClosingToken.IsCancellationRequested && _current >= 0 && _current < _elements.Count
            && _elements[_current].Elemento == element.Elemento)
        {
            SetPicture(content);
        }
    }

    private void SetPicture(byte[]? content)
    {
        _picture.Image?.Dispose();
        _picture.Image = null;

        if (content is not { Length: > 0 })
        {
            return;
        }

        try
        {
            using var stream = new MemoryStream(content);
            using var image = Image.FromStream(stream);
            _picture.Image = new Bitmap(image);
        }
        catch (ArgumentException)
        {
            ShowError("La imagen guardada no se puede mostrar.");
        }
    }

    private Task ChooseImageAsync()
    {
        if (_current < 0 || _files.OpenFile(this, FileTypeFilter.Images) is not { } path)
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            CommitEditor();
            var element = _elements[_current];
            byte[] content;

            try
            {
                content = await File.ReadAllBytesAsync(path, cancellationToken);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowError("No se pudo leer el archivo de imagen.");
                return;
            }

            _newImages[element.Elemento] = content;
            SetPicture(content);
            Inform("Imagen elegida; se grabará al guardar la sección.");
        });
    }

    private Task RemoveImageAsync()
    {
        if (_current >= 0)
        {
            CommitEditor();
            var element = _elements[_current] with { Ubicacion = string.Empty };
            _newImages.Remove(element.Elemento);
            _elements[_current] = element;
            ShowEditor(_current);
        }

        return Task.CompletedTask;
    }

    private Task HideLetterheadAsync()
    {
        CommitEditor();
        _elements = [.. _elements.Select(e => e with { Habilitado = 0 })];

        for (var i = 0; i < _elements.Count; i++)
        {
            FillRow(_grid.Rows[i], _elements[i]);
        }

        ShowEditor(_current);
        Inform("Todos los elementos del membrete quedaron ocultos; falta guardar la sección.");

        return Task.CompletedTask;
    }

    private Task SaveAsync()
    {
        CommitEditor();

        return RunAsync(async cancellationToken =>
        {
            var selected = _current;
            await _service.SaveSectionAsync(
                new CambiosSeccion(_format, _section, _elements, new Dictionary<int, byte[]>(_newImages)),
                cancellationToken);
            await LoadSectionAsync(cancellationToken);

            if (selected >= 0 && selected < _grid.Rows.Count)
            {
                _grid.CurrentCell = _grid.Rows[selected].Cells[0];
            }

            Inform("Sección guardada.");
        });
    }

    private Task DiscardAsync()
    {
        return RunAsync(LoadSectionAsync);
    }

    private Task PreviewAsync()
    {
        CommitEditor();

        if (IsModified)
        {
            ShowError("Guarde o descarte los cambios antes de ver la vista previa.");
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            var path = await _service.CreatePreviewAsync(_format, _section, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            _viewer.Open(path);
        });
    }

    private Task CreateAsync()
    {
        if (!ConfirmDiscard() || !Confirm("Nuevo formato", "¿Crear un nuevo formato para informes?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            var format = await _service.CreateAsync(cancellationToken);
            await ReloadFormatsAsync(format, cancellationToken);
            Inform($"Formato {format} creado.");
        });
    }

    private Task DeleteAsync()
    {
        var format = _format;

        if (!Confirm("Eliminar formato", $"Se eliminará el formato {format}. No se puede deshacer. ¿Continuar?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            await _service.DeleteAsync(format, cancellationToken);

            if (_copied == format)
            {
                _copied = null;
            }

            await ReloadFormatsAsync(0, cancellationToken);
            Inform($"Formato {format} eliminado.");
        });
    }

    private Task CopyAsync()
    {
        _copied = _format;
        _pasteButton.Enabled = true;
        Inform($"Formato {_format} memorizado: elija el formato de destino y presione \"Pegar\".");

        return Task.CompletedTask;
    }

    private Task PasteAsync()
    {
        var target = _format;

        if (_copied is not { } source
            || !Confirm(
                "Pegar formato",
                $"El formato {target} se reemplazará completo por una copia del formato {source}. ¿Continuar?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            await _service.CopyAsync(source, target, cancellationToken);
            await LoadSectionAsync(cancellationToken);
            Inform($"Formato {source} copiado sobre el formato {target}.");
        });
    }

    private Task ShowUsageAsync()
    {
        var format = _format;

        return RunAsync(async cancellationToken =>
        {
            var usage = await _service.GetUsageAsync(format, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Inform(usage.Count == 0
                ? $"El formato {format} no es utilizado."
                : $"El formato {format} es utilizado por: {string.Join("; ", usage)}");
        });
    }

    private Task EditLayoutAsync()
    {
        using var dialog = _forms.Create<DistribucionDialog>();
        dialog.Formato = _format;
        ShowLayoutDialog(dialog);

        return Task.CompletedTask;
    }

    private bool ConfirmDiscard()
    {
        CommitEditor();

        return !IsModified || Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Descartarlos?");
    }
}
