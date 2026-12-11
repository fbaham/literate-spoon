using AliquaLab.Application.Features.Parametrizacion.Dtos;

namespace AliquaLab.Presentation.Features.Parametrizacion;

// Numeración y vigencia, especificaciones y conexión web.
public partial class ParametrizacionSistemaForm
{
    private readonly FieldPanel<NumeracionOrdenes> _numbering = new("_numberingPanel");
    private readonly FieldPanel<OpcionesSistema> _options = new("_optionsPanel");
    private readonly FieldPanel<ConexionWeb> _web = new("_webPanel");
    private readonly DateTimePicker _startPicker = CreateDatePicker("_startPicker");
    private readonly DateTimePicker _endPicker = CreateDatePicker("_endPicker");

    private static DateTimePicker CreateDatePicker(string name)
    {
        return new DateTimePicker
        {
            Name = name,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd-MM-yyyy",
            ShowCheckBox = true,
            Width = 140,
        };
    }

    private static DateOnly? ReadDate(DateTimePicker picker)
    {
        return picker.Checked ? DateOnly.FromDateTime(picker.Value) : null;
    }

    private static void ShowDate(DateTimePicker picker, DateOnly? date)
    {
        if (date is { } value && value.ToDateTime(TimeOnly.MinValue) >= picker.MinDate)
        {
            picker.Value = value.ToDateTime(TimeOnly.MinValue);
            picker.Checked = true;
        }
        else
        {
            picker.Checked = false;
        }
    }

    private TabPage CreateGeneralPage()
    {
        _numbering.AddHeader("Numeración de órdenes");
        _numbering.AddChoice("_numberingMode", "Modalidad", n => n.Numeracion, (n, v) => n with { Numeracion = v },
            ("sistema", "Automática"), ("manual", "Manual"));
        _numbering.AddChoice("_numberingOrder", "Número", n => n.Orden, (n, v) => n with { Orden = v },
            ("diario", "Diario"), ("semanal", "Semanal"), ("mensual", "Mensual"), ("anual", "Anual"),
            ("unico", "Único"), ("gdiario", "Grupal diario"), ("gsemanal", "Grupal semanal"),
            ("gmensual", "Grupal mensual"), ("ganual", "Grupal anual"), ("gunico", "Grupal único"));
        _numbering.AddText("_initialNumber", "Número inicial", n => n.Inicial, (n, v) => n with { Inicial = v }, 10);
        _numbering.AddChoice("_lockMode", "Bloqueo", n => n.Bloqueo, (n, v) => n with { Bloqueo = v },
            (BloqueoOrdenes.SinBloqueo, "Sin bloqueo"), (BloqueoOrdenes.Global, "Global"),
            (BloqueoOrdenes.Grupal, "Grupal"));
        _numbering.Height = 170;
        _numbering.Dock = DockStyle.Top;

        var validity = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(0, 6, 0, 0) };
        validity.Controls.AddRange(
        [
            new Label { Text = "Vigencia del sistema: inicio", AutoSize = true, Margin = new Padding(3, 7, 3, 3) },
            _startPicker,
            new Label { Text = "término", AutoSize = true, Margin = new Padding(12, 7, 3, 3) },
            _endPicker,
            CreateAction("_saveValidityButton", "Guardar fechas", 120, SaveValidityAsync),
        ]);

        var content = new Panel();
        content.Controls.Add(validity);
        content.Controls.Add(_numbering);

        return CreatePage(
            "General", content,
            CreateAction("_saveNumberingButton", "Guardar numeración", 150, SaveNumberingAsync));
    }

    private TabPage CreateOptionsPage()
    {
        var panel = _options;

        panel.AddHeader("Nombres");
        panel.AddText("_generic", "Referencia de prestación", o => o.Generico, (o, v) => o with { Generico = v }, 15);
        panel.AddText("_service", "Definición de prestación", o => o.Prestacion, (o, v) => o with { Prestacion = v }, 15);
        panel.AddText("_paymentDocument", "Documento de pago", o => o.DocPago, (o, v) => o with { DocPago = v }, 15);
        panel.AddText("_entryDocument", "Documento de ingreso", o => o.DocIngreso, (o, v) => o with { DocIngreso = v }, 15);
        panel.AddText("_confirmed", "Mensaje de confirmado", o => o.Confirmado, (o, v) => o with { Confirmado = v }, 50);
        panel.AddText("_exclusions", "Exclusiones", o => o.Exclusiones, (o, v) => o with { Exclusiones = v }, 50);

        panel.AddHeader("Pacientes");
        panel.AddChoice("_checkDigit", "Dígito verificador del RUT", o => o.Digito, (o, v) => o with { Digito = v },
            (DigitoVerificador.No, "No se exige"), (DigitoVerificador.Exigir, "Exigir"),
            (DigitoVerificador.PermitirInvalido, "Aceptar RUT inválidos"));
        panel.AddChoice("_alternativeId", "Identificador alternativo", o => o.Alternativo, (o, v) => o with { Alternativo = v },
            (IdentificadorAlternativo.No, "No"), (IdentificadorAlternativo.CuentaCorriente, "Cuenta corriente"),
            (IdentificadorAlternativo.IdAlternativo, "Id alternativo"));
        panel.AddCheck("_upperCase", "Nombre del paciente en mayúsculas", o => o.Mayusculas, (o, v) => o with { Mayusculas = v });
        panel.AddCheck("_splitNames", "Separar nombres y apellidos", o => o.NombresSeparados, (o, v) => o with { NombresSeparados = v });
        AddFlag("_initials", "Iniciales del paciente en etiquetas", OpcionesIniciales.Iniciales);
        AddFlag("_dualRecord", "Utilizar registro dual de pacientes", OpcionesIniciales.Dual);
        AddFlag("_pab", "AB", OpcionesIniciales.Pab);
        panel.AddChoice("_vih", "VIH", o => o.Vih, (o, v) => o with { Vih = v },
            (0, "Sin definir"), (2, "Ninguna opción"), (1, "Iniciales en etiqueta"), (4, "Tratamiento por separado"),
            (6, "Marca <"), (3, "Iniciales y tratamiento por separado"), (5, "Iniciales y marca <"));

        panel.AddHeader("Órdenes y pagos");
        panel.AddChoice("_valuation", "Valorización de prestaciones", o => o.Valor, (o, v) => o with { Valor = v },
            (ModoValor.No, "No"), (ModoValor.Valor, "Utilizar"), (ModoValor.Separado, "Separada"), (ModoValor.Dual, "Dual"));
        panel.AddCheck("_directPayment", "Marcar pago directo", o => o.PagoDirecto, (o, v) => o with { PagoDirecto = v });
        panel.AddCheck("_noUnpaid", "No entregar exámenes sin pago", o => o.NoPagos, (o, v) => o with { NoPagos = v });
        panel.AddCheck("_withoutExams", "Grabar órdenes sin prestaciones", o => o.SinExamenes, (o, v) => o with { SinExamenes = v });
        panel.AddChoice("_redundant", "Prestaciones redundantes", o => o.Redundantes, (o, v) => o with { Redundantes = v },
            (Redundantes.Mantener, "Mantener"), (Redundantes.DescartarPorModulo, "Descartar por módulo"),
            (Redundantes.DescartarPorPrestacion, "Descartar por prestación"));
        panel.AddChoice("_import", "En incorporación de órdenes", o => o.Incorporacion, (o, v) => o with { Incorporacion = v },
            (Incorporacion.OR, "Renumerar repetidos"), (Incorporacion.OC, "Conservar repetidos"),
            (Incorporacion.OS, "Saltar repetidos"), (Incorporacion.ON, "Asignar número"));
        panel.AddCheck("_reception", "Habilitar recepción de muestras", o => o.Recepcion, (o, v) => o with { Recepcion = v });
        panel.AddCheck("_permanentDelete", "Eliminación definitiva de registros", o => o.EliminacionDefinitiva,
            (o, v) => o with { EliminacionDefinitiva = v });
        panel.AddCheck("_central", "Registro centralizado de órdenes",
            o => o.Central.HasFlag(OpcionesCentral.Central),
            (o, v) => o with { Central = v ? o.Central | OpcionesCentral.Central : o.Central & ~OpcionesCentral.Central });
        panel.AddCheck("_centralExtended", "Registro centralizado extendido",
            o => o.Central.HasFlag(OpcionesCentral.Extendido),
            (o, v) => o with { Central = v ? o.Central | OpcionesCentral.Extendido : o.Central & ~OpcionesCentral.Extendido });
        panel.AddCheck("_automatic", "Auto solo en servidor", o => o.Automatico, (o, v) => o with { Automatico = v });

        panel.AddHeader("Resultados e informes");
        panel.AddCheck("_review", "Revisión después de validación",
            o => o.Revision.HasFlag(OpcionesRevision.Revision),
            (o, v) => o with { Revision = v ? o.Revision | OpcionesRevision.Revision : o.Revision & ~OpcionesRevision.Revision });
        panel.AddCheck("_typed", "Dejar 'Digitado' al grabar sin cambios",
            o => o.Revision.HasFlag(OpcionesRevision.Digitado),
            (o, v) => o with { Revision = v ? o.Revision | OpcionesRevision.Digitado : o.Revision & ~OpcionesRevision.Digitado });
        panel.AddCheck("_unvalidate", "Desvalidación antes de modificación", o => o.Modo, (o, v) => o with { Modo = v });
        panel.AddCheck("_lockValidated", "Impedir modificación si tiene validados", o => o.Pre, (o, v) => o with { Pre = v });
        panel.AddCheck("_autoCritical", "Auto críticos", o => o.Criticos, (o, v) => o with { Criticos = v });
        panel.AddCheck("_equalResults", "Resultados iguales (=)", o => o.ResultadosIguales, (o, v) => o with { ResultadosIguales = v });
        panel.AddCheck("_accumulatedText", "Textos predefinidos acumulativos",
            o => o.Acumulativo.HasFlag(OpcionesAcumulativo.TextoAcumulativo),
            (o, v) => o with { Acumulativo = v ? o.Acumulativo | OpcionesAcumulativo.TextoAcumulativo : o.Acumulativo & ~OpcionesAcumulativo.TextoAcumulativo });
        panel.AddCheck("_selectByCode", "Sublistado de exámenes en ingreso",
            o => o.Acumulativo.HasFlag(OpcionesAcumulativo.SeleccionPorCodigo),
            (o, v) => o with { Acumulativo = v ? o.Acumulativo | OpcionesAcumulativo.SeleccionPorCodigo : o.Acumulativo & ~OpcionesAcumulativo.SeleccionPorCodigo });
        panel.AddCheck("_lastValidation", "Informar última validación",
            o => o.Posiciones.HasFlag(OpcionesPosiciones.UltimoValor),
            (o, v) => o with { Posiciones = v ? o.Posiciones | OpcionesPosiciones.UltimoValor : o.Posiciones & ~OpcionesPosiciones.UltimoValor });
        panel.AddCheck("_lastPrint", "Informar última impresión o envío",
            o => o.Posiciones.HasFlag(OpcionesPosiciones.UltimoIngreso),
            (o, v) => o with { Posiciones = v ? o.Posiciones | OpcionesPosiciones.UltimoIngreso : o.Posiciones & ~OpcionesPosiciones.UltimoIngreso });
        panel.AddCheck("_errorOrigin", "Registrar errores en integración", o => o.Origen, (o, v) => o with { Origen = v });
        panel.AddChoice("_content", "Contenido del informe", o => o.Contenido, (o, v) => o with { Contenido = v },
            (ContenidoInforme.PorOrden, "Por orden"), (ContenidoInforme.Unico, "Único"), (ContenidoInforme.Dividido, "Dividido"));
        panel.AddChoice("_pending", "Exámenes pendientes", o => o.Pendientes, (o, v) => o with { Pendientes = v },
            (InformePendientes.No, "No informar"), (InformePendientes.EnPrimeraPagina, "En la primera página"),
            (InformePendientes.Incluidos, "Incluidos en el informe"), (InformePendientes.Aparte, "En informe aparte"));
        panel.AddChoice("_folders", "Subcarpetas de informes", o => o.Subcarpetas, (o, v) => o with { Subcarpetas = v },
            (Subcarpetas.No, "No"), (Subcarpetas.Division, "AB"), (Subcarpetas.Mes, "Por mes"));

        panel.AddHeader("Marcas");
        panel.AddText("_markSeparator", "Separador", o => o.MarcaSeparador, (o, v) => o with { MarcaSeparador = v }, 5);
        panel.AddText("_markPosition", "Posición", o => o.MarcaPosicion, (o, v) => o with { MarcaPosicion = v }, 5);
        panel.AddText("_markLow", "Alterado inferior", o => o.MarcaAlteradoInferior, (o, v) => o with { MarcaAlteradoInferior = v }, 5);
        panel.AddText("_markHigh", "Alterado superior", o => o.MarcaAlteradoSuperior, (o, v) => o with { MarcaAlteradoSuperior = v }, 5);
        panel.AddText("_markCriticalLow", "Crítico inferior", o => o.MarcaCriticoInferior, (o, v) => o with { MarcaCriticoInferior = v }, 5);
        panel.AddText("_markCriticalHigh", "Crítico superior", o => o.MarcaCriticoSuperior, (o, v) => o with { MarcaCriticoSuperior = v }, 5);

        return CreatePage(
            "Especificaciones", panel,
            CreateAction("_saveOptionsButton", "Guardar especificaciones", 170, SaveOptionsAsync));

        void AddFlag(string name, string label, OpcionesIniciales flag) => panel.AddCheck(
            name, label, o => o.Iniciales.HasFlag(flag),
            (o, v) => o with { Iniciales = v ? o.Iniciales | flag : o.Iniciales & ~flag });
    }

    private TabPage CreateWebPage()
    {
        _web.AddText("_webId", "Id propio", w => w.IdWeb, (w, v) => w with { IdWeb = v }, 5);
        _web.AddNumber("_networkId", "Id de red", w => w.IdRed, (w, v) => w with { IdRed = v }, 0, short.MaxValue);
        _web.AddText("_id", "Identificador", w => w.Id, (w, v) => w with { Id = v }, 1);
        _web.AddChoice("_integration", "Integración", w => w.Integracion, (w, v) => w with { Integracion = v },
            (0, "Sin integración"), (1, "Con Barnafi"), (11, "Con Barnafi PDF"), (2, "Con H. C."), (3, "Con Kopland"),
            (4, "Con Rayen"), (14, "Con Rayen PreP."), (5, "Con Trakcare"), (6, "Con Sismeden"), (7, "Con Labocenter"),
            (8, "Con planilla local"));
        _web.AddCheck("_multiple", "Múltiple", w => (w.Multiple & 1) != 0,
            (w, v) => w with { Multiple = v ? w.Multiple | 1 : w.Multiple & ~1 });
        _web.AddCheck("_dual", "Dual", w => (w.Multiple & 2) != 0,
            (w, v) => w with { Multiple = v ? w.Multiple | 2 : w.Multiple & ~2 });
        _web.AddCheck("_withDatabase", "Con base de datos web", w => w.ConBaseDatos, (w, v) => w with { ConBaseDatos = v });
        _web.AddCheck("_active", "Web activa (requiere base de datos web)", w => w.Activa, (w, v) => w with { Activa = v });
        _web.AddCheck("_alternativeAccess", "Acceso web alternativo", w => w.AccesoWebAlternativo,
            (w, v) => w with { AccesoWebAlternativo = v });
        _web.AddNumber("_destination", "Destino externo", w => w.Destino, (w, v) => w with { Destino = v }, 0, short.MaxValue);

        return CreatePage("Web", _web, CreateAction("_saveWebButton", "Guardar conexión web", 150, SaveWebAsync));
    }

    private async Task LoadGeneralAsync(CancellationToken cancellationToken)
    {
        var numbering = await _parameters.GetNumberingAsync(cancellationToken);
        var validity = await _parameters.GetValidityAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _numbering.Bind(numbering);
        ShowDate(_startPicker, validity.Inicio);
        ShowDate(_endPicker, validity.Termino);
    }

    private async Task LoadOptionsAsync(CancellationToken cancellationToken)
    {
        var options = await _parameters.GetOptionsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _options.Bind(options);
    }

    private async Task LoadWebAsync(CancellationToken cancellationToken)
    {
        var web = await _parameters.GetWebConnectionAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _web.Bind(web);
    }

    private Task SaveNumberingAsync()
    {
        // Solo se recarga la numeración: las fechas sin guardar se conservan.
        return SaveAsync(
            token => _parameters.SaveNumberingAsync(_numbering.Read(), token),
            async token =>
            {
                var numbering = await _parameters.GetNumberingAsync(token);
                token.ThrowIfCancellationRequested();
                _numbering.Bind(numbering);
            },
            "Numeración guardada.");
    }

    private Task SaveValidityAsync()
    {
        return SaveAsync(
            token => _parameters.SaveValidityAsync(
                new VigenciaSistema(ReadDate(_startPicker), ReadDate(_endPicker)), token),
            _ => Task.CompletedTask,
            "Fechas guardadas.");
    }

    private Task SaveOptionsAsync()
    {
        return SaveAsync(
            token => _parameters.SaveOptionsAsync(_options.Read(), token), LoadOptionsAsync, "Especificaciones guardadas.");
    }

    private Task SaveWebAsync()
    {
        return SaveAsync(
            token => _parameters.SaveWebConnectionAsync(_web.Read(), token), LoadWebAsync, "Conexión web guardada.");
    }
}
