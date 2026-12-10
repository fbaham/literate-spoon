using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Soporte : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBSeleccionR")]
	private System.Windows.Forms.GroupBox _GBSeleccionR;

	[AccessedThroughProperty("LOHasta")]
	private System.Windows.Forms.Label _LOHasta;

	[AccessedThroughProperty("TBHasta")]
	private System.Windows.Forms.TextBox _TBHasta;

	[AccessedThroughProperty("TBDesde")]
	private System.Windows.Forms.TextBox _TBDesde;

	[AccessedThroughProperty("Label25")]
	private System.Windows.Forms.Label _Label25;

	[AccessedThroughProperty("LRango")]
	private System.Windows.Forms.Label _LRango;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("BAplicarR")]
	private System.Windows.Forms.Button _BAplicarR;

	[AccessedThroughProperty("DGVResultados")]
	private DataGridView _DGVResultados;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("BCancelarR")]
	private System.Windows.Forms.Button _BCancelarR;

	[AccessedThroughProperty("BModificarR")]
	private System.Windows.Forms.Button _BModificarR;

	[AccessedThroughProperty("BAceptarR")]
	private System.Windows.Forms.Button _BAceptarR;

	[AccessedThroughProperty("CBExamen")]
	private ComboBox _CBExamen;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("Button5")]
	private System.Windows.Forms.Button _Button5;

	[AccessedThroughProperty("Button4")]
	private System.Windows.Forms.Button _Button4;

	[AccessedThroughProperty("Button3")]
	private System.Windows.Forms.Button _Button3;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("CBBase")]
	private ComboBox _CBBase;

	[AccessedThroughProperty("GBSql")]
	private System.Windows.Forms.GroupBox _GBSql;

	[AccessedThroughProperty("TBClave")]
	private System.Windows.Forms.TextBox _TBClave;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("TBUsuario")]
	private System.Windows.Forms.TextBox _TBUsuario;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("TBCatalogo")]
	private System.Windows.Forms.TextBox _TBCatalogo;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("TBServidor")]
	private System.Windows.Forms.TextBox _TBServidor;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("GBMdb")]
	private System.Windows.Forms.GroupBox _GBMdb;

	[AccessedThroughProperty("TBNombre")]
	private System.Windows.Forms.TextBox _TBNombre;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("TBRuta")]
	private System.Windows.Forms.TextBox _TBRuta;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("CHBorrarExs")]
	private System.Windows.Forms.CheckBox _CHBorrarExs;

	[AccessedThroughProperty("CHPuntos")]
	private System.Windows.Forms.CheckBox _CHPuntos;

	[AccessedThroughProperty("CHBorrarSec")]
	private System.Windows.Forms.CheckBox _CHBorrarSec;

	[AccessedThroughProperty("Button6")]
	private System.Windows.Forms.Button _Button6;

	[AccessedThroughProperty("Button7")]
	private System.Windows.Forms.Button _Button7;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("TBOrigen")]
	private System.Windows.Forms.TextBox _TBOrigen;

	[AccessedThroughProperty("Button8")]
	private System.Windows.Forms.Button _Button8;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("ListBox1")]
	private System.Windows.Forms.ListBox _ListBox1;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("TBDestino")]
	private System.Windows.Forms.TextBox _TBDestino;

	[AccessedThroughProperty("Button9")]
	private System.Windows.Forms.Button _Button9;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("LNn")]
	private System.Windows.Forms.Label _LNn;

	[AccessedThroughProperty("TabPage4")]
	private TabPage _TabPage4;

	[AccessedThroughProperty("Button10")]
	private System.Windows.Forms.Button _Button10;

	[AccessedThroughProperty("GroupBox3")]
	private System.Windows.Forms.GroupBox _GroupBox3;

	[AccessedThroughProperty("TBClaveH")]
	private System.Windows.Forms.TextBox _TBClaveH;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("TBUsuarioH")]
	private System.Windows.Forms.TextBox _TBUsuarioH;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("TBCatalogoH")]
	private System.Windows.Forms.TextBox _TBCatalogoH;

	[AccessedThroughProperty("Label15")]
	private System.Windows.Forms.Label _Label15;

	[AccessedThroughProperty("TBServidorH")]
	private System.Windows.Forms.TextBox _TBServidorH;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("DGVOrdenesLU")]
	private DataGridView _DGVOrdenesLU;

	[AccessedThroughProperty("DGVOrdenesLUU")]
	private DataGridView _DGVOrdenesLUU;

	[AccessedThroughProperty("Button11")]
	private System.Windows.Forms.Button _Button11;

	[AccessedThroughProperty("DGVPacientesLU")]
	private DataGridView _DGVPacientesLU;

	[AccessedThroughProperty("DGVLogsLU")]
	private DataGridView _DGVLogsLU;

	[AccessedThroughProperty("DGVPeticionesLU")]
	private DataGridView _DGVPeticionesLU;

	[AccessedThroughProperty("LNOrdenesLU")]
	private System.Windows.Forms.Label _LNOrdenesLU;

	[AccessedThroughProperty("LNOrdenesLUU")]
	private System.Windows.Forms.Label _LNOrdenesLUU;

	[AccessedThroughProperty("LNLogsLU")]
	private System.Windows.Forms.Label _LNLogsLU;

	[AccessedThroughProperty("LNPeticionesLU")]
	private System.Windows.Forms.Label _LNPeticionesLU;

	[AccessedThroughProperty("LNPacientesLU")]
	private System.Windows.Forms.Label _LNPacientesLU;

	[AccessedThroughProperty("TabControl2")]
	private TabControl _TabControl2;

	[AccessedThroughProperty("TabPage5")]
	private TabPage _TabPage5;

	[AccessedThroughProperty("TabPage6")]
	private TabPage _TabPage6;

	[AccessedThroughProperty("TabPage7")]
	private TabPage _TabPage7;

	[AccessedThroughProperty("TabPage8")]
	private TabPage _TabPage8;

	[AccessedThroughProperty("TabPage9")]
	private TabPage _TabPage9;

	[AccessedThroughProperty("TabPage10")]
	private TabPage _TabPage10;

	[AccessedThroughProperty("DGVProcedenciasL")]
	private DataGridView _DGVProcedenciasL;

	[AccessedThroughProperty("LNProcedenciasL")]
	private System.Windows.Forms.Label _LNProcedenciasL;

	[AccessedThroughProperty("TabPage11")]
	private TabPage _TabPage11;

	[AccessedThroughProperty("Button12")]
	private System.Windows.Forms.Button _Button12;

	[AccessedThroughProperty("Button1")]
	private System.Windows.Forms.Button _Button1;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("BAplicarC")]
	private System.Windows.Forms.Button _BAplicarC;

	[AccessedThroughProperty("BCancelarC")]
	private System.Windows.Forms.Button _BCancelarC;

	[AccessedThroughProperty("BModificarC")]
	private System.Windows.Forms.Button _BModificarC;

	[AccessedThroughProperty("BAceptarC")]
	private System.Windows.Forms.Button _BAceptarC;

	[AccessedThroughProperty("DGVContenidosE")]
	private DataGridView _DGVContenidosE;

	[AccessedThroughProperty("GBSeleccionC")]
	private System.Windows.Forms.GroupBox _GBSeleccionC;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("TBHastaC")]
	private System.Windows.Forms.TextBox _TBHastaC;

	[AccessedThroughProperty("TBDesdeC")]
	private System.Windows.Forms.TextBox _TBDesdeC;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[AccessedThroughProperty("DTPFechaC")]
	private DateTimePicker _DTPFechaC;

	[AccessedThroughProperty("BExPac")]
	private System.Windows.Forms.Button _BExPac;

	[AccessedThroughProperty("DGVContenidosP")]
	private DataGridView _DGVContenidosP;

	[AccessedThroughProperty("Label20")]
	private System.Windows.Forms.Label _Label20;

	[AccessedThroughProperty("DTPFechaT")]
	private DateTimePicker _DTPFechaT;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("Label21")]
	private System.Windows.Forms.Label _Label21;

	[AccessedThroughProperty("BRepararC")]
	private System.Windows.Forms.Button _BRepararC;

	[AccessedThroughProperty("DTPFechaC2")]
	private DateTimePicker _DTPFechaC2;

	[AccessedThroughProperty("CBExamenes")]
	private ComboBox _CBExamenes;

	[AccessedThroughProperty("Label22")]
	private System.Windows.Forms.Label _Label22;

	[AccessedThroughProperty("CBOrigen")]
	private ComboBox _CBOrigen;

	[AccessedThroughProperty("Label23")]
	private System.Windows.Forms.Label _Label23;

	[AccessedThroughProperty("CBDestino")]
	private ComboBox _CBDestino;

	[AccessedThroughProperty("Label24")]
	private System.Windows.Forms.Label _Label24;

	[AccessedThroughProperty("RBUno")]
	private RadioButton _RBUno;

	[AccessedThroughProperty("RBMes")]
	private RadioButton _RBMes;

	[AccessedThroughProperty("RBIni")]
	private RadioButton _RBIni;

	[AccessedThroughProperty("CBIni")]
	private ComboBox _CBIni;

	[AccessedThroughProperty("CBAA")]
	private ComboBox _CBAA;

	[AccessedThroughProperty("CBMM")]
	private ComboBox _CBMM;

	[AccessedThroughProperty("TBIni")]
	private System.Windows.Forms.TextBox _TBIni;

	[AccessedThroughProperty("TBMes")]
	private System.Windows.Forms.TextBox _TBMes;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("Button13")]
	private System.Windows.Forms.Button _Button13;

	[AccessedThroughProperty("CHBorrarProc")]
	private System.Windows.Forms.CheckBox _CHBorrarProc;

	[AccessedThroughProperty("Button17")]
	private System.Windows.Forms.Button _Button17;

	[AccessedThroughProperty("Button16")]
	private System.Windows.Forms.Button _Button16;

	[AccessedThroughProperty("Button15")]
	private System.Windows.Forms.Button _Button15;

	[AccessedThroughProperty("Button14")]
	private System.Windows.Forms.Button _Button14;

	[AccessedThroughProperty("Button18")]
	private System.Windows.Forms.Button _Button18;

	[AccessedThroughProperty("Button19")]
	private System.Windows.Forms.Button _Button19;

	[AccessedThroughProperty("DTPHasta")]
	private DateTimePicker _DTPHasta;

	[AccessedThroughProperty("DTPDesde")]
	private DateTimePicker _DTPDesde;

	[AccessedThroughProperty("Label26")]
	private System.Windows.Forms.Label _Label26;

	[AccessedThroughProperty("Label27")]
	private System.Windows.Forms.Label _Label27;

	[AccessedThroughProperty("TBResultados")]
	private System.Windows.Forms.TextBox _TBResultados;

	[AccessedThroughProperty("TBExamen")]
	private System.Windows.Forms.TextBox _TBExamen;

	[AccessedThroughProperty("Button20")]
	private System.Windows.Forms.Button _Button20;

	[AccessedThroughProperty("Button21")]
	private System.Windows.Forms.Button _Button21;

	[AccessedThroughProperty("Button22")]
	private System.Windows.Forms.Button _Button22;

	[AccessedThroughProperty("Label28")]
	private System.Windows.Forms.Label _Label28;

	[AccessedThroughProperty("Button23")]
	private System.Windows.Forms.Button _Button23;

	[AccessedThroughProperty("TBProc")]
	private System.Windows.Forms.TextBox _TBProc;

	[AccessedThroughProperty("Button25")]
	private System.Windows.Forms.Button _Button25;

	[AccessedThroughProperty("Button24")]
	private System.Windows.Forms.Button _Button24;

	[AccessedThroughProperty("Button30")]
	private System.Windows.Forms.Button _Button30;

	[AccessedThroughProperty("TabPage12")]
	private TabPage _TabPage12;

	[AccessedThroughProperty("Label35")]
	private System.Windows.Forms.Label _Label35;

	[AccessedThroughProperty("Label34")]
	private System.Windows.Forms.Label _Label34;

	[AccessedThroughProperty("Button29")]
	private System.Windows.Forms.Button _Button29;

	[AccessedThroughProperty("Label30")]
	private System.Windows.Forms.Label _Label30;

	[AccessedThroughProperty("Label29")]
	private System.Windows.Forms.Label _Label29;

	[AccessedThroughProperty("TBMt")]
	private System.Windows.Forms.TextBox _TBMt;

	[AccessedThroughProperty("TBMi")]
	private System.Windows.Forms.TextBox _TBMi;

	[AccessedThroughProperty("TBAt")]
	private System.Windows.Forms.TextBox _TBAt;

	[AccessedThroughProperty("TBAi")]
	private System.Windows.Forms.TextBox _TBAi;

	[AccessedThroughProperty("Button28")]
	private System.Windows.Forms.Button _Button28;

	[AccessedThroughProperty("Button27")]
	private System.Windows.Forms.Button _Button27;

	[AccessedThroughProperty("PB")]
	private ProgressBar _PB;

	[AccessedThroughProperty("Button31")]
	private System.Windows.Forms.Button _Button31;

	[AccessedThroughProperty("TBMax")]
	private System.Windows.Forms.TextBox _TBMax;

	[AccessedThroughProperty("TBMin")]
	private System.Windows.Forms.TextBox _TBMin;

	[AccessedThroughProperty("TBCodigo")]
	private System.Windows.Forms.TextBox _TBCodigo;

	[AccessedThroughProperty("Button34")]
	private System.Windows.Forms.Button _Button34;

	[AccessedThroughProperty("Button33")]
	private System.Windows.Forms.Button _Button33;

	[AccessedThroughProperty("Button32")]
	private System.Windows.Forms.Button _Button32;

	[AccessedThroughProperty("Button26")]
	private System.Windows.Forms.Button _Button26;

	[AccessedThroughProperty("Button37")]
	private System.Windows.Forms.Button _Button37;

	[AccessedThroughProperty("RBN")]
	private RadioButton _RBN;

	[AccessedThroughProperty("RBV")]
	private RadioButton _RBV;

	[AccessedThroughProperty("RBT")]
	private RadioButton _RBT;

	[AccessedThroughProperty("GroupBox4")]
	private System.Windows.Forms.GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private System.Windows.Forms.GroupBox _GroupBox5;

	[AccessedThroughProperty("RBE")]
	private RadioButton _RBE;

	[AccessedThroughProperty("RBS")]
	private RadioButton _RBS;

	[AccessedThroughProperty("TBCodExa")]
	private System.Windows.Forms.TextBox _TBCodExa;

	[AccessedThroughProperty("Button35")]
	private System.Windows.Forms.Button _Button35;

	[AccessedThroughProperty("Button38")]
	private System.Windows.Forms.Button _Button38;

	[AccessedThroughProperty("Button36")]
	private System.Windows.Forms.Button _Button36;

	[AccessedThroughProperty("Button39")]
	private System.Windows.Forms.Button _Button39;

	[AccessedThroughProperty("Button40")]
	private System.Windows.Forms.Button _Button40;

	[AccessedThroughProperty("Label32")]
	private System.Windows.Forms.Label _Label32;

	[AccessedThroughProperty("Label31")]
	private System.Windows.Forms.Label _Label31;

	[AccessedThroughProperty("TBCMax")]
	private System.Windows.Forms.TextBox _TBCMax;

	[AccessedThroughProperty("TBCMin")]
	private System.Windows.Forms.TextBox _TBCMin;

	[AccessedThroughProperty("TBPos")]
	private System.Windows.Forms.TextBox _TBPos;

	[AccessedThroughProperty("TBCodPer")]
	private System.Windows.Forms.TextBox _TBCodPer;

	[AccessedThroughProperty("Button41")]
	private System.Windows.Forms.Button _Button41;

	[AccessedThroughProperty("Button42")]
	private System.Windows.Forms.Button _Button42;

	[AccessedThroughProperty("Button43")]
	private System.Windows.Forms.Button _Button43;

	[AccessedThroughProperty("TBArchivo")]
	private System.Windows.Forms.TextBox _TBArchivo;

	[AccessedThroughProperty("Button44")]
	private System.Windows.Forms.Button _Button44;

	[AccessedThroughProperty("Label36")]
	private System.Windows.Forms.Label _Label36;

	[AccessedThroughProperty("Label33")]
	private System.Windows.Forms.Label _Label33;

	[AccessedThroughProperty("TBN")]
	private System.Windows.Forms.TextBox _TBN;

	[AccessedThroughProperty("Button45")]
	private System.Windows.Forms.Button _Button45;

	[AccessedThroughProperty("Button46")]
	private System.Windows.Forms.Button _Button46;

	[AccessedThroughProperty("Button47")]
	private System.Windows.Forms.Button _Button47;

	[AccessedThroughProperty("Button48")]
	private System.Windows.Forms.Button _Button48;

	[AccessedThroughProperty("GroupBox6")]
	private System.Windows.Forms.GroupBox _GroupBox6;

	[AccessedThroughProperty("Button49")]
	private System.Windows.Forms.Button _Button49;

	[AccessedThroughProperty("TBTabla")]
	private System.Windows.Forms.TextBox _TBTabla;

	[AccessedThroughProperty("Label39")]
	private System.Windows.Forms.Label _Label39;

	[AccessedThroughProperty("Label38")]
	private System.Windows.Forms.Label _Label38;

	[AccessedThroughProperty("Label37")]
	private System.Windows.Forms.Label _Label37;

	[AccessedThroughProperty("TBLinea")]
	private System.Windows.Forms.TextBox _TBLinea;

	[AccessedThroughProperty("TBUnicoI")]
	private System.Windows.Forms.TextBox _TBUnicoI;

	[AccessedThroughProperty("Button50")]
	private System.Windows.Forms.Button _Button50;

	[AccessedThroughProperty("TBUnicoT")]
	private System.Windows.Forms.TextBox _TBUnicoT;

	[AccessedThroughProperty("Button51")]
	private System.Windows.Forms.Button _Button51;

	[AccessedThroughProperty("Button52")]
	private System.Windows.Forms.Button _Button52;

	[AccessedThroughProperty("Button53")]
	private System.Windows.Forms.Button _Button53;

	[AccessedThroughProperty("Button54")]
	private System.Windows.Forms.Button _Button54;

	[AccessedThroughProperty("Button55")]
	private System.Windows.Forms.Button _Button55;

	[AccessedThroughProperty("Button56")]
	private System.Windows.Forms.Button _Button56;

	[AccessedThroughProperty("Button57")]
	private System.Windows.Forms.Button _Button57;

	private string servidorlab;

	private string servidorweb;

	private string servidorweb2;

	private string version;

	private string ncorrel;

	private string ipftp;

	private string subdominioftp;

	private string usuarioftp;

	private string claveftp;

	private string ipweb;

	private string catalogoweb;

	private string usuarioweb;

	private string claveweb;

	private bool volumen;

	private bool dual;

	private DateTime finicio;

	private const int indice = 16;

	internal virtual System.Windows.Forms.GroupBox GBSeleccionR
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSeleccionR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSeleccionR = value;
		}
	}

	internal virtual System.Windows.Forms.Label LOHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _LOHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LOHasta = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHasta = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDesde = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LRango
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRango;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRango = value;
		}
	}

	internal virtual DateTimePicker DTPFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFecha = value;
		}
	}

	internal virtual System.Windows.Forms.Button BAplicarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicarR != null)
			{
				_BAplicarR.Click -= BAplicarR_Click;
			}
			_BAplicarR = value;
			if (_BAplicarR != null)
			{
				_BAplicarR.Click += BAplicarR_Click;
			}
		}
	}

	internal virtual DataGridView DGVResultados
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVResultados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVResultados != null)
			{
				_DGVResultados.CellBeginEdit -= DGVResultados_CellBeginEdit;
			}
			_DGVResultados = value;
			if (_DGVResultados != null)
			{
				_DGVResultados.CellBeginEdit += DGVResultados_CellBeginEdit;
			}
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BCancelarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarR != null)
			{
				_BCancelarR.Click -= BCancelarR_Click;
			}
			_BCancelarR = value;
			if (_BCancelarR != null)
			{
				_BCancelarR.Click += BCancelarR_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BModificarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarR != null)
			{
				_BModificarR.Click -= BModificarR_Click;
			}
			_BModificarR = value;
			if (_BModificarR != null)
			{
				_BModificarR.Click += BModificarR_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarR != null)
			{
				_BAceptarR.Click -= BAceptarR_Click;
			}
			_BAceptarR = value;
			if (_BAceptarR != null)
			{
				_BAceptarR.Click += BAceptarR_Click;
			}
		}
	}

	internal virtual ComboBox CBExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBExamen = value;
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button5 != null)
			{
				_Button5.Click -= Button5_Click;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				_Button5.Click += Button5_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button4 != null)
			{
				_Button4.Click -= Button4_Click;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.Click += Button4_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button3 != null)
			{
				_Button3.Click -= Button3_Click;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += Button3_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual ComboBox CBBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBBase != null)
			{
				_CBBase.SelectedIndexChanged -= CBBase_SelectedIndexChanged;
			}
			_CBBase = value;
			if (_CBBase != null)
			{
				_CBBase.SelectedIndexChanged += CBBase_SelectedIndexChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBSql
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSql;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSql = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBClave
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBClave = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuario = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCatalogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCatalogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCatalogo = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBServidor = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBMdb
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBMdb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBMdb = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombre = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBRuta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRuta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRuta = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHBorrarExs
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBorrarExs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBorrarExs = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPuntos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPuntos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPuntos = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHBorrarSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBorrarSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBorrarSec = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button6 != null)
			{
				_Button6.Click -= Button6_Click;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				_Button6.Click += Button6_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button7 != null)
			{
				_Button7.Click -= Button7_Click;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.Click += Button7_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBOrigen = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button8 != null)
			{
				_Button8.Click -= Button8_Click;
			}
			_Button8 = value;
			if (_Button8 != null)
			{
				_Button8.Click += Button8_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual System.Windows.Forms.ListBox ListBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ListBox1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDestino = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button9 != null)
			{
				_Button9.Click -= Button9_Click;
			}
			_Button9 = value;
			if (_Button9 != null)
			{
				_Button9.Click += Button9_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNn
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNn = value;
		}
	}

	internal virtual TabPage TabPage4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage4 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button10 != null)
			{
				_Button10.Click -= Button10_Click;
			}
			_Button10 = value;
			if (_Button10 != null)
			{
				_Button10.Click += Button10_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBClaveH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClaveH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBClaveH = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUsuarioH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioH = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCatalogoH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCatalogoH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCatalogoH = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBServidorH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBServidorH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBServidorH = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual DataGridView DGVOrdenesLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVOrdenesLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVOrdenesLU = value;
		}
	}

	internal virtual DataGridView DGVOrdenesLUU
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVOrdenesLUU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVOrdenesLUU = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button11 != null)
			{
				_Button11.Click -= Button11_Click;
			}
			_Button11 = value;
			if (_Button11 != null)
			{
				_Button11.Click += Button11_Click;
			}
		}
	}

	internal virtual DataGridView DGVPacientesLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPacientesLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVPacientesLU = value;
		}
	}

	internal virtual DataGridView DGVLogsLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVLogsLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVLogsLU = value;
		}
	}

	internal virtual DataGridView DGVPeticionesLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPeticionesLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVPeticionesLU = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNOrdenesLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNOrdenesLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNOrdenesLU = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNOrdenesLUU
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNOrdenesLUU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNOrdenesLUU = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNLogsLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNLogsLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNLogsLU = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNPeticionesLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNPeticionesLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNPeticionesLU = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNPacientesLU
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNPacientesLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNPacientesLU = value;
		}
	}

	internal virtual TabControl TabControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl2 = value;
		}
	}

	internal virtual TabPage TabPage5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage5 = value;
		}
	}

	internal virtual TabPage TabPage6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage6 = value;
		}
	}

	internal virtual TabPage TabPage7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage7 = value;
		}
	}

	internal virtual TabPage TabPage8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage8 = value;
		}
	}

	internal virtual TabPage TabPage9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage9 = value;
		}
	}

	internal virtual TabPage TabPage10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage10 = value;
		}
	}

	internal virtual DataGridView DGVProcedenciasL
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVProcedenciasL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVProcedenciasL = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNProcedenciasL
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNProcedenciasL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNProcedenciasL = value;
		}
	}

	internal virtual TabPage TabPage11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage11 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button12 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BAplicarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicarC != null)
			{
				_BAplicarC.Click -= BAplicarC_Click;
			}
			_BAplicarC = value;
			if (_BAplicarC != null)
			{
				_BAplicarC.Click += BAplicarC_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCancelarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarC != null)
			{
				_BCancelarC.Click -= BCancelarC_Click;
			}
			_BCancelarC = value;
			if (_BCancelarC != null)
			{
				_BCancelarC.Click += BCancelarC_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BModificarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarC != null)
			{
				_BModificarC.Click -= BModificarC_Click;
			}
			_BModificarC = value;
			if (_BModificarC != null)
			{
				_BModificarC.Click += BModificarC_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarC != null)
			{
				_BAceptarC.Click -= BAceptarC_Click;
			}
			_BAceptarC = value;
			if (_BAceptarC != null)
			{
				_BAceptarC.Click += BAceptarC_Click;
			}
		}
	}

	internal virtual DataGridView DGVContenidosE
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVContenidosE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVContenidosE != null)
			{
				_DGVContenidosE.CellBeginEdit -= DGVContenidosE_CellBeginEdit;
			}
			_DGVContenidosE = value;
			if (_DGVContenidosE != null)
			{
				_DGVContenidosE.CellBeginEdit += DGVContenidosE_CellBeginEdit;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBSeleccionC
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSeleccionC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSeleccionC = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBHastaC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHastaC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHastaC = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBDesdeC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDesdeC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDesdeC = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual DateTimePicker DTPFechaC
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaC = value;
		}
	}

	internal virtual System.Windows.Forms.Button BExPac
	{
		[DebuggerNonUserCode]
		get
		{
			return _BExPac;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BExPac != null)
			{
				_BExPac.Click -= BExPac_Click;
			}
			_BExPac = value;
			if (_BExPac != null)
			{
				_BExPac.Click += BExPac_Click;
			}
		}
	}

	internal virtual DataGridView DGVContenidosP
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVContenidosP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVContenidosP != null)
			{
				_DGVContenidosP.CellBeginEdit -= DGVContenidosP_CellBeginEdit;
			}
			_DGVContenidosP = value;
			if (_DGVContenidosP != null)
			{
				_DGVContenidosP.CellBeginEdit += DGVContenidosP_CellBeginEdit;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual DateTimePicker DTPFechaT
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaT = value;
		}
	}

	internal virtual DateTimePicker DTPFechaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaI = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BRepararC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRepararC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRepararC != null)
			{
				_BRepararC.Click -= BRepararC_Click;
			}
			_BRepararC = value;
			if (_BRepararC != null)
			{
				_BRepararC.Click += BRepararC_Click;
			}
		}
	}

	internal virtual DateTimePicker DTPFechaC2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaC2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaC2 = value;
		}
	}

	internal virtual ComboBox CBExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBExamenes = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual ComboBox CBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBOrigen = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual ComboBox CBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBDestino = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual RadioButton RBUno
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBUno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBUno = value;
		}
	}

	internal virtual RadioButton RBMes
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBMes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBMes = value;
		}
	}

	internal virtual RadioButton RBIni
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIni;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIni = value;
		}
	}

	internal virtual ComboBox CBIni
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBIni;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBIni = value;
		}
	}

	internal virtual ComboBox CBAA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBAA = value;
		}
	}

	internal virtual ComboBox CBMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBMM = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBIni
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIni;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIni = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMes = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button13 != null)
			{
				_Button13.Click -= Button13_Click;
			}
			_Button13 = value;
			if (_Button13 != null)
			{
				_Button13.Click += Button13_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHBorrarProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBorrarProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBorrarProc = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button17 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button16 != null)
			{
				_Button16.Click -= Button16_Click;
			}
			_Button16 = value;
			if (_Button16 != null)
			{
				_Button16.Click += Button16_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button15 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button14 != null)
			{
				_Button14.Click -= Button14_Click;
			}
			_Button14 = value;
			if (_Button14 != null)
			{
				_Button14.Click += Button14_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button18 != null)
			{
				_Button18.Click -= Button18_Click;
			}
			_Button18 = value;
			if (_Button18 != null)
			{
				_Button18.Click += Button18_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button19 != null)
			{
				_Button19.Click -= Button19_Click;
			}
			_Button19 = value;
			if (_Button19 != null)
			{
				_Button19.Click += Button19_Click;
			}
		}
	}

	internal virtual DateTimePicker DTPHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHasta = value;
		}
	}

	internal virtual DateTimePicker DTPDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesde = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBResultados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBResultados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBResultados = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExamen = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button20 != null)
			{
				_Button20.Click -= Button20_Click;
			}
			_Button20 = value;
			if (_Button20 != null)
			{
				_Button20.Click += Button20_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button21 != null)
			{
				_Button21.Click -= Button21_Click;
			}
			_Button21 = value;
			if (_Button21 != null)
			{
				_Button21.Click += Button21_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button22 != null)
			{
				_Button22.Click -= Button22_Click;
			}
			_Button22 = value;
			if (_Button22 != null)
			{
				_Button22.Click += Button22_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button23 != null)
			{
				_Button23.Click -= Button23_Click;
			}
			_Button23 = value;
			if (_Button23 != null)
			{
				_Button23.Click += Button23_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBProc = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button25 != null)
			{
				_Button25.Click -= Button25_Click;
			}
			_Button25 = value;
			if (_Button25 != null)
			{
				_Button25.Click += Button25_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button24 != null)
			{
				_Button24.Click -= Button24_Click;
			}
			_Button24 = value;
			if (_Button24 != null)
			{
				_Button24.Click += Button24_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button30 != null)
			{
				_Button30.Click -= Button30_Click;
			}
			_Button30 = value;
			if (_Button30 != null)
			{
				_Button30.Click += Button30_Click;
			}
		}
	}

	internal virtual TabPage TabPage12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage12 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button29 != null)
			{
				_Button29.Click -= Button29_Click;
			}
			_Button29 = value;
			if (_Button29 != null)
			{
				_Button29.Click += Button29_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMt = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMi
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMi = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBAt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAt = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBAi
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAi = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button28 != null)
			{
				_Button28.Click -= Button28_Click;
			}
			_Button28 = value;
			if (_Button28 != null)
			{
				_Button28.Click += Button28_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button27 != null)
			{
				_Button27.Click -= Button27_Click;
			}
			_Button27 = value;
			if (_Button27 != null)
			{
				_Button27.Click += Button27_Click;
			}
		}
	}

	internal virtual ProgressBar PB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PB = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button31 != null)
			{
				_Button31.Click -= Button31_Click;
			}
			_Button31 = value;
			if (_Button31 != null)
			{
				_Button31.Click += Button31_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMax = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMin = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button34 != null)
			{
				_Button34.Click -= Button34_Click;
			}
			_Button34 = value;
			if (_Button34 != null)
			{
				_Button34.Click += Button34_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button33 != null)
			{
				_Button33.Click -= Button33_Click;
			}
			_Button33 = value;
			if (_Button33 != null)
			{
				_Button33.Click += Button33_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button32 != null)
			{
				_Button32.Click -= Button32_Click;
			}
			_Button32 = value;
			if (_Button32 != null)
			{
				_Button32.Click += Button32_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button26 != null)
			{
				_Button26.Click -= Button26_Click;
			}
			_Button26 = value;
			if (_Button26 != null)
			{
				_Button26.Click += Button26_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button37 != null)
			{
				_Button37.Click -= Button27_Click;
			}
			_Button37 = value;
			if (_Button37 != null)
			{
				_Button37.Click += Button27_Click;
			}
		}
	}

	internal virtual RadioButton RBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBN = value;
		}
	}

	internal virtual RadioButton RBV
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBV = value;
		}
	}

	internal virtual RadioButton RBT
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBT = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual RadioButton RBE
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBE = value;
		}
	}

	internal virtual RadioButton RBS
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBS = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCodExa
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodExa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodExa = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button35 != null)
			{
				_Button35.Click -= Button35_Click;
			}
			_Button35 = value;
			if (_Button35 != null)
			{
				_Button35.Click += Button35_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button38 != null)
			{
				_Button38.Click -= Button38_Click;
			}
			_Button38 = value;
			if (_Button38 != null)
			{
				_Button38.Click += Button38_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button36 != null)
			{
				_Button36.Click -= Button36_Click;
			}
			_Button36 = value;
			if (_Button36 != null)
			{
				_Button36.Click += Button36_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button39 != null)
			{
				_Button39.Click -= Button39_Click;
			}
			_Button39 = value;
			if (_Button39 != null)
			{
				_Button39.Click += Button39_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button40 != null)
			{
				_Button40.Click -= Button40_Click;
			}
			_Button40 = value;
			if (_Button40 != null)
			{
				_Button40.Click += Button40_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCMax = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCMin = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPos = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCodPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodPer = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button41 != null)
			{
				_Button41.Click -= Button41_Click;
			}
			_Button41 = value;
			if (_Button41 != null)
			{
				_Button41.Click += Button41_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button42 != null)
			{
				_Button42.Click -= Button42_Click;
			}
			_Button42 = value;
			if (_Button42 != null)
			{
				_Button42.Click += Button42_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button43 != null)
			{
				_Button43.Click -= Button43_Click;
			}
			_Button43 = value;
			if (_Button43 != null)
			{
				_Button43.Click += Button43_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBArchivo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBArchivo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBArchivo = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button44 != null)
			{
				_Button44.Click -= Button44_Click;
			}
			_Button44 = value;
			if (_Button44 != null)
			{
				_Button44.Click += Button44_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBN = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button45 != null)
			{
				_Button45.Click -= Button45_Click;
			}
			_Button45 = value;
			if (_Button45 != null)
			{
				_Button45.Click += Button45_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button46 != null)
			{
				_Button46.Click -= Button46_Click;
			}
			_Button46 = value;
			if (_Button46 != null)
			{
				_Button46.Click += Button46_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button47 != null)
			{
				_Button47.Click -= Button47_Click;
			}
			_Button47 = value;
			if (_Button47 != null)
			{
				_Button47.Click += Button47_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button48 != null)
			{
				_Button48.Click -= Button48_Click;
			}
			_Button48 = value;
			if (_Button48 != null)
			{
				_Button48.Click += Button48_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button49 != null)
			{
				_Button49.Click -= Button49_Click;
			}
			_Button49 = value;
			if (_Button49 != null)
			{
				_Button49.Click += Button49_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBTabla
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTabla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTabla = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBLinea
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLinea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLinea = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUnicoI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUnicoI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUnicoI = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button50 != null)
			{
				_Button50.Click -= Button50_Click;
			}
			_Button50 = value;
			if (_Button50 != null)
			{
				_Button50.Click += Button50_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUnicoT
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUnicoT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUnicoT = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button51 != null)
			{
				_Button51.Click -= Button51_Click;
			}
			_Button51 = value;
			if (_Button51 != null)
			{
				_Button51.Click += Button51_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button52 != null)
			{
				_Button52.Click -= Button52_Click;
			}
			_Button52 = value;
			if (_Button52 != null)
			{
				_Button52.Click += Button52_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button53 != null)
			{
				_Button53.Click -= Button53_Click;
			}
			_Button53 = value;
			if (_Button53 != null)
			{
				_Button53.Click += Button53_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button54 != null)
			{
				_Button54.Click -= Button54_Click;
			}
			_Button54 = value;
			if (_Button54 != null)
			{
				_Button54.Click += Button54_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button55
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button55 != null)
			{
				_Button55.Click -= Button55_Click;
			}
			_Button55 = value;
			if (_Button55 != null)
			{
				_Button55.Click += Button55_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button56 != null)
			{
				_Button56.Click -= Button56_Click;
			}
			_Button56 = value;
			if (_Button56 != null)
			{
				_Button56.Click += Button56_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button57
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button57 != null)
			{
				_Button57.Click -= Button57_Click;
			}
			_Button57 = value;
			if (_Button57 != null)
			{
				_Button57.Click += Button57_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Soporte()
	{
		Load += OperacionOrd_Load;
		__ENCList.Add(new WeakReference(this));
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.GBSeleccionR = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.CBExamen = new System.Windows.Forms.ComboBox();
		this.LOHasta = new System.Windows.Forms.Label();
		this.TBHasta = new System.Windows.Forms.TextBox();
		this.TBDesde = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.LRango = new System.Windows.Forms.Label();
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this._BAplicarR = new System.Windows.Forms.Button();
		this._BAplicarR.Click += new System.EventHandler(this.BAplicarR_Click);
		this._DGVResultados = new System.Windows.Forms.DataGridView();
		this._DGVResultados.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVResultados_CellBeginEdit);
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this._BCancelarR = new System.Windows.Forms.Button();
		this._BCancelarR.Click += new System.EventHandler(this.BCancelarR_Click);
		this._BModificarR = new System.Windows.Forms.Button();
		this._BModificarR.Click += new System.EventHandler(this.BModificarR_Click);
		this._BAceptarR = new System.Windows.Forms.Button();
		this._BAceptarR.Click += new System.EventHandler(this.BAceptarR_Click);
		this.TabPage11 = new System.Windows.Forms.TabPage();
		this._BRepararC = new System.Windows.Forms.Button();
		this._BRepararC.Click += new System.EventHandler(this.BRepararC_Click);
		this._BExPac = new System.Windows.Forms.Button();
		this._BExPac.Click += new System.EventHandler(this.BExPac_Click);
		this._BAplicarC = new System.Windows.Forms.Button();
		this._BAplicarC.Click += new System.EventHandler(this.BAplicarC_Click);
		this._BCancelarC = new System.Windows.Forms.Button();
		this._BCancelarC.Click += new System.EventHandler(this.BCancelarC_Click);
		this._BModificarC = new System.Windows.Forms.Button();
		this._BModificarC.Click += new System.EventHandler(this.BModificarC_Click);
		this._BAceptarC = new System.Windows.Forms.Button();
		this._BAceptarC.Click += new System.EventHandler(this.BAceptarC_Click);
		this.GBSeleccionC = new System.Windows.Forms.GroupBox();
		this.DTPFechaC2 = new System.Windows.Forms.DateTimePicker();
		this.Label17 = new System.Windows.Forms.Label();
		this.TBHastaC = new System.Windows.Forms.TextBox();
		this.TBDesdeC = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.DTPFechaC = new System.Windows.Forms.DateTimePicker();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this._DGVContenidosP = new System.Windows.Forms.DataGridView();
		this._DGVContenidosP.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVContenidosP_CellBeginEdit);
		this._DGVContenidosE = new System.Windows.Forms.DataGridView();
		this._DGVContenidosE.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVContenidosE_CellBeginEdit);
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this._Button45 = new System.Windows.Forms.Button();
		this._Button45.Click += new System.EventHandler(this.Button45_Click);
		this.Label36 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.TBN = new System.Windows.Forms.TextBox();
		this._Button44 = new System.Windows.Forms.Button();
		this._Button44.Click += new System.EventHandler(this.Button44_Click);
		this.TBArchivo = new System.Windows.Forms.TextBox();
		this._Button43 = new System.Windows.Forms.Button();
		this._Button43.Click += new System.EventHandler(this.Button43_Click);
		this._Button39 = new System.Windows.Forms.Button();
		this._Button39.Click += new System.EventHandler(this.Button39_Click);
		this.Label28 = new System.Windows.Forms.Label();
		this._Button22 = new System.Windows.Forms.Button();
		this._Button22.Click += new System.EventHandler(this.Button22_Click);
		this._Button21 = new System.Windows.Forms.Button();
		this._Button21.Click += new System.EventHandler(this.Button21_Click);
		this.TBExamen = new System.Windows.Forms.TextBox();
		this._Button20 = new System.Windows.Forms.Button();
		this._Button20.Click += new System.EventHandler(this.Button20_Click);
		this.TBResultados = new System.Windows.Forms.TextBox();
		this._Button19 = new System.Windows.Forms.Button();
		this._Button19.Click += new System.EventHandler(this.Button19_Click);
		this.DTPHasta = new System.Windows.Forms.DateTimePicker();
		this.DTPDesde = new System.Windows.Forms.DateTimePicker();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this._Button18 = new System.Windows.Forms.Button();
		this._Button18.Click += new System.EventHandler(this.Button18_Click);
		this.Button17 = new System.Windows.Forms.Button();
		this._Button16 = new System.Windows.Forms.Button();
		this._Button16.Click += new System.EventHandler(this.Button16_Click);
		this.Button15 = new System.Windows.Forms.Button();
		this._Button14 = new System.Windows.Forms.Button();
		this._Button14.Click += new System.EventHandler(this.Button14_Click);
		this.CHBorrarProc = new System.Windows.Forms.CheckBox();
		this.Label11 = new System.Windows.Forms.Label();
		this._Button13 = new System.Windows.Forms.Button();
		this._Button13.Click += new System.EventHandler(this.Button13_Click);
		this.CBDestino = new System.Windows.Forms.ComboBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.CBOrigen = new System.Windows.Forms.ComboBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.CBExamenes = new System.Windows.Forms.ComboBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.DTPFechaT = new System.Windows.Forms.DateTimePicker();
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.CHBorrarSec = new System.Windows.Forms.CheckBox();
		this._Button6 = new System.Windows.Forms.Button();
		this._Button6.Click += new System.EventHandler(this.Button6_Click);
		this.CHPuntos = new System.Windows.Forms.CheckBox();
		this.CHBorrarExs = new System.Windows.Forms.CheckBox();
		this.GBSql = new System.Windows.Forms.GroupBox();
		this.TBClave = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBUsuario = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBCatalogo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBServidor = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._CBBase = new System.Windows.Forms.ComboBox();
		this._CBBase.SelectedIndexChanged += new System.EventHandler(this.CBBase_SelectedIndexChanged);
		this.Label1 = new System.Windows.Forms.Label();
		this._Button5 = new System.Windows.Forms.Button();
		this._Button5.Click += new System.EventHandler(this.Button5_Click);
		this._Button4 = new System.Windows.Forms.Button();
		this._Button4.Click += new System.EventHandler(this.Button4_Click);
		this._Button3 = new System.Windows.Forms.Button();
		this._Button3.Click += new System.EventHandler(this.Button3_Click);
		this.GBMdb = new System.Windows.Forms.GroupBox();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBRuta = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TabPage4 = new System.Windows.Forms.TabPage();
		this.TabControl2 = new System.Windows.Forms.TabControl();
		this.TabPage10 = new System.Windows.Forms.TabPage();
		this.DGVProcedenciasL = new System.Windows.Forms.DataGridView();
		this.LNProcedenciasL = new System.Windows.Forms.Label();
		this.TabPage5 = new System.Windows.Forms.TabPage();
		this.DGVOrdenesLUU = new System.Windows.Forms.DataGridView();
		this.LNOrdenesLUU = new System.Windows.Forms.Label();
		this.TabPage6 = new System.Windows.Forms.TabPage();
		this.DGVOrdenesLU = new System.Windows.Forms.DataGridView();
		this.LNOrdenesLU = new System.Windows.Forms.Label();
		this.TabPage7 = new System.Windows.Forms.TabPage();
		this.DGVPeticionesLU = new System.Windows.Forms.DataGridView();
		this.LNPeticionesLU = new System.Windows.Forms.Label();
		this.TabPage8 = new System.Windows.Forms.TabPage();
		this.DGVLogsLU = new System.Windows.Forms.DataGridView();
		this.LNLogsLU = new System.Windows.Forms.Label();
		this.TabPage9 = new System.Windows.Forms.TabPage();
		this.DGVPacientesLU = new System.Windows.Forms.DataGridView();
		this.LNPacientesLU = new System.Windows.Forms.Label();
		this._Button11 = new System.Windows.Forms.Button();
		this._Button11.Click += new System.EventHandler(this.Button11_Click);
		this._Button10 = new System.Windows.Forms.Button();
		this._Button10.Click += new System.EventHandler(this.Button10_Click);
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TBClaveH = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.TBUsuarioH = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBCatalogoH = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBServidorH = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.TBMax = new System.Windows.Forms.TextBox();
		this.TBMin = new System.Windows.Forms.TextBox();
		this.TBCodigo = new System.Windows.Forms.TextBox();
		this._Button30 = new System.Windows.Forms.Button();
		this._Button30.Click += new System.EventHandler(this.Button30_Click);
		this._Button25 = new System.Windows.Forms.Button();
		this._Button25.Click += new System.EventHandler(this.Button25_Click);
		this._Button24 = new System.Windows.Forms.Button();
		this._Button24.Click += new System.EventHandler(this.Button24_Click);
		this.TBProc = new System.Windows.Forms.TextBox();
		this._Button23 = new System.Windows.Forms.Button();
		this._Button23.Click += new System.EventHandler(this.Button23_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.TBIni = new System.Windows.Forms.TextBox();
		this.TBMes = new System.Windows.Forms.TextBox();
		this.CBMM = new System.Windows.Forms.ComboBox();
		this.CBAA = new System.Windows.Forms.ComboBox();
		this.RBIni = new System.Windows.Forms.RadioButton();
		this.RBUno = new System.Windows.Forms.RadioButton();
		this.RBMes = new System.Windows.Forms.RadioButton();
		this.Label13 = new System.Windows.Forms.Label();
		this.LNn = new System.Windows.Forms.Label();
		this._Button9 = new System.Windows.Forms.Button();
		this._Button9.Click += new System.EventHandler(this.Button9_Click);
		this.CBIni = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBDestino = new System.Windows.Forms.TextBox();
		this.ListBox1 = new System.Windows.Forms.ListBox();
		this._Button8 = new System.Windows.Forms.Button();
		this._Button8.Click += new System.EventHandler(this.Button8_Click);
		this.Label10 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBOrigen = new System.Windows.Forms.TextBox();
		this._Button7 = new System.Windows.Forms.Button();
		this._Button7.Click += new System.EventHandler(this.Button7_Click);
		this.TabPage12 = new System.Windows.Forms.TabPage();
		this._Button56 = new System.Windows.Forms.Button();
		this._Button56.Click += new System.EventHandler(this.Button56_Click);
		this._Button55 = new System.Windows.Forms.Button();
		this._Button55.Click += new System.EventHandler(this.Button55_Click);
		this._Button54 = new System.Windows.Forms.Button();
		this._Button54.Click += new System.EventHandler(this.Button54_Click);
		this._Button53 = new System.Windows.Forms.Button();
		this._Button53.Click += new System.EventHandler(this.Button53_Click);
		this._Button50 = new System.Windows.Forms.Button();
		this._Button50.Click += new System.EventHandler(this.Button50_Click);
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this._Button52 = new System.Windows.Forms.Button();
		this._Button52.Click += new System.EventHandler(this.Button52_Click);
		this._Button51 = new System.Windows.Forms.Button();
		this._Button51.Click += new System.EventHandler(this.Button51_Click);
		this.TBUnicoT = new System.Windows.Forms.TextBox();
		this._Button49 = new System.Windows.Forms.Button();
		this._Button49.Click += new System.EventHandler(this.Button49_Click);
		this.TBTabla = new System.Windows.Forms.TextBox();
		this.Label39 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label37 = new System.Windows.Forms.Label();
		this.TBLinea = new System.Windows.Forms.TextBox();
		this.TBUnicoI = new System.Windows.Forms.TextBox();
		this._Button48 = new System.Windows.Forms.Button();
		this._Button48.Click += new System.EventHandler(this.Button48_Click);
		this._Button47 = new System.Windows.Forms.Button();
		this._Button47.Click += new System.EventHandler(this.Button47_Click);
		this._Button46 = new System.Windows.Forms.Button();
		this._Button46.Click += new System.EventHandler(this.Button46_Click);
		this._Button42 = new System.Windows.Forms.Button();
		this._Button42.Click += new System.EventHandler(this.Button42_Click);
		this._Button41 = new System.Windows.Forms.Button();
		this._Button41.Click += new System.EventHandler(this.Button41_Click);
		this.Label32 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.TBCMax = new System.Windows.Forms.TextBox();
		this.TBCMin = new System.Windows.Forms.TextBox();
		this._Button40 = new System.Windows.Forms.Button();
		this._Button40.Click += new System.EventHandler(this.Button40_Click);
		this._Button38 = new System.Windows.Forms.Button();
		this._Button38.Click += new System.EventHandler(this.Button38_Click);
		this._Button36 = new System.Windows.Forms.Button();
		this._Button36.Click += new System.EventHandler(this.Button36_Click);
		this._Button35 = new System.Windows.Forms.Button();
		this._Button35.Click += new System.EventHandler(this.Button35_Click);
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.TBPos = new System.Windows.Forms.TextBox();
		this.TBCodPer = new System.Windows.Forms.TextBox();
		this.TBCodExa = new System.Windows.Forms.TextBox();
		this.RBE = new System.Windows.Forms.RadioButton();
		this.RBS = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.RBV = new System.Windows.Forms.RadioButton();
		this.RBN = new System.Windows.Forms.RadioButton();
		this.RBT = new System.Windows.Forms.RadioButton();
		this._Button37 = new System.Windows.Forms.Button();
		this._Button37.Click += new System.EventHandler(this.Button27_Click);
		this._Button26 = new System.Windows.Forms.Button();
		this._Button26.Click += new System.EventHandler(this.Button26_Click);
		this._Button34 = new System.Windows.Forms.Button();
		this._Button34.Click += new System.EventHandler(this.Button34_Click);
		this._Button33 = new System.Windows.Forms.Button();
		this._Button33.Click += new System.EventHandler(this.Button33_Click);
		this._Button32 = new System.Windows.Forms.Button();
		this._Button32.Click += new System.EventHandler(this.Button32_Click);
		this._Button31 = new System.Windows.Forms.Button();
		this._Button31.Click += new System.EventHandler(this.Button31_Click);
		this.PB = new System.Windows.Forms.ProgressBar();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this._Button29 = new System.Windows.Forms.Button();
		this._Button29.Click += new System.EventHandler(this.Button29_Click);
		this.Label30 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.TBMt = new System.Windows.Forms.TextBox();
		this.TBMi = new System.Windows.Forms.TextBox();
		this.TBAt = new System.Windows.Forms.TextBox();
		this.TBAi = new System.Windows.Forms.TextBox();
		this._Button28 = new System.Windows.Forms.Button();
		this._Button28.Click += new System.EventHandler(this.Button28_Click);
		this._Button27 = new System.Windows.Forms.Button();
		this._Button27.Click += new System.EventHandler(this.Button27_Click);
		this._Button57 = new System.Windows.Forms.Button();
		this._Button57.Click += new System.EventHandler(this.Button57_Click);
		this.GBSeleccionR.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVResultados).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage11.SuspendLayout();
		this.GBSeleccionC.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVContenidosP).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVContenidosE).BeginInit();
		this.TabPage3.SuspendLayout();
		this.GBSql.SuspendLayout();
		this.GBMdb.SuspendLayout();
		this.TabPage4.SuspendLayout();
		this.TabControl2.SuspendLayout();
		this.TabPage10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVProcedenciasL).BeginInit();
		this.TabPage5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVOrdenesLUU).BeginInit();
		this.TabPage6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVOrdenesLU).BeginInit();
		this.TabPage7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVPeticionesLU).BeginInit();
		this.TabPage8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVLogsLU).BeginInit();
		this.TabPage9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVPacientesLU).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPage12.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
		this.GBSeleccionR.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccionR.Controls.Add(this.GroupBox2);
		this.GBSeleccionR.Controls.Add(this.LOHasta);
		this.GBSeleccionR.Controls.Add(this.TBHasta);
		this.GBSeleccionR.Controls.Add(this.TBDesde);
		this.GBSeleccionR.Controls.Add(this.Label25);
		this.GBSeleccionR.Controls.Add(this.LRango);
		this.GBSeleccionR.Controls.Add(this.DTPFecha);
		System.Windows.Forms.GroupBox gBSeleccionR = this.GBSeleccionR;
		System.Drawing.Point location = new System.Drawing.Point(148, 2);
		gBSeleccionR.Location = location;
		this.GBSeleccionR.Name = "GBSeleccionR";
		System.Windows.Forms.GroupBox gBSeleccionR2 = this.GBSeleccionR;
		System.Drawing.Size size = new System.Drawing.Size(540, 100);
		gBSeleccionR2.Size = size;
		this.GBSeleccionR.TabIndex = 223;
		this.GBSeleccionR.TabStop = false;
		this.GroupBox2.Controls.Add(this.CBExamen);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(313, 16);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(204, 74);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 60;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Examen";
		this.CBExamen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen = this.CBExamen;
		location = new System.Drawing.Point(15, 20);
		cBExamen.Location = location;
		this.CBExamen.MaxDropDownItems = 16;
		this.CBExamen.Name = "CBExamen";
		System.Windows.Forms.ComboBox cBExamen2 = this.CBExamen;
		size = new System.Drawing.Size(175, 21);
		cBExamen2.Size = size;
		this.CBExamen.TabIndex = 26;
		this.LOHasta.AutoSize = true;
		System.Windows.Forms.Label lOHasta = this.LOHasta;
		location = new System.Drawing.Point(173, 70);
		lOHasta.Location = location;
		this.LOHasta.Name = "LOHasta";
		System.Windows.Forms.Label lOHasta2 = this.LOHasta;
		size = new System.Drawing.Size(17, 13);
		lOHasta2.Size = size;
		this.LOHasta.TabIndex = 59;
		this.LOHasta.Text = "al";
		this.TBHasta.BackColor = System.Drawing.SystemColors.Control;
		this.TBHasta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHasta.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHasta = this.TBHasta;
		location = new System.Drawing.Point(193, 63);
		tBHasta.Location = location;
		this.TBHasta.MaxLength = 8;
		this.TBHasta.Name = "TBHasta";
		System.Windows.Forms.TextBox tBHasta2 = this.TBHasta;
		size = new System.Drawing.Size(90, 27);
		tBHasta2.Size = size;
		this.TBHasta.TabIndex = 57;
		this.TBHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBDesde.BackColor = System.Drawing.SystemColors.Control;
		this.TBDesde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDesde.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDesde = this.TBDesde;
		location = new System.Drawing.Point(193, 33);
		tBDesde.Location = location;
		this.TBDesde.MaxLength = 8;
		this.TBDesde.Name = "TBDesde";
		System.Windows.Forms.TextBox tBDesde2 = this.TBDesde;
		size = new System.Drawing.Size(90, 27);
		tBDesde2.Size = size;
		this.TBDesde.TabIndex = 56;
		this.TBDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label = this.Label25;
		location = new System.Drawing.Point(36, 17);
		label.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label2 = this.Label25;
		size = new System.Drawing.Size(111, 13);
		label2.Size = size;
		this.Label25.TabIndex = 55;
		this.Label25.Text = "Fecha de Atención";
		this.LRango.AutoSize = true;
		System.Windows.Forms.Label lRango = this.LRango;
		location = new System.Drawing.Point(177, 17);
		lRango.Location = location;
		this.LRango.Name = "LRango";
		System.Windows.Forms.Label lRango2 = this.LRango;
		size = new System.Drawing.Size(109, 13);
		lRango2.Size = size;
		this.LRango.TabIndex = 54;
		this.LRango.Text = "Número de Orden";
		this.DTPFecha.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(37, 37);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(124, 23);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 52;
		this._BAplicarR.BackColor = System.Drawing.Color.Honeydew;
		this._BAplicarR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicarR = this._BAplicarR;
		location = new System.Drawing.Point(708, 68);
		bAplicarR.Location = location;
		this._BAplicarR.Name = "BAplicarR";
		System.Windows.Forms.Button bAplicarR2 = this._BAplicarR;
		size = new System.Drawing.Size(76, 24);
		bAplicarR2.Size = size;
		this._BAplicarR.TabIndex = 83;
		this._BAplicarR.Text = "Aplicar";
		this._BAplicarR.UseVisualStyleBackColor = false;
		this._DGVResultados.AllowUserToAddRows = false;
		this._DGVResultados.AllowUserToDeleteRows = false;
		this._DGVResultados.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVResultados = this._DGVResultados;
		location = new System.Drawing.Point(8, 112);
		dGVResultados.Location = location;
		this._DGVResultados.Name = "DGVResultados";
		this._DGVResultados.ReadOnly = true;
		this._DGVResultados.RowHeadersWidth = 24;
		this._DGVResultados.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVResultados2 = this._DGVResultados;
		size = new System.Drawing.Size(885, 353);
		dGVResultados2.Size = size;
		this._DGVResultados.TabIndex = 224;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage11);
		this.TabControl1.Controls.Add(this.TabPage3);
		this.TabControl1.Controls.Add(this.TabPage4);
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.TabPage12);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(12, 9);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(912, 532);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 225;
		this.TabPage1.Controls.Add(this._BAplicarR);
		this.TabPage1.Controls.Add(this._BCancelarR);
		this.TabPage1.Controls.Add(this._BModificarR);
		this.TabPage1.Controls.Add(this._BAceptarR);
		this.TabPage1.Controls.Add(this._DGVResultados);
		this.TabPage1.Controls.Add(this.GBSeleccionR);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(904, 506);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Resultados";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarR = this._BCancelarR;
		location = new System.Drawing.Point(753, 474);
		bCancelarR.Location = location;
		this._BCancelarR.Name = "BCancelarR";
		System.Windows.Forms.Button bCancelarR2 = this._BCancelarR;
		size = new System.Drawing.Size(80, 24);
		bCancelarR2.Size = size;
		this._BCancelarR.TabIndex = 227;
		this._BCancelarR.Text = "Cancelar";
		this._BCancelarR.UseVisualStyleBackColor = true;
		this._BCancelarR.Visible = false;
		System.Windows.Forms.Button bModificarR = this._BModificarR;
		location = new System.Drawing.Point(69, 474);
		bModificarR.Location = location;
		this._BModificarR.Name = "BModificarR";
		System.Windows.Forms.Button bModificarR2 = this._BModificarR;
		size = new System.Drawing.Size(80, 24);
		bModificarR2.Size = size;
		this._BModificarR.TabIndex = 225;
		this._BModificarR.Text = "Modificar";
		this._BModificarR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarR = this._BAceptarR;
		location = new System.Drawing.Point(669, 474);
		bAceptarR.Location = location;
		this._BAceptarR.Name = "BAceptarR";
		System.Windows.Forms.Button bAceptarR2 = this._BAceptarR;
		size = new System.Drawing.Size(80, 24);
		bAceptarR2.Size = size;
		this._BAceptarR.TabIndex = 226;
		this._BAceptarR.Text = "Aceptar";
		this._BAceptarR.UseVisualStyleBackColor = true;
		this._BAceptarR.Visible = false;
		this.TabPage11.Controls.Add(this._BRepararC);
		this.TabPage11.Controls.Add(this._BExPac);
		this.TabPage11.Controls.Add(this._BAplicarC);
		this.TabPage11.Controls.Add(this._BCancelarC);
		this.TabPage11.Controls.Add(this._BModificarC);
		this.TabPage11.Controls.Add(this._BAceptarC);
		this.TabPage11.Controls.Add(this.GBSeleccionC);
		this.TabPage11.Controls.Add(this.Button12);
		this.TabPage11.Controls.Add(this.Button1);
		this.TabPage11.Controls.Add(this.Button2);
		this.TabPage11.Controls.Add(this._DGVContenidosP);
		this.TabPage11.Controls.Add(this._DGVContenidosE);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage11;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage11.Name = "TabPage11";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage11;
		size = new System.Drawing.Size(904, 506);
		tabPage5.Size = size;
		this.TabPage11.TabIndex = 4;
		this.TabPage11.Text = "Contenidos";
		this.TabPage11.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bRepararC = this._BRepararC;
		location = new System.Drawing.Point(14, 477);
		bRepararC.Location = location;
		this._BRepararC.Name = "BRepararC";
		System.Windows.Forms.Button bRepararC2 = this._BRepararC;
		size = new System.Drawing.Size(107, 24);
		bRepararC2.Size = size;
		this._BRepararC.TabIndex = 246;
		this._BRepararC.Text = "Reparar Id";
		this._BRepararC.UseVisualStyleBackColor = true;
		this._BExPac.BackColor = System.Drawing.Color.Honeydew;
		this._BExPac.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bExPac = this._BExPac;
		location = new System.Drawing.Point(163, 69);
		bExPac.Location = location;
		this._BExPac.Name = "BExPac";
		System.Windows.Forms.Button bExPac2 = this._BExPac;
		size = new System.Drawing.Size(76, 24);
		bExPac2.Size = size;
		this._BExPac.TabIndex = 244;
		this._BExPac.Text = "Exs./Pacs.";
		this._BExPac.UseVisualStyleBackColor = false;
		this._BAplicarC.BackColor = System.Drawing.Color.Honeydew;
		this._BAplicarC.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicarC = this._BAplicarC;
		location = new System.Drawing.Point(607, 69);
		bAplicarC.Location = location;
		this._BAplicarC.Name = "BAplicarC";
		System.Windows.Forms.Button bAplicarC2 = this._BAplicarC;
		size = new System.Drawing.Size(76, 24);
		bAplicarC2.Size = size;
		this._BAplicarC.TabIndex = 238;
		this._BAplicarC.Text = "Aplicar";
		this._BAplicarC.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button bCancelarC = this._BCancelarC;
		location = new System.Drawing.Point(755, 477);
		bCancelarC.Location = location;
		this._BCancelarC.Name = "BCancelarC";
		System.Windows.Forms.Button bCancelarC2 = this._BCancelarC;
		size = new System.Drawing.Size(80, 24);
		bCancelarC2.Size = size;
		this._BCancelarC.TabIndex = 243;
		this._BCancelarC.Text = "Cancelar";
		this._BCancelarC.UseVisualStyleBackColor = true;
		this._BCancelarC.Visible = false;
		System.Windows.Forms.Button bModificarC = this._BModificarC;
		location = new System.Drawing.Point(159, 477);
		bModificarC.Location = location;
		this._BModificarC.Name = "BModificarC";
		System.Windows.Forms.Button bModificarC2 = this._BModificarC;
		size = new System.Drawing.Size(80, 24);
		bModificarC2.Size = size;
		this._BModificarC.TabIndex = 241;
		this._BModificarC.Text = "Modificar";
		this._BModificarC.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarC = this._BAceptarC;
		location = new System.Drawing.Point(671, 477);
		bAceptarC.Location = location;
		this._BAceptarC.Name = "BAceptarC";
		System.Windows.Forms.Button bAceptarC2 = this._BAceptarC;
		size = new System.Drawing.Size(80, 24);
		bAceptarC2.Size = size;
		this._BAceptarC.TabIndex = 242;
		this._BAceptarC.Text = "Aceptar";
		this._BAceptarC.UseVisualStyleBackColor = true;
		this._BAceptarC.Visible = false;
		this.GBSeleccionC.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccionC.Controls.Add(this.DTPFechaC2);
		this.GBSeleccionC.Controls.Add(this.Label17);
		this.GBSeleccionC.Controls.Add(this.TBHastaC);
		this.GBSeleccionC.Controls.Add(this.TBDesdeC);
		this.GBSeleccionC.Controls.Add(this.Label18);
		this.GBSeleccionC.Controls.Add(this.Label19);
		this.GBSeleccionC.Controls.Add(this.DTPFechaC);
		System.Windows.Forms.GroupBox gBSeleccionC = this.GBSeleccionC;
		location = new System.Drawing.Point(263, 3);
		gBSeleccionC.Location = location;
		this.GBSeleccionC.Name = "GBSeleccionC";
		System.Windows.Forms.GroupBox gBSeleccionC2 = this.GBSeleccionC;
		size = new System.Drawing.Size(318, 100);
		gBSeleccionC2.Size = size;
		this.GBSeleccionC.TabIndex = 239;
		this.GBSeleccionC.TabStop = false;
		this.DTPFechaC2.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaC2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaC = this.DTPFechaC2;
		location = new System.Drawing.Point(37, 63);
		dTPFechaC.Location = location;
		this.DTPFechaC2.Name = "DTPFechaC2";
		System.Windows.Forms.DateTimePicker dTPFechaC2 = this.DTPFechaC2;
		size = new System.Drawing.Size(124, 23);
		dTPFechaC2.Size = size;
		this.DTPFechaC2.TabIndex = 60;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label17;
		location = new System.Drawing.Point(173, 70);
		label3.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label4 = this.Label17;
		size = new System.Drawing.Size(17, 13);
		label4.Size = size;
		this.Label17.TabIndex = 59;
		this.Label17.Text = "al";
		this.TBHastaC.BackColor = System.Drawing.SystemColors.Control;
		this.TBHastaC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHastaC.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHastaC = this.TBHastaC;
		location = new System.Drawing.Point(193, 63);
		tBHastaC.Location = location;
		this.TBHastaC.MaxLength = 8;
		this.TBHastaC.Name = "TBHastaC";
		System.Windows.Forms.TextBox tBHastaC2 = this.TBHastaC;
		size = new System.Drawing.Size(90, 27);
		tBHastaC2.Size = size;
		this.TBHastaC.TabIndex = 57;
		this.TBHastaC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBDesdeC.BackColor = System.Drawing.SystemColors.Control;
		this.TBDesdeC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDesdeC.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDesdeC = this.TBDesdeC;
		location = new System.Drawing.Point(193, 33);
		tBDesdeC.Location = location;
		this.TBDesdeC.MaxLength = 8;
		this.TBDesdeC.Name = "TBDesdeC";
		System.Windows.Forms.TextBox tBDesdeC2 = this.TBDesdeC;
		size = new System.Drawing.Size(90, 27);
		tBDesdeC2.Size = size;
		this.TBDesdeC.TabIndex = 56;
		this.TBDesdeC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label18;
		location = new System.Drawing.Point(36, 17);
		label5.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label6 = this.Label18;
		size = new System.Drawing.Size(111, 13);
		label6.Size = size;
		this.Label18.TabIndex = 55;
		this.Label18.Text = "Fecha de Atención";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label19;
		location = new System.Drawing.Point(177, 17);
		label7.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label8 = this.Label19;
		size = new System.Drawing.Size(109, 13);
		label8.Size = size;
		this.Label19.TabIndex = 54;
		this.Label19.Text = "Número de Orden";
		this.DTPFechaC.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaC.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaC3 = this.DTPFechaC;
		location = new System.Drawing.Point(37, 37);
		dTPFechaC3.Location = location;
		this.DTPFechaC.Name = "DTPFechaC";
		System.Windows.Forms.DateTimePicker dTPFechaC4 = this.DTPFechaC;
		size = new System.Drawing.Size(124, 23);
		dTPFechaC4.Size = size;
		this.DTPFechaC.TabIndex = 52;
		System.Windows.Forms.Button button = this.Button12;
		location = new System.Drawing.Point(474, 477);
		button.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button2 = this.Button12;
		size = new System.Drawing.Size(107, 24);
		button2.Size = size;
		this.Button12.TabIndex = 237;
		this.Button12.Text = "Cambiar Fecha";
		this.Button12.UseVisualStyleBackColor = true;
		this.Button12.Visible = false;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(248, 477);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(107, 24);
		button4.Size = size;
		this.Button1.TabIndex = 235;
		this.Button1.Text = "Eliminar";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(361, 477);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(107, 24);
		button6.Size = size;
		this.Button2.TabIndex = 236;
		this.Button2.Text = "Renumerar";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button2.Visible = false;
		this._DGVContenidosP.AllowUserToAddRows = false;
		this._DGVContenidosP.AllowUserToDeleteRows = false;
		this._DGVContenidosP.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVContenidosP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVContenidosP = this._DGVContenidosP;
		location = new System.Drawing.Point(127, 113);
		dGVContenidosP.Location = location;
		this._DGVContenidosP.Name = "DGVContenidosP";
		this._DGVContenidosP.ReadOnly = true;
		this._DGVContenidosP.RowHeadersWidth = 24;
		this._DGVContenidosP.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVContenidosP2 = this._DGVContenidosP;
		size = new System.Drawing.Size(624, 353);
		dGVContenidosP2.Size = size;
		this._DGVContenidosP.TabIndex = 245;
		this._DGVContenidosP.Visible = false;
		this._DGVContenidosE.AllowUserToAddRows = false;
		this._DGVContenidosE.AllowUserToDeleteRows = false;
		this._DGVContenidosE.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVContenidosE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVContenidosE = this._DGVContenidosE;
		location = new System.Drawing.Point(127, 113);
		dGVContenidosE.Location = location;
		this._DGVContenidosE.Name = "DGVContenidosE";
		this._DGVContenidosE.ReadOnly = true;
		this._DGVContenidosE.RowHeadersWidth = 24;
		this._DGVContenidosE.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVContenidosE2 = this._DGVContenidosE;
		size = new System.Drawing.Size(624, 353);
		dGVContenidosE2.Size = size;
		this._DGVContenidosE.TabIndex = 240;
		this.TabPage3.Controls.Add(this._Button45);
		this.TabPage3.Controls.Add(this.Label36);
		this.TabPage3.Controls.Add(this.Label33);
		this.TabPage3.Controls.Add(this.TBN);
		this.TabPage3.Controls.Add(this._Button44);
		this.TabPage3.Controls.Add(this.TBArchivo);
		this.TabPage3.Controls.Add(this._Button43);
		this.TabPage3.Controls.Add(this._Button39);
		this.TabPage3.Controls.Add(this.Label28);
		this.TabPage3.Controls.Add(this._Button22);
		this.TabPage3.Controls.Add(this._Button21);
		this.TabPage3.Controls.Add(this.TBExamen);
		this.TabPage3.Controls.Add(this._Button20);
		this.TabPage3.Controls.Add(this.TBResultados);
		this.TabPage3.Controls.Add(this._Button19);
		this.TabPage3.Controls.Add(this.DTPHasta);
		this.TabPage3.Controls.Add(this.DTPDesde);
		this.TabPage3.Controls.Add(this.Label26);
		this.TabPage3.Controls.Add(this.Label27);
		this.TabPage3.Controls.Add(this._Button18);
		this.TabPage3.Controls.Add(this.Button17);
		this.TabPage3.Controls.Add(this._Button16);
		this.TabPage3.Controls.Add(this.Button15);
		this.TabPage3.Controls.Add(this._Button14);
		this.TabPage3.Controls.Add(this.CHBorrarProc);
		this.TabPage3.Controls.Add(this.Label11);
		this.TabPage3.Controls.Add(this._Button13);
		this.TabPage3.Controls.Add(this.CBDestino);
		this.TabPage3.Controls.Add(this.Label24);
		this.TabPage3.Controls.Add(this.CBOrigen);
		this.TabPage3.Controls.Add(this.Label23);
		this.TabPage3.Controls.Add(this.CBExamenes);
		this.TabPage3.Controls.Add(this.Label22);
		this.TabPage3.Controls.Add(this.DTPFechaT);
		this.TabPage3.Controls.Add(this.DTPFechaI);
		this.TabPage3.Controls.Add(this.Label21);
		this.TabPage3.Controls.Add(this.Label20);
		this.TabPage3.Controls.Add(this.CHBorrarSec);
		this.TabPage3.Controls.Add(this._Button6);
		this.TabPage3.Controls.Add(this.CHPuntos);
		this.TabPage3.Controls.Add(this.CHBorrarExs);
		this.TabPage3.Controls.Add(this.GBSql);
		this.TabPage3.Controls.Add(this._CBBase);
		this.TabPage3.Controls.Add(this.Label1);
		this.TabPage3.Controls.Add(this._Button5);
		this.TabPage3.Controls.Add(this._Button4);
		this.TabPage3.Controls.Add(this._Button3);
		this.TabPage3.Controls.Add(this.GBMdb);
		System.Windows.Forms.TabPage tabPage6 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage6.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		size = new System.Drawing.Size(904, 506);
		tabPage7.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "Nemus/Otros";
		this.TabPage3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this._Button45;
		location = new System.Drawing.Point(154, 154);
		button7.Location = location;
		this._Button45.Name = "Button45";
		System.Windows.Forms.Button button8 = this._Button45;
		size = new System.Drawing.Size(142, 24);
		button8.Size = size;
		this._Button45.TabIndex = 270;
		this._Button45.Text = "Corregir Procs/Prevs";
		this._Button45.UseVisualStyleBackColor = true;
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label36;
		location = new System.Drawing.Point(246, 62);
		label9.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label10 = this.Label36;
		size = new System.Drawing.Size(43, 13);
		label10.Size = size;
		this.Label36.TabIndex = 269;
		this.Label36.Text = "Líneas";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label33;
		location = new System.Drawing.Point(17, 62);
		label11.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label12 = this.Label33;
		size = new System.Drawing.Size(50, 13);
		label12.Size = size;
		this.Label33.TabIndex = 268;
		this.Label33.Text = "Archivo";
		System.Windows.Forms.TextBox tBN = this.TBN;
		location = new System.Drawing.Point(249, 76);
		tBN.Location = location;
		this.TBN.Name = "TBN";
		System.Windows.Forms.TextBox tBN2 = this.TBN;
		size = new System.Drawing.Size(46, 21);
		tBN2.Size = size;
		this.TBN.TabIndex = 267;
		this.TBN.Text = "9999";
		this.TBN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button9 = this._Button44;
		location = new System.Drawing.Point(154, 127);
		button9.Location = location;
		this._Button44.Name = "Button44";
		System.Windows.Forms.Button button10 = this._Button44;
		size = new System.Drawing.Size(142, 24);
		button10.Size = size;
		this._Button44.TabIndex = 266;
		this._Button44.Text = "Extraer Resultados";
		this._Button44.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBArchivo = this.TBArchivo;
		location = new System.Drawing.Point(21, 76);
		tBArchivo.Location = location;
		this.TBArchivo.Name = "TBArchivo";
		System.Windows.Forms.TextBox tBArchivo2 = this.TBArchivo;
		size = new System.Drawing.Size(226, 21);
		tBArchivo2.Size = size;
		this.TBArchivo.TabIndex = 232;
		this.TBArchivo.Text = "planilla .xlsx";
		System.Windows.Forms.Button button11 = this._Button43;
		location = new System.Drawing.Point(154, 100);
		button11.Location = location;
		this._Button43.Name = "Button43";
		System.Windows.Forms.Button button12 = this._Button43;
		size = new System.Drawing.Size(142, 24);
		button12.Size = size;
		this._Button43.TabIndex = 265;
		this._Button43.Text = "Extraer Exámenes";
		this._Button43.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this._Button39;
		location = new System.Drawing.Point(482, 75);
		button13.Location = location;
		this._Button39.Name = "Button39";
		System.Windows.Forms.Button button14 = this._Button39;
		size = new System.Drawing.Size(142, 24);
		button14.Size = size;
		this._Button39.TabIndex = 264;
		this._Button39.Text = "Reparar Exámenes";
		this._Button39.UseVisualStyleBackColor = true;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label28;
		location = new System.Drawing.Point(698, 388);
		label13.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label14 = this.Label28;
		size = new System.Drawing.Size(41, 13);
		label14.Size = size;
		this.Label28.TabIndex = 263;
		this.Label28.Text = "desde";
		System.Windows.Forms.Button button15 = this._Button22;
		location = new System.Drawing.Point(334, 472);
		button15.Location = location;
		this._Button22.Name = "Button22";
		System.Windows.Forms.Button button16 = this._Button22;
		size = new System.Drawing.Size(142, 24);
		button16.Size = size;
		this._Button22.TabIndex = 262;
		this._Button22.Text = "Importar Asign.";
		this._Button22.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this._Button21;
		location = new System.Drawing.Point(482, 322);
		button17.Location = location;
		this._Button21.Name = "Button21";
		System.Windows.Forms.Button button18 = this._Button21;
		size = new System.Drawing.Size(142, 24);
		button18.Size = size;
		this._Button21.TabIndex = 261;
		this._Button21.Text = "Importar Previsiones";
		this._Button21.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBExamen = this.TBExamen;
		location = new System.Drawing.Point(482, 444);
		tBExamen.Location = location;
		this.TBExamen.Name = "TBExamen";
		System.Windows.Forms.TextBox tBExamen2 = this.TBExamen;
		size = new System.Drawing.Size(63, 21);
		tBExamen2.Size = size;
		this.TBExamen.TabIndex = 260;
		this.TBExamen.Text = "BPS";
		System.Windows.Forms.Button button19 = this._Button20;
		location = new System.Drawing.Point(334, 442);
		button19.Location = location;
		this._Button20.Name = "Button20";
		System.Windows.Forms.Button button20 = this._Button20;
		size = new System.Drawing.Size(142, 24);
		button20.Size = size;
		this._Button20.TabIndex = 259;
		this._Button20.Text = "Importar Mensajes";
		this._Button20.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBResultados = this.TBResultados;
		location = new System.Drawing.Point(745, 385);
		tBResultados.Location = location;
		this.TBResultados.Name = "TBResultados";
		System.Windows.Forms.TextBox tBResultados2 = this.TBResultados;
		size = new System.Drawing.Size(80, 21);
		tBResultados2.Size = size;
		this.TBResultados.TabIndex = 258;
		System.Windows.Forms.Button button21 = this._Button19;
		location = new System.Drawing.Point(683, 412);
		button21.Location = location;
		this._Button19.Name = "Button19";
		System.Windows.Forms.Button button22 = this._Button19;
		size = new System.Drawing.Size(142, 24);
		button22.Size = size;
		this._Button19.TabIndex = 257;
		this._Button19.Text = "Importar Resultados";
		this._Button19.UseVisualStyleBackColor = true;
		this.DTPHasta.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHasta = this.DTPHasta;
		location = new System.Drawing.Point(701, 348);
		dTPHasta.Location = location;
		this.DTPHasta.Name = "DTPHasta";
		System.Windows.Forms.DateTimePicker dTPHasta2 = this.DTPHasta;
		size = new System.Drawing.Size(124, 23);
		dTPHasta2.Size = size;
		this.DTPHasta.TabIndex = 256;
		this.DTPHasta.Visible = false;
		this.DTPDesde.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesde = this.DTPDesde;
		location = new System.Drawing.Point(701, 321);
		dTPDesde.Location = location;
		this.DTPDesde.Name = "DTPDesde";
		System.Windows.Forms.DateTimePicker dTPDesde2 = this.DTPDesde;
		size = new System.Drawing.Size(124, 23);
		dTPDesde2.Size = size;
		this.DTPDesde.TabIndex = 255;
		this.DTPDesde.Visible = false;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label26;
		location = new System.Drawing.Point(654, 353);
		label15.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label16 = this.Label26;
		size = new System.Drawing.Size(38, 13);
		label16.Size = size;
		this.Label26.TabIndex = 254;
		this.Label26.Text = "hasta";
		this.Label26.Visible = false;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label27;
		location = new System.Drawing.Point(651, 326);
		label17.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label18 = this.Label27;
		size = new System.Drawing.Size(41, 13);
		label18.Size = size;
		this.Label27.TabIndex = 253;
		this.Label27.Text = "desde";
		this.Label27.Visible = false;
		System.Windows.Forms.Button button23 = this._Button18;
		location = new System.Drawing.Point(334, 412);
		button23.Location = location;
		this._Button18.Name = "Button18";
		System.Windows.Forms.Button button24 = this._Button18;
		size = new System.Drawing.Size(142, 24);
		button24.Size = size;
		this._Button18.TabIndex = 252;
		this._Button18.Text = "Importar Muestras";
		this._Button18.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.Button17;
		location = new System.Drawing.Point(334, 382);
		button25.Location = location;
		this.Button17.Name = "Button17";
		System.Windows.Forms.Button button26 = this.Button17;
		size = new System.Drawing.Size(142, 24);
		button26.Size = size;
		this.Button17.TabIndex = 251;
		this.Button17.Text = "Importar Usuarios";
		this.Button17.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this._Button16;
		location = new System.Drawing.Point(482, 382);
		button27.Location = location;
		this._Button16.Name = "Button16";
		System.Windows.Forms.Button button28 = this._Button16;
		size = new System.Drawing.Size(142, 24);
		button28.Size = size;
		this._Button16.TabIndex = 250;
		this._Button16.Text = "Importar Pacientes";
		this._Button16.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.Button15;
		location = new System.Drawing.Point(482, 352);
		button29.Location = location;
		this.Button15.Name = "Button15";
		System.Windows.Forms.Button button30 = this.Button15;
		size = new System.Drawing.Size(142, 24);
		button30.Size = size;
		this.Button15.TabIndex = 249;
		this.Button15.Text = "Importar Espec.";
		this.Button15.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this._Button14;
		location = new System.Drawing.Point(334, 352);
		button31.Location = location;
		this._Button14.Name = "Button14";
		System.Windows.Forms.Button button32 = this._Button14;
		size = new System.Drawing.Size(142, 24);
		button32.Size = size;
		this._Button14.TabIndex = 248;
		this._Button14.Text = "Importar Médicos";
		this._Button14.UseVisualStyleBackColor = true;
		this.CHBorrarProc.AutoSize = true;
		System.Windows.Forms.CheckBox cHBorrarProc = this.CHBorrarProc;
		location = new System.Drawing.Point(334, 301);
		cHBorrarProc.Location = location;
		this.CHBorrarProc.Name = "CHBorrarProc";
		System.Windows.Forms.CheckBox cHBorrarProc2 = this.CHBorrarProc;
		size = new System.Drawing.Size(171, 17);
		cHBorrarProc2.Size = size;
		this.CHBorrarProc.TabIndex = 247;
		this.CHBorrarProc.Text = "Primero Borrar contenido";
		this.CHBorrarProc.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label11;
		location = new System.Drawing.Point(209, 301);
		label19.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label20 = this.Label11;
		size = new System.Drawing.Size(87, 13);
		label20.Size = size;
		this.Label11.TabIndex = 246;
		this.Label11.Text = "Histopatología";
		System.Windows.Forms.Button button33 = this._Button13;
		location = new System.Drawing.Point(334, 322);
		button33.Location = location;
		this._Button13.Name = "Button13";
		System.Windows.Forms.Button button34 = this._Button13;
		size = new System.Drawing.Size(142, 24);
		button34.Size = size;
		this._Button13.TabIndex = 245;
		this._Button13.Text = "Importar Proc.";
		this._Button13.UseVisualStyleBackColor = true;
		this.CBDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBDestino.FormattingEnabled = true;
		this.CBDestino.Items.AddRange(new object[10] { "", "elementos1L", "elementosdetL (numero=2)", "elementosdetL (numero=5)", "elementosdetL (numero=6)", "elementosdetL (numero=7)", "elementosdetL (numero=8)", "elementosdetL (numero=9)", "elementosdetL (numero=10)", "elementosdetL (numero=16)" });
		System.Windows.Forms.ComboBox cBDestino = this.CBDestino;
		location = new System.Drawing.Point(383, 193);
		cBDestino.Location = location;
		this.CBDestino.MaxDropDownItems = 16;
		this.CBDestino.Name = "CBDestino";
		System.Windows.Forms.ComboBox cBDestino2 = this.CBDestino;
		size = new System.Drawing.Size(198, 21);
		cBDestino2.Size = size;
		this.CBDestino.TabIndex = 244;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label24;
		location = new System.Drawing.Point(331, 196);
		label21.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label22 = this.Label24;
		size = new System.Drawing.Size(50, 13);
		label22.Size = size;
		this.Label24.TabIndex = 243;
		this.Label24.Text = "Destino";
		this.CBOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBOrigen.FormattingEnabled = true;
		this.CBOrigen.Items.AddRange(new object[8] { "", "secciones", "muestras", "procedencias", "programas", "previsiones", "medicos", "especialistas" });
		System.Windows.Forms.ComboBox cBOrigen = this.CBOrigen;
		location = new System.Drawing.Point(383, 166);
		cBOrigen.Location = location;
		this.CBOrigen.MaxDropDownItems = 16;
		this.CBOrigen.Name = "CBOrigen";
		System.Windows.Forms.ComboBox cBOrigen2 = this.CBOrigen;
		size = new System.Drawing.Size(142, 21);
		cBOrigen2.Size = size;
		this.CBOrigen.TabIndex = 242;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label23;
		location = new System.Drawing.Point(331, 169);
		label23.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label24 = this.Label23;
		size = new System.Drawing.Size(45, 13);
		label24.Size = size;
		this.Label23.TabIndex = 241;
		this.Label23.Text = "Origen";
		this.CBExamenes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamenes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenes = this.CBExamenes;
		location = new System.Drawing.Point(701, 130);
		cBExamenes.Location = location;
		this.CBExamenes.MaxDropDownItems = 16;
		this.CBExamenes.Name = "CBExamenes";
		System.Windows.Forms.ComboBox cBExamenes2 = this.CBExamenes;
		size = new System.Drawing.Size(175, 21);
		cBExamenes2.Size = size;
		this.CBExamenes.TabIndex = 239;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label22;
		location = new System.Drawing.Point(638, 133);
		label25.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label26 = this.Label22;
		size = new System.Drawing.Size(53, 13);
		label26.Size = size;
		this.Label22.TabIndex = 238;
		this.Label22.Text = "Examen";
		this.DTPFechaT.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaT = this.DTPFechaT;
		location = new System.Drawing.Point(701, 101);
		dTPFechaT.Location = location;
		this.DTPFechaT.Name = "DTPFechaT";
		System.Windows.Forms.DateTimePicker dTPFechaT2 = this.DTPFechaT;
		size = new System.Drawing.Size(124, 23);
		dTPFechaT2.Size = size;
		this.DTPFechaT.TabIndex = 237;
		this.DTPFechaI.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(701, 74);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(124, 23);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 236;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label21;
		location = new System.Drawing.Point(654, 106);
		label27.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label28 = this.Label21;
		size = new System.Drawing.Size(38, 13);
		label28.Size = size;
		this.Label21.TabIndex = 235;
		this.Label21.Text = "hasta";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label20;
		location = new System.Drawing.Point(651, 79);
		label29.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label30 = this.Label20;
		size = new System.Drawing.Size(41, 13);
		label30.Size = size;
		this.Label20.TabIndex = 232;
		this.Label20.Text = "desde";
		this.CHBorrarSec.AutoSize = true;
		System.Windows.Forms.CheckBox cHBorrarSec = this.CHBorrarSec;
		location = new System.Drawing.Point(350, 230);
		cHBorrarSec.Location = location;
		this.CHBorrarSec.Name = "CHBorrarSec";
		System.Windows.Forms.CheckBox cHBorrarSec2 = this.CHBorrarSec;
		size = new System.Drawing.Size(171, 17);
		cHBorrarSec2.Size = size;
		this.CHBorrarSec.TabIndex = 231;
		this.CHBorrarSec.Text = "Primero Borrar contenido";
		this.CHBorrarSec.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this._Button6;
		location = new System.Drawing.Point(334, 253);
		button35.Location = location;
		this._Button6.Name = "Button6";
		System.Windows.Forms.Button button36 = this._Button6;
		size = new System.Drawing.Size(142, 24);
		button36.Size = size;
		this._Button6.TabIndex = 230;
		this._Button6.Text = "Importar Tabla";
		this._Button6.UseVisualStyleBackColor = true;
		this.CHPuntos.AutoSize = true;
		this.CHPuntos.Checked = true;
		this.CHPuntos.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHPuntos = this.CHPuntos;
		location = new System.Drawing.Point(350, 132);
		cHPuntos.Location = location;
		this.CHPuntos.Name = "CHPuntos";
		System.Windows.Forms.CheckBox cHPuntos2 = this.CHPuntos;
		size = new System.Drawing.Size(247, 17);
		cHPuntos2.Size = size;
		this.CHPuntos.TabIndex = 229;
		this.CHPuntos.Text = "Eliminar Puntos del Código de Examen";
		this.CHPuntos.UseVisualStyleBackColor = true;
		this.CHBorrarExs.AutoSize = true;
		System.Windows.Forms.CheckBox cHBorrarExs = this.CHBorrarExs;
		location = new System.Drawing.Point(350, 105);
		cHBorrarExs.Location = location;
		this.CHBorrarExs.Name = "CHBorrarExs";
		System.Windows.Forms.CheckBox cHBorrarExs2 = this.CHBorrarExs;
		size = new System.Drawing.Size(175, 17);
		cHBorrarExs2.Size = size;
		this.CHBorrarExs.TabIndex = 228;
		this.CHBorrarExs.Text = "Primero Borrar Exámenes";
		this.CHBorrarExs.UseVisualStyleBackColor = true;
		this.GBSql.Controls.Add(this.TBClave);
		this.GBSql.Controls.Add(this.Label5);
		this.GBSql.Controls.Add(this.TBUsuario);
		this.GBSql.Controls.Add(this.Label4);
		this.GBSql.Controls.Add(this.TBCatalogo);
		this.GBSql.Controls.Add(this.Label3);
		this.GBSql.Controls.Add(this.TBServidor);
		this.GBSql.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox gBSql = this.GBSql;
		location = new System.Drawing.Point(148, 2);
		gBSql.Location = location;
		this.GBSql.Name = "GBSql";
		System.Windows.Forms.GroupBox gBSql2 = this.GBSql;
		size = new System.Drawing.Size(741, 43);
		gBSql2.Size = size;
		this.GBSql.TabIndex = 226;
		this.GBSql.TabStop = false;
		this.GBSql.Visible = false;
		System.Windows.Forms.TextBox tBClave = this.TBClave;
		location = new System.Drawing.Point(621, 14);
		tBClave.Location = location;
		this.TBClave.Name = "TBClave";
		System.Windows.Forms.TextBox tBClave2 = this.TBClave;
		size = new System.Drawing.Size(111, 21);
		tBClave2.Size = size;
		this.TBClave.TabIndex = 231;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label5;
		location = new System.Drawing.Point(578, 17);
		label31.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label32 = this.Label5;
		size = new System.Drawing.Size(37, 13);
		label32.Size = size;
		this.Label5.TabIndex = 230;
		this.Label5.Text = "clave";
		System.Windows.Forms.TextBox tBUsuario = this.TBUsuario;
		location = new System.Drawing.Point(498, 14);
		tBUsuario.Location = location;
		this.TBUsuario.Name = "TBUsuario";
		System.Windows.Forms.TextBox tBUsuario2 = this.TBUsuario;
		size = new System.Drawing.Size(63, 21);
		tBUsuario2.Size = size;
		this.TBUsuario.TabIndex = 229;
		this.TBUsuario.Text = "sa";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label4;
		location = new System.Drawing.Point(438, 17);
		label33.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label34 = this.Label4;
		size = new System.Drawing.Size(49, 13);
		label34.Size = size;
		this.Label4.TabIndex = 228;
		this.Label4.Text = "usuario";
		System.Windows.Forms.TextBox tBCatalogo = this.TBCatalogo;
		location = new System.Drawing.Point(294, 14);
		tBCatalogo.Location = location;
		this.TBCatalogo.Name = "TBCatalogo";
		System.Windows.Forms.TextBox tBCatalogo2 = this.TBCatalogo;
		size = new System.Drawing.Size(127, 21);
		tBCatalogo2.Size = size;
		this.TBCatalogo.TabIndex = 227;
		this.TBCatalogo.Text = "labcliente";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(205, 17);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(87, 13);
		label36.Size = size;
		this.Label3.TabIndex = 226;
		this.Label3.Text = "base de datos";
		System.Windows.Forms.TextBox tBServidor = this.TBServidor;
		location = new System.Drawing.Point(62, 14);
		tBServidor.Location = location;
		this.TBServidor.Name = "TBServidor";
		System.Windows.Forms.TextBox tBServidor2 = this.TBServidor;
		size = new System.Drawing.Size(127, 21);
		tBServidor2.Size = size;
		this.TBServidor.TabIndex = 225;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(6, 17);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(54, 13);
		label38.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "servidor";
		this._CBBase.BackColor = System.Drawing.SystemColors.Window;
		this._CBBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBBase.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._CBBase.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBBase.FormattingEnabled = true;
		this._CBBase.Items.AddRange(new object[2] { "SQL", "MDB" });
		System.Windows.Forms.ComboBox cBBase = this._CBBase;
		location = new System.Drawing.Point(68, 16);
		cBBase.Location = location;
		this._CBBase.Name = "CBBase";
		System.Windows.Forms.ComboBox cBBase2 = this._CBBase;
		size = new System.Drawing.Size(62, 22);
		cBBase2.Size = size;
		this._CBBase.TabIndex = 225;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label1;
		location = new System.Drawing.Point(17, 20);
		label39.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label40 = this.Label1;
		size = new System.Drawing.Size(45, 13);
		label40.Size = size;
		this.Label1.TabIndex = 224;
		this.Label1.Text = "Origen";
		System.Windows.Forms.Button button37 = this._Button5;
		location = new System.Drawing.Point(683, 166);
		button37.Location = location;
		this._Button5.Name = "Button5";
		System.Windows.Forms.Button button38 = this._Button5;
		size = new System.Drawing.Size(142, 24);
		button38.Size = size;
		this._Button5.TabIndex = 223;
		this._Button5.Text = "Importar Resultados";
		this._Button5.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this._Button4;
		location = new System.Drawing.Point(334, 75);
		button39.Location = location;
		this._Button4.Name = "Button4";
		System.Windows.Forms.Button button40 = this._Button4;
		size = new System.Drawing.Size(142, 24);
		button40.Size = size;
		this._Button4.TabIndex = 222;
		this._Button4.Text = "Importar Exámenes";
		this._Button4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this._Button3;
		location = new System.Drawing.Point(683, 223);
		button41.Location = location;
		this._Button3.Name = "Button3";
		System.Windows.Forms.Button button42 = this._Button3;
		size = new System.Drawing.Size(142, 24);
		button42.Size = size;
		this._Button3.TabIndex = 221;
		this._Button3.Text = "Importar Pacientes";
		this._Button3.UseVisualStyleBackColor = true;
		this.GBMdb.Controls.Add(this.TBNombre);
		this.GBMdb.Controls.Add(this.Label8);
		this.GBMdb.Controls.Add(this.TBRuta);
		this.GBMdb.Controls.Add(this.Label9);
		System.Windows.Forms.GroupBox gBMdb = this.GBMdb;
		location = new System.Drawing.Point(148, 3);
		gBMdb.Location = location;
		this.GBMdb.Name = "GBMdb";
		System.Windows.Forms.GroupBox gBMdb2 = this.GBMdb;
		size = new System.Drawing.Size(741, 43);
		gBMdb2.Size = size;
		this.GBMdb.TabIndex = 227;
		this.GBMdb.TabStop = false;
		this.GBMdb.Visible = false;
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(425, 14);
		tBNombre.Location = location;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(127, 21);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 227;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label8;
		location = new System.Drawing.Point(336, 17);
		label41.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label42 = this.Label8;
		size = new System.Drawing.Size(87, 13);
		label42.Size = size;
		this.Label8.TabIndex = 226;
		this.Label8.Text = "base de datos";
		System.Windows.Forms.TextBox tBRuta = this.TBRuta;
		location = new System.Drawing.Point(62, 14);
		tBRuta.Location = location;
		this.TBRuta.Name = "TBRuta";
		System.Windows.Forms.TextBox tBRuta2 = this.TBRuta;
		size = new System.Drawing.Size(259, 21);
		tBRuta2.Size = size;
		this.TBRuta.TabIndex = 225;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label9;
		location = new System.Drawing.Point(26, 17);
		label43.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label44 = this.Label9;
		size = new System.Drawing.Size(30, 13);
		label44.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "ruta";
		this.TabPage4.Controls.Add(this.TabControl2);
		this.TabPage4.Controls.Add(this._Button11);
		this.TabPage4.Controls.Add(this._Button10);
		this.TabPage4.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage8 = this.TabPage4;
		location = new System.Drawing.Point(4, 22);
		tabPage8.Location = location;
		this.TabPage4.Name = "TabPage4";
		System.Windows.Forms.TabPage tabPage9 = this.TabPage4;
		size = new System.Drawing.Size(904, 506);
		tabPage9.Size = size;
		this.TabPage4.TabIndex = 3;
		this.TabPage4.Text = "Web Hosting";
		this.TabPage4.UseVisualStyleBackColor = true;
		this.TabControl2.Controls.Add(this.TabPage10);
		this.TabControl2.Controls.Add(this.TabPage5);
		this.TabControl2.Controls.Add(this.TabPage6);
		this.TabControl2.Controls.Add(this.TabPage7);
		this.TabControl2.Controls.Add(this.TabPage8);
		this.TabControl2.Controls.Add(this.TabPage9);
		System.Windows.Forms.TabControl tabControl3 = this.TabControl2;
		location = new System.Drawing.Point(10, 80);
		tabControl3.Location = location;
		this.TabControl2.Name = "TabControl2";
		this.TabControl2.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl2;
		size = new System.Drawing.Size(883, 416);
		tabControl4.Size = size;
		this.TabControl2.TabIndex = 243;
		this.TabPage10.Controls.Add(this.DGVProcedenciasL);
		this.TabPage10.Controls.Add(this.LNProcedenciasL);
		System.Windows.Forms.TabPage tabPage10 = this.TabPage10;
		location = new System.Drawing.Point(4, 22);
		tabPage10.Location = location;
		this.TabPage10.Name = "TabPage10";
		System.Windows.Forms.TabPage tabPage11 = this.TabPage10;
		size = new System.Drawing.Size(875, 390);
		tabPage11.Size = size;
		this.TabPage10.TabIndex = 5;
		this.TabPage10.Text = "procedenciasL";
		this.TabPage10.UseVisualStyleBackColor = true;
		this.DGVProcedenciasL.AllowUserToAddRows = false;
		this.DGVProcedenciasL.AllowUserToDeleteRows = false;
		this.DGVProcedenciasL.AllowUserToResizeRows = false;
		this.DGVProcedenciasL.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVProcedenciasL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVProcedenciasL = this.DGVProcedenciasL;
		location = new System.Drawing.Point(21, 36);
		dGVProcedenciasL.Location = location;
		this.DGVProcedenciasL.Name = "DGVProcedenciasL";
		this.DGVProcedenciasL.ReadOnly = true;
		this.DGVProcedenciasL.RowHeadersWidth = 24;
		this.DGVProcedenciasL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVProcedenciasL2 = this.DGVProcedenciasL;
		size = new System.Drawing.Size(830, 338);
		dGVProcedenciasL2.Size = size;
		this.DGVProcedenciasL.TabIndex = 239;
		this.LNProcedenciasL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNProcedenciasL = this.LNProcedenciasL;
		location = new System.Drawing.Point(802, 9);
		lNProcedenciasL.Location = location;
		this.LNProcedenciasL.Name = "LNProcedenciasL";
		System.Windows.Forms.Label lNProcedenciasL2 = this.LNProcedenciasL;
		size = new System.Drawing.Size(39, 19);
		lNProcedenciasL2.Size = size;
		this.LNProcedenciasL.TabIndex = 240;
		this.LNProcedenciasL.Text = "?";
		this.LNProcedenciasL.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TabPage5.Controls.Add(this.DGVOrdenesLUU);
		this.TabPage5.Controls.Add(this.LNOrdenesLUU);
		System.Windows.Forms.TabPage tabPage12 = this.TabPage5;
		location = new System.Drawing.Point(4, 22);
		tabPage12.Location = location;
		this.TabPage5.Name = "TabPage5";
		System.Windows.Forms.TabPage tabPage13 = this.TabPage5;
		padding = new System.Windows.Forms.Padding(3);
		tabPage13.Padding = padding;
		System.Windows.Forms.TabPage tabPage14 = this.TabPage5;
		size = new System.Drawing.Size(875, 390);
		tabPage14.Size = size;
		this.TabPage5.TabIndex = 0;
		this.TabPage5.Text = "ordenesLUU";
		this.TabPage5.UseVisualStyleBackColor = true;
		this.DGVOrdenesLUU.AllowUserToAddRows = false;
		this.DGVOrdenesLUU.AllowUserToDeleteRows = false;
		this.DGVOrdenesLUU.AllowUserToResizeRows = false;
		this.DGVOrdenesLUU.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVOrdenesLUU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVOrdenesLUU = this.DGVOrdenesLUU;
		location = new System.Drawing.Point(21, 36);
		dGVOrdenesLUU.Location = location;
		this.DGVOrdenesLUU.Name = "DGVOrdenesLUU";
		this.DGVOrdenesLUU.ReadOnly = true;
		this.DGVOrdenesLUU.RowHeadersWidth = 24;
		this.DGVOrdenesLUU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVOrdenesLUU2 = this.DGVOrdenesLUU;
		size = new System.Drawing.Size(830, 338);
		dGVOrdenesLUU2.Size = size;
		this.DGVOrdenesLUU.TabIndex = 232;
		this.LNOrdenesLUU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNOrdenesLUU = this.LNOrdenesLUU;
		location = new System.Drawing.Point(802, 9);
		lNOrdenesLUU.Location = location;
		this.LNOrdenesLUU.Name = "LNOrdenesLUU";
		System.Windows.Forms.Label lNOrdenesLUU2 = this.LNOrdenesLUU;
		size = new System.Drawing.Size(39, 19);
		lNOrdenesLUU2.Size = size;
		this.LNOrdenesLUU.TabIndex = 238;
		this.LNOrdenesLUU.Text = "?";
		this.LNOrdenesLUU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TabPage6.Controls.Add(this.DGVOrdenesLU);
		this.TabPage6.Controls.Add(this.LNOrdenesLU);
		System.Windows.Forms.TabPage tabPage15 = this.TabPage6;
		location = new System.Drawing.Point(4, 22);
		tabPage15.Location = location;
		this.TabPage6.Name = "TabPage6";
		System.Windows.Forms.TabPage tabPage16 = this.TabPage6;
		padding = new System.Windows.Forms.Padding(3);
		tabPage16.Padding = padding;
		System.Windows.Forms.TabPage tabPage17 = this.TabPage6;
		size = new System.Drawing.Size(875, 390);
		tabPage17.Size = size;
		this.TabPage6.TabIndex = 1;
		this.TabPage6.Text = "ordenesLU";
		this.TabPage6.UseVisualStyleBackColor = true;
		this.DGVOrdenesLU.AllowUserToAddRows = false;
		this.DGVOrdenesLU.AllowUserToDeleteRows = false;
		this.DGVOrdenesLU.AllowUserToResizeRows = false;
		this.DGVOrdenesLU.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVOrdenesLU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVOrdenesLU = this.DGVOrdenesLU;
		location = new System.Drawing.Point(21, 36);
		dGVOrdenesLU.Location = location;
		this.DGVOrdenesLU.Name = "DGVOrdenesLU";
		this.DGVOrdenesLU.ReadOnly = true;
		this.DGVOrdenesLU.RowHeadersWidth = 24;
		this.DGVOrdenesLU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVOrdenesLU2 = this.DGVOrdenesLU;
		size = new System.Drawing.Size(830, 338);
		dGVOrdenesLU2.Size = size;
		this.DGVOrdenesLU.TabIndex = 233;
		this.LNOrdenesLU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNOrdenesLU = this.LNOrdenesLU;
		location = new System.Drawing.Point(802, 9);
		lNOrdenesLU.Location = location;
		this.LNOrdenesLU.Name = "LNOrdenesLU";
		System.Windows.Forms.Label lNOrdenesLU2 = this.LNOrdenesLU;
		size = new System.Drawing.Size(39, 19);
		lNOrdenesLU2.Size = size;
		this.LNOrdenesLU.TabIndex = 239;
		this.LNOrdenesLU.Text = "?";
		this.LNOrdenesLU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TabPage7.Controls.Add(this.DGVPeticionesLU);
		this.TabPage7.Controls.Add(this.LNPeticionesLU);
		System.Windows.Forms.TabPage tabPage18 = this.TabPage7;
		location = new System.Drawing.Point(4, 22);
		tabPage18.Location = location;
		this.TabPage7.Name = "TabPage7";
		System.Windows.Forms.TabPage tabPage19 = this.TabPage7;
		size = new System.Drawing.Size(875, 390);
		tabPage19.Size = size;
		this.TabPage7.TabIndex = 2;
		this.TabPage7.Text = "peticionesLU";
		this.TabPage7.UseVisualStyleBackColor = true;
		this.DGVPeticionesLU.AllowUserToAddRows = false;
		this.DGVPeticionesLU.AllowUserToDeleteRows = false;
		this.DGVPeticionesLU.AllowUserToResizeRows = false;
		this.DGVPeticionesLU.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVPeticionesLU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPeticionesLU = this.DGVPeticionesLU;
		location = new System.Drawing.Point(21, 36);
		dGVPeticionesLU.Location = location;
		this.DGVPeticionesLU.Name = "DGVPeticionesLU";
		this.DGVPeticionesLU.ReadOnly = true;
		this.DGVPeticionesLU.RowHeadersWidth = 24;
		this.DGVPeticionesLU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPeticionesLU2 = this.DGVPeticionesLU;
		size = new System.Drawing.Size(830, 338);
		dGVPeticionesLU2.Size = size;
		this.DGVPeticionesLU.TabIndex = 234;
		this.LNPeticionesLU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNPeticionesLU = this.LNPeticionesLU;
		location = new System.Drawing.Point(802, 9);
		lNPeticionesLU.Location = location;
		this.LNPeticionesLU.Name = "LNPeticionesLU";
		System.Windows.Forms.Label lNPeticionesLU2 = this.LNPeticionesLU;
		size = new System.Drawing.Size(39, 19);
		lNPeticionesLU2.Size = size;
		this.LNPeticionesLU.TabIndex = 240;
		this.LNPeticionesLU.Text = "?";
		this.LNPeticionesLU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TabPage8.Controls.Add(this.DGVLogsLU);
		this.TabPage8.Controls.Add(this.LNLogsLU);
		System.Windows.Forms.TabPage tabPage20 = this.TabPage8;
		location = new System.Drawing.Point(4, 22);
		tabPage20.Location = location;
		this.TabPage8.Name = "TabPage8";
		System.Windows.Forms.TabPage tabPage21 = this.TabPage8;
		size = new System.Drawing.Size(875, 390);
		tabPage21.Size = size;
		this.TabPage8.TabIndex = 3;
		this.TabPage8.Text = "logsLU";
		this.TabPage8.UseVisualStyleBackColor = true;
		this.DGVLogsLU.AllowUserToAddRows = false;
		this.DGVLogsLU.AllowUserToDeleteRows = false;
		this.DGVLogsLU.AllowUserToResizeRows = false;
		this.DGVLogsLU.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVLogsLU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVLogsLU = this.DGVLogsLU;
		location = new System.Drawing.Point(21, 36);
		dGVLogsLU.Location = location;
		this.DGVLogsLU.Name = "DGVLogsLU";
		this.DGVLogsLU.ReadOnly = true;
		this.DGVLogsLU.RowHeadersWidth = 24;
		this.DGVLogsLU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVLogsLU2 = this.DGVLogsLU;
		size = new System.Drawing.Size(830, 338);
		dGVLogsLU2.Size = size;
		this.DGVLogsLU.TabIndex = 235;
		this.LNLogsLU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNLogsLU = this.LNLogsLU;
		location = new System.Drawing.Point(802, 9);
		lNLogsLU.Location = location;
		this.LNLogsLU.Name = "LNLogsLU";
		System.Windows.Forms.Label lNLogsLU2 = this.LNLogsLU;
		size = new System.Drawing.Size(39, 19);
		lNLogsLU2.Size = size;
		this.LNLogsLU.TabIndex = 241;
		this.LNLogsLU.Text = "?";
		this.LNLogsLU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TabPage9.Controls.Add(this.DGVPacientesLU);
		this.TabPage9.Controls.Add(this.LNPacientesLU);
		System.Windows.Forms.TabPage tabPage22 = this.TabPage9;
		location = new System.Drawing.Point(4, 22);
		tabPage22.Location = location;
		this.TabPage9.Name = "TabPage9";
		System.Windows.Forms.TabPage tabPage23 = this.TabPage9;
		size = new System.Drawing.Size(875, 390);
		tabPage23.Size = size;
		this.TabPage9.TabIndex = 4;
		this.TabPage9.Text = "pacientesLU";
		this.TabPage9.UseVisualStyleBackColor = true;
		this.DGVPacientesLU.AllowUserToAddRows = false;
		this.DGVPacientesLU.AllowUserToDeleteRows = false;
		this.DGVPacientesLU.AllowUserToResizeRows = false;
		this.DGVPacientesLU.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVPacientesLU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPacientesLU = this.DGVPacientesLU;
		location = new System.Drawing.Point(21, 36);
		dGVPacientesLU.Location = location;
		this.DGVPacientesLU.Name = "DGVPacientesLU";
		this.DGVPacientesLU.ReadOnly = true;
		this.DGVPacientesLU.RowHeadersWidth = 24;
		this.DGVPacientesLU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPacientesLU2 = this.DGVPacientesLU;
		size = new System.Drawing.Size(830, 338);
		dGVPacientesLU2.Size = size;
		this.DGVPacientesLU.TabIndex = 236;
		this.LNPacientesLU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNPacientesLU = this.LNPacientesLU;
		location = new System.Drawing.Point(802, 9);
		lNPacientesLU.Location = location;
		this.LNPacientesLU.Name = "LNPacientesLU";
		System.Windows.Forms.Label lNPacientesLU2 = this.LNPacientesLU;
		size = new System.Drawing.Size(39, 19);
		lNPacientesLU2.Size = size;
		this.LNPacientesLU.TabIndex = 242;
		this.LNPacientesLU.Text = "?";
		this.LNPacientesLU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.Button button43 = this._Button11;
		location = new System.Drawing.Point(45, 48);
		button43.Location = location;
		this._Button11.Name = "Button11";
		System.Windows.Forms.Button button44 = this._Button11;
		size = new System.Drawing.Size(142, 24);
		button44.Size = size;
		this._Button11.TabIndex = 237;
		this._Button11.Text = "Mostrar Contenido";
		this._Button11.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button45 = this._Button10;
		location = new System.Drawing.Point(713, 48);
		button45.Location = location;
		this._Button10.Name = "Button10";
		System.Windows.Forms.Button button46 = this._Button10;
		size = new System.Drawing.Size(142, 24);
		button46.Size = size;
		this._Button10.TabIndex = 231;
		this._Button10.Text = "Crear Tablas";
		this._Button10.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.TBClaveH);
		this.GroupBox3.Controls.Add(this.Label12);
		this.GroupBox3.Controls.Add(this.TBUsuarioH);
		this.GroupBox3.Controls.Add(this.Label14);
		this.GroupBox3.Controls.Add(this.TBCatalogoH);
		this.GroupBox3.Controls.Add(this.Label15);
		this.GroupBox3.Controls.Add(this.TBServidorH);
		this.GroupBox3.Controls.Add(this.Label16);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(45, -1);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(810, 43);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 227;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.TextBox tBClaveH = this.TBClaveH;
		location = new System.Drawing.Point(680, 14);
		tBClaveH.Location = location;
		this.TBClaveH.Name = "TBClaveH";
		System.Windows.Forms.TextBox tBClaveH2 = this.TBClaveH;
		size = new System.Drawing.Size(111, 21);
		tBClaveH2.Size = size;
		this.TBClaveH.TabIndex = 231;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label12;
		location = new System.Drawing.Point(637, 17);
		label45.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label46 = this.Label12;
		size = new System.Drawing.Size(37, 13);
		label46.Size = size;
		this.Label12.TabIndex = 230;
		this.Label12.Text = "clave";
		System.Windows.Forms.TextBox tBUsuarioH = this.TBUsuarioH;
		location = new System.Drawing.Point(498, 14);
		tBUsuarioH.Location = location;
		this.TBUsuarioH.Name = "TBUsuarioH";
		System.Windows.Forms.TextBox tBUsuarioH2 = this.TBUsuarioH;
		size = new System.Drawing.Size(113, 21);
		tBUsuarioH2.Size = size;
		this.TBUsuarioH.TabIndex = 229;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label14;
		location = new System.Drawing.Point(447, 17);
		label47.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label48 = this.Label14;
		size = new System.Drawing.Size(49, 13);
		label48.Size = size;
		this.Label14.TabIndex = 228;
		this.Label14.Text = "usuario";
		System.Windows.Forms.TextBox tBCatalogoH = this.TBCatalogoH;
		location = new System.Drawing.Point(294, 14);
		tBCatalogoH.Location = location;
		this.TBCatalogoH.Name = "TBCatalogoH";
		System.Windows.Forms.TextBox tBCatalogoH2 = this.TBCatalogoH;
		size = new System.Drawing.Size(127, 21);
		tBCatalogoH2.Size = size;
		this.TBCatalogoH.TabIndex = 227;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label15;
		location = new System.Drawing.Point(205, 17);
		label49.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label50 = this.Label15;
		size = new System.Drawing.Size(87, 13);
		label50.Size = size;
		this.Label15.TabIndex = 226;
		this.Label15.Text = "base de datos";
		System.Windows.Forms.TextBox tBServidorH = this.TBServidorH;
		location = new System.Drawing.Point(62, 14);
		tBServidorH.Location = location;
		this.TBServidorH.Name = "TBServidorH";
		System.Windows.Forms.TextBox tBServidorH2 = this.TBServidorH;
		size = new System.Drawing.Size(127, 21);
		tBServidorH2.Size = size;
		this.TBServidorH.TabIndex = 225;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label16;
		location = new System.Drawing.Point(6, 17);
		label51.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label52 = this.Label16;
		size = new System.Drawing.Size(54, 13);
		label52.Size = size;
		this.Label16.TabIndex = 0;
		this.Label16.Text = "servidor";
		this.TabPage2.Controls.Add(this.TBMax);
		this.TabPage2.Controls.Add(this.TBMin);
		this.TabPage2.Controls.Add(this.TBCodigo);
		this.TabPage2.Controls.Add(this._Button30);
		this.TabPage2.Controls.Add(this._Button25);
		this.TabPage2.Controls.Add(this._Button24);
		this.TabPage2.Controls.Add(this.TBProc);
		this.TabPage2.Controls.Add(this._Button23);
		this.TabPage2.Controls.Add(this.GroupBox1);
		this.TabPage2.Controls.Add(this._Button7);
		System.Windows.Forms.TabPage tabPage24 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage24.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage25 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage25.Padding = padding;
		System.Windows.Forms.TabPage tabPage26 = this.TabPage2;
		size = new System.Drawing.Size(904, 506);
		tabPage26.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Informes";
		this.TabPage2.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBMax = this.TBMax;
		location = new System.Drawing.Point(836, 434);
		tBMax.Location = location;
		this.TBMax.Name = "TBMax";
		System.Windows.Forms.TextBox tBMax2 = this.TBMax;
		size = new System.Drawing.Size(52, 21);
		tBMax2.Size = size;
		this.TBMax.TabIndex = 264;
		System.Windows.Forms.TextBox tBMin = this.TBMin;
		location = new System.Drawing.Point(782, 434);
		tBMin.Location = location;
		this.TBMin.Name = "TBMin";
		System.Windows.Forms.TextBox tBMin2 = this.TBMin;
		size = new System.Drawing.Size(52, 21);
		tBMin2.Size = size;
		this.TBMin.TabIndex = 263;
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo;
		location = new System.Drawing.Point(660, 434);
		tBCodigo.Location = location;
		this.TBCodigo.Name = "TBCodigo";
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo;
		size = new System.Drawing.Size(113, 21);
		tBCodigo2.Size = size;
		this.TBCodigo.TabIndex = 262;
		System.Windows.Forms.Button button47 = this._Button30;
		location = new System.Drawing.Point(397, 461);
		button47.Location = location;
		this._Button30.Name = "Button30";
		System.Windows.Forms.Button button48 = this._Button30;
		size = new System.Drawing.Size(148, 24);
		button48.Size = size;
		this._Button30.TabIndex = 256;
		this._Button30.Text = "Traspasar Citaciones";
		this._Button30.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button49 = this._Button25;
		location = new System.Drawing.Point(585, 461);
		button49.Location = location;
		this._Button25.Name = "Button25";
		System.Windows.Forms.Button button50 = this._Button25;
		size = new System.Drawing.Size(148, 24);
		button50.Size = size;
		this._Button25.TabIndex = 237;
		this._Button25.Text = "Exportar Asociados";
		this._Button25.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button51 = this._Button24;
		location = new System.Drawing.Point(740, 461);
		button51.Location = location;
		this._Button24.Name = "Button24";
		System.Windows.Forms.Button button52 = this._Button24;
		size = new System.Drawing.Size(148, 24);
		button52.Size = size;
		this._Button24.TabIndex = 236;
		this._Button24.Text = "Importar Asociados";
		this._Button24.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBProc = this.TBProc;
		location = new System.Drawing.Point(339, 463);
		tBProc.Location = location;
		this.TBProc.Name = "TBProc";
		System.Windows.Forms.TextBox tBProc2 = this.TBProc;
		size = new System.Drawing.Size(52, 21);
		tBProc2.Size = size;
		this.TBProc.TabIndex = 235;
		System.Windows.Forms.Button button53 = this._Button23;
		location = new System.Drawing.Point(180, 462);
		button53.Location = location;
		this._Button23.Name = "Button23";
		System.Windows.Forms.Button button54 = this._Button23;
		size = new System.Drawing.Size(148, 24);
		button54.Size = size;
		this._Button23.TabIndex = 234;
		this._Button23.Text = "Exportar Citaciones";
		this._Button23.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.TBIni);
		this.GroupBox1.Controls.Add(this.TBMes);
		this.GroupBox1.Controls.Add(this.CBMM);
		this.GroupBox1.Controls.Add(this.CBAA);
		this.GroupBox1.Controls.Add(this.RBIni);
		this.GroupBox1.Controls.Add(this.RBUno);
		this.GroupBox1.Controls.Add(this.RBMes);
		this.GroupBox1.Controls.Add(this.Label13);
		this.GroupBox1.Controls.Add(this.LNn);
		this.GroupBox1.Controls.Add(this._Button9);
		this.GroupBox1.Controls.Add(this.CBIni);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.TBDestino);
		this.GroupBox1.Controls.Add(this.ListBox1);
		this.GroupBox1.Controls.Add(this._Button8);
		this.GroupBox1.Controls.Add(this.Label10);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.TBOrigen);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(26, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(502, 387);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 233;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Archivos Pdf";
		System.Windows.Forms.TextBox tBIni = this.TBIni;
		location = new System.Drawing.Point(365, 313);
		tBIni.Location = location;
		this.TBIni.Name = "TBIni";
		System.Windows.Forms.TextBox tBIni2 = this.TBIni;
		size = new System.Drawing.Size(20, 21);
		tBIni2.Size = size;
		this.TBIni.TabIndex = 248;
		this.TBIni.Text = "1";
		this.TBIni.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox tBMes = this.TBMes;
		location = new System.Drawing.Point(191, 313);
		tBMes.Location = location;
		this.TBMes.Name = "TBMes";
		System.Windows.Forms.TextBox tBMes2 = this.TBMes;
		size = new System.Drawing.Size(20, 21);
		tBMes2.Size = size;
		this.TBMes.TabIndex = 247;
		this.TBMes.Text = "4";
		this.TBMes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CBMM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBMM.FormattingEnabled = true;
		this.CBMM.Items.AddRange(new object[12]
		{
			"01", "02", "03", "04", "05", "06", "07", "08", "09", "10",
			"11", "12"
		});
		System.Windows.Forms.ComboBox cBMM = this.CBMM;
		location = new System.Drawing.Point(275, 313);
		cBMM.Location = location;
		this.CBMM.MaxDropDownItems = 16;
		this.CBMM.Name = "CBMM";
		System.Windows.Forms.ComboBox cBMM2 = this.CBMM;
		size = new System.Drawing.Size(39, 21);
		cBMM2.Size = size;
		this.CBMM.TabIndex = 246;
		this.CBAA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBAA.FormattingEnabled = true;
		this.CBAA.Items.AddRange(new object[4] { "2013", "2014", "2015", "2016" });
		System.Windows.Forms.ComboBox cBAA = this.CBAA;
		location = new System.Drawing.Point(217, 313);
		cBAA.Location = location;
		this.CBAA.MaxDropDownItems = 16;
		this.CBAA.Name = "CBAA";
		System.Windows.Forms.ComboBox cBAA2 = this.CBAA;
		size = new System.Drawing.Size(52, 21);
		cBAA2.Size = size;
		this.CBAA.TabIndex = 245;
		this.RBIni.AutoSize = true;
		System.Windows.Forms.RadioButton rBIni = this.RBIni;
		location = new System.Drawing.Point(328, 295);
		rBIni.Location = location;
		this.RBIni.Name = "RBIni";
		System.Windows.Forms.RadioButton rBIni2 = this.RBIni;
		size = new System.Drawing.Size(104, 17);
		rBIni2.Size = size;
		this.RBIni.TabIndex = 244;
		this.RBIni.TabStop = true;
		this.RBIni.Text = "carpeta inicial";
		this.RBIni.UseVisualStyleBackColor = true;
		this.RBUno.AutoSize = true;
		System.Windows.Forms.RadioButton rBUno = this.RBUno;
		location = new System.Drawing.Point(79, 295);
		rBUno.Location = location;
		this.RBUno.Name = "RBUno";
		System.Windows.Forms.RadioButton rBUno2 = this.RBUno;
		size = new System.Drawing.Size(102, 17);
		rBUno2.Size = size;
		this.RBUno.TabIndex = 243;
		this.RBUno.Text = "carpeta única";
		this.RBUno.UseVisualStyleBackColor = true;
		this.RBMes.AutoSize = true;
		this.RBMes.Checked = true;
		System.Windows.Forms.RadioButton rBMes = this.RBMes;
		location = new System.Drawing.Point(199, 295);
		rBMes.Location = location;
		this.RBMes.Name = "RBMes";
		System.Windows.Forms.RadioButton rBMes2 = this.RBMes;
		size = new System.Drawing.Size(115, 17);
		rBMes2.Size = size;
		this.RBMes.TabIndex = 242;
		this.RBMes.TabStop = true;
		this.RBMes.Text = "carpeta periodo";
		this.RBMes.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label13;
		location = new System.Drawing.Point(405, 238);
		label53.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label54 = this.Label13;
		size = new System.Drawing.Size(16, 13);
		label54.Size = size;
		this.Label13.TabIndex = 241;
		this.Label13.Text = "#";
		this.LNn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lNn = this.LNn;
		location = new System.Drawing.Point(421, 241);
		lNn.Location = location;
		this.LNn.Name = "LNn";
		System.Windows.Forms.Label lNn2 = this.LNn;
		size = new System.Drawing.Size(58, 21);
		lNn2.Size = size;
		this.LNn.TabIndex = 240;
		this.LNn.Text = "0";
		this.LNn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.Button button55 = this._Button9;
		location = new System.Drawing.Point(79, 341);
		button55.Location = location;
		this._Button9.Name = "Button9";
		System.Windows.Forms.Button button56 = this._Button9;
		size = new System.Drawing.Size(148, 24);
		button56.Size = size;
		this._Button9.TabIndex = 239;
		this._Button9.Text = "Buscar Archivos";
		this._Button9.UseVisualStyleBackColor = true;
		this.CBIni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBIni.FormattingEnabled = true;
		this.CBIni.Items.AddRange(new object[26]
		{
			"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
			"K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
			"U", "V", "W", "X", "Y", "Z"
		});
		System.Windows.Forms.ComboBox cBIni = this.CBIni;
		location = new System.Drawing.Point(391, 313);
		cBIni.Location = location;
		this.CBIni.Name = "CBIni";
		System.Windows.Forms.ComboBox cBIni2 = this.CBIni;
		size = new System.Drawing.Size(41, 21);
		cBIni2.Size = size;
		this.CBIni.TabIndex = 238;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label6;
		location = new System.Drawing.Point(19, 271);
		label55.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label56 = this.Label6;
		size = new System.Drawing.Size(50, 13);
		label56.Size = size;
		this.Label6.TabIndex = 236;
		this.Label6.Text = "Destino";
		System.Windows.Forms.TextBox tBDestino = this.TBDestino;
		location = new System.Drawing.Point(79, 268);
		tBDestino.Location = location;
		this.TBDestino.Name = "TBDestino";
		System.Windows.Forms.TextBox tBDestino2 = this.TBDestino;
		size = new System.Drawing.Size(303, 21);
		tBDestino2.Size = size;
		this.TBDestino.TabIndex = 235;
		this.ListBox1.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.ListBox1;
		location = new System.Drawing.Point(79, 62);
		listBox.Location = location;
		this.ListBox1.Name = "ListBox1";
		System.Windows.Forms.ListBox listBox2 = this.ListBox1;
		size = new System.Drawing.Size(400, 173);
		listBox2.Size = size;
		this.ListBox1.TabIndex = 234;
		System.Windows.Forms.Button button57 = this._Button8;
		location = new System.Drawing.Point(233, 341);
		button57.Location = location;
		this._Button8.Name = "Button8";
		System.Windows.Forms.Button button58 = this._Button8;
		size = new System.Drawing.Size(148, 24);
		button58.Size = size;
		this._Button8.TabIndex = 228;
		this._Button8.Text = "Enviar Archivos";
		this._Button8.UseVisualStyleBackColor = true;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label10;
		location = new System.Drawing.Point(19, 64);
		label57.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label58 = this.Label10;
		size = new System.Drawing.Size(56, 13);
		label58.Size = size;
		this.Label10.TabIndex = 232;
		this.Label10.Text = "Archivos";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label7;
		location = new System.Drawing.Point(19, 35);
		label59.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label60 = this.Label7;
		size = new System.Drawing.Size(45, 13);
		label60.Size = size;
		this.Label7.TabIndex = 231;
		this.Label7.Text = "Origen";
		System.Windows.Forms.TextBox tBOrigen = this.TBOrigen;
		location = new System.Drawing.Point(79, 32);
		tBOrigen.Location = location;
		this.TBOrigen.Name = "TBOrigen";
		System.Windows.Forms.TextBox tBOrigen2 = this.TBOrigen;
		size = new System.Drawing.Size(303, 21);
		tBOrigen2.Size = size;
		this.TBOrigen.TabIndex = 230;
		System.Windows.Forms.Button button59 = this._Button7;
		location = new System.Drawing.Point(26, 462);
		button59.Location = location;
		this._Button7.Name = "Button7";
		System.Windows.Forms.Button button60 = this._Button7;
		size = new System.Drawing.Size(148, 24);
		button60.Size = size;
		this._Button7.TabIndex = 227;
		this._Button7.Text = "Importar Citaciones";
		this._Button7.UseVisualStyleBackColor = true;
		this.TabPage12.Controls.Add(this._Button57);
		this.TabPage12.Controls.Add(this._Button56);
		this.TabPage12.Controls.Add(this._Button55);
		this.TabPage12.Controls.Add(this._Button54);
		this.TabPage12.Controls.Add(this._Button53);
		this.TabPage12.Controls.Add(this._Button50);
		this.TabPage12.Controls.Add(this.GroupBox6);
		this.TabPage12.Controls.Add(this._Button48);
		this.TabPage12.Controls.Add(this._Button47);
		this.TabPage12.Controls.Add(this._Button46);
		this.TabPage12.Controls.Add(this._Button42);
		this.TabPage12.Controls.Add(this._Button41);
		this.TabPage12.Controls.Add(this.Label32);
		this.TabPage12.Controls.Add(this.Label31);
		this.TabPage12.Controls.Add(this.TBCMax);
		this.TabPage12.Controls.Add(this.TBCMin);
		this.TabPage12.Controls.Add(this._Button40);
		this.TabPage12.Controls.Add(this._Button38);
		this.TabPage12.Controls.Add(this._Button36);
		this.TabPage12.Controls.Add(this._Button35);
		this.TabPage12.Controls.Add(this.GroupBox5);
		this.TabPage12.Controls.Add(this.GroupBox4);
		this.TabPage12.Controls.Add(this._Button37);
		this.TabPage12.Controls.Add(this._Button26);
		this.TabPage12.Controls.Add(this._Button34);
		this.TabPage12.Controls.Add(this._Button33);
		this.TabPage12.Controls.Add(this._Button32);
		this.TabPage12.Controls.Add(this._Button31);
		this.TabPage12.Controls.Add(this.PB);
		this.TabPage12.Controls.Add(this.Label35);
		this.TabPage12.Controls.Add(this.Label34);
		this.TabPage12.Controls.Add(this._Button29);
		this.TabPage12.Controls.Add(this.Label30);
		this.TabPage12.Controls.Add(this.Label29);
		this.TabPage12.Controls.Add(this.TBMt);
		this.TabPage12.Controls.Add(this.TBMi);
		this.TabPage12.Controls.Add(this.TBAt);
		this.TabPage12.Controls.Add(this.TBAi);
		this.TabPage12.Controls.Add(this._Button28);
		this.TabPage12.Controls.Add(this._Button27);
		System.Windows.Forms.TabPage tabPage27 = this.TabPage12;
		location = new System.Drawing.Point(4, 22);
		tabPage27.Location = location;
		this.TabPage12.Name = "TabPage12";
		System.Windows.Forms.TabPage tabPage28 = this.TabPage12;
		size = new System.Drawing.Size(904, 506);
		tabPage28.Size = size;
		this.TabPage12.TabIndex = 5;
		this.TabPage12.Text = "Ajustes";
		this.TabPage12.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button61 = this._Button56;
		location = new System.Drawing.Point(448, 118);
		button61.Location = location;
		this._Button56.Name = "Button56";
		System.Windows.Forms.Button button62 = this._Button56;
		size = new System.Drawing.Size(174, 24);
		button62.Size = size;
		this._Button56.TabIndex = 306;
		this._Button56.Text = "recalcularcostos";
		this._Button56.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button63 = this._Button55;
		location = new System.Drawing.Point(665, 479);
		button63.Location = location;
		this._Button55.Name = "Button55";
		System.Windows.Forms.Button button64 = this._Button55;
		size = new System.Drawing.Size(174, 24);
		button64.Size = size;
		this._Button55.TabIndex = 305;
		this._Button55.Text = "Corregir hba1c";
		this._Button55.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button65 = this._Button54;
		location = new System.Drawing.Point(448, 479);
		button65.Location = location;
		this._Button54.Name = "Button54";
		System.Windows.Forms.Button button66 = this._Button54;
		size = new System.Drawing.Size(174, 24);
		button66.Size = size;
		this._Button54.TabIndex = 304;
		this._Button54.Text = "Actualizar Envío a web";
		this._Button54.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button67 = this._Button53;
		location = new System.Drawing.Point(448, 461);
		button67.Location = location;
		this._Button53.Name = "Button53";
		System.Windows.Forms.Button button68 = this._Button53;
		size = new System.Drawing.Size(174, 24);
		button68.Size = size;
		this._Button53.TabIndex = 303;
		this._Button53.Text = "Actualizar Validador";
		this._Button53.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button69 = this._Button50;
		location = new System.Drawing.Point(665, 461);
		button69.Location = location;
		this._Button50.Name = "Button50";
		System.Windows.Forms.Button button70 = this._Button50;
		size = new System.Drawing.Size(174, 24);
		button70.Size = size;
		this._Button50.TabIndex = 302;
		this._Button50.Text = "Corregir linea 2";
		this._Button50.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this._Button52);
		this.GroupBox6.Controls.Add(this._Button51);
		this.GroupBox6.Controls.Add(this.TBUnicoT);
		this.GroupBox6.Controls.Add(this._Button49);
		this.GroupBox6.Controls.Add(this.TBTabla);
		this.GroupBox6.Controls.Add(this.Label39);
		this.GroupBox6.Controls.Add(this.Label38);
		this.GroupBox6.Controls.Add(this.Label37);
		this.GroupBox6.Controls.Add(this.TBLinea);
		this.GroupBox6.Controls.Add(this.TBUnicoI);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(373, 336);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(496, 119);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 301;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Duplicados";
		System.Windows.Forms.Button button71 = this._Button52;
		location = new System.Drawing.Point(292, 75);
		button71.Location = location;
		this._Button52.Name = "Button52";
		System.Windows.Forms.Button button72 = this._Button52;
		size = new System.Drawing.Size(174, 24);
		button72.Size = size;
		this._Button52.TabIndex = 300;
		this._Button52.Text = "eliminar en ordenesL()";
		this._Button52.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button73 = this._Button51;
		location = new System.Drawing.Point(292, 18);
		button73.Location = location;
		this._Button51.Name = "Button51";
		System.Windows.Forms.Button button74 = this._Button51;
		size = new System.Drawing.Size(174, 24);
		button74.Size = size;
		this._Button51.TabIndex = 299;
		this._Button51.Text = "eliminar en ordenesL";
		this._Button51.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBUnicoT = this.TBUnicoT;
		location = new System.Drawing.Point(176, 51);
		tBUnicoT.Location = location;
		this.TBUnicoT.MaxLength = 15;
		this.TBUnicoT.Name = "TBUnicoT";
		System.Windows.Forms.TextBox tBUnicoT2 = this.TBUnicoT;
		size = new System.Drawing.Size(95, 21);
		tBUnicoT2.Size = size;
		this.TBUnicoT.TabIndex = 298;
		System.Windows.Forms.Button button75 = this._Button49;
		location = new System.Drawing.Point(292, 49);
		button75.Location = location;
		this._Button49.Name = "Button49";
		System.Windows.Forms.Button button76 = this._Button49;
		size = new System.Drawing.Size(174, 24);
		button76.Size = size;
		this._Button49.TabIndex = 297;
		this._Button49.Text = "eliminar en peticionesL()";
		this._Button49.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBTabla = this.TBTabla;
		location = new System.Drawing.Point(75, 24);
		tBTabla.Location = location;
		this.TBTabla.MaxLength = 15;
		this.TBTabla.Name = "TBTabla";
		System.Windows.Forms.TextBox tBTabla2 = this.TBTabla;
		size = new System.Drawing.Size(55, 21);
		tBTabla2.Size = size;
		this.TBTabla.TabIndex = 293;
		this.Label39.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label39;
		location = new System.Drawing.Point(19, 29);
		label61.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label62 = this.Label39;
		size = new System.Drawing.Size(35, 13);
		label62.Size = size;
		this.Label39.TabIndex = 292;
		this.Label39.Text = "tabla";
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label63 = this.Label38;
		location = new System.Drawing.Point(19, 82);
		label63.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label64 = this.Label38;
		size = new System.Drawing.Size(34, 13);
		label64.Size = size;
		this.Label38.TabIndex = 291;
		this.Label38.Text = "línea";
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label37;
		location = new System.Drawing.Point(19, 55);
		label65.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label66 = this.Label37;
		size = new System.Drawing.Size(37, 13);
		label66.Size = size;
		this.Label37.TabIndex = 290;
		this.Label37.Text = "único";
		System.Windows.Forms.TextBox tBLinea = this.TBLinea;
		location = new System.Drawing.Point(75, 78);
		tBLinea.Location = location;
		this.TBLinea.MaxLength = 15;
		this.TBLinea.Name = "TBLinea";
		System.Windows.Forms.TextBox tBLinea2 = this.TBLinea;
		size = new System.Drawing.Size(55, 21);
		tBLinea2.Size = size;
		this.TBLinea.TabIndex = 289;
		System.Windows.Forms.TextBox tBUnicoI = this.TBUnicoI;
		location = new System.Drawing.Point(75, 51);
		tBUnicoI.Location = location;
		this.TBUnicoI.MaxLength = 15;
		this.TBUnicoI.Name = "TBUnicoI";
		System.Windows.Forms.TextBox tBUnicoI2 = this.TBUnicoI;
		size = new System.Drawing.Size(95, 21);
		tBUnicoI2.Size = size;
		this.TBUnicoI.TabIndex = 288;
		System.Windows.Forms.Button button77 = this._Button48;
		location = new System.Drawing.Point(709, 72);
		button77.Location = location;
		this._Button48.Name = "Button48";
		System.Windows.Forms.Button button78 = this._Button48;
		size = new System.Drawing.Size(174, 24);
		button78.Size = size;
		this._Button48.TabIndex = 300;
		this._Button48.Text = "Convertir Resultados";
		this._Button48.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button79 = this._Button47;
		location = new System.Drawing.Point(448, 12);
		button79.Location = location;
		this._Button47.Name = "Button47";
		System.Windows.Forms.Button button80 = this._Button47;
		size = new System.Drawing.Size(174, 24);
		button80.Size = size;
		this._Button47.TabIndex = 299;
		this._Button47.Text = "Exámenes con Mayúsculas";
		this._Button47.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button81 = this._Button46;
		location = new System.Drawing.Point(709, 12);
		button81.Location = location;
		this._Button46.Name = "Button46";
		System.Windows.Forms.Button button82 = this._Button46;
		size = new System.Drawing.Size(174, 24);
		button82.Size = size;
		this._Button46.TabIndex = 298;
		this._Button46.Text = "Separar Nombres";
		this._Button46.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button83 = this._Button42;
		location = new System.Drawing.Point(8, 459);
		button83.Location = location;
		this._Button42.Name = "Button42";
		System.Windows.Forms.Button button84 = this._Button42;
		size = new System.Drawing.Size(174, 24);
		button84.Size = size;
		this._Button42.TabIndex = 297;
		this._Button42.Text = "Reparar log impresión";
		this._Button42.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button85 = this._Button41;
		location = new System.Drawing.Point(709, 42);
		button85.Location = location;
		this._Button41.Name = "Button41";
		System.Windows.Forms.Button button86 = this._Button41;
		size = new System.Drawing.Size(174, 24);
		button86.Size = size;
		this._Button41.TabIndex = 296;
		this._Button41.Text = "Traspasar Eliminados";
		this._Button41.UseVisualStyleBackColor = true;
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label32;
		location = new System.Drawing.Point(765, 251);
		label67.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label68 = this.Label32;
		size = new System.Drawing.Size(51, 13);
		label68.Size = size;
		this.Label32.TabIndex = 295;
		this.Label32.Text = "C. Max.";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label31;
		location = new System.Drawing.Point(765, 226);
		label69.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label70 = this.Label31;
		size = new System.Drawing.Size(47, 13);
		label70.Size = size;
		this.Label31.TabIndex = 294;
		this.Label31.Text = "C. Min.";
		System.Windows.Forms.TextBox tBCMax = this.TBCMax;
		location = new System.Drawing.Point(831, 248);
		tBCMax.Location = location;
		this.TBCMax.MaxLength = 15;
		this.TBCMax.Name = "TBCMax";
		System.Windows.Forms.TextBox tBCMax2 = this.TBCMax;
		size = new System.Drawing.Size(51, 21);
		tBCMax2.Size = size;
		this.TBCMax.TabIndex = 293;
		System.Windows.Forms.TextBox tBCMin = this.TBCMin;
		location = new System.Drawing.Point(831, 223);
		tBCMin.Location = location;
		this.TBCMin.MaxLength = 15;
		this.TBCMin.Name = "TBCMin";
		System.Windows.Forms.TextBox tBCMin2 = this.TBCMin;
		size = new System.Drawing.Size(51, 21);
		tBCMin2.Size = size;
		this.TBCMin.TabIndex = 288;
		System.Windows.Forms.Button button87 = this._Button40;
		location = new System.Drawing.Point(4, 155);
		button87.Location = location;
		this._Button40.Name = "Button40";
		System.Windows.Forms.Button button88 = this._Button40;
		size = new System.Drawing.Size(174, 24);
		button88.Size = size;
		this._Button40.TabIndex = 292;
		this._Button40.Text = "Recalcular Críticos";
		this._Button40.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button89 = this._Button38;
		location = new System.Drawing.Point(280, 405);
		button89.Location = location;
		this._Button38.Name = "Button38";
		System.Windows.Forms.Button button90 = this._Button38;
		size = new System.Drawing.Size(78, 24);
		button90.Size = size;
		this._Button38.TabIndex = 291;
		this._Button38.Text = "Traer C.";
		this._Button38.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button91 = this._Button36;
		location = new System.Drawing.Point(184, 405);
		button91.Location = location;
		this._Button36.Name = "Button36";
		System.Windows.Forms.Button button92 = this._Button36;
		size = new System.Drawing.Size(78, 24);
		button92.Size = size;
		this._Button36.TabIndex = 290;
		this._Button36.Text = "Enviar C.";
		this._Button36.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button93 = this._Button35;
		location = new System.Drawing.Point(184, 459);
		button93.Location = location;
		this._Button35.Name = "Button35";
		System.Windows.Forms.Button button94 = this._Button35;
		size = new System.Drawing.Size(174, 24);
		button94.Size = size;
		this._Button35.TabIndex = 289;
		this._Button35.Text = "Reparar Críticos=0";
		this._Button35.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.TBPos);
		this.GroupBox5.Controls.Add(this.TBCodPer);
		this.GroupBox5.Controls.Add(this.TBCodExa);
		this.GroupBox5.Controls.Add(this.RBE);
		this.GroupBox5.Controls.Add(this.RBS);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(505, 149);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(247, 166);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 288;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Exámenes";
		System.Windows.Forms.TextBox tBPos = this.TBPos;
		location = new System.Drawing.Point(204, 102);
		tBPos.Location = location;
		this.TBPos.Name = "TBPos";
		System.Windows.Forms.TextBox tBPos2 = this.TBPos;
		size = new System.Drawing.Size(26, 21);
		tBPos2.Size = size;
		this.TBPos.TabIndex = 289;
		System.Windows.Forms.TextBox tBCodPer = this.TBCodPer;
		location = new System.Drawing.Point(96, 102);
		tBCodPer.Location = location;
		this.TBCodPer.MaxLength = 15;
		this.TBCodPer.Name = "TBCodPer";
		System.Windows.Forms.TextBox tBCodPer2 = this.TBCodPer;
		size = new System.Drawing.Size(106, 21);
		tBCodPer2.Size = size;
		this.TBCodPer.TabIndex = 288;
		System.Windows.Forms.TextBox tBCodExa = this.TBCodExa;
		location = new System.Drawing.Point(96, 73);
		tBCodExa.Location = location;
		this.TBCodExa.MaxLength = 15;
		this.TBCodExa.Name = "TBCodExa";
		System.Windows.Forms.TextBox tBCodExa2 = this.TBCodExa;
		size = new System.Drawing.Size(134, 21);
		tBCodExa2.Size = size;
		this.TBCodExa.TabIndex = 287;
		this.RBE.AutoSize = true;
		System.Windows.Forms.RadioButton rBE = this.RBE;
		location = new System.Drawing.Point(19, 74);
		rBE.Location = location;
		this.RBE.Name = "RBE";
		System.Windows.Forms.RadioButton rBE2 = this.RBE;
		size = new System.Drawing.Size(71, 17);
		rBE2.Size = size;
		this.RBE.TabIndex = 286;
		this.RBE.Text = "Examen";
		this.RBE.UseVisualStyleBackColor = true;
		this.RBS.AutoSize = true;
		this.RBS.Checked = true;
		System.Windows.Forms.RadioButton rBS = this.RBS;
		location = new System.Drawing.Point(19, 59);
		rBS.Location = location;
		this.RBS.Name = "RBS";
		System.Windows.Forms.RadioButton rBS2 = this.RBS;
		size = new System.Drawing.Size(58, 17);
		rBS2.Size = size;
		this.RBS.TabIndex = 285;
		this.RBS.TabStop = true;
		this.RBS.Text = "Todos";
		this.RBS.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.RBV);
		this.GroupBox4.Controls.Add(this.RBN);
		this.GroupBox4.Controls.Add(this.RBT);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(371, 149);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(121, 166);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 287;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Estado";
		this.RBV.AutoSize = true;
		System.Windows.Forms.RadioButton rBV = this.RBV;
		location = new System.Drawing.Point(14, 74);
		rBV.Location = location;
		this.RBV.Name = "RBV";
		System.Windows.Forms.RadioButton rBV2 = this.RBV;
		size = new System.Drawing.Size(79, 17);
		rBV2.Size = size;
		this.RBV.TabIndex = 285;
		this.RBV.Text = "Validados";
		this.RBV.UseVisualStyleBackColor = true;
		this.RBN.AutoSize = true;
		System.Windows.Forms.RadioButton rBN = this.RBN;
		location = new System.Drawing.Point(14, 89);
		rBN.Location = location;
		this.RBN.Name = "RBN";
		System.Windows.Forms.RadioButton rBN2 = this.RBN;
		size = new System.Drawing.Size(98, 17);
		rBN2.Size = size;
		this.RBN.TabIndex = 286;
		this.RBN.Text = "No Validados";
		this.RBN.UseVisualStyleBackColor = true;
		this.RBT.AutoSize = true;
		this.RBT.Checked = true;
		System.Windows.Forms.RadioButton rBT = this.RBT;
		location = new System.Drawing.Point(14, 59);
		rBT.Location = location;
		this.RBT.Name = "RBT";
		System.Windows.Forms.RadioButton rBT2 = this.RBT;
		size = new System.Drawing.Size(58, 17);
		rBT2.Size = size;
		this.RBT.TabIndex = 284;
		this.RBT.TabStop = true;
		this.RBT.Text = "Todos";
		this.RBT.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button95 = this._Button37;
		location = new System.Drawing.Point(184, 90);
		button95.Location = location;
		this._Button37.Name = "Button37";
		System.Windows.Forms.Button button96 = this._Button37;
		size = new System.Drawing.Size(174, 24);
		button96.Size = size;
		this._Button37.TabIndex = 283;
		this._Button37.Text = "Numerar Ordenes";
		this._Button37.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button97 = this._Button26;
		location = new System.Drawing.Point(184, 248);
		button97.Location = location;
		this._Button26.Name = "Button26";
		System.Windows.Forms.Button button98 = this._Button26;
		size = new System.Drawing.Size(174, 24);
		button98.Size = size;
		this._Button26.TabIndex = 282;
		this._Button26.Text = "Marcar Alterados";
		this._Button26.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button99 = this._Button34;
		location = new System.Drawing.Point(184, 183);
		button99.Location = location;
		this._Button34.Name = "Button34";
		System.Windows.Forms.Button button100 = this._Button34;
		size = new System.Drawing.Size(174, 24);
		button100.Size = size;
		this._Button34.TabIndex = 279;
		this._Button34.Text = "Reasignar Alterados";
		this._Button34.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button101 = this._Button33;
		location = new System.Drawing.Point(184, 355);
		button101.Location = location;
		this._Button33.Name = "Button33";
		System.Windows.Forms.Button button102 = this._Button33;
		size = new System.Drawing.Size(174, 24);
		button102.Size = size;
		this._Button33.TabIndex = 278;
		this._Button33.Text = "Reasignar Métodos";
		this._Button33.UseVisualStyleBackColor = true;
		this._Button32.Enabled = false;
		System.Windows.Forms.Button button103 = this._Button32;
		location = new System.Drawing.Point(184, 323);
		button103.Location = location;
		this._Button32.Name = "Button32";
		System.Windows.Forms.Button button104 = this._Button32;
		size = new System.Drawing.Size(174, 24);
		button104.Size = size;
		this._Button32.TabIndex = 277;
		this._Button32.Text = "Reasignar Unidades";
		this._Button32.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button105 = this._Button31;
		location = new System.Drawing.Point(184, 291);
		button105.Location = location;
		this._Button31.Name = "Button31";
		System.Windows.Forms.Button button106 = this._Button31;
		size = new System.Drawing.Size(174, 24);
		button106.Size = size;
		this._Button31.TabIndex = 276;
		this._Button31.Text = "Reasignar Res. anteriores";
		this._Button31.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar pB = this.PB;
		location = new System.Drawing.Point(297, 18);
		pB.Location = location;
		this.PB.Name = "PB";
		System.Windows.Forms.ProgressBar pB2 = this.PB;
		size = new System.Drawing.Size(146, 23);
		pB2.Size = size;
		this.PB.TabIndex = 275;
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label35;
		location = new System.Drawing.Point(19, 63);
		label71.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label72 = this.Label35;
		size = new System.Drawing.Size(38, 13);
		label72.Size = size;
		this.Label35.TabIndex = 274;
		this.Label35.Text = "hasta";
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label34;
		location = new System.Drawing.Point(19, 37);
		label73.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label74 = this.Label34;
		size = new System.Drawing.Size(41, 13);
		label74.Size = size;
		this.Label34.TabIndex = 273;
		this.Label34.Text = "desde";
		System.Windows.Forms.Button button107 = this._Button29;
		location = new System.Drawing.Point(184, 155);
		button107.Location = location;
		this._Button29.Name = "Button29";
		System.Windows.Forms.Button button108 = this._Button29;
		size = new System.Drawing.Size(174, 24);
		button108.Size = size;
		this._Button29.TabIndex = 268;
		this._Button29.Text = "Agregar Críticos";
		this._Button29.UseVisualStyleBackColor = true;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label30;
		location = new System.Drawing.Point(137, 18);
		label75.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label76 = this.Label30;
		size = new System.Drawing.Size(28, 13);
		label76.Size = size;
		this.Label30.TabIndex = 267;
		this.Label30.Text = "año";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label29;
		location = new System.Drawing.Point(77, 18);
		label77.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label78 = this.Label29;
		size = new System.Drawing.Size(31, 13);
		label78.Size = size;
		this.Label29.TabIndex = 266;
		this.Label29.Text = "mes";
		System.Windows.Forms.TextBox tBMt = this.TBMt;
		location = new System.Drawing.Point(72, 60);
		tBMt.Location = location;
		this.TBMt.Name = "TBMt";
		System.Windows.Forms.TextBox tBMt2 = this.TBMt;
		size = new System.Drawing.Size(52, 21);
		tBMt2.Size = size;
		this.TBMt.TabIndex = 265;
		System.Windows.Forms.TextBox tBMi = this.TBMi;
		location = new System.Drawing.Point(72, 34);
		tBMi.Location = location;
		this.TBMi.Name = "TBMi";
		System.Windows.Forms.TextBox tBMi2 = this.TBMi;
		size = new System.Drawing.Size(52, 21);
		tBMi2.Size = size;
		this.TBMi.TabIndex = 264;
		System.Windows.Forms.TextBox tBAt = this.TBAt;
		location = new System.Drawing.Point(130, 60);
		tBAt.Location = location;
		this.TBAt.Name = "TBAt";
		System.Windows.Forms.TextBox tBAt2 = this.TBAt;
		size = new System.Drawing.Size(52, 21);
		tBAt2.Size = size;
		this.TBAt.TabIndex = 263;
		System.Windows.Forms.TextBox tBAi = this.TBAi;
		location = new System.Drawing.Point(130, 34);
		tBAi.Location = location;
		this.TBAi.Name = "TBAi";
		System.Windows.Forms.TextBox tBAi2 = this.TBAi;
		size = new System.Drawing.Size(52, 21);
		tBAi2.Size = size;
		this.TBAi.TabIndex = 262;
		System.Windows.Forms.Button button109 = this._Button28;
		location = new System.Drawing.Point(184, 220);
		button109.Location = location;
		this._Button28.Name = "Button28";
		System.Windows.Forms.Button button110 = this._Button28;
		size = new System.Drawing.Size(174, 24);
		button110.Size = size;
		this._Button28.TabIndex = 258;
		this._Button28.Text = "Recalcular Alterados";
		this._Button28.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button111 = this._Button27;
		location = new System.Drawing.Point(184, 118);
		button111.Location = location;
		this._Button27.Name = "Button27";
		System.Windows.Forms.Button button112 = this._Button27;
		size = new System.Drawing.Size(174, 24);
		button112.Size = size;
		this._Button27.TabIndex = 257;
		this._Button27.Text = "Numerar Ordenes = 0";
		this._Button27.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button113 = this._Button57;
		location = new System.Drawing.Point(709, 102);
		button113.Location = location;
		this._Button57.Name = "Button57";
		System.Windows.Forms.Button button114 = this._Button57;
		size = new System.Drawing.Size(174, 24);
		button114.Size = size;
		this._Button57.TabIndex = 307;
		this._Button57.Text = "Convertir a Estructuras";
		this._Button57.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(934, 546);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Soporte";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Funciones avanzadas";
		this.GBSeleccionR.ResumeLayout(false);
		this.GBSeleccionR.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVResultados).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage11.ResumeLayout(false);
		this.GBSeleccionC.ResumeLayout(false);
		this.GBSeleccionC.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVContenidosP).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVContenidosE).EndInit();
		this.TabPage3.ResumeLayout(false);
		this.TabPage3.PerformLayout();
		this.GBSql.ResumeLayout(false);
		this.GBSql.PerformLayout();
		this.GBMdb.ResumeLayout(false);
		this.GBMdb.PerformLayout();
		this.TabPage4.ResumeLayout(false);
		this.TabControl2.ResumeLayout(false);
		this.TabPage10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVProcedenciasL).EndInit();
		this.TabPage5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVOrdenesLUU).EndInit();
		this.TabPage6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVOrdenesLU).EndInit();
		this.TabPage7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVPeticionesLU).EndInit();
		this.TabPage8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVLogsLU).EndInit();
		this.TabPage9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVPacientesLU).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage12.ResumeLayout(false);
		this.TabPage12.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.ResumeLayout(false);
	}

	private void OperacionOrd_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersion.Text;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersionNeo.Text;
		}
		LeerParametrizacion();
		LeerExamenes();
		FijarColumnas();
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			TBOrigen.Text = "c:\\nobel1.0\\informes";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			TBOrigen.Text = "c:\\neolab2.0\\informes";
		}
		TBDestino.Text = "ftp://" + ipftp + "/" + subdominioftp + "/informes/";
		TBServidorH.Text = ipweb;
		TBCatalogoH.Text = catalogoweb;
		TBUsuarioH.Text = usuarioweb;
		TBClaveH.Text = claveweb;
		TBServidor.Text = Dns.GetHostName();
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				ncorrel = oleDbDataReader["orden"].ToString();
				if (Conversions.ToInteger(oleDbDataReader["volumen"]) == 0)
				{
					volumen = false;
				}
				else
				{
					volumen = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["volumen"]) == 2)
				{
					dual = true;
				}
				else
				{
					dual = false;
				}
				string[] array = oleDbDataReader["bdweb"].ToString().Split(';');
				ipweb = array[0];
				catalogoweb = array[1];
				usuarioweb = array[2];
				claveweb = array[3];
				if (Operators.CompareString(array[0], "", TextCompare: false) != 0)
				{
					servidorweb = "Provider=SQLOLEDB;data source=" + array[0] + "; initial catalog=" + array[1] + "; user id=" + array[2] + "; password=" + array[3] + ";";
				}
				string[] array2 = oleDbDataReader["bdweb2"].ToString().Split(';');
				if (Operators.CompareString(array2[0], "", TextCompare: false) != 0)
				{
					servidorweb2 = "Provider=SQLOLEDB;data source=" + array2[0] + "; initial catalog=" + array2[1] + "; user id=" + array2[2] + "; password=" + array2[3] + ";";
				}
				string[] array3 = oleDbDataReader["ftpweb"].ToString().Split(';');
				if (Operators.CompareString(array3[0], "", TextCompare: false) != 0)
				{
					ipftp = array3[0];
					subdominioftp = array3[1];
					usuarioftp = array3[2];
					claveftp = array3[3];
				}
				finicio = Conversions.ToDate(Class4.FechaInicio());
			}
		}
	}

	public void LeerExamenes()
	{
		CBExamen.Items.Clear();
		CBExamenes.Items.Clear();
		CBExamenes.Items.Add("todos");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM examenesdefL WHERE habilitado= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBExamen.Items.Add(oleDbDataReader["nombre"].ToString());
					CBExamenes.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVResultados = DGVResultados;
		dGVResultados.Columns.Clear();
		dGVResultados.Columns.Add("Fecha", "Fecha");
		dGVResultados.Columns.Add("Orden", "Orden");
		dGVResultados.Columns.Add("#", "#");
		dGVResultados.Columns.Add("Examen", "Examen");
		dGVResultados.Columns.Add("p1", "p1");
		dGVResultados.Columns.Add("p2", "p2");
		dGVResultados.Columns.Add("cod.", "cod.");
		dGVResultados.Columns.Add("res.", "res.");
		dGVResultados.Columns.Add("uni.", "uni.");
		dGVResultados.Columns.Add("ref.", "ref.");
		dGVResultados.Columns.Add("met.", "met.");
		dGVResultados.Columns.Add("min.", "min.");
		dGVResultados.Columns.Add("max.", "max.");
		dGVResultados.Columns.Add("alt.", "alt.");
		dGVResultados.Columns.Add("r.ant.", "r.ant.");
		dGVResultados.Columns.Add("res", "res");
		dGVResultados.Columns.Add("unico", "unico");
		dGVResultados.Columns.Add("rn", "rn");
		dGVResultados.Columns.Add("", "");
		dGVResultados.Columns[0].Width = 75;
		dGVResultados.Columns[1].Width = 65;
		dGVResultados.Columns[2].Width = 25;
		dGVResultados.Columns[3].Width = 80;
		dGVResultados.Columns[4].Width = 25;
		dGVResultados.Columns[5].Width = 25;
		dGVResultados.Columns[6].Width = 80;
		dGVResultados.Columns[7].Width = 80;
		dGVResultados.Columns[8].Width = 60;
		dGVResultados.Columns[9].Width = 75;
		dGVResultados.Columns[10].Width = 60;
		dGVResultados.Columns[11].Width = 40;
		dGVResultados.Columns[12].Width = 40;
		dGVResultados.Columns[13].Width = 30;
		dGVResultados.Columns[14].Width = 80;
		dGVResultados.Columns[15].Visible = false;
		dGVResultados.Columns[16].Visible = false;
		dGVResultados.Columns[17].Visible = false;
		dGVResultados.Columns[18].Width = 18;
		dGVResultados.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVResultados = null;
		DataGridView dGVContenidosP = DGVContenidosP;
		dGVContenidosP.Columns.Clear();
		dGVContenidosP.Columns.Add("Fecha", "Fecha");
		dGVContenidosP.Columns.Add("Orden", "Orden");
		dGVContenidosP.Columns.Add("Id Pac", "Id Pac");
		dGVContenidosP.Columns.Add("Estado", "Estado");
		dGVContenidosP.Columns.Add("unico", "unico");
		dGVContenidosP.Columns.Add("fecha0", "fecha0");
		dGVContenidosP.Columns.Add("orden0", "orden0");
		dGVContenidosP.Columns.Add("idpac0", "idpac0");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Eliminar";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVContenidosP.Columns.Add(dataGridViewButtonColumn);
		dGVContenidosP.Columns.Add("", "");
		dGVContenidosP.Columns[0].Width = 75;
		dGVContenidosP.Columns[1].Width = 65;
		dGVContenidosP.Columns[2].Width = 95;
		dGVContenidosP.Columns[3].Width = 80;
		dGVContenidosP.Columns[4].Visible = false;
		dGVContenidosP.Columns[5].Visible = false;
		dGVContenidosP.Columns[6].Visible = false;
		dGVContenidosP.Columns[7].Visible = false;
		dGVContenidosP.Columns[8].Width = 30;
		dGVContenidosP.Columns[9].Width = 18;
		dGVContenidosP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVContenidosP = null;
		DataGridView dGVContenidosE = DGVContenidosE;
		dGVContenidosE.Columns.Clear();
		dGVContenidosE.Columns.Add("Fecha", "Fecha");
		dGVContenidosE.Columns.Add("Orden", "Orden");
		dGVContenidosE.Columns.Add("#", "#");
		dGVContenidosE.Columns.Add("Examen", "Examen");
		dGVContenidosE.Columns.Add("Estado", "Estado");
		dGVContenidosE.Columns.Add("unico", "unico");
		dGVContenidosE.Columns.Add("fecha0", "fecha0");
		dGVContenidosE.Columns.Add("orden0", "orden0");
		dGVContenidosE.Columns.Add("linea0", "linea0");
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "Eliminar";
		dataGridViewButtonColumn2.HeaderText = "-";
		dGVContenidosE.Columns.Add(dataGridViewButtonColumn2);
		dGVContenidosE.Columns.Add("", "");
		dGVContenidosE.Columns[0].Width = 75;
		dGVContenidosE.Columns[1].Width = 65;
		dGVContenidosE.Columns[2].Width = 25;
		dGVContenidosE.Columns[3].Width = 80;
		dGVContenidosE.Columns[4].Width = 60;
		dGVContenidosE.Columns[5].Visible = false;
		dGVContenidosE.Columns[6].Visible = false;
		dGVContenidosE.Columns[7].Visible = false;
		dGVContenidosE.Columns[8].Visible = false;
		dGVContenidosE.Columns[9].Width = 30;
		dGVContenidosE.Columns[10].Width = 18;
		dGVContenidosE.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVContenidosE = null;
	}

	private void BAplicarR_Click(object sender, EventArgs e)
	{
		LeerSeleccionR();
	}

	private void BAplicarC_Click(object sender, EventArgs e)
	{
		LeerSeleccionC();
	}

	private void BModificarR_Click(object sender, EventArgs e)
	{
		DGVResultados.ReadOnly = false;
		GBSeleccionR.Enabled = false;
		BAplicarR.Enabled = false;
		BModificarR.Visible = false;
		BAceptarR.Visible = true;
		BCancelarR.Visible = true;
		DGVResultados.Focus();
	}

	private void BModificarC_Click(object sender, EventArgs e)
	{
		DGVContenidosE.ReadOnly = false;
		GBSeleccionC.Enabled = false;
		BAplicarC.Enabled = false;
		BModificarC.Visible = false;
		BAceptarC.Visible = true;
		BCancelarC.Visible = true;
		DGVContenidosE.Focus();
	}

	private void BRepararC_Click(object sender, EventArgs e)
	{
		BRepararC.Enabled = false;
		checked
		{
			int num = DGVContenidosP.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int idpac = Conversions.ToInteger(DGVContenidosP.Rows[num2].Cells[2].Value);
				string text = CedulaDe(idpac);
				string text2 = NombreDe(idpac);
				int num5 = Conversions.ToInteger(DGVContenidosP.Rows[num2].Cells[4].Value);
				string text3 = DTPFechaC.Value.Year + DTPFechaC.Value.Month.ToString("00");
				string text4 = ProcedenciaDe(num5, text3);
				string text5 = Conversions.ToString(DGVContenidosP.Rows[num2].Cells[0].Value);
				int num6 = Conversions.ToInteger(DGVContenidosP.Rows[num2].Cells[1].Value);
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "SELECT * FROM logsL" + text3 + " WHERE unico= " + Conversions.ToString(num5) + " AND linea= 0 AND (accion= 'Ingreso de Orden' OR accion= 'Modificación de Orden') ORDER BY fecha DESC";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						string[] array = oleDbDataReader["detalle"].ToString().Split(',');
						string text6 = array[1].Substring(5);
						string text7 = array[2].Substring(8);
						string text8 = array[3].Substring(6);
						string text9 = array[4].Substring(14);
						if ((Operators.CompareString(text6, text, TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(text6, 1, 5), "n del", TextCompare: false) != 0))
						{
							string text10 = "único:" + num5 + "\r\n";
							text10 = text10 + "fecha:" + text5 + "\r\n";
							text10 = text10 + "orden:" + num6 + "\r\n";
							text10 = text10 + "proc:" + text4 + "\r\n";
							text10 = text10 + "idpac:" + idpac + "\r\n";
							text10 = text10 + "nombre:" + text7 + "\r\n";
							text10 = text10 + "rut:" + text6 + "\r\n";
							text10 = text10 + "sexo:" + text8 + "\r\n";
							text10 = text10 + "fnac:" + text9 + "\r\n";
							text10 = text10 + "(actual:" + text + " " + text2 + ")";
							MessageBox.Show(text10);
							int num7 = IdDe("cedula", text6);
							string text11;
							if ((num7 == 0) | (Operators.CompareString(text6, "", TextCompare: false) == 0))
							{
								num7 = SiguienteCorrelativo("paciente", 0, 0, 0, text4);
								text11 = "INSERT INTO pacientesL (id, nombre, cedula, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, getario, fingreso) VALUES(";
								text11 = text11 + Conversions.ToString(num7) + ", '" + text7 + "', '" + text6 + "', '" + text8 + "', '" + text9 + "', '', '', '', '', '', '', '', '')";
								OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
								oleDbConnection2.Open();
								OleDbCommand oleDbCommand2 = new OleDbCommand(text11, oleDbConnection2);
								object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
								oleDbConnection2.Close();
							}
							text11 = "UPDATE ordenesL SET idpaciente= " + Conversions.ToString(num7) + " WHERE unico= " + Conversions.ToString(num5);
							OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
							oleDbConnection3.Open();
							OleDbCommand oleDbCommand3 = new OleDbCommand(text11, oleDbConnection3);
							object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
							text11 = "UPDATE ordenesL" + text3 + " SET idpaciente= " + Conversions.ToString(num7) + " WHERE unico= " + Conversions.ToString(num5);
							oleDbCommand3 = new OleDbCommand(text11, oleDbConnection3);
							objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
							oleDbConnection3.Close();
						}
					}
				}
				num2++;
			}
			BRepararC.Enabled = true;
		}
	}

	private void BAceptarR_Click(object sender, EventArgs e)
	{
		string text = DTPFecha.Value.Year + DTPFecha.Value.Month.ToString("00");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			int num = DGVResultados.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVResultados.Rows[num2].Cells[4].Value, "|"), DGVResultados.Rows[num2].Cells[5].Value), "|"), Strings.Left(Conversions.ToString(Operators.ConcatenateObject(DGVResultados.Rows[num2].Cells[6].Value, "               ")), 15)), "|"), DGVResultados.Rows[num2].Cells[7].Value), "|"), DGVResultados.Rows[num2].Cells[8].Value), "|"), DGVResultados.Rows[num2].Cells[9].Value), "|"), DGVResultados.Rows[num2].Cells[10].Value), "|"), DGVResultados.Rows[num2].Cells[11].Value), "|"), DGVResultados.Rows[num2].Cells[12].Value), "|"), DGVResultados.Rows[num2].Cells[13].Value), "|"), DGVResultados.Rows[num2].Cells[14].Value));
				if (Operators.ConditionalCompareObjectNotEqual(text2, DGVResultados.Rows[num2].Cells[15].Value, TextCompare: false))
				{
					string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("UPDATE peticionesL" + text, " SET resultado"), DGVResultados.Rows[num2].Cells[17].Value), "= '"), text2), "' WHERE unico= "), DGVResultados.Rows[num2].Cells[16].Value), " AND linea= "), DGVResultados.Rows[num2].Cells[2].Value));
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				}
				num2++;
			}
			oleDbConnection.Close();
			DGVResultados.ReadOnly = true;
			GBSeleccionR.Enabled = true;
			BAplicarR.Enabled = true;
			BModificarR.Visible = true;
			BAceptarR.Visible = false;
			BCancelarR.Visible = false;
			LeerSeleccionR();
		}
	}

	private void BAceptarC_Click(object sender, EventArgs e)
	{
		string text = DTPFechaC.Value.Year + DTPFechaC.Value.Month.ToString("00");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			int num = DGVContenidosE.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				num2++;
			}
			oleDbConnection.Close();
			DGVResultados.ReadOnly = true;
			GBSeleccionR.Enabled = true;
			BAplicarR.Enabled = true;
			BModificarR.Visible = true;
			BAceptarR.Visible = false;
			BCancelarR.Visible = false;
			LeerSeleccionR();
		}
	}

	private void BCancelarR_Click(object sender, EventArgs e)
	{
		DGVResultados.ReadOnly = true;
		GBSeleccionR.Enabled = true;
		BAplicarR.Enabled = true;
		BModificarR.Visible = true;
		BAceptarR.Visible = false;
		BCancelarR.Visible = false;
		LeerSeleccionR();
	}

	private void BCancelarC_Click(object sender, EventArgs e)
	{
		DGVContenidosE.ReadOnly = true;
		GBSeleccionC.Enabled = true;
		BAplicarC.Enabled = true;
		BModificarC.Visible = true;
		BAceptarC.Visible = false;
		BCancelarC.Visible = false;
		LeerSeleccionC();
	}

	private void BExPac_Click(object sender, EventArgs e)
	{
		BExPac.Enabled = false;
		if (DGVContenidosE.Visible)
		{
			DGVContenidosE.Visible = false;
			DGVContenidosP.Visible = true;
		}
		else
		{
			DGVContenidosE.Visible = true;
			DGVContenidosP.Visible = false;
		}
		BExPac.Enabled = true;
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		if (!GBSql.Visible & !GBMdb.Visible)
		{
			return;
		}
		Button3.Enabled = false;
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientes", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						try
						{
							string sDest = Class4.RutconFormato(oleDbDataReader["rut"].ToString());
							if (Operators.CompareString(Strings.Mid(sDest, 12, 1), "k", TextCompare: false) == 0)
							{
								StringType.MidStmtStr(ref sDest, 12, 1, "K");
							}
							if (!(!ExisteCedula(sDest) | (Operators.CompareString(sDest, "", TextCompare: false) == 0)))
							{
								continue;
							}
							int num = SgteId("P");
							string sDest2 = oleDbDataReader["nombre"].ToString();
							int length = sDest2.Length;
							int num2 = 1;
							while (true)
							{
								int num3 = num2;
								int num4 = length;
								if (num3 > num4)
								{
									break;
								}
								if (Operators.CompareString(Strings.Mid(sDest2, num2, 1), "'", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest2, num2, 1, " ");
								}
								num2++;
							}
							string text = oleDbDataReader["sexo"].ToString();
							if (Operators.CompareString(text, "M", TextCompare: false) == 0)
							{
								text = "Masculino";
							}
							if (Operators.CompareString(text, "F", TextCompare: false) == 0)
							{
								text = "Femenino";
							}
							string text2 = oleDbDataReader["edad"].ToString();
							string text3 = oleDbDataReader["fechanac"].ToString();
							if (Information.IsDate(text3))
							{
								int num5 = Conversions.ToInteger(Strings.Mid(text3, 1, 2));
								int num6 = Conversions.ToInteger(Strings.Mid(text3, 4, 2));
								int num7;
								if (text3.Length == 8)
								{
									num7 = Conversions.ToInteger(Strings.Mid(text3, 7, 2));
									num7 = ((num7 < 12) ? (num7 + 2000) : (num7 + 1900));
								}
								else
								{
									num7 = Conversions.ToInteger(Strings.Mid(text3, 7, 4));
								}
								text3 = Strings.Format(num5, "00") + "." + Strings.Format(num6, "00") + "." + Strings.Format(num7);
							}
							else
							{
								text3 = "";
							}
							string text4 = oleDbDataReader["fono"].ToString();
							if (Operators.CompareString(text4, "0", TextCompare: false) == 0)
							{
								text4 = "";
							}
							string text5 = oleDbDataReader["direccion"].ToString();
							string text6 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
							string text7 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
							text7 = text7 + "VALUES (" + Conversions.ToString(num) + ", '" + sDest + "', '" + sDest2 + "', '" + text + "', '" + text3 + "', '" + text2 + "', '" + text4 + "', '" + text5 + "', '', '', '', '" + text6 + "')";
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand(text7, oleDbConnection2);
							oleDbConnection2.Open();
							object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
							oleDbConnection2.Close();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							MessageBox.Show(Information.Err().Description, "Interrupción al importar paciente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							Button3.Enabled = true;
							ProjectData.ClearProjectError();
						}
					}
				}
			}
			Button3.Enabled = true;
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		if (!GBSql.Visible & !GBMdb.Visible)
		{
			return;
		}
		Button4.Enabled = false;
		if (CHBorrarExs.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM examenesdefL";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenesdetL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenescosL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenesgruL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenes", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					int num = 0;
					int num41 = default;
					string[] array = default;
					while (oleDbDataReader.Read())
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["codigo"])))
						{
							continue;
						}
						string text = oleDbDataReader["codigo"].ToString();
						string text2 = text;
						int num4;
						if (CHPuntos.Checked)
						{
							text2 = "";
							int length = text.Length;
							int num2 = 1;
							while (true)
							{
								int num3 = num2;
								num4 = length;
								if (num3 > num4)
								{
									break;
								}
								if (Operators.CompareString(Strings.Mid(text, num2, 1), ".", TextCompare: false) != 0)
								{
									text2 += Strings.Mid(text, num2, 1);
								}
								num2++;
							}
						}
						if (ExisteCodigo("examenesdefL", text2))
						{
							continue;
						}
						string text3 = oleDbDataReader["nombre"].ToString();
						string text4 = oleDbDataReader["interno"].ToString();
						string text5 = text3;
						string text6 = text2;
						string text7 = oleDbDataReader["seccion"].ToString();
						string text8 = "";
						string text9 = "";
						string text10 = "";
						string text11 = "";
						int num5 = Conversions.ToInteger(oleDbDataReader["visible"]);
						int num6 = 0;
						int num7 = 1;
						int num8 = 0;
						int num9 = 1;
						int num10 = 0;
						int num11 = Conversions.ToInteger(oleDbDataReader["agrupado"]);
						int num12 = 1;
						string text12 = "";
						string text13 = "";
						int num13 = 1;
						int num14 = 1;
						int num15 = 0;
						int num16 = 0;
						string text14 = oleDbDataReader["tipo"].ToString();
						int num17 = SgtePrioridad();
						int num18 = 1;
						int num19 = 0;
						string text15 = text;
						string text16 = text3;
						int num20 = 0;
						int num21 = 0;
						int num22 = num18;
						int num23 = 0;
						int num24 = 1;
						int num25 = 1;
						string text17 = "";
						num11++;
						if (!((Operators.CompareString(text14, "N", TextCompare: false) == 0) | (Operators.CompareString(text14, "T", TextCompare: false) == 0) | (Operators.CompareString(text14, "X", TextCompare: false) == 0) | (Operators.CompareString(text14, "P", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text14, 1, 1), "F", TextCompare: false) == 0)))
						{
							continue;
						}
						text14 = "P";
						string text18 = Strings.Mid(text3, 1, 1).ToUpper();
						if (Strings.Asc(text18) < 65)
						{
							text18 = "#";
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						string text19 = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, muestra, habilitado, derivado, valorizado, restringido, desglosable, comunicable, informe, entrega, plazo, aviso, factor, costoadj, parametros, elementos, tipo, prioridad, repetible, externalizable, asociado1, asociado2, controlable, recepcionable, planilla, desvalidable, columnas, replicas, indicaciones, letra, urgente) ";
						text19 = text19 + "VALUES ('" + text2 + "', '" + text3 + "', '" + text4 + "', '" + text5 + "', '" + text6 + "', '" + text7 + "', '" + text8 + "', '" + text9 + "', '" + text10 + "', '" + text11 + "', ";
						text19 = text19 + Conversions.ToString(num5) + ", " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + ", " + Conversions.ToString(num9) + ", " + Conversions.ToString(num10) + ", " + Conversions.ToString(num11) + ", ";
						text19 = text19 + Conversions.ToString(num12) + ", '" + text12 + "', '" + text13 + "', " + Conversions.ToString(num13) + ", " + Conversions.ToString(num14) + ", 0, 0, '" + text14 + "', " + Conversions.ToString(num17) + ", " + Conversions.ToString(num18) + ", " + Conversions.ToString(num19) + ", '" + text15 + "', '" + text16 + "', " + Conversions.ToString(num20) + ", " + Conversions.ToString(num21) + ", " + Conversions.ToString(num21) + ", " + Conversions.ToString(num23) + ", 1, " + Conversions.ToString(num25) + ", '" + text17 + "', '" + text18 + "', 0)";
						OleDbCommand oleDbCommand3 = new OleDbCommand(text19, oleDbConnection3);
						oleDbConnection3.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						oleDbConnection3.Close();
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						string text20 = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, col, ajustex, ajustey, numero4) ";
						OleDbCommand oleDbCommand4 = new OleDbCommand();
						oleDbConnection4.Open();
						string text21;
						object objectValue3;
						if (Conversions.ToInteger(oleDbDataReader["perfil"]) == 1)
						{
							text21 = "VALUES ('" + text2 + "', 1, 'Literal', 1, 1, 1, 1, 1, 'Título', '" + text3 + "', '', 1, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 2, 'Literal', 1, 2, 1, 1, 1, 'Encabezado', 'Parámetro', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 3, 'Literal', 4, 2, 1, 1, 1, 'Encabezado', 'Resultado', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 4, 'Literal', 6, 2, 1, 1, 1, 'Encabezado', 'Unidad', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 5, 'Literal', 7, 2, 1, 1, 1, 'Encabezado', 'Valor de Referencia', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 6, 'Literal', 9, 2, 1, 1, 1, 'Encabezado', 'Método', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						}
						else
						{
							text21 = "VALUES ('" + text2 + "', 1, 'Literal', 1, 1, 1, 1, 1, 'Encabezado', 'Parámetro', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 2, 'Literal', 4, 1, 1, 1, 1, 'Encabezado', 'Resultado', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 3, 'Literal', 6, 1, 1, 1, 1, 'Encabezado', 'Unidad', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 4, 'Literal', 7, 1, 1, 1, 1, 'Encabezado', 'Valor de Referencia', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 5, 'Literal', 9, 1, 1, 1, 1, 'Encabezado', 'Método', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							text21 = "VALUES ('" + text2 + "', 6, 'Literal', 1, 2, 1, 1, 1, 'Texto', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
							objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						}
						int num26 = 7;
						int num27 = 3;
						int num28 = 101;
						int num29 = 1;
						int num30 = 0;
						int num31 = 1;
						int num32 = 4;
						int num33 = 6;
						int num34 = 7;
						int num35 = 9;
						int num36 = Conversions.ToInteger(oleDbDataReader["examenes"]);
						int num37 = 1;
						while (true)
						{
							int num38 = num37;
							num4 = num36;
							if (num38 > num4)
							{
								break;
							}
							string text22 = oleDbDataReader[num37 + 19].ToString();
							OleDbConnection oleDbConnection5 = new OleDbConnection(connectionString);
							OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM examenes WHERE codigo= '" + text22 + "'", oleDbConnection5);
							using (oleDbConnection5)
							{
								oleDbConnection5.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand5.ExecuteReader();
								if (oleDbDataReader2.HasRows)
								{
									oleDbDataReader2.Read();
									if (CHPuntos.Checked)
									{
										string text23 = "";
										int length2 = text22.Length;
										int num39 = 1;
										while (true)
										{
											int num40 = num39;
											num4 = length2;
											if (num40 > num4)
											{
												break;
											}
											if (Operators.CompareString(Strings.Mid(text22, num39, 1), ".", TextCompare: false) != 0)
											{
												text23 += Strings.Mid(text22, num39, 1);
											}
											num39++;
										}
										text22 = text23;
									}
									string text24 = oleDbDataReader2["tipo"].ToString();
									string text25 = oleDbDataReader2["nombre"].ToString();
									string text26 = oleDbDataReader2["interno"].ToString();
									string text27 = oleDbDataReader2["unidad"].ToString();
									string text28 = oleDbDataReader2["metodo"].ToString();
									string text29 = oleDbDataReader2["predeterminado"].ToString();
									string text30 = oleDbDataReader2["formula"].ToString();
									string text31 = oleDbDataReader2["tabla"].ToString();
									string text32 = "";
									string text33 = "";
									if ((Operators.CompareString(text24, "N", TextCompare: false) == 0) | (Operators.CompareString(text24, "T", TextCompare: false) == 0) | (Operators.CompareString(text24, "X", TextCompare: false) == 0) | (Operators.CompareString(text24, "A", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text24, 1, 1), "F", TextCompare: false) == 0) | (Operators.CompareString(text24, "", TextCompare: false) == 0))
									{
										num41 = num26;
										text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Prestación', " + Conversions.ToString(num31) + ", " + Conversions.ToString(num27) + ", " + Conversions.ToString(num28) + ", " + Conversions.ToString(num29) + ", " + Conversions.ToString(num41) + ", '" + text22 + "', '" + text25 + "', '" + text25 + "', 1, 3, 0, 1, '', '', '', '', '1', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
										oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
										objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										num30++;
										num26++;
										if ((Operators.CompareString(text24, "N", TextCompare: false) == 0) | (Operators.CompareString(text24, "X", TextCompare: false) == 0))
										{
											text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Resultado', " + Conversions.ToString(num32) + ", " + Conversions.ToString(num27) + ", 1, 2, " + Conversions.ToString(num41) + ", 'Numérico', '" + text29 + "', '', 1, 1, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
										}
										if ((Operators.CompareString(text24, "T", TextCompare: false) == 0) | (Operators.CompareString(text24, "A", TextCompare: false) == 0) | (Operators.CompareString(text24, "", TextCompare: false) == 0))
										{
											text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Resultado', " + Conversions.ToString(num32) + ", " + Conversions.ToString(num27) + ", 1, 2, " + Conversions.ToString(num41) + ", 'Texto', '" + text29 + "', '', 1, 1, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
										}
										if (Operators.CompareString(Strings.Mid(text24, 1, 1), "F", TextCompare: false) == 0)
										{
											text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Resultado', " + Conversions.ToString(num32) + ", " + Conversions.ToString(num27) + ", 1, 2, " + Conversions.ToString(num41) + ", 'Fórmula', '@', '', 1, 1, 0, 1, '" + text30 + "', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
										}
										if ((Operators.CompareString(text31, "", TextCompare: false) != 0) & (Operators.CompareString(text31, " ", TextCompare: false) != 0))
										{
											OleDbConnection oleDbConnection6 = new OleDbConnection(connectionString);
											OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM mensajes WHERE tipo= '" + text31 + "' ORDER BY codigo", oleDbConnection6);
											using (oleDbConnection6)
											{
												oleDbConnection6.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand6.ExecuteReader();
												if (oleDbDataReader3.HasRows)
												{
													int num42 = 1;
													while (oleDbDataReader3.Read())
													{
														text32 = text32 + ", predef" + num42;
														string text34 = oleDbDataReader3["descripcion"].ToString();
														if (text34.Length >= 100)
														{
															text34 = text34.Substring(0, 100);
														}
														text33 = ((num42 != 1) ? (text33 + "', '" + text34) : (text33 + ", '" + text34));
														num42++;
													}
												}
											}
											text32 = Strings.Left(text20, text20.Length - 2) + text32 + ") ";
											text33 = Strings.Left(text21, text21.Length - 1) + text33 + "')";
										}
										else
										{
											text32 = text20;
											text33 = text21;
										}
										oleDbCommand4 = new OleDbCommand(text32 + text33, oleDbConnection4);
										objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										num26++;
										text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Unidad', " + Conversions.ToString(num33) + ", " + Conversions.ToString(num27) + ", 0, 1, " + Conversions.ToString(num41) + ", '" + text27 + "', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
										oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
										objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										num26++;
										bool flag = false;
										int num43 = 1;
										int num44 = 0;
										int num46;
										do
										{
											string str = oleDbDataReader2[num44 * 2 + 60].ToString();
											string text35 = oleDbDataReader2[num44 * 2 + 61].ToString();
											if (Operators.CompareString(Strings.Mid(str, 7, 1), "1", TextCompare: false) == 0)
											{
												string text36 = "";
												string text37 = "";
												string text38 = "";
												string text39 = "";
												string text40 = "";
												string text41 = "";
												if (Operators.CompareString(Strings.Mid(str, 1, 1), "M", TextCompare: false) == 0)
												{
													text38 = "Masculino";
												}
												if (Operators.CompareString(Strings.Mid(str, 1, 1), "F", TextCompare: false) == 0)
												{
													text38 = "Femenino";
												}
												if (Operators.CompareString(Strings.Mid(str, 6, 1), "A", TextCompare: false) == 0)
												{
													text37 = "Años";
												}
												if (Operators.CompareString(Strings.Mid(str, 6, 1), "M", TextCompare: false) == 0)
												{
													text37 = "Meses";
												}
												if (Operators.CompareString(Strings.Mid(str, 6, 1), "S", TextCompare: false) == 0)
												{
													text37 = "Semanas";
												}
												if (Operators.CompareString(Strings.Mid(str, 6, 1), "D", TextCompare: false) == 0)
												{
													text37 = "Días";
												}
												if ((Operators.CompareString(Strings.Mid(str, 2, 2), "  ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(str, 4, 2), "  ", TextCompare: false) != 0))
												{
													text36 = Strings.Mid(str, 2, 2).Trim() + " - " + Strings.Mid(str, 4, 2).Trim();
												}
												text39 = text35;
												int num45 = text35.IndexOf("-");
												if (num45 > -1)
												{
													text40 = text35.Substring(0, num45).Trim();
													text41 = text35.Substring(num45 + 1).Trim();
												}
												text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Valor de Referencia', " + Conversions.ToString(num34) + ", " + Conversions.ToString(num27) + ", 0, 0, " + Conversions.ToString(num41) + ", '', '', '', 0, 0, 0, " + Conversions.ToString(num43) + ", '" + text36 + "', '" + text37 + "', '" + text38 + "', '" + text39 + "', '" + text40 + "', '" + text41 + "', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
												oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
												objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
												num43++;
												flag = true;
											}
											num44++;
											num46 = num44;
											num4 = 15;
										}
										while (num46 <= num4);
										if (flag)
										{
											num26++;
										}
										text21 = "VALUES ('" + text2 + "', " + Conversions.ToString(num26) + ", 'Método', " + Conversions.ToString(num35) + ", " + Conversions.ToString(num27) + ", 4, 1, " + Conversions.ToString(num41) + ", '" + text28 + "', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
										oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
										objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										num26++;
										num28++;
										num29++;
										num27++;
									}
									if ((Operators.CompareString(text24, "C", TextCompare: false) == 0) | (Operators.CompareString(text24, "S", TextCompare: false) == 0))
									{
										text21 = "VALUES ('" + text2 + "', 6, 'Literal', " + Conversions.ToString(num31) + ", " + Conversions.ToString(num27) + ", " + Conversions.ToString(num28) + ", " + Conversions.ToString(num29) + ", " + Conversions.ToString(num41) + ", 'SubTítulo', '" + text25 + "', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
										oleDbCommand4 = new OleDbCommand(text20 + text21, oleDbConnection4);
										objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										num26++;
										num28++;
										num29++;
										num27++;
									}
								}
							}
							num37++;
						}
						text21 = "UPDATE examenesdefL SET parametros= " + Conversions.ToString(num30) + ", elementos= " + Conversions.ToString(num26) + " WHERE codigo= '" + text2 + "'";
						oleDbCommand4 = new OleDbCommand(text21, oleDbConnection4);
						objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						oleDbConnection4.Close();
						int num47 = 0;
						int num48;
						do
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[num47 + 102])) && Conversions.ToInteger(oleDbDataReader[num47 + 102]) > 0)
							{
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + text2 + "', " + Conversions.ToString(num47 + 1) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader[num47 + 102])) + ")";
								num++;
							}
							num47++;
							num48 = num47;
							num4 = 19;
						}
						while (num48 <= num4);
					}
					if (num > 0)
					{
						OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
						oleDbConnection7.Open();
						int num49 = num - 1;
						int num50 = 0;
						while (true)
						{
							int num51 = num50;
							int num4 = num49;
							if (num51 > num4)
							{
								break;
							}
							OleDbCommand oleDbCommand7 = new OleDbCommand(array[num50], oleDbConnection7);
							object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
							num50++;
						}
						oleDbConnection7.Close();
					}
				}
			}
			Button4.Enabled = true;
		}
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || ((Operators.CompareString(CBOrigen.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "", TextCompare: false) == 0)) || MessageBox.Show("importar " + CBOrigen.Text + " como " + CBDestino.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button6.Enabled = false;
		int num = 0;
		if (CHBorrarSec.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = default;
			switch (CBDestino.Text)
			{
			case "elementos1L":
				cmdText = "DELETE FROM elementos1L";
				break;
			case "elementosdetL (numero=2)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 2";
				break;
			case "elementosdetL (numero=5)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 5";
				break;
			case "elementosdetL (numero=6)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 6";
				break;
			case "elementosdetL (numero=7)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 7";
				break;
			case "elementosdetL (numero=8)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 8";
				break;
			case "elementosdetL (numero=9)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 9";
				break;
			case "elementosdetL (numero=10)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 10";
				break;
			case "elementosdetL (numero=16)":
				cmdText = "DELETE FROM elementosdetL WHERE numero= 16";
				break;
			}
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = default;
		switch (CBOrigen.Text)
		{
		case "secciones":
			cmdText2 = "SELECT * FROM secciones ORDER BY codigo";
			break;
		case "muestras":
			cmdText2 = "SELECT * FROM muestras ORDER BY codigo";
			break;
		case "medicos":
			cmdText2 = "SELECT * FROM medicos ORDER BY codigo";
			break;
		case "especialistas":
			cmdText2 = "SELECT * FROM especialistas ORDER BY codigo";
			break;
		case "programas":
			cmdText2 = "SELECT * FROM programas ORDER BY codigo";
			break;
		case "previsiones":
			cmdText2 = "SELECT * FROM previsiones ORDER BY codigo";
			break;
		case "procedencias":
			cmdText2 = "SELECT * FROM procedencias ORDER BY codigo";
			break;
		}
		string text = default;
		switch (CBDestino.Text)
		{
		case "elementos1L":
			text = "INSERT INTO elementos1L (codigo, nombre, habilitado, selecto, grupo) VALUES ('";
			break;
		case "elementosdetL (numero=2)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (2, '";
			break;
		case "elementosdetL (numero=5)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (5, '";
			break;
		case "elementosdetL (numero=6)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (6, '";
			break;
		case "elementosdetL (numero=7)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (7, '";
			break;
		case "elementosdetL (numero=8)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (8, '";
			break;
		case "elementosdetL (numero=9)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (9, '";
			break;
		case "elementosdetL (numero=10)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (10, '";
			break;
		case "elementosdetL (numero=16)":
			text = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, grupo) VALUES (16, '";
			break;
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = text + Conversions.ToInteger(oleDbDataReader["codigo"]).ToString("00000") + "', '" + oleDbDataReader["descripcion"].ToString() + "', 1, 0, '0')";
						num++;
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
			}
			oleDbConnection3.Close();
			Button6.Enabled = true;
		}
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		string text = "";
		if (GBSql.Visible)
		{
			text = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			text = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0 || MessageBox.Show("traer resultados anteriores del periodo indicado?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		Button5.Enabled = false;
		int num = 0;
		checked
		{
			int num2 = DTPFechaI.Value.Year - 2000;
			int month = DTPFechaI.Value.Month;
			int num3 = DTPFechaT.Value.Year - 2000;
			int month2 = DTPFechaT.Value.Month;
			int num4 = num2;
			int num5 = month;
			int num6 = num2 * 100 + month;
			int num7 = num2 * 10000 + month * 100 + DTPFechaI.Value.Day;
			int num8 = num3 * 10000 + month2 * 100 + DTPFechaT.Value.Day;
			int num9 = 0;
			string[] array = (string[])Utils.CopyArray(array, new string[num9 + 1]);
			array[num9] = "";
			num9++;
			string text2 = "";
			string text3 = ExamenDe(CBExamenes.Text);
			while (num6 <= num3 * 100 + month2)
			{
				string text4 = "mov" + num5.ToString("00") + num4.ToString("00");
				OleDbConnection oleDbConnection = new OleDbConnection(text);
				string cmdText = ((!((Operators.CompareString(CBExamenes.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBExamenes.Text, "(todos)", TextCompare: false) == 0))) ? ("SELECT * FROM " + text4 + " WHERE examen= '" + text3 + "' AND fechaabs>= " + Conversions.ToString(num7) + " AND fechaabs<= " + Conversions.ToString(num8) + " ORDER BY fechaabs, folio") : ("SELECT * FROM " + text4 + " WHERE fechaabs>= " + Conversions.ToString(num7) + " AND fechaabs<= " + Conversions.ToString(num8) + " ORDER BY fechaabs, folio"));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							try
							{
								string text5 = oleDbDataReader["paciente"].ToString();
								string text6 = oleDbDataReader["rut"].ToString();
								string text7 = oleDbDataReader["fechanac"].ToString();
								if (text7.Length == 8)
								{
									text7 = Strings.Mid(text7, 1, 2) + "." + Strings.Mid(text7, 4, 2) + ".19" + Strings.Mid(text7, 7, 2);
								}
								if (text7.Length == 10)
								{
									text7 = Strings.Mid(text7, 1, 2) + "." + Strings.Mid(text7, 4, 2) + "." + Strings.Mid(text7, 7, 4);
								}
								string text8 = oleDbDataReader["sexo"].ToString();
								if (Operators.CompareString(text8, "M", TextCompare: false) == 0)
								{
									text8 = "Masculino";
								}
								if (Operators.CompareString(text8, "F", TextCompare: false) == 0)
								{
									text8 = "Femenino";
								}
								string text9 = oleDbDataReader["edad"].ToString();
								if (Information.IsDate(text7))
								{
									text9 = Class4.EdadActual(text7);
								}
								int dias = Class4.DiasCumplidos(text7, text9);
								int num10 = ((Operators.CompareString(text6, "", TextCompare: false) == 0) ? IdDe("nombre", text5) : IdDe("cedula", text6));
								string text10 = "01";
								if (num10 == 0)
								{
									num10 = SgteId("P");
									string text11 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
									text5 = text5.ToUpper();
									if (text5.Contains("'"))
									{
										int length = text5.Length;
										int num11 = 1;
										while (true)
										{
											int num12 = num11;
											int num13 = length;
											if (num12 > num13)
											{
												break;
											}
											if (Operators.CompareString(Strings.Mid(text5, num11, 1), "'", TextCompare: false) == 0)
											{
												StringType.MidStmtStr(ref text5, num11, 1, " ");
											}
											num11++;
										}
									}
									OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
									string text12 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
									text12 = text12 + "VALUES (" + Conversions.ToString(num10) + ", '" + text6 + "', '" + text5 + "', '" + text8 + "', '" + text7 + "', '" + text9 + "', '', '', '', '', '', '" + text11 + "')";
									OleDbCommand oleDbCommand2 = new OleDbCommand(text12, oleDbConnection2);
									oleDbConnection2.Open();
									object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
									oleDbConnection2.Close();
								}
								int num14 = Conversions.ToInteger(oleDbDataReader["folio"]);
								string str = oleDbDataReader["fecha"].ToString();
								str = Strings.Mid(str, 1, 2) + "." + Strings.Mid(str, 4, 2) + ".20" + Strings.Mid(str, 7, 2);
								int num15 = Conversions.ToInteger(Strings.Mid(str, 7, 4)) * 10000 + Conversions.ToInteger(Strings.Mid(str, 4, 2)) * 100 + Conversions.ToInteger(Strings.Mid(str, 1, 2));
								int num16 = 0;
								int num17 = 0;
								int num18 = 0;
								int num19 = 0;
								int num20 = 0;
								int num21 = 0;
								int num22 = 0;
								int num23 = 0;
								int num24 = 0;
								int num25 = 0;
								num16 = num14;
								num25 = num14;
								string text13 = Strings.Mid(str, 7, 4) + Strings.Mid(str, 4, 2);
								string text14 = Strings.Left(text13, 4);
								if (!volumen | (volumen & dual & (Operators.CompareString(text14, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
								{
									text14 = "";
								}
								if (!ExisteOrden(Conversions.ToDate(str), num14))
								{
									num17 = SgteId("N");
									while (ExisteCorrelativo("unico", num17))
									{
										num17 = SgteId("N");
									}
									switch (ncorrel)
									{
									case "diario":
										num18 = num14;
										break;
									case "mensual":
										num19 = num14;
										break;
									case "anual":
										num20 = num14;
										break;
									case "unico":
										num17 = num14;
										break;
									case "gdiario":
										num22 = num14;
										break;
									case "gmensual":
										num23 = num14;
										break;
									case "ganual":
										num24 = num14;
										break;
									case "gunico":
										num21 = num14;
										break;
									}
									int num26 = num15;
									string text15 = Strings.Format(DateTime.Now.Hour, "00") + ":" + Strings.Format(DateTime.Now.Minute, "00");
									string text16 = Strings.Format(num15);
									string str2 = text15;
									string text17 = Strings.Format(num15);
									string str3 = text15;
									string text18 = Strings.Mid(text15, 1, 2) + Strings.Mid(text15, 4, 2) + text16 + Strings.Mid(str2, 1, 2) + Strings.Mid(str2, 4, 2) + text17 + Strings.Mid(str3, 1, 2) + Strings.Mid(str3, 4, 2);
									int num27 = Conversions.ToInteger(Strings.Mid(str, 1, 2));
									int num28 = Conversions.ToInteger(Strings.Mid(str, 4, 2));
									int num29 = Conversions.ToInteger(Strings.Mid(str, 7, 4));
									int num30 = num29 * 10000 + num28 * 100 + num27;
									string text19 = oleDbDataReader["medico"].ToString();
									string text20 = oleDbDataReader["programa"].ToString();
									string text21 = oleDbDataReader["procedencia"].ToString();
									OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
									string text22 = "INSERT INTO ordenesL" + text14 + " (unico, diario, mensual, anual, gunico, gdiario, gmensual, ganual, externo, manual, dd, mm, aa, idpaciente, tabla, fabsoluta) ";
									text22 = text22 + "VALUES (" + Conversions.ToString(num17) + ", " + Conversions.ToString(num18) + ", " + Conversions.ToString(num19) + ", " + Conversions.ToString(num20) + ", " + Conversions.ToString(num21) + ", " + Conversions.ToString(num22) + ", " + Conversions.ToString(num23) + ", " + Conversions.ToString(num24) + ", " + Conversions.ToString(num16) + ", " + Conversions.ToString(num25) + ", " + Conversions.ToString(num27) + ", " + Conversions.ToString(num28) + ", " + Conversions.ToString(num29) + ", " + Conversions.ToString(num10) + ", '" + text13 + "', " + Conversions.ToString(num30) + ")";
									OleDbCommand oleDbCommand3 = new OleDbCommand(text22, oleDbConnection3);
									oleDbConnection3.Open();
									object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
									oleDbConnection3.Close();
									string text23 = "INSERT INTO ordenesL" + text13 + " (idpaciente, fatencion, fh3d, fecha, unico, orden, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, cuenta, obs, urgente, estado, examenes, transmitidos, validados, indiceweb, elemento16) ";
									text23 = text23 + "VALUES (" + Conversions.ToString(num10) + ", " + Conversions.ToString(num26) + ", '" + text18 + "', '" + str + "', " + Conversions.ToString(num17) + ", " + Conversions.ToString(num14) + ", '" + text21 + "', '" + text20 + "', '', '" + text19 + "', '', '', '', '', '', 0, 'Procesado', 0, 0, 0, 0, '')";
									OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand4 = new OleDbCommand(text23, oleDbConnection4);
									oleDbConnection4.Open();
									object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
									oleDbConnection4.Close();
								}
								else
								{
									num17 = UnicoDe(str, num14);
								}
								string examen = oleDbDataReader["examen"].ToString();
								string text24 = oleDbDataReader["estado"].ToString();
								if (Operators.CompareString(text24, "P", TextCompare: false) == 0)
								{
									text24 = "Ingresado";
								}
								if ((Operators.CompareString(text24, "I", TextCompare: false) == 0) | (Operators.CompareString(text24, "E", TextCompare: false) == 0))
								{
									text24 = "Validado";
								}
								string str4 = oleDbDataReader["firma"].ToString();
								str4 = Strings.Mid(str4, 1, 5);
								string str5 = oleDbDataReader["fechares"].ToString();
								examen = AsociadoDe(examen);
								if (Operators.CompareString(examen, "", TextCompare: false) != 0)
								{
									if (ExistePacienteExamen(text13, num17, examen))
									{
										continue;
									}
									int num31 = Conversions.ToInteger(SgteLinea(text13, num17));
									byte[] array2 = new byte[51];
									string[] array3 = new string[51];
									string[] array4 = new string[51];
									string[] array5 = new string[51];
									string[] array6 = new string[51];
									string[] array7 = new string[51];
									string[] array8 = new string[51];
									string[] array9 = new string[51];
									string[] array10 = new string[51];
									string[] array11 = new string[51];
									int num32 = 0;
									OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + examen + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND num1= '1' ORDER BY posiciony, posicionx", oleDbConnection5);
									using (oleDbConnection5)
									{
										oleDbConnection5.Open();
										OleDbDataReader oleDbDataReader2 = oleDbCommand5.ExecuteReader();
										if (oleDbDataReader2.HasRows)
										{
											while (oleDbDataReader2.Read())
											{
												int num33 = num32;
												int num34 = 1;
												int num35 = 0;
												bool flag = false;
												array2[num33] = 1;
												array4[num33] = Strings.Left(oleDbDataReader2["texto1"].ToString() + "               ", 15);
												array3[num33] = Strings.Left(oleDbDataReader2["tipo"].ToString(), 1);
												int num36 = Conversions.ToInteger(oleDbDataReader2["elemento"]);
												OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + examen + "' AND pertenencia= " + Conversions.ToString(num36) + " ORDER BY linea", oleDbConnection6);
												using (oleDbConnection6)
												{
													oleDbConnection6.Open();
													OleDbDataReader oleDbDataReader3 = oleDbCommand6.ExecuteReader();
													if (oleDbDataReader3.HasRows)
													{
														while (oleDbDataReader3.Read())
														{
															switch (oleDbDataReader3["tipo"].ToString())
															{
															case "Resultado":
															{
																string right = oleDbDataReader2["texto1"].ToString();
																OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
																OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT asociado1 FROM examenesdefL WHERE codigo= '" + examen + "'", oleDbConnection7);
																using (oleDbConnection7)
																{
																	oleDbConnection7.Open();
																	OleDbDataReader oleDbDataReader4 = oleDbCommand7.ExecuteReader();
																	if (oleDbDataReader4.HasRows)
																	{
																		oleDbDataReader4.Read();
																		OleDbConnection oleDbConnection8 = new OleDbConnection(text);
																		OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM examenes WHERE codigo= '" + oleDbDataReader4["asociado1"].ToString() + "'", oleDbConnection8);
																		using (oleDbConnection8)
																		{
																			oleDbConnection8.Open();
																			OleDbDataReader oleDbDataReader5 = oleDbCommand8.ExecuteReader();
																			if (oleDbDataReader5.HasRows)
																			{
																				oleDbDataReader5.Read();
																				int num37 = Conversions.ToInteger(oleDbDataReader5["examenes"]) - 1;
																				int num38 = 0;
																				while (true)
																				{
																					int num39 = num38;
																					int num13 = num37;
																					if (num39 <= num13)
																					{
																						if (Operators.CompareString(SinPuntos(oleDbDataReader5[num38 + 20].ToString()), right, TextCompare: false) == 0)
																						{
																							array5[num33] = oleDbDataReader[num38 + 29].ToString();
																							array5[num33] = Strings.Mid(array5[num33], 1, 50);
																							break;
																						}
																						num38++;
																						continue;
																					}
																					break;
																				}
																			}
																		}
																	}
																}
																num34 = Conversions.ToInteger(oleDbDataReader3["numero2"]);
																if (num34 == 0)
																{
																	num34 = 1;
																}
																break;
															}
															case "Unidad":
																array6[num33] = oleDbDataReader3["texto1"].ToString();
																break;
															case "Método":
																array8[num33] = oleDbDataReader3["texto1"].ToString();
																break;
															case "Valor de Referencia":
															{
																string rangor = oleDbDataReader3["txt1"].ToString();
																string periodor = oleDbDataReader3["txt2"].ToString();
																string sexor = oleDbDataReader3["txt3"].ToString();
																if (ReferenciaVerificada(text8, dias, rangor, periodor, sexor))
																{
																	if (array2[num32] != 1)
																	{
																		array2[num32] = 2;
																	}
																	array3[num32] = array3[num33];
																	array4[num32] = array4[num33];
																	array7[num32] = oleDbDataReader3["txt4"].ToString();
																	array9[num33] = oleDbDataReader3["num1"].ToString();
																	array10[num33] = oleDbDataReader3["num2"].ToString();
																	num32++;
																	num35++;
																	flag = true;
																}
																break;
															}
															}
														}
													}
												}
												array11[num33] = "";
												if (!flag)
												{
													num32++;
													num35++;
												}
												if (num34 > num35)
												{
													num32 += num34 - num35;
													int num40 = num32 - (num34 - num35);
													int num41 = num32;
													int num42 = num40;
													while (true)
													{
														int num43 = num42;
														int num13 = num41;
														if (num43 > num13)
														{
															break;
														}
														array2[num42] = 2;
														array3[num42] = array3[num33];
														array4[num42] = array4[num33];
														num42++;
													}
												}
												if (num34 >= num35)
												{
													continue;
												}
												int num44 = num32 - (num35 - num34);
												int num45 = num32 - 1;
												int num46 = num44;
												while (true)
												{
													int num47 = num46;
													int num13 = num45;
													if (num47 > num13)
													{
														break;
													}
													array5[num46] = "#";
													num46++;
												}
											}
											OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
											string text25 = "INSERT INTO peticionesL" + text13 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas, ";
											int num48 = num32;
											int num49 = 1;
											while (true)
											{
												int num50 = num49;
												int num13 = num48;
												if (num50 > num13)
												{
													break;
												}
												text25 = text25 + "resultado" + num49 + ", ";
												num49++;
											}
											text25 += "registro, etiquetas, condicion) ";
											text25 = text25 + "VALUES (" + Conversions.ToString(num17) + ", " + Conversions.ToString(num31) + ", '" + examen + "', '', '0', '" + text24 + "', 0, 0, 0, 0, '', '', '', '', 0, " + num32 + ", '";
											int num51 = num32 - 1;
											int num52 = 0;
											while (true)
											{
												int num53 = num52;
												int num13 = num51;
												if (num53 > num13)
												{
													break;
												}
												text25 = text25 + Conversions.ToString(array2[num52]) + "|" + array3[num52] + "|" + array4[num52] + "|" + array5[num52] + "|" + array6[num52] + "|" + array7[num52] + "|" + array8[num52] + "|" + array9[num52] + "|" + array10[num52] + "| |" + array11[num52] + "', '";
												num52++;
											}
											text25 += "', '', '')";
											OleDbCommand oleDbCommand9 = new OleDbCommand(text25, oleDbConnection9);
											oleDbConnection9.Open();
											object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand9.ExecuteScalar());
											oleDbConnection9.Close();
										}
									}
									int num54 = CantidadDeExamenes(text13, num17);
									if (num54 > 0)
									{
										OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand10 = new OleDbCommand("UPDATE ordenesL" + text13 + " SET examenes= " + Conversions.ToString(num54) + ", validados= " + Conversions.ToString(num54) + " WHERE unico= " + Conversions.ToString(num17), oleDbConnection10);
										oleDbConnection10.Open();
										object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand10.ExecuteScalar());
										oleDbConnection10.Close();
									}
									if (Operators.CompareString(text24, "Validado", TextCompare: false) == 0)
									{
										OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
										string text26 = "INSERT INTO logsL" + text13 + " (fecha, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
										text26 = text26 + "VALUES ('20" + Strings.Mid(str5, 7, 2) + Strings.Mid(str5, 4, 2) + Strings.Mid(str5, 1, 2) + Strings.Mid(str5, 11, 2) + Strings.Mid(str5, 14, 2) + "', 'Validación de Resultado', '', " + Conversions.ToString(num17) + ", " + Conversions.ToString(num31) + ", '" + str4 + "', '01', '" + version + "', 1)";
										OleDbCommand oleDbCommand11 = new OleDbCommand(text26, oleDbConnection11);
										oleDbConnection11.Open();
										object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
										oleDbConnection11.Close();
									}
									num++;
									continue;
								}
								string text27 = oleDbDataReader["examen"].ToString();
								int num55 = Array.IndexOf(array, text27);
								if (num55 == -1)
								{
									array = (string[])Utils.CopyArray(array, new string[num9 + 1]);
									array[num9] = text27;
									num9++;
									text2 = text2 + text27 + "; ";
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								ProjectData.ClearProjectError();
							}
						}
					}
				}
				num5++;
				if (num5 == 13)
				{
					num5 = 1;
					num4++;
				}
				num6 = num4 * 100 + num5;
			}
			if (Operators.CompareString(text2, "", TextCompare: false) != 0)
			{
				MessageBox.Show("códigos de examen no encontrados: " + text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			MessageBox.Show(num + " registros procesados", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Button5.Enabled = true;
		}
	}

	private void Button7_Click(object sender, EventArgs e)
	{
		Button7.Enabled = false;
		checked
		{
			int num = Conversions.ToInteger(DateAndTime.Now.Year - 2000 + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb2);
			string cmdText = "SELECT * FROM citacionesL WHERE orden= 0 AND fatencion>= " + Conversions.ToString(num) + " ORDER BY citacion";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					int num3 = default;
					while (oleDbDataReader.Read())
					{
						int num2 = Conversions.ToInteger(oleDbDataReader["citacion"]);
						if (ExisteCitacion(num2, servidorlab))
						{
							continue;
						}
						string text = oleDbDataReader["cedula"].ToString();
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb2);
						string cmdText2 = "SELECT * FROM pacientesL WHERE cedula= '" + text + "'";
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								num3 = Conversions.ToInteger(oleDbDataReader2["id"]);
								if (!ExistePaciente(num3, servidorlab))
								{
									OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
									string text2 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
									string text3 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, getario, alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
									text3 = text3 + "VALUES (" + Conversions.ToString(num3) + ", '" + text + "', '" + oleDbDataReader2["nombre"].ToString() + "', '" + oleDbDataReader2["sexo"].ToString() + "', '" + oleDbDataReader2["fnacimiento"].ToString() + "', '" + oleDbDataReader2["edad"].ToString() + "', '', '', ";
									text3 = text3 + "'" + oleDbDataReader2["elemento11"].ToString() + "', '" + oleDbDataReader2["elemento12"].ToString() + "', '" + oleDbDataReader2["elemento13"].ToString() + "', '" + oleDbDataReader2["elemento14"].ToString() + "', '" + oleDbDataReader2["elemento15"].ToString() + "', '" + text2 + "')";
									OleDbCommand oleDbCommand3 = new OleDbCommand(text3, oleDbConnection3);
									oleDbConnection3.Open();
									object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
									oleDbConnection3.Close();
								}
							}
						}
						int num4 = Conversions.ToInteger(oleDbDataReader["examenes"]);
						int num5 = SiguienteCorrelativo("unico");
						while (ExisteCorrelativo("unico", num5))
						{
							num5 = SiguienteCorrelativo("unico");
						}
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						string text4 = "INSERT INTO citacionesL (idpaciente, unico, citacion, fcitacion, fatencion, frecepcion, hcitacion, hatencion, hrecepcion, orden, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, obs, lineas, estado";
						string text5 = "VALUES (" + Conversions.ToString(num3) + ", " + Conversions.ToString(num5) + ", " + Conversions.ToString(num2) + ", " + Conversions.ToString(Conversions.ToInteger("20" + oleDbDataReader["fcitacion"].ToString())) + ", " + Conversions.ToString(Conversions.ToInteger("20" + oleDbDataReader["fatencion"].ToString())) + ", 0, '', '08:00', '', 0, '";
						text5 = text5 + oleDbDataReader["procedencia"].ToString() + "', '" + CodigoDe(5, oleDbDataReader["elemento5"].ToString()) + "', '" + CodigoDe(6, oleDbDataReader["elemento6"].ToString()) + "', '" + CodigoDe(7, oleDbDataReader["elemento7"].ToString()) + "', '" + CodigoDe(8, oleDbDataReader["elemento8"].ToString()) + "', '" + CodigoDe(9, oleDbDataReader["elemento9"].ToString()) + "', '" + CodigoDe(10, oleDbDataReader["elemento10"].ToString()) + "', '" + CodigoDe(16, oleDbDataReader["elemento16"].ToString()) + "', '" + oleDbDataReader["obs"].ToString() + "', " + Conversions.ToString(num4) + ", 'Citado";
						int num6 = num4;
						int num7 = 1;
						while (true)
						{
							int num8 = num7;
							int num9 = num6;
							if (num8 > num9)
							{
								break;
							}
							text4 = text4 + ", examen" + num7;
							text5 = text5 + "', '" + oleDbDataReader[num7 + 16 - 1].ToString();
							num7++;
						}
						text4 += ") ";
						text5 += "')";
						OleDbCommand oleDbCommand4 = new OleDbCommand(text4 + text5, oleDbConnection4);
						oleDbConnection4.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						oleDbConnection4.Close();
					}
				}
			}
			Button7.Enabled = true;
		}
	}

	private void Button23_Click(object sender, EventArgs e)
	{
		Button23.Enabled = false;
		string text = "";
		checked
		{
			int num = Conversions.ToInteger(DateAndTime.Now.Year - 2000 + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb2);
			string cmdText = ((Operators.CompareString(TBProc.Text, "", TextCompare: false) != 0) ? ("SELECT * FROM citacionesL WHERE procedencia= '" + TBProc.Text + "' AND orden= 0 AND fatencion>= " + Conversions.ToString(num) + " ORDER BY citacion") : ("SELECT * FROM citacionesL WHERE orden= 0 AND fatencion>= " + Conversions.ToString(num) + " ORDER BY citacion"));
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					int num3 = default;
					while (oleDbDataReader.Read())
					{
						int num2 = Conversions.ToInteger(oleDbDataReader["citacion"]);
						string text2 = oleDbDataReader["cedula"].ToString();
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb2);
						string cmdText2 = "SELECT * FROM pacientesL WHERE cedula= '" + text2 + "'";
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								num3 = Conversions.ToInteger(oleDbDataReader2["id"]);
								string text3 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
								text = text + "P:" + num3 + ";" + text2 + ";" + oleDbDataReader2["nombre"].ToString() + ";" + oleDbDataReader2["sexo"].ToString() + ";" + oleDbDataReader2["fnacimiento"].ToString() + ";" + oleDbDataReader2["edad"].ToString() + ";";
								text = text + oleDbDataReader2["elemento11"].ToString() + ";" + oleDbDataReader2["elemento12"].ToString() + ";" + oleDbDataReader2["elemento13"].ToString() + ";" + oleDbDataReader2["elemento14"].ToString() + ";" + oleDbDataReader2["elemento15"].ToString() + ";" + text3 + "\\";
							}
						}
						int num4 = Conversions.ToInteger(oleDbDataReader["examenes"]);
						text = text + "C:" + num3 + ";" + num2 + ";20" + oleDbDataReader["fcitacion"].ToString() + ";20" + oleDbDataReader["fatencion"].ToString() + ";";
						text = text + oleDbDataReader["procedencia"].ToString() + ";" + oleDbDataReader["elemento5"].ToString() + ";" + oleDbDataReader["elemento6"].ToString() + ";" + oleDbDataReader["elemento7"].ToString() + ";" + oleDbDataReader["elemento8"].ToString() + ";" + oleDbDataReader["elemento9"].ToString() + ";" + oleDbDataReader["elemento10"].ToString() + ";" + oleDbDataReader["elemento16"].ToString() + ";" + oleDbDataReader["obs"].ToString() + ";" + num4 + ";Citado";
						int num5 = num4;
						int num6 = 1;
						while (true)
						{
							int num7 = num6;
							int num8 = num5;
							if (num7 > num8)
							{
								break;
							}
							text = text + ";" + oleDbDataReader[num6 + 16 - 1].ToString();
							num6++;
						}
						text += "\\";
					}
				}
			}
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				string text4 = "c:\\nobel1.0";
				string text5 = "citaciones.txt";
				StreamWriter streamWriter = new StreamWriter(text4 + "\\" + text5);
				streamWriter.WriteLine(text);
				streamWriter.Flush();
				streamWriter.Close();
				streamWriter.Dispose();
			}
			Button23.Enabled = true;
		}
	}

	private void Button25_Click(object sender, EventArgs e)
	{
		Button25.Enabled = false;
		string text = "c:\\nobel1.0";
		string text2 = "asociados.txt";
		StreamWriter streamWriter = new StreamWriter(text + "\\" + text2);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo, asociado1, asociado2 FROM examenesdefL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string value = oleDbDataReader["codigo"].ToString() + ";" + oleDbDataReader["asociado1"].ToString() + ";" + oleDbDataReader["asociado2"].ToString();
					streamWriter.WriteLine(value);
				}
			}
		}
		streamWriter.Flush();
		streamWriter.Close();
		streamWriter.Dispose();
		Button25.Enabled = true;
	}

	private void Button24_Click(object sender, EventArgs e)
	{
		Button24.Enabled = false;
		string text = "c:\\nobel1.0";
		string text2 = "asociados.txt";
		int num = 0;
		StreamReader streamReader = new StreamReader(text + "\\" + text2);
		checked
		{
			string[] array2 = default;
			for (string text3 = streamReader.ReadLine(); text3 != null; text3 = streamReader.ReadLine())
			{
				string[] array = text3.Split(';');
				array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
				array2[num] = "UPDATE examenesdefL SET asociado1= '" + array[1] + "', asociado2= '" + array[2] + "' WHERE codigo= '" + array[0] + "'";
				num++;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand = new OleDbCommand(array2[num3], oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num3++;
			}
			oleDbConnection.Close();
			Button24.Enabled = true;
		}
	}

	private void Button8_Click(object sender, EventArgs e)
	{
		Button8.Enabled = false;
		string text = "";
		if (RBMes.Checked)
		{
			text = CBAA.Text + CBMM.Text + "/";
		}
		if (RBIni.Checked)
		{
			text = CBIni.Text + "/";
		}
		if (Operators.CompareString(Strings.Right(TBOrigen.Text, 1), "\\", TextCompare: false) != 0)
		{
			TBOrigen.Text += "\\";
		}
		if (Operators.CompareString(Strings.Right(TBDestino.Text, 1), "/", TextCompare: false) != 0)
		{
			TBDestino.Text += "/";
		}
		checked
		{
			int num = ListBox1.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text2 = ListBox1.Items[num2].ToString();
				((ServerComputer)MyProject.Computer).Network.UploadFile(TBOrigen.Text + text2, TBDestino.Text + text + text2, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
				num2++;
			}
			Button8.Enabled = true;
		}
	}

	private void Button9_Click(object sender, EventArgs e)
	{
		ListBox1.Items.Clear();
		string[] array = new string[1] { "*.pdf" };
		ReadOnlyCollection<string> files = ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(TBOrigen.Text, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, array);
		foreach (string item in files)
		{
			string text = item.Substring(checked(item.LastIndexOf('\\') + 1));
			if (RBUno.Checked)
			{
				ListBox1.Items.Add(text);
			}
			if (RBMes.Checked)
			{
				string[] array2 = text.Split('_');
				if (Information.UBound(array2) >= Conversions.ToInteger(TBMes.Text) && Operators.CompareString(Strings.Mid(array2[Conversions.ToInteger(TBMes.Text)], 3), CBMM.Text + Strings.Mid(CBAA.Text, 3), TextCompare: false) == 0)
				{
					ListBox1.Items.Add(text);
				}
			}
			if (RBIni.Checked && Operators.CompareString(Strings.Mid(text, 2, 1).ToUpper(), CBIni.Text, TextCompare: false) == 0)
			{
				ListBox1.Items.Add(text);
			}
		}
		LNn.Text = ListBox1.Items.Count.ToString();
	}

	private void Button10_Click(object sender, EventArgs e)
	{
		string connectionString = "Provider=SQLOLEDB;data source=" + TBServidorH.Text + "; initial catalog=" + TBCatalogoH.Text + "; user id=" + TBUsuarioH.Text + "; password=" + TBClaveH.Text + ";";
		int num = 0;
		int num2 = 0;
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				string cmdText = "CREATE TABLE ordenesLUU (diario BigInt, mensual BigInt, anual BigInt, unico BigInt, gdiario BigInt, gmensual BigInt, ganual BigInt, gunico BigInt, externo BigInt, manual BigInt, dd SmallInt, mm SmallInt, aa Int, idpaciente BigInt, tabla NVarchar(6), fabsoluta BigInt, origen NVarChar(5), destino NVarChar(5))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
				string cmdText2 = "CREATE TABLE ordenesLU (idpaciente BigInt, fatencion BigInt, fh3d NVarChar(28), fecha NVarChar(10), unico BigInt, elemento1 NVarChar(5), elemento5 NVarChar(5), elemento6 NVarChar(5), elemento7 NVarChar(5), elemento8 NVarChar(5), elemento9 NVarChar(5), elemento10 NVarChar(5), elemento16 NVarChar(5), cuenta NVarChar(15), obs NVarChar(50), urgente SmallInt, estado NVarChar(10), examenes SmallInt, validados SmallInt, transmitidos SmallInt, indiceweb Int, origen NVarChar(5), destino NVarChar(5))";
				oleDbConnection2.Open();
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbCommand2.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(connectionString);
				string text = "CREATE TABLE peticionesLU (unico BigInt, linea SmallInt, examen NvarChar(15), obs NVarChar(50), muestra NVarChar(5), estado NVarChar(15), impreso SmallInt, transmitido SmallInt, costo BigInt, pago BigInt, forma NVarChar(5), prestador NVarChar(5), documento NVarChar(50), fpago NVarChar(12), registro NVarChar(50), alterado SmallInt, lineas SmallInt, ";
				text += "resultado1 NVarChar(250), resultado2 NVarChar(250), resultado3 NVarChar(250), resultado4 NVarChar(250), resultado5 NVarChar(250), resultado6 NVarChar(250), resultado7 NVarChar(250), resultado8 NVarChar(250), resultado9 NVarChar(250), resultado10 NVarChar(250), ";
				text += "resultado11 NVarChar(250), resultado12 NVarChar(250), resultado13 NVarChar(250), resultado14 NVarChar(250), resultado15 NVarChar(250), resultado16 NVarChar(250), resultado17 NVarChar(250), resultado18 NVarChar(250), resultado19 NVarChar(250), resultado20 NVarChar(250), ";
				text += "resultado21 NVarChar(250), resultado22 NVarChar(250), resultado23 NVarChar(250), resultado24 NVarChar(250), resultado25 NVarChar(250), resultado26 NVarChar(250), resultado27 NVarChar(250), resultado28 NVarChar(250), resultado29 NVarChar(250), resultado30 NVarChar(250), ";
				text += "resultado31 NVarChar(250), resultado32 NVarChar(250), resultado33 NVarChar(250), resultado34 NVarChar(250), resultado35 NVarChar(250), resultado36 NVarChar(250), resultado37 NVarChar(250), resultado38 NVarChar(250), resultado39 NVarChar(250), resultado40 NVarChar(250), ";
				text += "resultado41 NVarChar(250), resultado42 NVarChar(250), resultado43 NVarChar(250), resultado44 NVarChar(250), resultado45 NVarChar(250), resultado46 NVarChar(250), resultado47 NVarChar(250), resultado48 NVarChar(250), resultado49 NVarChar(250), resultado50 NVarChar(250), etiquetas NVarChar(50), condicion NVarChar(15), origen NVarChar(5), destino NVarChar(5))";
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection(connectionString);
				string cmdText3 = "CREATE TABLE logsLU (fecha NvarChar(15), hora NVarChar(5), accion NVarChar(100), detalle NVarChar(500), unico Int, linea SmallInt, usuario NVarChar(5), estacion NVarChar(5), secuencia Int, origen NVarChar(5), destino NVarChar(5))";
				oleDbConnection4.Open();
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection4);
				oleDbCommand4.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection5 = new OleDbConnection(connectionString);
				string cmdText4 = "CREATE TABLE pacientesLU (id BigInt, cedula NVarChar(15), nombre NVarChar(50), sexo NVarChar(10), fnacimiento NvarChar(10), edad NVarChar(20), getario NVarChar(5), alternativo NVarChar(15), elemento11 NVarChar(50), elemento12 NVarChar(50), elemento13 NVarChar(50), elemento14 NVarChar(50), elemento15 NVarChar(50), fingreso NVarChar(10), origen NVarChar(5), destino NVarChar(5))";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection5);
				oleDbCommand5.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection6 = new OleDbConnection(connectionString);
				string cmdText5 = "CREATE TABLE procedenciasL (codigo NVarChar(5), nombre NVarChar(50), dependencia SmallInt, acceso NvarChar(10), correlativo BigInt, base BigInt, citacion BigInt, impresora NVarChar(50), ajustex SmallInt)";
				oleDbConnection6.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText5, oleDbConnection6);
				oleDbCommand6.ExecuteNonQuery();
				cmdText5 = "INSERT INTO procedenciasL (codigo, nombre, dependencia, acceso, correlativo, base, citacion, impresora, ajustex) VALUES ('0', '(seleccionar)', 0, '0', 0, 0, 0, '', 0)";
				oleDbCommand6.CommandText = cmdText5;
				oleDbCommand6.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				num2++;
				ProjectData.ClearProjectError();
			}
			MessageBox.Show("tablas creadas= " + num + "\rtablas ya creadas= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void Button11_Click(object sender, EventArgs e)
	{
		BindingSource bindingSource = new BindingSource();
		string connectionString = "Provider=SQLOLEDB;data source=" + TBServidorH.Text + "; initial catalog=" + TBCatalogoH.Text + "; user id=" + TBUsuarioH.Text + "; password=" + TBClaveH.Text + ";";
		using (OleDbConnection oleDbConnection = new OleDbConnection(connectionString))
		{
			oleDbConnection.Open();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM procedenciasL", oleDbConnection);
			System.Data.DataTable dataTable = new System.Data.DataTable();
			oleDbDataAdapter.Fill(dataTable);
			bindingSource.DataSource = dataTable;
			DGVProcedenciasL.Columns.Clear();
			DGVProcedenciasL.DataSource = RuntimeHelpers.GetObjectValue(bindingSource.DataSource);
			LNProcedenciasL.Text = Conversions.ToString(bindingSource.Count);
		}
		using (OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString))
		{
			oleDbConnection2.Open();
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM ordenesLUU", oleDbConnection2);
			System.Data.DataTable dataTable2 = new System.Data.DataTable();
			oleDbDataAdapter2.Fill(dataTable2);
			bindingSource.DataSource = dataTable2;
			DGVOrdenesLUU.Columns.Clear();
			DGVOrdenesLUU.DataSource = RuntimeHelpers.GetObjectValue(bindingSource.DataSource);
			LNOrdenesLUU.Text = Conversions.ToString(bindingSource.Count);
		}
		using (OleDbConnection oleDbConnection3 = new OleDbConnection(connectionString))
		{
			oleDbConnection3.Open();
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM ordenesLU", oleDbConnection3);
			System.Data.DataTable dataTable3 = new System.Data.DataTable();
			oleDbDataAdapter3.Fill(dataTable3);
			bindingSource.DataSource = dataTable3;
			DGVOrdenesLU.Columns.Clear();
			DGVOrdenesLU.DataSource = RuntimeHelpers.GetObjectValue(bindingSource.DataSource);
			LNOrdenesLU.Text = Conversions.ToString(bindingSource.Count);
		}
		using (OleDbConnection oleDbConnection4 = new OleDbConnection(connectionString))
		{
			oleDbConnection4.Open();
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM peticionesLU", oleDbConnection4);
			System.Data.DataTable dataTable4 = new System.Data.DataTable();
			oleDbDataAdapter4.Fill(dataTable4);
			bindingSource.DataSource = dataTable4;
			DGVPeticionesLU.Columns.Clear();
			DGVPeticionesLU.DataSource = RuntimeHelpers.GetObjectValue(bindingSource.DataSource);
			LNPeticionesLU.Text = Conversions.ToString(bindingSource.Count);
		}
		using (OleDbConnection oleDbConnection5 = new OleDbConnection(connectionString))
		{
			oleDbConnection5.Open();
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM logsLU", oleDbConnection5);
			System.Data.DataTable dataTable5 = new System.Data.DataTable();
			oleDbDataAdapter5.Fill(dataTable5);
			bindingSource.DataSource = dataTable5;
			DGVLogsLU.Columns.Clear();
			DGVLogsLU.DataSource = RuntimeHelpers.GetObjectValue(bindingSource.DataSource);
			LNLogsLU.Text = Conversions.ToString(bindingSource.Count);
		}
		using OleDbConnection oleDbConnection6 = new OleDbConnection(connectionString);
		oleDbConnection6.Open();
		OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT * FROM pacientesLU", oleDbConnection6);
		System.Data.DataTable dataTable6 = new System.Data.DataTable();
		oleDbDataAdapter6.Fill(dataTable6);
		bindingSource.DataSource = dataTable6;
		DGVPacientesLU.Columns.Clear();
		DGVPacientesLU.DataSource = RuntimeHelpers.GetObjectValue(bindingSource.DataSource);
		LNPacientesLU.Text = Conversions.ToString(bindingSource.Count);
	}

	private void Button13_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar procedencias?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button13.Enabled = false;
		int num = 0;
		if (CHBorrarProc.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM elementos1L";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = "SELECT * FROM procedencias ORDER BY codigo";
		string text = "INSERT INTO elementos1L (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, base, grupo, alternativa, bloqueo) VALUES ('";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["codigo"])))
						{
							string text2 = oleDbDataReader["descripcion"].ToString();
							if (Operators.CompareString(text2, "procedencia", TextCompare: false) == 0)
							{
								text2 += oleDbDataReader["codigo"].ToString();
							}
							array = (string[])Utils.CopyArray(array, new string[num + 1]);
							array[num] = text + oleDbDataReader["codigo"].ToString() + "', '" + text2 + "', '0', '', 1, 0, 0, 0, " + oleDbDataReader["informe"].ToString() + ", '', '" + oleDbDataReader["grupo"].ToString() + "', '', 0)";
							num++;
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
			}
			oleDbConnection3.Close();
			Button13.Enabled = true;
		}
	}

	private void Button14_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar médicos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button14.Enabled = false;
		int num = 0;
		if (CHBorrarProc.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM elementosdetL WHERE numero= 7";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = "SELECT * FROM medicos ORDER BY codigo";
		string text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, base, grupo, alternativa) VALUES (7, '";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["codigo"])))
						{
							string text2 = oleDbDataReader["descripcion"].ToString();
							array = (string[])Utils.CopyArray(array, new string[num + 1]);
							array[num] = text + oleDbDataReader["codigo"].ToString() + "', '" + text2 + "', '0', '', 1, 0, 0, 0, 0, '', '', '')";
							num++;
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
			}
			oleDbConnection3.Close();
			Button14.Enabled = true;
		}
	}

	private void Button18_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar muestras?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button18.Enabled = false;
		int num = 0;
		if (CHBorrarProc.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM elementosdetL WHERE numero= 10";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = "SELECT * FROM muestras ORDER BY codigo";
		string text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, base, grupo, alternativa) VALUES (10, '";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["codigo"])))
						{
							string text2 = oleDbDataReader["descripcion"].ToString();
							array = (string[])Utils.CopyArray(array, new string[num + 1]);
							array[num] = text + oleDbDataReader["codigo"].ToString() + "', '" + text2 + "', '0', '', 1, 0, 0, 0, 0, '', '', '')";
							num++;
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
			}
			oleDbConnection3.Close();
			Button18.Enabled = true;
		}
	}

	private void Button16_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar pacientes?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button16.Enabled = false;
		int num = 0;
		int num2 = 101;
		if (CHBorrarProc.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM pacientesL";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = "SELECT * FROM pacientes ORDER BY nombre";
		string text = "INSERT INTO pacientesL (id, nombre, cedula, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) VALUES (";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string sDest = oleDbDataReader["nombre"].ToString();
						if (sDest.Contains("'"))
						{
							int length = sDest.Length;
							int num3 = 1;
							while (true)
							{
								int num4 = num3;
								int num5 = length;
								if (num4 > num5)
								{
									break;
								}
								if (Operators.CompareString(Strings.Mid(sDest, num3, 1), "'", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, num3, 1, " ");
								}
								num3++;
							}
						}
						string text2 = oleDbDataReader["sexo"].ToString();
						if (Operators.CompareString(text2, "M", TextCompare: false) == 0)
						{
							text2 = "Masculino";
						}
						if (Operators.CompareString(text2, "F", TextCompare: false) == 0)
						{
							text2 = "Femenino";
						}
						string text3 = oleDbDataReader["fechanac"].ToString();
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							text3 = ((!(Conversion.Val(Strings.Mid(text3, 7, 2)) > 17.0)) ? (Strings.Mid(text3, 1, 2) + "." + Strings.Mid(text3, 4, 2) + ".20" + Strings.Mid(text3, 7, 2)) : (Strings.Mid(text3, 1, 2) + "." + Strings.Mid(text3, 4, 2) + ".19" + Strings.Mid(text3, 7, 2)));
						}
						else
						{
							text3 = "  .  .";
						}
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = text + Conversions.ToString(num2) + ", '" + sDest + "', '" + oleDbDataReader["rut"].ToString() + "', '" + text2 + "', '" + text3 + "', '" + oleDbDataReader["edad"].ToString() + "', '" + oleDbDataReader["ficha"].ToString() + "', '', '', '', '', '')";
						num++;
						num2++;
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num6 = num - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num7], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num7++;
			}
			oleDbConnection3.Close();
			Button16.Enabled = true;
		}
	}

	private void Button19_Click(object sender, EventArgs e)
	{
		string text = "";
		if (GBSql.Visible)
		{
			text = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			text = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0 || MessageBox.Show("traer resultados anteriores?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		Button19.Enabled = false;
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM movimiento WHERE folio>= " + Conversions.ToString(Conversions.ToInteger(TBResultados.Text)) + " ORDER BY folio", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						try
						{
							string text2 = oleDbDataReader["paciente"].ToString();
							string text3 = oleDbDataReader["rut"].ToString();
							string text4 = oleDbDataReader["fechanac"].ToString();
							if (text4.Length == 8)
							{
								text4 = Strings.Mid(text4, 1, 2) + "." + Strings.Mid(text4, 4, 2) + ".19" + Strings.Mid(text4, 7, 2);
							}
							if (text4.Length == 10)
							{
								text4 = Strings.Mid(text4, 1, 2) + "." + Strings.Mid(text4, 4, 2) + "." + Strings.Mid(text4, 7, 4);
							}
							string text5 = oleDbDataReader["sexo"].ToString();
							if (Operators.CompareString(text5, "M", TextCompare: false) == 0)
							{
								text5 = "Masculino";
							}
							if (Operators.CompareString(text5, "F", TextCompare: false) == 0)
							{
								text5 = "Femenino";
							}
							string text6 = oleDbDataReader["edad"].ToString();
							if (Information.IsDate(text4))
							{
								text6 = Class4.EdadActual(text4);
							}
							int num2 = Class4.DiasCumplidos(text4, text6);
							int num3 = IdDe("cedula", text3);
							string text7 = "01";
							if (num3 == 0)
							{
								num3 = SiguienteCorrelativo("paciente");
								string text8 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
								text2 = text2.ToUpper();
								int length = text2.Length;
								int num4 = 1;
								while (true)
								{
									int num5 = num4;
									int num6 = length;
									if (num5 > num6)
									{
										break;
									}
									if (Operators.CompareString(Strings.Mid(text2, num4, 1), "'", TextCompare: false) == 0)
									{
										StringType.MidStmtStr(ref text2, num4, 1, " ");
									}
									num4++;
								}
								OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
								string text9 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
								text9 = text9 + "VALUES (" + Conversions.ToString(num3) + ", '" + text3 + "', '" + text2 + "', '" + text5 + "', '" + text4 + "', '" + text6 + "', '', '', '', '', '', '" + text8 + "')";
								OleDbCommand oleDbCommand2 = new OleDbCommand(text9, oleDbConnection2);
								oleDbConnection2.Open();
								object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
								oleDbConnection2.Close();
							}
							string text10 = oleDbDataReader["ficha"].ToString();
							int num7 = Conversions.ToInteger(oleDbDataReader["folio"]);
							string str = oleDbDataReader["fecha"].ToString();
							str = Strings.Mid(str, 1, 2) + "." + Strings.Mid(str, 4, 2) + ".20" + Strings.Mid(str, 7, 2);
							int num8 = Conversions.ToInteger(Strings.Mid(str, 7, 4)) * 10000 + Conversions.ToInteger(Strings.Mid(str, 4, 2)) * 100 + Conversions.ToInteger(Strings.Mid(str, 1, 2));
							int num9 = 0;
							int num10 = 0;
							int num11 = 0;
							int num12 = 0;
							int num13 = 0;
							int num14 = 0;
							int num15 = 0;
							int num16 = 0;
							int num17 = 0;
							int num18 = 0;
							num9 = num7;
							num18 = num7;
							num10 = num7;
							int num19 = num7;
							string text11 = Strings.Mid(str, 7, 4) + Strings.Mid(str, 4, 2);
							string text12 = Strings.Left(text11, 4);
							if (!volumen | (volumen & dual & (Operators.CompareString(text12, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
							{
								text12 = "";
							}
							if (!ExisteOrden(Conversions.ToDate(str), num7))
							{
								switch (ncorrel)
								{
								case "diario":
									num11 = num7;
									break;
								case "mensual":
									num12 = num7;
									break;
								case "anual":
									num13 = num7;
									break;
								case "unico":
									num10 = num7;
									break;
								case "gdiario":
									num15 = num7;
									break;
								case "gmensual":
									num16 = num7;
									break;
								case "ganual":
									num17 = num7;
									break;
								case "gunico":
									num14 = num7;
									break;
								}
								int num20 = num8;
								string text13 = Strings.Format(DateTime.Now.Hour, "00") + ":" + Strings.Format(DateTime.Now.Minute, "00");
								string text14 = Strings.Format(num8);
								string str2 = text13;
								string text15 = Strings.Format(num8);
								string str3 = text13;
								string text16 = Strings.Mid(text13, 1, 2) + Strings.Mid(text13, 4, 2) + text14 + Strings.Mid(str2, 1, 2) + Strings.Mid(str2, 4, 2) + text15 + Strings.Mid(str3, 1, 2) + Strings.Mid(str3, 4, 2);
								int num21 = Conversions.ToInteger(Strings.Mid(str, 1, 2));
								int num22 = Conversions.ToInteger(Strings.Mid(str, 4, 2));
								int num23 = Conversions.ToInteger(Strings.Mid(str, 7, 4));
								int num24 = num23 * 10000 + num22 * 100 + num21;
								string text17 = oleDbDataReader["medico"].ToString();
								string text18 = oleDbDataReader["prevision"].ToString();
								if (Operators.CompareString(Strings.Right(text18, 2), "-0", TextCompare: false) == 0)
								{
									text18 = Strings.Left(text18, text18.Length - 2);
								}
								string text19 = oleDbDataReader["procedencia"].ToString();
								string text20 = oleDbDataReader["especialista"].ToString();
								string text21 = oleDbDataReader["muestra"].ToString();
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
								string text22 = "INSERT INTO ordenesL" + text12 + " (interno, unico, diario, mensual, anual, gunico, gdiario, gmensual, ganual, externo, manual, dd, mm, aa, idpaciente, tabla, fabsoluta) ";
								text22 = text22 + "VALUES (" + Conversions.ToString(num10) + ", " + Conversions.ToString(num19) + ", " + Conversions.ToString(num11) + ", " + Conversions.ToString(num12) + ", " + Conversions.ToString(num13) + ", " + Conversions.ToString(num14) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(num16) + ", " + Conversions.ToString(num17) + ", " + Conversions.ToString(num9) + ", " + Conversions.ToString(num18) + ", " + Conversions.ToString(num21) + ", " + Conversions.ToString(num22) + ", " + Conversions.ToString(num23) + ", " + Conversions.ToString(num3) + ", '" + text11 + "', " + Conversions.ToString(num24) + ")";
								OleDbCommand oleDbCommand3 = new OleDbCommand(text22, oleDbConnection3);
								oleDbConnection3.Open();
								object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
								oleDbConnection3.Close();
								string text23 = "INSERT INTO ordenesL" + text11 + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, cuenta, obs, urgente, estado, examenes, transmitidos, validados, indiceweb, elemento16) ";
								text23 = text23 + "VALUES (" + Conversions.ToString(num3) + ", " + Conversions.ToString(num20) + ", '" + text16 + "', '" + str + "', " + Conversions.ToString(num10) + ", '" + text19 + "', '', '" + text18 + "', '" + text17 + "', '" + text20 + "', '" + text20 + "', '" + text21 + "', '" + text10 + "', '', 0, 'Procesado', 0, 0, 0, 0, '')";
								OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand4 = new OleDbCommand(text23, oleDbConnection4);
								oleDbConnection4.Open();
								object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
								oleDbConnection4.Close();
							}
							else
							{
								num10 = UnicoDe(str, num7);
							}
							string examen = oleDbDataReader["examen"].ToString();
							string text24 = oleDbDataReader["estado"].ToString();
							if (Operators.CompareString(text24, "P", TextCompare: false) == 0)
							{
								text24 = "Ingresado";
							}
							if ((Operators.CompareString(text24, "I", TextCompare: false) == 0) | (Operators.CompareString(text24, "E", TextCompare: false) == 0))
							{
								text24 = "Validado";
							}
							string str4 = oleDbDataReader["firma"].ToString();
							str4 = Strings.Mid(str4, 1, 5);
							string str5 = oleDbDataReader["fechares"].ToString();
							examen = AsociadoDe(examen);
							if (Operators.CompareString(examen, "", TextCompare: false) == 0 || ExistePacienteExamen(text11, num10, examen))
							{
								continue;
							}
							int num25 = Conversions.ToInteger(SgteLinea(text11, num10));
							string text25 = oleDbDataReader["muestra"].ToString();
							string text26 = oleDbDataReader["valor2"].ToString();
							string[] array = oleDbDataReader["valor1"].ToString().Split('\r');
							string text27 = oleDbDataReader["costo"].ToString();
							if (!Versioned.IsNumeric(text27))
							{
								text27 = "0";
							}
							string text28 = oleDbDataReader["pago"].ToString();
							if (!Versioned.IsNumeric(text28))
							{
								text28 = "0";
							}
							OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
							object left = "VALUES (" + Conversions.ToString(num10) + ", " + Conversions.ToString(num25) + ", '" + examen + "', '', '0', '" + text24 + "', 0, 0, " + text27 + ", " + text28 + ", '', '', '', '', 0, '";
							left = Operators.AddObject(left, string.Concat("1|P|Codigos        |" + text26, "|||||| |', '"));
							left = Operators.AddObject(left, string.Concat("1|P|Muestra        |&10:" + text25, "|||||| |', '"));
							int num26 = 3;
							int num27 = 1;
							int num28 = 70;
							int num29 = Information.UBound(array);
							int num30 = 0;
							while (true)
							{
								int num31 = num30;
								int num6 = num29;
								if (num31 > num6)
								{
									break;
								}
								if ((array[num30] != null && array[num30].Length > num28) ? true : false)
								{
									string text29 = LineaFormateada(array[num30], num28);
									int num32 = 0;
									int length2 = text29.Length;
									int num33 = num28;
									int num34 = length2;
									int num35 = 1;
									while (true)
									{
										int num36 = (num33 >> 31) ^ num35;
										num6 = (num33 >> 31) ^ num34;
										if (num36 > num6)
										{
											break;
										}
										num32++;
										num35 += num33;
									}
									int num37 = 1;
									int length3 = text29.Length;
									int num38 = num28;
									int num39 = length3;
									int num40 = 1;
									while (true)
									{
										int num41 = (num38 >> 31) ^ num40;
										num6 = (num38 >> 31) ^ num39;
										if (num41 > num6)
										{
											break;
										}
										string text30 = Strings.Mid(text29, num40, num28).Trim();
										if (num37 < num32)
										{
											text30 += "&";
										}
										num37++;
										if (num26 <= 50)
										{
											left = Operators.AddObject(left, string.Concat(string.Concat(string.Concat(string.Concat(num27 + "|P|", Strings.Left(examen + "               ", 15)), "|"), text30), "|||||| |', '"));
											num26++;
											if (num26 == 4)
											{
												num27 = 2;
											}
										}
										num40 += num38;
									}
								}
								else if (num26 <= 50)
								{
									left = Operators.AddObject(left, string.Concat(string.Concat(string.Concat(string.Concat(num27 + "|P|", Strings.Left(examen + "               ", 15)), "|"), array[num30]), "|||||| |', '"));
									num26++;
									if (num26 == 4)
									{
										num27 = 2;
									}
								}
								num30++;
							}
							left = Operators.AddObject(left, string.Concat("', '', '', " + Conversions.ToString(num26 - 1), ")"));
							string text31 = "INSERT INTO peticionesL" + text11 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, ";
							int num42 = num26 - 1;
							int num43 = 1;
							while (true)
							{
								int num44 = num43;
								int num6 = num42;
								if (num44 > num6)
								{
									break;
								}
								text31 = text31 + "resultado" + num43 + ", ";
								num43++;
							}
							text31 += "registro, etiquetas, condicion, lineas) ";
							OleDbCommand oleDbCommand5 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(text31, left)), oleDbConnection5);
							oleDbConnection5.Open();
							object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
							oleDbConnection5.Close();
							int num45 = CantidadDeExamenes(text11, num10);
							if (num45 > 0)
							{
								OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand6 = new OleDbCommand("UPDATE ordenesL" + text11 + " SET examenes= " + Conversions.ToString(num45) + ", validados= " + Conversions.ToString(num45) + " WHERE unico= " + Conversions.ToString(num10), oleDbConnection6);
								oleDbConnection6.Open();
								object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
								oleDbConnection6.Close();
							}
							if (Operators.CompareString(text24, "Validado", TextCompare: false) == 0)
							{
								OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
								string text32 = "INSERT INTO logsL" + text11 + " (fecha, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
								text32 = text32 + "VALUES ('20" + Strings.Mid(str5, 7, 2) + Strings.Mid(str5, 4, 2) + Strings.Mid(str5, 1, 2) + Strings.Mid(str5, 11, 2) + Strings.Mid(str5, 14, 2) + "', 'Validación de Resultado', '', " + Conversions.ToString(num10) + ", " + Conversions.ToString(num25) + ", '" + str4 + "', '01', '" + version + "', 1)";
								OleDbCommand oleDbCommand7 = new OleDbCommand(text32, oleDbConnection7);
								oleDbConnection7.Open();
								object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
								oleDbConnection7.Close();
							}
							num++;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							ProjectData.ClearProjectError();
						}
					}
				}
			}
			MessageBox.Show(num + " registros procesados", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Button19.Enabled = true;
		}
	}

	private void Button20_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar mensajes?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button20.Enabled = false;
		int num = 1;
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText = "SELECT * FROM mensajes ORDER BY codigo";
		string text = "UPDATE examenesdetL SET ";
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					if (num > 1)
					{
						text += ", ";
					}
					text = text + "predef" + num + "= '" + oleDbDataReader["codigo"].ToString() + "=" + oleDbDataReader["descripcion"].ToString() + "'";
					num = checked(num + 1);
				}
			}
		}
		text = text + " WHERE codigo= '" + TBExamen.Text + "' AND tipo= 'Resultado' AND pertenencia= 5";
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection2);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		Button20.Enabled = true;
	}

	private void Button21_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar previsiones?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button21.Enabled = false;
		int num = 0;
		if (CHBorrarProc.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM elementosdetL WHERE numero= 6";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = "SELECT * FROM previsiones ORDER BY codigo";
		string text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, base, grupo, alternativa) VALUES (6, '";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["codigo"])))
						{
							string text2 = oleDbDataReader["descripcion"].ToString();
							array = (string[])Utils.CopyArray(array, new string[num + 1]);
							array[num] = text + oleDbDataReader["codigo"].ToString() + "', '" + text2 + "', '0', '', 1, 0, 0, 0, 0, '', '', '')";
							num++;
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
			}
			oleDbConnection3.Close();
			Button21.Enabled = true;
		}
	}

	private void Button22_Click(object sender, EventArgs e)
	{
		if ((!GBSql.Visible & !GBMdb.Visible) || MessageBox.Show("importar asignaciones?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
		{
			return;
		}
		Button22.Enabled = false;
		int num = 0;
		if (CHBorrarProc.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM relacionesL";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		string connectionString = default;
		if (GBSql.Visible)
		{
			connectionString = "Provider=SQLOLEDB;data source=" + TBServidor.Text + "; initial catalog=" + TBCatalogo.Text + "; user id=" + TBUsuario.Text + "; password=" + TBClave.Text + ";";
		}
		if (GBMdb.Visible)
		{
			connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBRuta.Text + "\\" + TBNombre.Text + ".mdb";
		}
		string cmdText2 = "SELECT * FROM asignaciones ORDER BY procedencia";
		string text = "INSERT INTO relacionesL (condicion1, valor1, condicion2, valor2, condicion3, valor3, lista, indice) VALUES ('1', '";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["proc"])))
						{
							array = (string[])Utils.CopyArray(array, new string[num + 1]);
							array[num] = text + oleDbDataReader["proc"].ToString() + "', '', '', '', '', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["lista"])) + ", " + Conversions.ToString(num + 1) + ")";
							num++;
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
			}
			oleDbConnection3.Close();
			Button22.Enabled = true;
		}
	}

	private void DGVResultados_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex < 6)
		{
			e.Cancel = true;
		}
	}

	private void DGVContenidosP_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex > 2)
		{
			e.Cancel = true;
		}
	}

	private void DGVContenidosE_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex != 2) & (e.ColumnIndex != 4))
		{
			e.Cancel = true;
		}
	}

	private void CBBase_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBBase.Text, "SQL", TextCompare: false) == 0)
		{
			GBSql.Visible = true;
			GBMdb.Visible = false;
		}
		if (Operators.CompareString(CBBase.Text, "MDB", TextCompare: false) == 0)
		{
			GBSql.Visible = false;
			GBMdb.Visible = true;
		}
	}

	private void LeerSeleccionR()
	{
		DGVResultados.Rows.Clear();
		string text = ncorrel;
		string text2 = "";
		string text3 = default;
		if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) != 0)
		{
			text3 = Class4.CodigoDe("examen", CBExamen.Text, "compacto");
		}
		string text4 = default;
		if ((Operators.CompareString(TBHasta.Text, "", TextCompare: false) == 0) & (Operators.CompareString(TBDesde.Text, "", TextCompare: false) == 0))
		{
			text4 = "ordenesL.fabsoluta= " + Conversions.ToString(Class4.FAbsolutaF(DTPFecha.Value));
		}
		else
		{
			string left = ncorrel;
			if (Operators.CompareString(left, "diario", TextCompare: false) == 0 || Operators.CompareString(left, "gdiario", TextCompare: false) == 0)
			{
				text4 = "ordenesL." + text + ">= " + TBDesde.Text + " AND ordenesL." + text + "<= " + TBHasta.Text + " AND ordenesL.fabsoluta= " + Conversions.ToString(Class4.FAbsolutaF(DTPFecha.Value));
			}
			else if (Operators.CompareString(left, "mensual", TextCompare: false) == 0 || Operators.CompareString(left, "gmensual", TextCompare: false) == 0)
			{
				text4 = "ordenesL." + text + ">= " + TBDesde.Text + " AND ordenesL." + text + "<= " + TBHasta.Text + " AND ordenesL.mm= " + Conversions.ToString(DTPFecha.Value.Month) + " AND ordenesL.aa= " + Conversions.ToString(DTPFecha.Value.Year);
			}
			else if (Operators.CompareString(left, "anual", TextCompare: false) == 0 || Operators.CompareString(left, "ganual", TextCompare: false) == 0)
			{
				text4 = "ordenesL." + text + ">= " + TBDesde.Text + " AND ordenesL." + text + "<= " + TBHasta.Text + " AND ordenesL.aa= " + Conversions.ToString(DTPFecha.Value.Year);
			}
			else if (Operators.CompareString(left, "unico", TextCompare: false) == 0 || Operators.CompareString(left, "gunico", TextCompare: false) == 0)
			{
				text4 = "ordenesL." + text + ">= " + TBDesde.Text + " AND ordenesL." + text + "<= " + TBHasta.Text;
			}
		}
		string cmdText = "SELECT * FROM ordenesL WHERE " + text4 + " ORDER BY fabsoluta, " + text;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				string text6 = default;
				while (oleDbDataReader.Read())
				{
					string text5 = oleDbDataReader["tabla"].ToString();
					int num = Conversions.ToInteger(oleDbDataReader["unico"]);
					switch (ncorrel)
					{
					case "diario":
						text6 = oleDbDataReader["diario"].ToString();
						break;
					case "mensual":
						text6 = oleDbDataReader["mensual"].ToString();
						break;
					case "anual":
						text6 = oleDbDataReader["anual"].ToString();
						break;
					case "unico":
						text6 = oleDbDataReader["unico"].ToString();
						break;
					case "gdiario":
						text6 = oleDbDataReader["gdiario"].ToString();
						break;
					case "gmensual":
						text6 = oleDbDataReader["gmensual"].ToString();
						break;
					case "ganual":
						text6 = oleDbDataReader["ganual"].ToString();
						break;
					case "gunico":
						text6 = oleDbDataReader["gunico"].ToString();
						break;
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + text5 + " WHERE unico= " + Conversions.ToString(num), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (!oleDbDataReader2.HasRows)
						{
							continue;
						}
						oleDbDataReader2.Read();
						string text7 = oleDbDataReader2["fecha"].ToString();
						if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) != 0)
						{
							text2 = " AND peticionesL" + text5 + ".examen= '" + text3 + "'";
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text5 + " WHERE unico= " + Conversions.ToString(num) + text2 + " ORDER BY linea", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (!oleDbDataReader3.HasRows)
							{
								continue;
							}
							while (oleDbDataReader3.Read())
							{
								int num2 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
								int num3 = 1;
								while (true)
								{
									int num4 = num3;
									int num5 = num2;
									if (num4 > num5)
									{
										break;
									}
									string text8 = oleDbDataReader3[16 + num3].ToString();
									string[] array = text8.Split('|');
									if (num3 == 1)
									{
										DGVResultados.Rows.Add(text7, text6, oleDbDataReader3["linea"].ToString(), oleDbDataReader3["examen"].ToString(), array[0], array[1], array[2].Trim(), array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], text8, num, num3.ToString(), "");
									}
									else
									{
										DGVResultados.Rows.Add("", "", "", "", array[0], array[1], array[2].Trim(), array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], text8, num, num3.ToString(), "");
									}
									num3++;
								}
							}
						}
					}
				}
			}
		}
	}

	private void LeerSeleccionC()
	{
		DGVContenidosE.Rows.Clear();
		DGVContenidosP.Rows.Clear();
		string text = ncorrel;
		string text2 = default;
		if ((Operators.CompareString(TBHastaC.Text, "", TextCompare: false) == 0) & (Operators.CompareString(TBDesdeC.Text, "", TextCompare: false) == 0))
		{
			text2 = ((DateTime.Compare(DTPFechaC.Value, DTPFechaC2.Value) != 0) ? ("ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(DTPFechaC.Value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(DTPFechaC2.Value))) : ("ordenesL.fabsoluta= " + Conversions.ToString(Class4.FAbsolutaF(DTPFechaC.Value))));
		}
		else
		{
			string left = ncorrel;
			if (Operators.CompareString(left, "diario", TextCompare: false) == 0 || Operators.CompareString(left, "gdiario", TextCompare: false) == 0)
			{
				text2 = "ordenesL." + text + ">= " + TBDesdeC.Text + " AND ordenesL." + text + "<= " + TBHastaC.Text + " AND ordenesL.fabsoluta= " + Conversions.ToString(Class4.FAbsolutaF(DTPFechaC.Value));
			}
			else if (Operators.CompareString(left, "mensual", TextCompare: false) == 0 || Operators.CompareString(left, "gmensual", TextCompare: false) == 0)
			{
				text2 = "ordenesL." + text + ">= " + TBDesdeC.Text + " AND ordenesL." + text + "<= " + TBHastaC.Text + " AND ordenesL.mm= " + Conversions.ToString(DTPFechaC.Value.Month) + " AND ordenesL.aa= " + Conversions.ToString(DTPFechaC.Value.Year);
			}
			else if (Operators.CompareString(left, "anual", TextCompare: false) == 0 || Operators.CompareString(left, "ganual", TextCompare: false) == 0)
			{
				text2 = "ordenesL." + text + ">= " + TBDesdeC.Text + " AND ordenesL." + text + "<= " + TBHastaC.Text + " AND ordenesL.aa= " + Conversions.ToString(DTPFechaC.Value.Year);
			}
			else if (Operators.CompareString(left, "unico", TextCompare: false) == 0 || Operators.CompareString(left, "gunico", TextCompare: false) == 0)
			{
				text2 = "ordenesL." + text + ">= " + TBDesdeC.Text + " AND ordenesL." + text + "<= " + TBHastaC.Text;
			}
		}
		string cmdText = "SELECT * FROM ordenesL WHERE " + text2 + " ORDER BY fabsoluta, " + text;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			string text4 = default;
			while (oleDbDataReader.Read())
			{
				string text3 = oleDbDataReader["tabla"].ToString();
				int num = Conversions.ToInteger(oleDbDataReader["unico"]);
				switch (ncorrel)
				{
				case "diario":
					text4 = oleDbDataReader["diario"].ToString();
					break;
				case "mensual":
					text4 = oleDbDataReader["mensual"].ToString();
					break;
				case "anual":
					text4 = oleDbDataReader["anual"].ToString();
					break;
				case "unico":
					text4 = oleDbDataReader["unico"].ToString();
					break;
				case "gdiario":
					text4 = oleDbDataReader["gdiario"].ToString();
					break;
				case "gmensual":
					text4 = oleDbDataReader["gmensual"].ToString();
					break;
				case "ganual":
					text4 = oleDbDataReader["ganual"].ToString();
					break;
				case "gunico":
					text4 = oleDbDataReader["gunico"].ToString();
					break;
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + text3 + " WHERE unico= " + Conversions.ToString(num), oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						continue;
					}
					oleDbDataReader2.Read();
					string text5 = oleDbDataReader2["fecha"].ToString();
					int num2 = Conversions.ToInteger(oleDbDataReader2["idpaciente"]);
					DGVContenidosP.Rows.Add(text5, text4, num2, oleDbDataReader2["estado"].ToString(), num, text5, text4, num2, "-", "");
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text3 + " WHERE unico= " + Conversions.ToString(num) + " ORDER BY linea", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							while (oleDbDataReader3.Read())
							{
								int num3 = Conversions.ToInteger(oleDbDataReader3["linea"]);
								string text6 = oleDbDataReader3["estado"].ToString();
								DGVContenidosE.Rows.Add(text5, text4, num3, oleDbDataReader3["examen"].ToString(), text6, num, num3, text6, "-", "");
							}
						}
					}
				}
			}
		}
	}

	public void FijarUnico(int correlativo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE correlativosL SET correlativo= " + Conversions.ToString(correlativo) + " WHERE tipo= 'U'", oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	public int UnicoActual()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string text = "";
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'U'", oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["correlativo"]);
				return result;
			}
		}
		return result;
	}

	public bool ExisteCedula(string cedula)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE cedula= '" + cedula + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExistePaciente(int idpac, string servidor)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidor);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(idpac), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteCitacion(int citacion, string servidor)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidor);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM citacionesL WHERE citacion= " + Conversions.ToString(citacion), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SgteId(string tipo)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string text = "";
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= '" + tipo + "' AND elemento= ''", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = checked(Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1);
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		string text2 = "";
		if (num == 0)
		{
			num = 1;
			text2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('" + tipo + "', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
		}
		else
		{
			text2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= '" + tipo + "' AND elemento= ''";
		}
		OleDbCommand oleDbCommand2 = new OleDbCommand(text2, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
	}

	public bool ExisteCodigo(string tabla, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT codigo FROM " + tabla + " WHERE codigo= '" + codigo + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SgtePrioridad()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT prioridad FROM examenesdefL ORDER BY prioridad DESC";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["prioridad"]) + 1);
			}
			return 1;
		}
	}

	public string CodigoDe(int elemento, string dato)
	{
		string cmdText = ((elemento != 1) ? ("SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(elemento) + " AND nombre= '" + dato + "'") : ("SELECT codigo FROM elementos1L WHERE nombre= '" + dato + "'"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["codigo"].ToString();
				return result;
			}
		}
		return result;
	}

	public int SiguienteCorrelativo(string tipo, int dd = 0, int mm = 0, int aa = 0, string codigo = "")
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "";
		switch (tipo)
		{
		case "paciente":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'P' AND elemento= '" + codigo + "'";
			break;
		case "diario":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'D' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
			break;
		case "mensual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'M' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
			break;
		case "anual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'A' AND aa= " + Conversions.ToString(aa);
			break;
		case "unico":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'U' AND elemento= '" + codigo + "'";
			break;
		case "gdiario":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			break;
		case "gmensual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GM' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			break;
		case "ganual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GA' AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			break;
		case "gunico":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GU' AND elemento= '" + codigo + "'";
			break;
		case "ficticio":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'F' AND elemento= '" + codigo + "'";
			break;
		case "citacion":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'C'";
			break;
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1;
				}
			}
			bool flag = false;
			int num2 = 0;
			if (Operators.CompareString(codigo, "", TextCompare: false) != 0)
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementos1L WHERE codigo= '" + codigo + "'", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						oleDbDataReader2.Read();
						int num3 = Conversions.ToInteger(oleDbDataReader2["inicial"]);
						int num4 = Conversions.ToInteger(oleDbDataReader2["cupo"]);
						if (num4 > 0)
						{
							if (num >= num3 + num4)
							{
								flag = true;
							}
							num2 = Conversions.ToInteger(oleDbDataReader2["alternativa"]);
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			string cmdText2 = "";
			if (num == 0)
			{
				num = ((Operators.CompareString(tipo, "paciente", TextCompare: false) == 0) ? ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? 1 : (Conversions.ToInteger(codigo) * 1000000 + 1)) : ((Operators.CompareString(tipo, "ficticio", TextCompare: false) == 0) ? 1 : ((!((Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0) | (Operators.CompareString(tipo, "gmensual", TextCompare: false) == 0) | (Operators.CompareString(tipo, "ganual", TextCompare: false) == 0) | (Operators.CompareString(tipo, "gunico", TextCompare: false) == 0))) ? Conversions.ToInteger(CorrelativoBase()) : Conversions.ToInteger(CorrelativoBase(codigo)))));
				switch (tipo)
				{
				case "paciente":
					cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '')") : ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')"));
					break;
				case "diario":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('D', " + Conversions.ToString(num) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '')";
					break;
				case "mensual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('M', " + Conversions.ToString(num) + ", 0, " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '')";
					break;
				case "anual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('A', " + Conversions.ToString(num) + ", 0, 0, " + Conversions.ToString(aa) + ", '')";
					break;
				case "unico":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('U', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
					break;
				case "gdiario":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GD', " + Conversions.ToString(num) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '" + codigo + "')";
					break;
				case "gmensual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GM', " + Conversions.ToString(num) + ", 0, " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '" + codigo + "')";
					break;
				case "ganual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GA', " + Conversions.ToString(num) + ", 0, 0, " + Conversions.ToString(aa) + ", '" + codigo + "')";
					break;
				case "gunico":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GU', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')";
					break;
				case "ficticio":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('F', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')";
					break;
				case "citacion":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('C', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
					break;
				}
			}
			else
			{
				switch (tipo)
				{
				case "paciente":
					cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? ("UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'P'") : ("UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
					break;
				case "diario":
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'D' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
					break;
				case "mensual":
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'M' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
					break;
				case "anual":
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'A' AND aa= " + Conversions.ToString(aa);
					break;
				case "unico":
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'U'";
					break;
				case "gdiario":
					if (flag & (num < num2))
					{
						num = num2;
					}
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
					break;
				case "gmensual":
					if (flag & (num < num2))
					{
						num = num2;
					}
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'GM' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
					break;
				case "ganual":
					if (flag & (num < num2))
					{
						num = num2;
					}
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'GA' AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
					break;
				case "gunico":
					if (flag & (num < num2))
					{
						num = num2;
					}
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'GU' AND elemento= '" + codigo + "'";
					break;
				case "ficticio":
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'F' AND elemento= '" + codigo + "'";
					break;
				case "citacion":
					cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'C'";
					break;
				}
			}
			OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
			oleDbConnection3.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
			oleDbConnection3.Close();
			return num;
		}
	}

	public bool ExisteCorrelativo(string tipo, int correlativo, int dd = 0, int mm = 0, int aa = 0, string elemento = "")
	{
		if (!volumen | (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0) | (Operators.CompareString(tipo, "ficticio", TextCompare: false) == 0) | (Operators.CompareString(tipo, "citacion", TextCompare: false) == 0))
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "";
			switch (tipo)
			{
			case "paciente":
				cmdText = "SELECT id FROM pacientesL WHERE id= " + Conversions.ToString(correlativo);
				break;
			case "diario":
				cmdText = "SELECT diario FROM ordenesL WHERE diario= " + Conversions.ToString(correlativo) + " AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "mensual":
				cmdText = "SELECT mensual FROM ordenesL WHERE mensual= " + Conversions.ToString(correlativo) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "anual":
				cmdText = "SELECT anual FROM ordenesL WHERE anual= " + Conversions.ToString(correlativo) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "unico":
				cmdText = "SELECT unico FROM ordenesL WHERE unico= " + Conversions.ToString(correlativo);
				break;
			case "gdiario":
				cmdText = "SELECT gdiario FROM ordenesL WHERE gdiario= " + Conversions.ToString(correlativo) + " AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "gmensual":
				cmdText = "SELECT gmensual FROM ordenesL WHERE gmensual= " + Conversions.ToString(correlativo) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "ganual":
				cmdText = "SELECT ganual FROM ordenesL WHERE ganual= " + Conversions.ToString(correlativo) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "gunico":
				cmdText = "SELECT gunico FROM ordenesL WHERE gunico= " + Conversions.ToString(correlativo);
				break;
			case "ficticio":
				cmdText = "SELECT cedula FROM pacientesL WHERE cedula= '" + elemento + "'";
				break;
			case "citacion":
				cmdText = "SELECT citacion FROM citacionesL WHERE citacion= " + Conversions.ToString(correlativo);
				break;
			}
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				return oleDbDataReader.HasRows;
			}
		}
		int year = finicio.Year;
		int year2 = DateTime.Now.Year;
		for (int num = year2; num >= year; num = checked(num - 1))
		{
			string text = num.ToString();
			if (dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
			{
				text = "";
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string cmdText2 = "";
			switch (tipo)
			{
			case "diario":
				cmdText2 = "SELECT diario FROM ordenesL" + text + " WHERE diario= " + Conversions.ToString(correlativo) + " AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "mensual":
				cmdText2 = "SELECT mensual FROM ordenesL" + text + " WHERE mensual= " + Conversions.ToString(correlativo) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "anual":
				cmdText2 = "SELECT anual FROM ordenesL" + text + " WHERE anual= " + Conversions.ToString(correlativo) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "unico":
				cmdText2 = "SELECT unico FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(correlativo);
				break;
			case "gdiario":
				cmdText2 = "SELECT gdiario FROM ordenesL" + text + " WHERE gdiario= " + Conversions.ToString(correlativo) + " AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "gmensual":
				cmdText2 = "SELECT gmensual FROM ordenesL" + text + " WHERE gmensual= " + Conversions.ToString(correlativo) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "ganual":
				cmdText2 = "SELECT ganual FROM ordenesL" + text + " WHERE ganual= " + Conversions.ToString(correlativo) + " AND aa= " + Conversions.ToString(aa);
				break;
			case "gunico":
				cmdText2 = "SELECT gunico FROM ordenesL" + text + " WHERE gunico= " + Conversions.ToString(correlativo);
				break;
			}
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					return true;
				}
			}
		}
		return false;
	}

	public string CorrelativoBase(string codigo = "")
	{
		checked
		{
			if (Operators.CompareString(codigo, "", TextCompare: false) == 0)
			{
				string text = "";
				string text2 = "";
				string cmdText = "SELECT compuesto FROM parametrosgloL";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				string result = default;
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						result = Conversions.ToString(1);
						return result;
					}
					oleDbDataReader.Read();
					text = oleDbDataReader["compuesto"].ToString().ToLower();
					if (Versioned.IsNumeric(text))
					{
						result = text;
						return result;
					}
					text2 = Strings.Mid(text, 5, 3);
					if (Operators.CompareString(Strings.Mid(text, 1, 4), "aamm", TextCompare: false) == 0)
					{
						result = Strings.Format(DateTime.Now.Year - 2000, "00") + Strings.Format(DateTime.Now.Month, "00") + text2;
						return result;
					}
					if (Operators.CompareString(Strings.Mid(text, 1, 4), "mmaa", TextCompare: false) == 0)
					{
						result = Strings.Format(DateTime.Now.Month, "00") + Strings.Format(DateTime.Now.Year - 2000, "00") + text2;
						return result;
					}
				}
				return result;
			}
			string cmdText2 = "SELECT inicial FROM elementos1L WHERE codigo= '" + codigo + "'";
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					return Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["inicial"]));
				}
				return Conversions.ToString(1);
			}
		}
	}

	public string ProcedenciaDe(int unico, string tabla)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT elemento1 FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["elemento1"].ToString();
			}
			return string.Empty;
		}
	}

	public int IdDe(string campo, string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM pacientesL WHERE " + campo + "= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["id"]);
			}
			return 0;
		}
	}

	public int UnicoDe(string fecha, int orden)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT unico FROM ordenesL WHERE " + ncorrel + "= " + Conversions.ToString(orden) + " AND dd= " + Conversions.ToString(Conversions.ToInteger(Strings.Mid(fecha, 1, 2))) + " AND mm= " + Conversions.ToString(Conversions.ToInteger(Strings.Mid(fecha, 4, 2))) + " AND aa= " + Conversions.ToString(Conversions.ToInteger(Strings.Mid(fecha, 7, 4))), oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["unico"]);
				return result;
			}
		}
		return result;
	}

	public bool ExisteOrden(DateTime fecha, int orden)
	{
		string text = fecha.Year.ToString();
		if (!volumen | (volumen & dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
		{
			text = "";
		}
		string cmdText = default;
		if (Operators.CompareString(ncorrel, "diario", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(fecha.Day) + " AND mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND diario= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "mensual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND mensual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "anual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE aa=" + Conversions.ToString(fecha.Year) + " AND anual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "unico", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(fecha.Day) + " AND mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND gdiario= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "gmensual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND gmensual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "ganual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE aa=" + Conversions.ToString(fecha.Year) + " AND ganual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "gunico", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE gunico= " + Conversions.ToString(orden);
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int OrdenDe(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT orden FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["orden"].ToString());
				return result;
			}
		}
		return result;
	}

	public string ExamenDe(string tabla, int unico, int linea)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT examen FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["examen"].ToString();
				return result;
			}
		}
		return result;
	}

	public string ExamenDe(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT asociado1 FROM examenesdefL WHERE nombre= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["asociado1"].ToString();
			}
			return string.Empty;
		}
	}

	public string AsociadoDe(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE asociado1= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string CedulaDe(int idpac)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cedula FROM pacientesL WHERE id= " + Conversions.ToString(idpac), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["cedula"].ToString();
			}
			return string.Empty;
		}
	}

	public string NombreDe(int idpac)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM pacientesL WHERE id= " + Conversions.ToString(idpac), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return string.Empty;
		}
	}

	public bool ExistePacienteExamen(string tabla, int unico, string examen)
	{
		string cmdText = "SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND examen= '" + examen + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string SgteLinea(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " ORDER BY linea DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["linea"]) + 1).ToString();
			}
			return "1";
		}
	}

	public int CantidadDeExamenes(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT Count(linea) AS cantidad FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND muestra<> '1' AND estado<> 'Eliminado'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["cantidad"]);
			}
			return 0;
		}
	}

	public bool ReferenciaVerificada(string sexo, int dias, string rangor, string periodor, string sexor)
	{
		if (Operators.CompareString(periodor, "", TextCompare: false) == 0)
		{
			if ((Operators.CompareString(sexor, "", TextCompare: false) == 0) | (Operators.CompareString(sexor, sexo, TextCompare: false) == 0))
			{
				return true;
			}
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int length = rangor.Length;
		int num5 = 1;
		checked
		{
			while (true)
			{
				int num6 = num5;
				int num7 = length;
				if (num6 > num7)
				{
					break;
				}
				if ((Operators.CompareString(Strings.Mid(rangor, num5, 1), "-", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(rangor, num5, 1), "/", TextCompare: false) == 0))
				{
					num3 = Conversions.ToInteger(Strings.Left(rangor, num5 - 1).Trim());
					num4 = Conversions.ToInteger(Strings.Right(rangor, rangor.Length - num5).Trim());
					break;
				}
				num5++;
			}
			int num8 = 0;
			if (Operators.CompareString(periodor, "Días", TextCompare: false) == 0)
			{
				num8 = 1;
			}
			if (Operators.CompareString(periodor, "Semanas", TextCompare: false) == 0)
			{
				num8 = 7;
			}
			if (Operators.CompareString(periodor, "Meses", TextCompare: false) == 0)
			{
				num8 = 31;
			}
			if (Operators.CompareString(periodor, "Años", TextCompare: false) == 0)
			{
				num8 = 365;
			}
			num = num3 * num8;
			num2 = num4 * num8 - 1;
			if ((dias >= num) & (dias <= num2))
			{
				if ((Operators.CompareString(sexor, "", TextCompare: false) == 0) | (Operators.CompareString(sexor, sexo, TextCompare: false) == 0))
				{
					return true;
				}
				return false;
			}
			bool result = default;
			return result;
		}
	}

	public string LineaFormateada(string resultado, int max)
	{
		string text = "";
		string str = "                                                                                                                                                                                                                                                          ";
		if (resultado.Length < max)
		{
			return resultado;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		int length = resultado.Length;
		int num4 = 1;
		checked
		{
			while (true)
			{
				int num5 = num4;
				int num6 = length;
				if (num5 > num6)
				{
					break;
				}
				string left = Strings.Mid(resultado, num4, 1);
				num++;
				if ((Operators.CompareString(left, " ", TextCompare: false) == 0) | (Operators.CompareString(left, ".", TextCompare: false) == 0) | (Operators.CompareString(left, ",", TextCompare: false) == 0) | (Operators.CompareString(left, "\r", TextCompare: false) == 0))
				{
					num2 = num4;
				}
				if (num4 == resultado.Length)
				{
					text += Strings.Mid(resultado, num3, resultado.Length - num3 + 1);
				}
				if ((num == max) | (Operators.CompareString(left, "\r", TextCompare: false) == 0))
				{
					string text2 = ((num3 != 1) ? Strings.Mid(resultado, num3, num2 - num3 + 1) : Strings.Mid(resultado, 1, num2));
					text = text + text2 + Strings.Left(str, max - text2.Length);
					num4 = num2;
					num = 0;
					num3 = num2 + 1;
				}
				num4++;
			}
			return text;
		}
	}

	public string SinPuntos(string dato)
	{
		string text = "";
		int length = dato.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(dato, num, 1), ".", TextCompare: false) != 0)
			{
				text += Strings.Mid(dato, num, 1);
			}
			num = checked(num + 1);
		}
		return text;
	}

	private void Button26_Click(object sender, EventArgs e)
	{
		Button26.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string[] array = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					try
					{
						string text = "";
						if (RBV.Checked)
						{
							text = " WHERE estado= 'Validado'";
						}
						if (RBN.Checked)
						{
							text = " WHERE estado<> 'Validado'";
						}
						string text2 = "";
						if (RBE.Checked)
						{
							text2 = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (" AND examen= '" + TBCodExa.Text + "'") : (" WHERE examen= '" + TBCodExa.Text + "'"));
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + num4 + num9.ToString("00") + text + text2, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									bool flag = false;
									bool flag2 = false;
									bool flag3 = false;
									int num11 = 0;
									int num12 = Conversions.ToInteger(oleDbDataReader["lineas"]);
									int num13 = 1;
									while (true)
									{
										int num14 = num13;
										num6 = num12;
										if (num14 > num6)
										{
											break;
										}
										if (oleDbDataReader[num13 + 16].ToString().Contains("<<") | oleDbDataReader[num13 + 16].ToString().Contains(">>"))
										{
											flag3 = true;
										}
										if (oleDbDataReader[num13 + 16].ToString().Contains("<-") | oleDbDataReader[num13 + 16].ToString().Contains("->"))
										{
											flag2 = true;
										}
										if (oleDbDataReader[num13 + 16].ToString().Contains("<") | oleDbDataReader[num13 + 16].ToString().Contains(">"))
										{
											flag = true;
										}
										num13++;
									}
									if (flag3)
									{
										num11 = 3;
									}
									else if (flag2)
									{
										num11 = 2;
									}
									else if (flag)
									{
										num11 = 1;
									}
									array = (string[])Utils.CopyArray(array, new string[num + 1]);
									array[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET alterado= " + Conversions.ToString(num11) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
									num++;
								}
							}
						}
						if (num > 0)
						{
							OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
							oleDbConnection3.Open();
							int num15 = num - 1;
							int num16 = 0;
							while (true)
							{
								int num17 = num16;
								num6 = num15;
								if (num17 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand2 = new OleDbCommand(array[num16], oleDbConnection3);
								oleDbCommand2.ExecuteNonQuery();
								num16++;
							}
							oleDbConnection3.Close();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(ex2.Message, "error al resolver críticos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						ProjectData.ClearProjectError();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button26.Enabled = true;
		}
	}

	private void Button27_Click(object sender, EventArgs e)
	{
		Button27.Enabled = false;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num = Conversions.ToInteger(TBAi.Text);
		int num2 = Conversions.ToInteger(TBAt.Text);
		int num3 = num;
		checked
		{
			string[] array = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				int num6 = Conversions.ToInteger(TBMi.Text);
				int num7 = Conversions.ToInteger(TBMt.Text);
				int num8 = num6;
				while (true)
				{
					int num9 = num8;
					num5 = num7;
					if (num9 > num5)
					{
						break;
					}
					int num10 = 0;
					string text = " WHERE orden= 0";
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "Button37", TextCompare: false))
					{
						text = "";
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT unico FROM ordenesL" + num3 + num8.ToString("00") + text, oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + oleDbDataReader["unico"].ToString(), oleDbConnection3);
								using (oleDbConnection3)
								{
									oleDbConnection3.Open();
									OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
									if (oleDbDataReader2.HasRows)
									{
										oleDbDataReader2.Read();
										array = (string[])Utils.CopyArray(array, new string[num10 + 1]);
										switch (ncorrel)
										{
										case "diario":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["diario"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "gdiario":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gdiario"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "semanal":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["semanal"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "gsemanal":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gsemanal"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "mensual":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["mensual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "gmensual":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gmensual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "anual":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["anual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "ganual":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ganual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "unico":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["interno"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										case "gunico":
											array[num10] = "UPDATE ordenesL" + num3 + num8.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gunico"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
											break;
										}
										num10++;
									}
								}
							}
						}
					}
					if (num10 > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num11 = num10 - 1;
						int num12 = 0;
						while (true)
						{
							int num13 = num12;
							num5 = num11;
							if (num13 > num5)
							{
								break;
							}
							OleDbCommand oleDbCommand3 = new OleDbCommand(array[num12], oleDbConnection4);
							oleDbCommand3.ExecuteNonQuery();
							num12++;
						}
						oleDbConnection4.Close();
					}
					num8++;
				}
				num3++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button27.Enabled = true;
		}
	}

	private void Button28_Click(object sender, EventArgs e)
	{
		Button28.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					try
					{
						string text = "";
						if (RBV.Checked)
						{
							text = " WHERE estado= 'Validado'";
						}
						if (RBN.Checked)
						{
							text = " WHERE estado<> 'Validado'";
						}
						string text2 = "";
						if (RBE.Checked)
						{
							text2 = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (" AND examen= '" + TBCodExa.Text + "'") : (" WHERE examen= '" + TBCodExa.Text + "'"));
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + num4 + num9.ToString("00") + text + text2, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									string text3 = "";
									int num11 = Conversions.ToInteger(oleDbDataReader["lineas"]);
									int num12 = 1;
									while (true)
									{
										int num13 = num12;
										num6 = num11;
										if (num13 > num6)
										{
											break;
										}
										string[] array = oleDbDataReader[num12 + 16].ToString().Split('|');
										if (Versioned.IsNumeric(array[3]))
										{
											if ((((Versioned.IsNumeric(array[13]) && Conversion.Val(array[3]) < Conversion.Val(array[13])) ? 1 : 0) | ((Versioned.IsNumeric(array[14]) && Conversion.Val(array[3]) > Conversion.Val(array[14])) ? 1 : 0)) != 0)
											{
												if ((Versioned.IsNumeric(array[13]) && Conversion.Val(array[3]) < Conversion.Val(array[13])) ? true : false)
												{
													array[9] = "<<";
												}
												if ((Versioned.IsNumeric(array[14]) && Conversion.Val(array[3]) > Conversion.Val(array[14])) ? true : false)
												{
													array[9] = ">>";
												}
											}
											else if ((((Versioned.IsNumeric(array[11]) && Conversion.Val(array[3]) < Conversion.Val(array[11])) ? 1 : 0) | ((Versioned.IsNumeric(array[12]) && Conversion.Val(array[3]) > Conversion.Val(array[12])) ? 1 : 0)) != 0)
											{
												if ((Versioned.IsNumeric(array[11]) && Conversion.Val(array[3]) < Conversion.Val(array[11])) ? true : false)
												{
													array[9] = "<-";
												}
												if ((Versioned.IsNumeric(array[12]) && Conversion.Val(array[3]) > Conversion.Val(array[12])) ? true : false)
												{
													array[9] = "->";
												}
											}
											else
											{
												array[9] = " ";
												if ((((Versioned.IsNumeric(array[7]) && Conversion.Val(array[3]) < Conversion.Val(array[7])) ? 1 : 0) | ((Versioned.IsNumeric(array[8]) && Conversion.Val(array[3]) > Conversion.Val(array[8])) ? 1 : 0)) != 0)
												{
													if ((Versioned.IsNumeric(array[7]) && Conversion.Val(array[3]) < Conversion.Val(array[7])) ? true : false)
													{
														array[9] = "<";
													}
													if ((Versioned.IsNumeric(array[8]) && Conversion.Val(array[3]) > Conversion.Val(array[8])) ? true : false)
													{
														array[9] = ">";
													}
												}
											}
										}
										else
										{
											array[9] = " ";
										}
										string text4 = array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|" + array[12] + "|" + array[13] + "|" + array[14];
										text3 = text3 + "resultado" + num12 + "= '" + text4 + "', ";
										num12++;
									}
									if (Operators.CompareString(text3, "", TextCompare: false) != 0)
									{
										text3 = Strings.Left(text3, text3.Length - 2);
										array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
										array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text3 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
										num++;
									}
								}
							}
						}
						if (num > 0)
						{
							OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
							oleDbConnection3.Open();
							int num14 = num - 1;
							int num15 = 0;
							while (true)
							{
								int num16 = num15;
								num6 = num14;
								if (num16 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand2 = new OleDbCommand(array2[num15], oleDbConnection3);
								oleDbCommand2.ExecuteNonQuery();
								num15++;
							}
							oleDbConnection3.Close();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(ex2.Message, "error al actualizar críticos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						ProjectData.ClearProjectError();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button28.Enabled = true;
		}
	}

	private void Button29_Click(object sender, EventArgs e)
	{
		Button29.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					try
					{
						string text = "";
						if (RBV.Checked)
						{
							text = " WHERE estado= 'Validado'";
						}
						if (RBN.Checked)
						{
							text = " WHERE estado<> 'Validado'";
						}
						string text2 = "";
						if (RBE.Checked)
						{
							text2 = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (" AND examen= '" + TBCodExa.Text + "'") : (" WHERE examen= '" + TBCodExa.Text + "'"));
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + num4 + num9.ToString("00") + text + text2, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									string text3 = "";
									string text4 = oleDbDataReader["examen"].ToString();
									int num11 = Conversions.ToInteger(oleDbDataReader["lineas"]);
									int num12 = 1;
									while (true)
									{
										int num13 = num12;
										num6 = num11;
										if (num13 > num6)
										{
											break;
										}
										string text5 = "";
										string text6 = "";
										string text7 = oleDbDataReader[num12 + 16].ToString();
										string[] array = text7.Split('|');
										string text8 = array[2].Trim();
										OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT pertenencia FROM examenesdetL WHERE codigo= '" + text4 + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND texto1= '" + text8 + "'", oleDbConnection3);
										using (oleDbConnection3)
										{
											oleDbConnection3.Open();
											OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
											if (oleDbDataReader2.HasRows)
											{
												oleDbDataReader2.Read();
												OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT texto2, texto3 FROM examenesdetL WHERE codigo= '" + text4 + "' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["pertenencia"])) + " AND tipo= 'Valor de Referencia'", oleDbConnection4);
												using (oleDbConnection4)
												{
													oleDbConnection4.Open();
													OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
													if (oleDbDataReader3.HasRows)
													{
														oleDbDataReader3.Read();
														text5 = oleDbDataReader3["texto2"].ToString();
														text6 = oleDbDataReader3["texto3"].ToString();
													}
												}
											}
										}
										text3 = ((Information.UBound(array) >= 14) ? (text3 + "resultado" + num12 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|" + array[12] + "|" + text5 + "|" + text6 + "', ") : (text3 + "resultado" + num12 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|||" + text5 + "|" + text6 + "', "));
										num12++;
									}
									if (Operators.CompareString(text3, "", TextCompare: false) != 0)
									{
										text3 = Strings.Left(text3, text3.Length - 2);
										array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
										array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text3 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
										num++;
									}
								}
							}
						}
						if (num > 0)
						{
							OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
							oleDbConnection5.Open();
							int num14 = num - 1;
							int num15 = 0;
							while (true)
							{
								int num16 = num15;
								num6 = num14;
								if (num16 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand4 = new OleDbCommand(array2[num15], oleDbConnection5);
								oleDbCommand4.ExecuteNonQuery();
								num15++;
							}
							oleDbConnection5.Close();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(ex2.Message, "error al actualizar críticos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						ProjectData.ClearProjectError();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button29.Enabled = true;
		}
	}

	private void Button30_Click(object sender, EventArgs e)
	{
		Button30.Enabled = false;
		checked
		{
			int num = Conversions.ToInteger(DateAndTime.Now.Year - 2000 + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb2);
			string cmdText = "SELECT * FROM citacionesL WHERE orden= 0 AND fatencion>= " + Conversions.ToString(num) + " ORDER BY citacion";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					int num3 = default;
					while (oleDbDataReader.Read())
					{
						int num2 = Conversions.ToInteger(oleDbDataReader["citacion"]);
						if (ExisteCitacion(num2, servidorweb))
						{
							continue;
						}
						string text = oleDbDataReader["cedula"].ToString();
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb2);
						string cmdText2 = "SELECT * FROM pacientesL WHERE cedula= '" + text + "'";
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								num3 = Conversions.ToInteger(oleDbDataReader2["id"]);
								if (!ExistePaciente(num3, servidorweb))
								{
									OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb);
									string text2 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
									string text3 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, getario, alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
									text3 = text3 + "VALUES (" + Conversions.ToString(num3) + ", '" + text + "', '" + oleDbDataReader2["nombre"].ToString() + "', '" + oleDbDataReader2["sexo"].ToString() + "', '" + oleDbDataReader2["fnacimiento"].ToString() + "', '" + oleDbDataReader2["edad"].ToString() + "', '', '', ";
									text3 = text3 + "'" + oleDbDataReader2["elemento11"].ToString() + "', '" + oleDbDataReader2["elemento12"].ToString() + "', '" + oleDbDataReader2["elemento13"].ToString() + "', '" + oleDbDataReader2["elemento14"].ToString() + "', '" + oleDbDataReader2["elemento15"].ToString() + "', '" + text2 + "')";
									OleDbCommand oleDbCommand3 = new OleDbCommand(text3, oleDbConnection3);
									oleDbConnection3.Open();
									object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
									oleDbConnection3.Close();
								}
							}
						}
						int num4 = Conversions.ToInteger(oleDbDataReader["examenes"]);
						int num5 = SiguienteCorrelativo("unico");
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorweb);
						string text4 = "INSERT INTO citacionesL (idpaciente, unico, citacion, fcitacion, fatencion, frecepcion, hcitacion, hatencion, hrecepcion, orden, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, obs, lineas, estado";
						string text5 = "VALUES (" + Conversions.ToString(num3) + ", " + Conversions.ToString(num5) + ", " + Conversions.ToString(num2) + ", " + Conversions.ToString(Conversions.ToInteger("20" + oleDbDataReader["fcitacion"].ToString())) + ", " + Conversions.ToString(Conversions.ToInteger("20" + oleDbDataReader["fatencion"].ToString())) + ", 0, '', '08:00', '', 0, '";
						text5 = text5 + oleDbDataReader["procedencia"].ToString() + "', '" + CodigoDe(5, oleDbDataReader["elemento5"].ToString()) + "', '" + CodigoDe(6, oleDbDataReader["elemento6"].ToString()) + "', '" + CodigoDe(7, oleDbDataReader["elemento7"].ToString()) + "', '" + CodigoDe(8, oleDbDataReader["elemento8"].ToString()) + "', '" + CodigoDe(9, oleDbDataReader["elemento9"].ToString()) + "', '" + CodigoDe(10, oleDbDataReader["elemento10"].ToString()) + "', '" + CodigoDe(16, oleDbDataReader["elemento16"].ToString()) + "', '" + oleDbDataReader["obs"].ToString() + "', " + Conversions.ToString(num4) + ", 'Citado";
						int num6 = num4;
						int num7 = 1;
						while (true)
						{
							int num8 = num7;
							int num9 = num6;
							if (num8 > num9)
							{
								break;
							}
							text4 = text4 + ", examen" + num7;
							text5 = text5 + "', '" + oleDbDataReader[num7 + 16 - 1].ToString();
							num7++;
						}
						text4 += ") ";
						text5 += "')";
						OleDbCommand oleDbCommand4 = new OleDbCommand(text4 + text5, oleDbConnection4);
						oleDbConnection4.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						oleDbConnection4.Close();
					}
				}
			}
			Button30.Enabled = true;
		}
	}

	private void Button34_Click(object sender, EventArgs e)
	{
		Button34.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string sexo = default;
			int dias = default;
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					try
					{
						int num11 = 0;
						string text = num4 + num9.ToString("00");
						string text2 = "";
						if (RBV.Checked)
						{
							text2 = " WHERE estado= 'Validado'";
						}
						if (RBN.Checked)
						{
							text2 = " WHERE estado<> 'Validado'";
						}
						string text3 = "";
						if (RBE.Checked)
						{
							text3 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? (" AND examen= '" + TBCodExa.Text + "'") : (" WHERE examen= '" + TBCodExa.Text + "'"));
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + text + text2 + text3, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									int num12 = Conversions.ToInteger(oleDbDataReader["unico"].ToString());
									if (num12 != num11)
									{
										int codigo = PacienteDe(text, num12);
										sexo = SexoDe(codigo);
										string fnac = FNacDe(codigo);
										string edad = EdadDe(codigo);
										dias = Class4.DiasCumplidos(fnac, edad);
										num11 = num12;
									}
									string text4 = oleDbDataReader["examen"].ToString();
									string text5 = "";
									int num13 = Conversions.ToInteger(oleDbDataReader["lineas"]);
									int num14 = 1;
									while (true)
									{
										int num15 = num14;
										num6 = num13;
										if (num15 > num6)
										{
											break;
										}
										string text6 = "";
										string text7 = "";
										string text8 = "";
										string text9 = "";
										string text10 = "";
										string text11 = "";
										string text12 = "";
										string[] array = oleDbDataReader[num14 + 16].ToString().Split('|');
										OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT pertenencia FROM examenesdetL WHERE codigo= '" + text4 + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND texto1= '" + array[2].Trim() + "'", oleDbConnection3);
										using (oleDbConnection3)
										{
											oleDbConnection3.Open();
											OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
											if (oleDbDataReader2.HasRows)
											{
												oleDbDataReader2.Read();
												OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text4 + "' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["pertenencia"])) + " AND tipo= 'Valor de Referencia' ORDER BY linea", oleDbConnection4);
												using (oleDbConnection4)
												{
													oleDbConnection4.Open();
													OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
													if (oleDbDataReader3.HasRows)
													{
														while (oleDbDataReader3.Read())
														{
															string rangor = oleDbDataReader3["txt1"].ToString();
															string periodor = oleDbDataReader3["txt2"].ToString();
															string sexor = oleDbDataReader3["txt3"].ToString();
															string text13 = oleDbDataReader3["texto2"].ToString();
															string text14 = oleDbDataReader3["texto3"].ToString();
															if (ReferenciaVerificada(sexo, dias, rangor, periodor, sexor))
															{
																text6 = oleDbDataReader3["txt4"].ToString();
																text7 = oleDbDataReader3["num1"].ToString();
																text8 = oleDbDataReader3["num2"].ToString();
																text9 = oleDbDataReader3["num5"].ToString();
																text10 = oleDbDataReader3["num6"].ToString();
																text11 = ((!((Operators.CompareString(text13, "", TextCompare: false) == 0) | (Operators.CompareString(text13, "?", TextCompare: false) == 0))) ? text13 : oleDbDataReader3["num3"].ToString());
																text12 = ((!((Operators.CompareString(text14, "", TextCompare: false) == 0) | (Operators.CompareString(text14, "?", TextCompare: false) == 0))) ? text14 : oleDbDataReader3["num4"].ToString());
																break;
															}
														}
													}
												}
											}
										}
										text5 = text5 + "resultado" + num14 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + text6 + "|" + array[6] + "|" + text7 + "|" + text8 + "| |" + array[10] + "|" + text9 + "|" + text10 + "|" + text11 + "|" + text12 + "', ";
										num14++;
									}
									if (Operators.CompareString(text5, "", TextCompare: false) != 0)
									{
										text5 = Strings.Left(text5, text5.Length - 2);
										array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
										array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text5 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
										num++;
									}
								}
							}
						}
						if (num > 0)
						{
							OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
							oleDbConnection5.Open();
							int num16 = num - 1;
							int num17 = 0;
							while (true)
							{
								int num18 = num17;
								num6 = num16;
								if (num18 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand4 = new OleDbCommand(array2[num17], oleDbConnection5);
								oleDbCommand4.ExecuteNonQuery();
								num17++;
							}
							oleDbConnection5.Close();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(ex2.Message, "error al actualizar críticos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						ProjectData.ClearProjectError();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button34.Enabled = true;
		}
	}

	private void Button31_Click(object sender, EventArgs e)
	{
		Button31.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			int paciente = default;
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					try
					{
						int num11 = 0;
						string text = num4 + num9.ToString("00");
						string text2 = "";
						if (RBV.Checked)
						{
							text2 = " WHERE estado= 'Validado'";
						}
						if (RBN.Checked)
						{
							text2 = " WHERE estado<> 'Validado'";
						}
						string text3 = "";
						if (RBE.Checked)
						{
							text3 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? (" AND examen= '" + TBCodExa.Text + "'") : (" WHERE examen= '" + TBCodExa.Text + "'"));
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + text + text2 + text3, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									string text4 = "";
									int num12 = Conversions.ToInteger(oleDbDataReader["unico"]);
									if (num12 != num11)
									{
										paciente = PacienteDe(text, num12);
										num11 = num12;
									}
									string examen = oleDbDataReader["examen"].ToString();
									int num13 = Conversions.ToInteger(oleDbDataReader["lineas"]);
									int num14 = 1;
									while (true)
									{
										int num15 = num14;
										num6 = num13;
										if (num15 > num6)
										{
											break;
										}
										string text5 = oleDbDataReader[num14 + 16].ToString();
										string[] array = text5.Split('|');
										string parametro = array[2].Trim();
										string text6 = ResultadoAnteriorDe(paciente, num12, examen, parametro, "");
										text4 = ((Information.UBound(array) >= 14) ? (text4 + "resultado" + num14 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + text6 + "|" + array[11] + "|" + array[12] + "|" + array[13] + "|" + array[14] + "', ") : (text4 + "resultado" + num14 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + text6 + "', "));
										num14++;
									}
									if (Operators.CompareString(text4, "", TextCompare: false) != 0)
									{
										text4 = Strings.Left(text4, text4.Length - 2);
										array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
										array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text4 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
										num++;
									}
								}
							}
						}
						if (num > 0)
						{
							OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
							oleDbConnection3.Open();
							int num16 = num - 1;
							int num17 = 0;
							while (true)
							{
								int num18 = num17;
								num6 = num16;
								if (num18 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand2 = new OleDbCommand(array2[num17], oleDbConnection3);
								oleDbCommand2.ExecuteNonQuery();
								num17++;
							}
							oleDbConnection3.Close();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(ex2.Message, "error al actualizar resultados anteriores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						ProjectData.ClearProjectError();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button31.Enabled = true;
		}
	}

	private void Button35_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE examenesdetL SET num3='', num4='' WHERE num3='0' AND num4='0'", oleDbConnection);
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Interaction.MsgBox("ok");
	}

	public int PacienteDe(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT idpaciente FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["idpaciente"]);
			}
			return 0;
		}
	}

	public string FNacDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT fnacimiento FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["fnacimiento"].ToString();
			}
			return string.Empty;
		}
	}

	public string EdadDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT edad FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["edad"].ToString();
			}
			return string.Empty;
		}
	}

	public string SexoDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT sexo FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["sexo"].ToString();
			}
			return string.Empty;
		}
	}

	public string ResultadoAnteriorDe(int paciente, int interno, string examen, string parametro, string tipo)
	{
		checked
		{
			string result = default;
			try
			{
				int num = FechaAbsDe(interno);
				string text = "1|" + tipo + "|" + parametro;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(paciente) + " AND unico<> " + Conversions.ToString(interno) + " AND fabsoluta< " + Conversions.ToString(num) + " ORDER BY fabsoluta DESC", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							string text2 = oleDbDataReader["tabla"].ToString();
							int num2 = Conversions.ToInteger(oleDbDataReader["unico"]);
							string text3 = "          [" + Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString() + "]";
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE (examen= '" + examen + "' OR examen= '" + parametro.Trim() + "') AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado<> 'Eliminado'", oleDbConnection);
							using (oleDbConnection2)
							{
								oleDbConnection2.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
								if (!oleDbDataReader2.HasRows)
								{
									continue;
								}
								oleDbDataReader2.Read();
								int num3 = 1;
								while (true)
								{
									string text4 = oleDbDataReader2[num3 + 16].ToString();
									if ((Operators.CompareString(Strings.Mid(text4, 1, 1), "1", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(text4, 5, 15).Trim(), parametro, TextCompare: false) == 0))
									{
										int i;
										for (i = 21; (Operators.CompareString(Strings.Mid(text4, i, 1), "|", TextCompare: false) != 0) & (i < text4.Length); i++)
										{
										}
										result = ((i <= 21) ? string.Empty : (Strings.Mid(Strings.Mid(text4, 21, i - 21), 1, 28) + text3));
										break;
									}
									num3++;
									int num4 = num3;
									int num5 = 50;
									if (num4 <= num5)
									{
										continue;
									}
									goto end_IL_0218;
								}
								break;
								end_IL_0218:;
							}
						}
					}
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = string.Empty;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public int FechaAbsDe(int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT fabsoluta FROM ordenesL WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["fabsoluta"]);
			}
			return 0;
		}
	}

	private void Button36_Click(object sender, EventArgs e)
	{
		Button36.Enabled = false;
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM citacionesL ORDER BY citacion", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text = text + oleDbDataReader["unico"].ToString() + ";" + oleDbDataReader["idpaciente"].ToString() + ";" + oleDbDataReader["cuenta"].ToString() + ";" + oleDbDataReader["citacion"].ToString() + ";" + oleDbDataReader["fcitacion"].ToString() + ";" + oleDbDataReader["fatencion"].ToString() + ";";
					text = text + oleDbDataReader["frecepcion"].ToString() + ";" + oleDbDataReader["hcitacion"].ToString() + ";" + oleDbDataReader["hatencion"].ToString() + ";" + oleDbDataReader["hrecepcion"].ToString() + ";" + oleDbDataReader["orden"].ToString() + ";";
					text = text + oleDbDataReader["elemento1"].ToString() + ";" + oleDbDataReader["elemento5"].ToString() + ";" + oleDbDataReader["elemento6"].ToString() + ";" + oleDbDataReader["elemento7"].ToString() + ";" + oleDbDataReader["elemento8"].ToString() + ";" + oleDbDataReader["elemento9"].ToString() + ";" + oleDbDataReader["elemento10"].ToString() + ";" + oleDbDataReader["elemento16"].ToString() + ";" + oleDbDataReader["obs"].ToString() + ";" + oleDbDataReader["urgente"].ToString() + ";" + oleDbDataReader["lineas"].ToString() + ";" + oleDbDataReader["estado"].ToString() + ";";
					text = text + oleDbDataReader["examen1"].ToString() + ";" + oleDbDataReader["examen2"].ToString() + ";" + oleDbDataReader["examen3"].ToString() + ";" + oleDbDataReader["examen4"].ToString() + ";" + oleDbDataReader["examen5"].ToString() + ";" + oleDbDataReader["examen6"].ToString() + ";" + oleDbDataReader["examen7"].ToString() + ";" + oleDbDataReader["examen8"].ToString() + ";" + oleDbDataReader["examen9"].ToString() + ";" + oleDbDataReader["examen10"].ToString() + ";";
					text = text + oleDbDataReader["examen11"].ToString() + ";" + oleDbDataReader["examen12"].ToString() + ";" + oleDbDataReader["examen13"].ToString() + ";" + oleDbDataReader["examen14"].ToString() + ";" + oleDbDataReader["examen15"].ToString() + ";" + oleDbDataReader["examen16"].ToString() + ";" + oleDbDataReader["examen17"].ToString() + ";" + oleDbDataReader["examen18"].ToString() + ";" + oleDbDataReader["examen19"].ToString() + ";" + oleDbDataReader["examen10"].ToString() + ";";
					text = text + oleDbDataReader["examen21"].ToString() + ";" + oleDbDataReader["examen22"].ToString() + ";" + oleDbDataReader["examen23"].ToString() + ";" + oleDbDataReader["examen24"].ToString() + ";" + oleDbDataReader["examen25"].ToString() + ";" + oleDbDataReader["examen26"].ToString() + ";" + oleDbDataReader["examen27"].ToString() + ";" + oleDbDataReader["examen28"].ToString() + ";" + oleDbDataReader["examen29"].ToString() + ";" + oleDbDataReader["examen20"].ToString() + ";";
					text = text + oleDbDataReader["examen31"].ToString() + ";" + oleDbDataReader["examen32"].ToString() + ";" + oleDbDataReader["examen33"].ToString() + ";" + oleDbDataReader["examen34"].ToString() + ";" + oleDbDataReader["examen35"].ToString() + ";" + oleDbDataReader["examen36"].ToString() + ";" + oleDbDataReader["examen37"].ToString() + ";" + oleDbDataReader["examen38"].ToString() + ";" + oleDbDataReader["examen39"].ToString() + ";" + oleDbDataReader["examen40"].ToString() + ";";
					text = text + oleDbDataReader["examen41"].ToString() + ";" + oleDbDataReader["examen42"].ToString() + ";" + oleDbDataReader["examen43"].ToString() + ";" + oleDbDataReader["examen44"].ToString() + ";" + oleDbDataReader["examen45"].ToString() + ";" + oleDbDataReader["examen46"].ToString() + ";" + oleDbDataReader["examen47"].ToString() + ";" + oleDbDataReader["examen48"].ToString() + ";" + oleDbDataReader["examen49"].ToString() + ";" + oleDbDataReader["examen50"].ToString();
					text += "\\";
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			string text2 = "c:\\nobel1.0";
			string text3 = "citaciones.txt";
			StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text3);
			streamWriter.WriteLine(text);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
		}
		Button36.Enabled = true;
	}

	private void Button38_Click(object sender, EventArgs e)
	{
		Button38.Enabled = false;
		string text = "c:\\nobel1.0";
		string text2 = "citaciones.txt";
		StreamReader streamReader = new StreamReader(text + "\\" + text2);
		string text3 = streamReader.ReadToEnd();
		string[] array = text3.Split('\\');
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			int num = Information.UBound(array) - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string[] array2 = array[num2].Split(';');
				string text4 = "INSERT INTO citacionesL (unico, idpaciente, cuenta, citacion, fcitacion, fatencion, frecepcion, hcitacion, hatencion, hrecepcion, orden, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, obs, urgente, lineas, estado, ";
				text4 += "examen1, examen2, examen3, examen4, examen5, examen6, examen7, examen8, examen9, examen10, ";
				text4 += "examen11, examen12, examen13, examen14, examen15, examen16, examen17, examen18, examen19, examen20, ";
				text4 += "examen21, examen22, examen23, examen24, examen25, examen26, examen27, examen28, examen29, examen30, ";
				text4 += "examen31, examen32, examen33, examen34, examen35, examen36, examen37, examen38, examen39, examen40, ";
				text4 += "examen41, examen42, examen43, examen44, examen45, examen46, examen47, examen48, examen49, examen50) VALUES (";
				text4 = text4 + array2[0] + ", " + array2[1] + ", '" + array2[2] + "', " + array2[3] + ", '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', '" + array2[7] + "', '" + array2[8] + "', '" + array2[9] + "', " + array2[10] + ", '";
				text4 = text4 + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', '" + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', " + array2[20] + ", " + array2[21] + ", '" + array2[22] + "', '";
				text4 = text4 + array2[23] + "', '" + array2[24] + "', '" + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '";
				text4 = text4 + array2[33] + "', '" + array2[34] + "', '" + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '";
				text4 = text4 + array2[43] + "', '" + array2[44] + "', '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '";
				text4 = text4 + array2[53] + "', '" + array2[54] + "', '" + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '";
				text4 = text4 + array2[63] + "', '" + array2[64] + "', '" + array2[65] + "', '" + array2[66] + "', '" + array2[67] + "', '" + array2[68] + "', '" + array2[69] + "', '" + array2[70] + "', '" + array2[71] + "', '" + array2[72] + "')";
				OleDbCommand oleDbCommand = new OleDbCommand(text4, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num2++;
			}
			oleDbConnection.Close();
			Button38.Enabled = true;
		}
	}

	private void Button39_Click(object sender, EventArgs e)
	{
		Button39.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdetL GROUP BY codigo ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				while (oleDbDataReader.Read())
				{
					string text = oleDbDataReader["codigo"].ToString();
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND elemento= 1", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (!oleDbDataReader2.HasRows)
						{
							string text2 = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, col, ajustex, ajustey, numero4) ";
							text2 = text2 + "VALUES ('" + text + "', 1, 'Literal', 3, 1, 1, 1, 1, 'Texto', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
							OleDbCommand oleDbCommand3 = new OleDbCommand(text2, oleDbConnection2);
							object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						}
					}
				}
				oleDbConnection2.Close();
			}
		}
		Button39.Enabled = true;
	}

	private void Button40_Click(object sender, EventArgs e)
	{
		Button40.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					try
					{
						string text = "";
						if (Operators.CompareString(TBCodExa.Text, "", TextCompare: false) != 0)
						{
							text = " WHERE examen= '" + TBCodExa.Text + "'";
						}
						if (Operators.CompareString(TBCodPer.Text, "", TextCompare: false) != 0)
						{
							text = text + " OR examen= '" + TBCodPer.Text + "'";
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + num4 + num9.ToString("00") + text, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									string left = oleDbDataReader["examen"].ToString();
									if (Operators.CompareString(left, TBCodExa.Text, TextCompare: false) == 0)
									{
										string[] array = oleDbDataReader["resultado1"].ToString().Split('|');
										if (Versioned.IsNumeric(array[3]) && (((Versioned.IsNumeric(TBCMin.Text) && Conversion.Val(array[3]) < Conversion.Val(TBCMin.Text)) ? 1 : 0) | ((Versioned.IsNumeric(TBCMax.Text) && Conversion.Val(array[3]) > Conversion.Val(TBCMax.Text)) ? 1 : 0)) != 0)
										{
											if ((Versioned.IsNumeric(TBCMin.Text) && Conversion.Val(array[3]) < Conversion.Val(TBCMin.Text)) ? true : false)
											{
												array[9] = "<<";
											}
											if ((Versioned.IsNumeric(TBCMax.Text) && Conversion.Val(array[3]) > Conversion.Val(TBCMax.Text)) ? true : false)
											{
												array[9] = ">>";
											}
											string text2;
											if (Information.UBound(array) < 11)
											{
												text2 = "resultado1= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|||" + TBCMin.Text + "|" + TBCMax.Text + "'";
											}
											else
											{
												text2 = ((Information.UBound(array) >= 12) ? ("resultado1= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|" + array[12] + "|" + TBCMin.Text + "|" + TBCMax.Text + "'") : ("resultado1= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "||" + TBCMin.Text + "|" + TBCMax.Text + "'"));
											}
											array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
											array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text2 + ", alterado= 3 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
											num++;
										}
									}
									if (Operators.CompareString(left, TBCodPer.Text, TextCompare: false) != 0)
									{
										continue;
									}
									int num11 = Conversions.ToInteger(TBPos.Text);
									string[] array3 = oleDbDataReader[num11 + 16].ToString().Split('|');
									if (Versioned.IsNumeric(array3[3]) && (((Versioned.IsNumeric(TBCMin.Text) && Conversion.Val(array3[3]) < Conversion.Val(TBCMin.Text)) ? 1 : 0) | ((Versioned.IsNumeric(TBCMax.Text) && Conversion.Val(array3[3]) > Conversion.Val(TBCMax.Text)) ? 1 : 0)) != 0)
									{
										if ((Versioned.IsNumeric(TBCMin.Text) && Conversion.Val(array3[3]) < Conversion.Val(TBCMin.Text)) ? true : false)
										{
											array3[9] = "<<";
										}
										if ((Versioned.IsNumeric(TBCMax.Text) && Conversion.Val(array3[3]) > Conversion.Val(TBCMax.Text)) ? true : false)
										{
											array3[9] = ">>";
										}
										string text3;
										if (Information.UBound(array3) < 11)
										{
											text3 = "resultado" + num11 + "= '" + array3[0] + "|" + array3[1] + "|" + array3[2] + "|" + array3[3] + "|" + array3[4] + "|" + array3[5] + "|" + array3[6] + "|" + array3[7] + "|" + array3[8] + "|" + array3[9] + "|" + array3[10] + "|||" + TBCMin.Text + "|" + TBCMax.Text + "'";
										}
										else
										{
											text3 = ((Information.UBound(array3) >= 12) ? ("resultado" + num11 + "= '" + array3[0] + "|" + array3[1] + "|" + array3[2] + "|" + array3[3] + "|" + array3[4] + "|" + array3[5] + "|" + array3[6] + "|" + array3[7] + "|" + array3[8] + "|" + array3[9] + "|" + array3[10] + "|" + array3[11] + "|" + array3[12] + "|" + TBCMin.Text + "|" + TBCMax.Text + "'") : ("resultado" + num11 + "= '" + array3[0] + "|" + array3[1] + "|" + array3[2] + "|" + array3[3] + "|" + array3[4] + "|" + array3[5] + "|" + array3[6] + "|" + array3[7] + "|" + array3[8] + "|" + array3[9] + "|" + array3[10] + "|" + array3[11] + "||" + TBCMin.Text + "|" + TBCMax.Text + "'"));
										}
										array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
										array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text3 + ", alterado= 3 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
										num++;
									}
								}
							}
						}
						if (num > 0)
						{
							OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
							oleDbConnection3.Open();
							int num12 = num - 1;
							int num13 = 0;
							while (true)
							{
								int num14 = num13;
								num6 = num12;
								if (num14 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand2 = new OleDbCommand(array2[num13], oleDbConnection3);
								oleDbCommand2.ExecuteNonQuery();
								num13++;
							}
							oleDbConnection3.Close();
							num = 0;
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(ex2.Message, "error al actualizar críticos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						ProjectData.ClearProjectError();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button40.Enabled = true;
		}
	}

	private void Button33_Click(object sender, EventArgs e)
	{
		Button33.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					string text = num4 + num9.ToString("00");
					string text2 = "";
					if (RBV.Checked)
					{
						text2 = " WHERE estado= 'Validado'";
					}
					if (RBN.Checked)
					{
						text2 = " WHERE estado<> 'Validado'";
					}
					string text3 = "";
					if (RBE.Checked)
					{
						text3 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? (" AND examen= '" + TBCodExa.Text + "'") : (" WHERE examen= '" + TBCodExa.Text + "'"));
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + text + text2 + text3, oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								int num11 = Conversions.ToInteger(oleDbDataReader["unico"].ToString());
								string text4 = oleDbDataReader["examen"].ToString();
								string text5 = "";
								int num12 = Conversions.ToInteger(oleDbDataReader["lineas"]);
								int num13 = 1;
								while (true)
								{
									int num14 = num13;
									num6 = num12;
									if (num14 > num6)
									{
										break;
									}
									string text6 = "";
									string[] array = oleDbDataReader[num13 + 16].ToString().Split('|');
									OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT pertenencia FROM examenesdetL WHERE codigo= '" + text4 + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND texto1= '" + array[2].Trim() + "'", oleDbConnection4);
									using (oleDbConnection4)
									{
										oleDbConnection4.Open();
										OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
										if (oleDbDataReader2.HasRows)
										{
											oleDbDataReader2.Read();
											OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text4 + "' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["pertenencia"])) + " AND tipo= 'Método'", oleDbConnection5);
											using (oleDbConnection5)
											{
												oleDbConnection5.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
												if (oleDbDataReader3.HasRows)
												{
													oleDbDataReader3.Read();
													text6 = oleDbDataReader3["texto1"].ToString();
												}
											}
										}
									}
									if (Information.UBound(array) == 10)
									{
										text5 = text5 + "resultado" + num13 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + text6 + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "||||', ";
									}
									if (Information.UBound(array) == 11)
									{
										text5 = text5 + "resultado" + num13 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + text6 + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|||', ";
									}
									if (Information.UBound(array) == 12)
									{
										text5 = text5 + "resultado" + num13 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + text6 + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|" + array[12] + "||', ";
									}
									if (Information.UBound(array) == 13)
									{
										text5 = text5 + "resultado" + num13 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + text6 + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|" + array[12] + "|" + array[13] + "|', ";
									}
									if (Information.UBound(array) == 14)
									{
										text5 = text5 + "resultado" + num13 + "= '" + array[0] + "|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + text6 + "|" + array[7] + "|" + array[8] + "|" + array[9] + "|" + array[10] + "|" + array[11] + "|" + array[12] + "|" + array[13] + "|" + array[14] + "', ";
									}
									num13++;
								}
								if (Operators.CompareString(text5, "", TextCompare: false) != 0)
								{
									text5 = Strings.Left(text5, text5.Length - 2);
									array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
									array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text5 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"]));
									OleDbCommand oleDbCommand4 = new OleDbCommand(array2[num], oleDbConnection2);
									oleDbCommand4.ExecuteNonQuery();
									num++;
								}
							}
						}
					}
					oleDbConnection2.Close();
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button33.Enabled = true;
		}
	}

	private void Button32_Click(object sender, EventArgs e)
	{
	}

	private void Button41_Click(object sender, EventArgs e)
	{
		Button41.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					string text = num4 + num9.ToString("00");
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE estado= 'Eliminado'", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
							}
						}
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			Button41.Enabled = true;
		}
	}

	private void Button42_Click(object sender, EventArgs e)
	{
		Button42.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					string text = num4 + num9.ToString("00");
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL" + text + " WHERE accion= 'Impresión de Informe de Resultados'", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								int num11 = Conversions.ToInteger(oleDbDataReader["unico"].ToString());
								int num12 = Conversions.ToInteger(oleDbDataReader["linea"].ToString());
								int num13 = OrdenDe(text, num11);
								string codigo = ExamenDe(text, num11, num12);
								OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE logsL" + text + " SET detalle= 'Orden=" + num13 + " " + Class4.NombreDe("P", codigo, "compacto") + "' WHERE unico= " + Conversions.ToString(num11) + " AND linea= " + Conversions.ToString(num12) + " AND accion= 'Impresión de Informe de Resultados'", oleDbConnection);
								oleDbCommand2.ExecuteNonQuery();
							}
						}
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			Button42.Enabled = true;
		}
	}

	private void Button43_Click(object sender, EventArgs e)
	{
		Button43.Enabled = false;
		int i = 1;
		string filename = "c:\\neolab2.0\\" + TBArchivo.Text;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		if (CHBorrarExs.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = "DELETE FROM examenesdefL";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenesdetL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenescosL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenesgruL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		int num = 0;
		int num2 = 0;
		if (!Versioned.IsNumeric(TBN.Text))
		{
			TBN.Text = "99999";
		}
		checked
		{
			for (; i <= Conversions.ToInteger(TBN.Text); i++)
			{
				string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 3], null, "Value", new object[0], null, null, null));
				if (text == null || !text.Contains("-") || 1 == 0)
				{
					continue;
				}
				string[] array = text.Split('-');
				string text2 = Strings.Mid(array[0].Trim(), 1, 50).Trim();
				string text3 = Strings.Mid(array[1].Trim(), 1, 50).Trim();
				string text4 = CodigoDe(text2);
				string text5 = CodigoDe(text3);
				string text6 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 4], null, "Value", new object[0], null, null, null));
				string text7 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 5], null, "Value", new object[0], null, null, null));
				string text8 = "";
				if (Operators.CompareString(text6, "F", TextCompare: false) == 0)
				{
					text6 = "Fórmula";
					text8 = "@";
				}
				if (Operators.CompareString(text6, "A", TextCompare: false) == 0)
				{
					text6 = (((text7 == null || text7.Length <= 5) && 0 == 0) ? "Numérico" : "Texto");
				}
				string text9 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 6], null, "Value", new object[0], null, null, null));
				if (Operators.CompareString(Strings.Mid(text9, 1, 1), "(", TextCompare: false) == 0)
				{
					text9 = Strings.Mid(text9, 2);
				}
				if ((text9 != null && text9.Length > 1 && Operators.CompareString(Strings.Mid(text9, text9.Length, 1), ")", TextCompare: false) == 0) ? true : false)
				{
					text9 = Strings.Mid(text9, 1, text9.Length - 1);
				}
				string text10 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 8], null, "Value", new object[0], null, null, null));
				string text11 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 9], null, "Value", new object[0], null, null, null));
				string text12 = text10 + " - " + text11;
				if ((Operators.CompareString(text12, " - ", TextCompare: false) == 0) | (Operators.CompareString(text12, "-", TextCompare: false) == 0))
				{
					text12 = "";
				}
				if (Operators.CompareString(text4, "", TextCompare: false) == 0)
				{
					text4 = SgteCodigo("examenesdefL");
					string cmdText = "INSERT INTO examenesdefL (codigo, nombre, letra, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, muestra, habilitado, valorizado, excluido, restringidosel, restringidores, restringidoimp, restringidoest, restringidoweb, desglosable, comunicable, informe, subgrupo, entrega, plazo, rango, aviso, factor, costoadj, parametros, elementos, tipo, prioridad, repetible, externalizable, asociado1, asociado2, controlable, recepcionable, planilla, desvalidable, integral, columnas, replicas, indicaciones, urgente, cupos, estadistica) ";
					cmdText = cmdText + "VALUES ('" + text4 + "', '" + text2 + "', '" + Strings.Mid(text2, 1, 1).ToUpper() + "', '" + Strings.Mid(text2, 1, 5) + "', '" + text2 + "', '" + text4 + "', '0', '', '', '', '', 1, 1, 0, 0, 0, 0, 0, 0, 1, 0, 1, '', 0, '', '', 0, 1, 0, 0, 0, 'P', " + Conversions.ToString(SgtePrioridad()) + ", 0, 0, '" + text4 + "', '" + text2 + "', 0, 0, 0, 0, 0, 1, 1, '', 0, 0, '')";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					num++;
				}
				if (Operators.CompareString(text5, "", TextCompare: false) == 0)
				{
					text5 = SgteCodigo("examenesdefL");
					string cmdText = "INSERT INTO examenesdefL (codigo, nombre, letra, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, muestra, habilitado, valorizado, excluido, restringidosel, restringidores, restringidoimp, restringidoest, restringidoweb, desglosable, comunicable, informe, subgrupo, entrega, plazo, rango, aviso, factor, costoadj, parametros, elementos, tipo, prioridad, repetible, externalizable, asociado1, asociado2, controlable, recepcionable, planilla, desvalidable, integral, columnas, replicas, indicaciones, urgente, cupos, estadistica) ";
					cmdText = cmdText + "VALUES ('" + text5 + "', '" + text3 + "', '" + Strings.Mid(text3, 1, 1).ToUpper() + "', '" + Strings.Mid(text3, 1, 5) + "', '" + text3 + "', '" + text5 + "', '0', '', '', '', '', 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 1, '', 0, '', '', 0, 1, 0, 0, 0, 'P', " + Conversions.ToString(SgtePrioridad()) + ", 0, 0, '" + text5 + "', '" + text3 + "', 0, 0, 0, 0, 0, 1, 1, '', 0, 0, '')";
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection2);
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					num++;
				}
				if (!Existe(text4, text5))
				{
					int num3 = SgteElemento(text4);
					int num4 = SgteFila(text4);
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					string text13 = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, col, ajustex, ajustey, numero4) ";
					string text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3) + ", 'Prestación', 1, " + Conversions.ToString(num4) + ", 101, " + Conversions.ToString(num4 - 1) + ", " + Conversions.ToString(num3) + ", '" + text5 + "', '" + text3 + "', '" + text3 + "', 1, 3, 0, 1, '', '', '', '', '1', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
					OleDbCommand oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 1) + ", 'Resultado', 4, " + Conversions.ToString(num4) + ", 1, 2, " + Conversions.ToString(num3) + ", '" + text6 + "', '" + text8 + "', '', 1, 1, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
					oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 2) + ", 'Unidad', 6, " + Conversions.ToString(num4) + ", 1, 0, " + Conversions.ToString(num3) + ", '" + text9 + "', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
					oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 3) + ", 'Valor de Referencia', 8, " + Conversions.ToString(num4) + ", 1, 0, " + Conversions.ToString(num3) + ", '', '', '', 0, 0, 0, 1, '', '', '', '" + text12 + "', '" + text10 + "', '" + text11 + "', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
					oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 4) + ", 'Método', 9, " + Conversions.ToString(num4) + ", 1, 4, " + Conversions.ToString(num3) + ", '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
					oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 5) + ", 'Res. Anterior', 7, " + Conversions.ToString(num4) + ", 1, 4, " + Conversions.ToString(num3) + ", 'con Fecha arriba', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
					oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					if (num3 < 12)
					{
						text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 6) + ", 'Literal', 1, 1, 1, 1, 0, 'Encabezado', 'Parámetro', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
						oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 7) + ", 'Literal', 4, 1, 1, 1, 0, 'Encabezado', 'Resultado', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
						oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 8) + ", 'Literal', 6, 1, 1, 1, 0, 'Encabezado', 'Unidad', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
						oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 9) + ", 'Literal', 8, 1, 1, 1, 0, 'Encabezado', 'Valor de Referencia', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
						oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 10) + ", 'Literal', 9, 1, 1, 1, 0, 'Encabezado', 'Método', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
						oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						text14 = "VALUES ('" + text4 + "', " + Conversions.ToString(num3 + 11) + ", 'Literal', 7, 1, 1, 1, 0, 'Encabezado', 'Res. Anterior', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
						oleDbCommand4 = new OleDbCommand(text13 + text14, oleDbConnection3);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						text14 = "UPDATE examenesdefL SET parametros= parametros+ 1, elementos= " + Conversions.ToString(num3 + 11) + " WHERE codigo= '" + text4 + "'";
					}
					else
					{
						text14 = "UPDATE examenesdefL SET parametros= parametros+ 1, elementos= " + Conversions.ToString(num3 + 5) + " WHERE codigo= '" + text4 + "'";
					}
					oleDbCommand4 = new OleDbCommand(text14, oleDbConnection3);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbConnection3.Close();
					num2++;
				}
				else if (Operators.CompareString(text12, "", TextCompare: false) == 0)
				{
				}
			}
			oleDbConnection2.Close();
			MessageBox.Show("Registros nuevos de definición= " + num + "\r\nRegistros nuevos de detalle= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Button43.Enabled = true;
		}
	}

	public string CodigoDe(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE asociado2= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string SgteCodigo(string tabla)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT asociado1 FROM examenesdefL ORDER BY asociado1 DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["asociado1"]) + 1).ToString("0000000");
			}
			return "0000001";
		}
	}

	public bool Existe(string codigo1, string codigo2)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdetL WHERE codigo= '" + codigo1 + "' AND tipo= 'Prestación' AND texto1= '" + codigo2 + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool Existe(string codigo1, string codigo2, string referencia)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT pertenencia FROM examenesdetL WHERE codigo= '" + codigo1 + "' AND tipo= 'Prestación' AND texto1= '" + codigo2 + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT txt4 FROM examenesdetL WHERE codigo= '" + codigo1 + "' AND tipo= 'Valor de Referencia' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["pertenencia"])), oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(oleDbDataReader2["txt4"].ToString(), referencia, TextCompare: false) == 0)
							{
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	public int SgteElemento(string codigo1)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT elemento FROM examenesdetL WHERE codigo= '" + codigo1 + "' ORDER BY elemento DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["elemento"]) + 1);
			}
			return 1;
		}
	}

	public int SgteFila(string codigo1)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT posiciony FROM examenesdetL WHERE codigo= '" + codigo1 + "' ORDER BY posiciony DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["posiciony"]) + 1);
			}
			return 3;
		}
	}

	private void Button44_Click(object sender, EventArgs e)
	{
		Button44.Enabled = false;
		int i = 1;
		string filename = "c:\\neolab2.0\\" + TBArchivo.Text;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num = 0;
		if (!Versioned.IsNumeric(TBN.Text))
		{
			TBN.Text = "99999";
		}
		checked
		{
			for (; i <= Conversions.ToInteger(TBN.Text); i++)
			{
				string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 1], null, "Value", new object[0], null, null, null));
				string value = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 1], null, "Value", new object[0], null, null, null));
				string text2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 19], null, "Value", new object[0], null, null, null));
				string txt = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 18], null, "Value", new object[0], null, null, null));
				string text3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 2], null, "Value", new object[0], null, null, null));
				string text4 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 22], null, "Value", new object[0], null, null, null));
				string text5 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 23], null, "Value", new object[0], null, null, null));
				string str = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 14], null, "Value", new object[0], null, null, null));
				string text6 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 15], null, "Value", new object[0], null, null, null));
				string text7 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 16], null, "Value", new object[0], null, null, null));
				string text8 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 17], null, "Value", new object[0], null, null, null));
				string text9 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 20], null, "Value", new object[0], null, null, null));
				string text10 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 7], null, "Value", new object[0], null, null, null));
				if (!Versioned.IsNumeric(text))
				{
					continue;
				}
				int num2 = Conversions.ToInteger(Strings.Mid(text2, 7, 4) + Strings.Mid(text2, 4, 2) + Strings.Mid(text2, 1, 2));
				int num3 = Conversions.ToInteger(Strings.Mid(text2, 1, 2));
				int num4 = Conversions.ToInteger(Strings.Mid(text2, 4, 2));
				int num5 = Conversions.ToInteger(Strings.Mid(text2, 7, 4));
				string text11 = Strings.Mid(text2, 7, 4) + Strings.Mid(text2, 4, 2);
				str = Strings.Mid(str, 1, 2) + "." + Strings.Mid(str, 4, 2) + "." + Strings.Mid(str, 7, 4);
				txt = Class4.RutconFormato(txt);
				int num6 = PacienteDe(txt);
				if (num6 == 0)
				{
					num6 = SgtePaciente();
					string text12 = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year;
					string text13 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, getario, alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, propio, fingreso, iniciales) ";
					text13 = text13 + "VALUES (" + Conversions.ToString(num6) + ", '" + txt + "', '" + text3 + "', '" + text4 + "', '" + str + "', '" + text5 + "', '', '', '', '', '', '', '', '', '" + text12 + "', '')";
					OleDbCommand oleDbCommand = new OleDbCommand(text13, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				}
				string text14 = ProcDe(text7);
				if (Operators.CompareString(text14, "", TextCompare: false) == 0)
				{
					text14 = SgteProc();
					string text13 = "INSERT INTO elementos1L (codigo, nombre, habilitado, selecto, inicial, cupo, formato, formatoweb, bloqueo) VALUES ('" + text14 + "', '" + text7 + "', 1, 0, 0, 0, 0, 0, 0)";
					OleDbCommand oleDbCommand2 = new OleDbCommand(text13, oleDbConnection);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				}
				string text15 = PrevDe(text6);
				if (Operators.CompareString(text15, "", TextCompare: false) == 0)
				{
					text15 = SgtePrev();
					string text13 = "INSERT INTO elementosdetL (numero, codigo, nombre, habilitado, selecto, inicial, cupo, formato, posicion) VALUES (6, '" + text15 + "', '" + text6 + "', 1, 0, 0, 0, 0, 0)";
					OleDbCommand oleDbCommand3 = new OleDbCommand(text13, oleDbConnection);
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				}
				if (!ExisteIngreso(text11, Conversions.ToInteger(value)))
				{
					string text13 = "INSERT INTO ordenesL (interno, unico, diario, semanal, mensual, anual, gunico, gdiario, gsemanal, gmensual, ganual, externo, manual, dd, mm, aa, ss, idpaciente, tabla, fabsoluta) ";
					text13 = text13 + "VALUES (0, " + Conversions.ToString(Conversions.ToInteger(value)) + ", 0, 0, 0, 0, 0, 0, 0, 0, " + Conversions.ToString(Conversions.ToInteger(text)) + ", " + Conversions.ToString(Conversions.ToInteger(text)) + ", 0, " + Conversions.ToString(num3) + ", " + Conversions.ToString(num4) + ", " + Conversions.ToString(num5) + ", 0, " + Conversions.ToString(num6) + ", '" + text11 + "', " + Conversions.ToString(num2) + ")";
					OleDbCommand oleDbCommand4 = new OleDbCommand(text13, oleDbConnection);
					object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					string text16 = "0000" + num2 + "0000" + num2 + "0000";
					text13 = "INSERT INTO ordenesL" + text11 + " (idpaciente, fatencion, fh3d, fecha, orden, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, cuenta, obs, urgente, estado, examenes, transmitidos, validados, indiceweb, lista, eliminacion) ";
					text13 = text13 + "VALUES (" + Conversions.ToString(num6) + ", " + Conversions.ToString(num2) + ", '" + text16 + "', '" + text2 + "', " + Conversions.ToString(Conversions.ToInteger(text)) + ", " + Conversions.ToString(Conversions.ToInteger(value)) + ", '" + text14 + "', '" + text15 + "', '', '', '', '', '', '', '', 'sistema externo', 0, 'Procesada', 0, 0, 0, 0, 0, '')";
					oleDbCommand4 = new OleDbCommand(text13, oleDbConnection);
					objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				}
				string text17 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 3], null, "Value", new object[0], null, null, null));
				if ((text17 != null && text17.Contains("-")) ? true : false)
				{
					string[] array = text17.Split('-');
					string examen = Strings.Mid(array[0].Trim(), 1, 50).Trim();
					string examen2 = Strings.Mid(array[1].Trim(), 1, 50).Trim();
					string text18 = CodigoDe(examen);
					string text19 = CodigoDe(examen2);
					string left = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 4], null, "Value", new object[0], null, null, null));
					string txt2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 5], null, "Value", new object[0], null, null, null));
					txt2 = PuntoDe(txt2);
					if (Operators.CompareString(left, "F", TextCompare: false) == 0)
					{
						txt2 = "@" + txt2;
					}
					if (Operators.CompareString(text10, "N", TextCompare: false) == 0)
					{
						text10 = " ";
					}
					if (Operators.CompareString(text10, "B", TextCompare: false) == 0)
					{
						text10 = "<";
					}
					if (Operators.CompareString(text10, "A", TextCompare: false) == 0)
					{
						text10 = ">";
					}
					string text20 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 6], null, "Value", new object[0], null, null, null));
					if (Operators.CompareString(Strings.Mid(text20, 1, 1), "(", TextCompare: false) == 0)
					{
						text20 = Strings.Mid(text20, 2);
					}
					if ((text20 != null && text20.Length > 1 && Operators.CompareString(Strings.Mid(text20, text20.Length, 1), ")", TextCompare: false) == 0) ? true : false)
					{
						text20 = Strings.Mid(text20, 1, text20.Length - 1);
					}
					string txt3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 8], null, "Value", new object[0], null, null, null));
					string txt4 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 9], null, "Value", new object[0], null, null, null));
					txt3 = PuntoDe(txt3);
					txt4 = PuntoDe(txt4);
					string text21 = txt3 + " - " + txt4;
					if ((Operators.CompareString(text21, " - ", TextCompare: false) == 0) | (Operators.CompareString(text21, "-", TextCompare: false) == 0))
					{
						text21 = "";
					}
					int num7 = SgteLinea(text11, Conversions.ToInteger(value), text18);
					if (num7 > 0)
					{
						string text13 = "INSERT INTO peticionesL" + text11 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas, registro, etiquetas, condicion, eliminacion) ";
						text13 = text13 + "VALUES (" + Conversions.ToString(Conversions.ToInteger(value)) + ", " + Conversions.ToString(num7) + ", '" + text18 + "', '', '', 'Validado', 0, 0, 0, 0, '', '', '', 0, 0, 0, '', '', '', '')";
						OleDbCommand oleDbCommand5 = new OleDbCommand(text13, oleDbConnection);
						object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
						text13 = "INSERT INTO logsL" + text11 + " (fecha, accion, detalle, unico, linea, usuario, estacion, version, secuencia, eliminacion) ";
						text13 = text13 + "VALUES (" + num2 + "0000, 'Validación de Resultado', '" + text18 + "', " + Conversions.ToString(Conversions.ToInteger(value)) + ", " + Conversions.ToString(num7) + ", 'T.M.', '00', '" + version + "', 1, '')";
						oleDbCommand5 = new OleDbCommand(text13, oleDbConnection);
						objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
					}
					int num8 = PosicionDe(text11, Conversions.ToInteger(value), text18, text19);
					if (num8 > 0)
					{
						string text22 = "1|P|" + Strings.Mid(text19 + "               ", 1, 15) + "|" + txt2 + "|" + text20 + "|" + text21 + "||" + txt3 + "|" + txt4 + "|" + text10 + "|||||";
						string text13 = "UPDATE peticionesL" + text11 + " SET lineas= lineas+ 1, resultado" + num8 + "= '" + text22 + "' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(value)) + " AND examen= '" + text18 + "'";
						OleDbCommand oleDbCommand6 = new OleDbCommand(text13, oleDbConnection);
						object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
						num++;
					}
				}
			}
			oleDbConnection.Close();
			MessageBox.Show("Resultados nuevos= " + num, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Button44.Enabled = true;
		}
	}

	public int PacienteDe(string cedula)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM pacientesL WHERE cedula= '" + cedula + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["id"]);
			}
			return 0;
		}
	}

	public int SgtePaciente()
	{
		int num = 1;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'P' AND elemento= ''", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = checked(Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1);
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'P' AND elemento= ''", oleDbConnection2);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
	}

	public string ProcDe(string sucursal)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementos1L WHERE nombre= '" + sucursal + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string SgteProc()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementos1L ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToDouble(Conversions.ToInteger(oleDbDataReader["codigo"]).ToString("00")) + 1.0);
			}
			return "01";
		}
	}

	public string PrevDe(string prevision)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 6 AND nombre= '" + prevision + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string SgtePrev()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 6 ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToDouble(Conversions.ToInteger(oleDbDataReader["codigo"]).ToString("00")) + 1.0);
			}
			return "01";
		}
	}

	public bool ExisteIngreso(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT unico FROM ordenesL WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SgteLinea(string tabla, int interno, string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT examen, linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " ORDER BY linea", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				int num = default;
				while (oleDbDataReader.Read())
				{
					if (Operators.CompareString(oleDbDataReader["examen"].ToString(), examen, TextCompare: false) == 0)
					{
						return 0;
					}
					num = Conversions.ToInteger(oleDbDataReader["linea"]);
				}
				return checked(num + 1);
			}
			return 1;
		}
	}

	public int PosicionDe(string tabla, int interno, string examen, string parametro)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND examen= '" + examen + "'", oleDbConnection);
		checked
		{
			int result = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					int num = Conversions.ToInteger(oleDbDataReader["lineas"]);
					int num2 = 1;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string[] array = oleDbDataReader[16 + num2].ToString().Split('|');
						if (Operators.CompareString(array[2].Trim(), parametro, TextCompare: false) == 0)
						{
							result = 0;
							return result;
						}
						num2++;
					}
					result = Conversions.ToInteger(oleDbDataReader["lineas"]) + 1;
					return result;
				}
			}
			return result;
		}
	}

	public string PuntoDe(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		int length = txt.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(txt, num, 1), ",", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref txt, num, 1, ".");
			}
			num = checked(num + 1);
		}
		return txt;
	}

	private void Button45_Click(object sender, EventArgs e)
	{
		Button45.Enabled = false;
		int i = 1;
		string filename = "c:\\neolab2.0\\" + TBArchivo.Text;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num = 0;
		if (!Versioned.IsNumeric(TBN.Text))
		{
			TBN.Text = "99999";
		}
		for (; i <= Conversions.ToInteger(TBN.Text); i = checked(i + 1))
		{
			string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 1], null, "Value", new object[0], null, null, null));
			string str = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 19], null, "Value", new object[0], null, null, null));
			string prevision = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 15], null, "Value", new object[0], null, null, null));
			string sucursal = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, 16], null, "Value", new object[0], null, null, null));
			if (Versioned.IsNumeric(text))
			{
				int num2 = Conversions.ToInteger(Strings.Mid(str, 7, 4) + Strings.Mid(str, 4, 2) + Strings.Mid(str, 1, 2));
				string text2 = Strings.Mid(str, 7, 4) + Strings.Mid(str, 4, 2);
				string text3 = ProcDe(sucursal);
				string text4 = PrevDe(prevision);
				string cmdText = "UPDATE ordenesL" + text2 + " SET elemento1= '" + text3 + "', elemento6= '" + text4 + "' WHERE unico= " + text;
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			}
		}
		oleDbConnection.Close();
		Button45.Enabled = true;
	}

	private void Button46_Click(object sender, EventArgs e)
	{
		Button46.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id, nombre FROM pacientesL", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = oleDbDataReader["nombre"].ToString();
						int length = text.Length;
						int num = 1;
						while (true)
						{
							int num2 = num;
							int num3 = length;
							if (num2 > num3)
							{
								break;
							}
							if (Operators.CompareString(Strings.Mid(text, num, 1), " ", TextCompare: false) == 0)
							{
								string text2 = Strings.Mid(text, 1, num - 1);
								string text3 = Strings.Mid(text, num + 1);
								string cmdText = "UPDATE pacientesL SET nombres= '" + text2 + "', apellidos= '" + text3 + "' WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["id"]));
								OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
								oleDbCommand2.ExecuteNonQuery();
								break;
							}
							num++;
						}
					}
				}
			}
			Button46.Enabled = true;
		}
	}

	private void Button47_Click(object sender, EventArgs e)
	{
		Button47.Enabled = false;
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo, nombre, compacto, sigla FROM examenesdefL", oleDbConnection);
		checked
		{
			string[] array = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = oleDbDataReader["codigo"].ToString();
						string text2 = oleDbDataReader["nombre"].ToString().ToUpper();
						string text3 = oleDbDataReader["compacto"].ToString().ToUpper();
						string text4 = oleDbDataReader["sigla"].ToString().ToUpper();
						string text5 = "UPDATE examenesdefL SET nombre= '" + text2 + "', compacto= '" + text3 + "', sigla= '" + text4 + "' WHERE codigo= '" + text + "'";
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = text5;
						num++;
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT codigo, elemento, texto3 FROM examenesdetL WHERE texto3<> ''", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						string text6 = oleDbDataReader2["codigo"].ToString();
						string text7 = oleDbDataReader2["elemento"].ToString();
						string text8 = oleDbDataReader2["texto3"].ToString().ToUpper();
						string text9 = "UPDATE examenesdetL SET texto3= '" + text8 + "' WHERE codigo= '" + text6 + "' AND elemento= " + text7;
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = text9;
						num++;
					}
				}
			}
			if (num > 1)
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				oleDbConnection3.Open();
				int num2 = num - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					OleDbCommand oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
					oleDbCommand3.ExecuteNonQuery();
					num3++;
				}
				oleDbConnection3.Close();
			}
			Button47.Enabled = true;
		}
	}

	private void Button48_Click(object sender, EventArgs e)
	{
		Button48.Enabled = false;
		int num = 0;
		if (!Versioned.IsNumeric(TBAi.Text))
		{
			TBAi.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBAt.Text))
		{
			TBAt.Text = DateAndTime.Now.Year.ToString();
		}
		if (!Versioned.IsNumeric(TBMi.Text))
		{
			TBMi.Text = DateAndTime.Now.Month.ToString();
		}
		if (!Versioned.IsNumeric(TBMt.Text))
		{
			TBMt.Text = DateAndTime.Now.Month.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = Conversions.ToInteger(TBAi.Text);
		int num3 = Conversions.ToInteger(TBAt.Text);
		int num4 = num2;
		checked
		{
			string text3 = default;
			string text4 = default;
			string text5 = default;
			string text6 = default;
			string text7 = default;
			string text8 = default;
			string text9 = default;
			string text10 = default;
			string text11 = default;
			string text12 = default;
			string text13 = default;
			string text14 = default;
			string text15 = default;
			string text16 = default;
			string[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Conversions.ToInteger(TBMi.Text);
				int num8 = Conversions.ToInteger(TBMt.Text);
				int num9 = num7;
				while (true)
				{
					int num10 = num9;
					num6 = num8;
					if (num10 > num6)
					{
						break;
					}
					PB.Value = (int)Math.Round((double)((num4 - 2000 - 12) * 12 + num9) / 72.0 * 100.0);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + num4 + num9.ToString("00"), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								int num11 = Conversions.ToInteger(oleDbDataReader["unico"]);
								int num12 = Conversions.ToInteger(oleDbDataReader["linea"]);
								int num13 = Conversions.ToInteger(oleDbDataReader["lineas"]) + 1;
								string text = "";
								string text2 = "";
								int num14 = 1;
								for (int i = 1; i <= num13; i++)
								{
									string[] array = oleDbDataReader[16 + i].ToString().Split('|');
									if ((Operators.CompareString(array[0], "1", TextCompare: false) == 0) | (Operators.CompareString(array[0], "2", TextCompare: false) == 0))
									{
										break;
									}
									if ((Operators.CompareString(array[2], text2, TextCompare: false) != 0) | (i == num13))
									{
										if (Operators.CompareString(text2, "", TextCompare: false) != 0)
										{
											text = text + "resultado" + num14 + "= '" + text3 + "|" + text4 + "|" + text5 + "|" + text6 + "|" + text7 + "|" + text8 + "|" + text9 + "|" + text10 + "|" + text11 + "|" + text12 + "|" + text13 + "|" + text14 + "|" + text15 + "|" + text16 + "', ";
											num14++;
										}
										text2 = array[2];
										text3 = array[2];
										text4 = array[3];
										text5 = array[4];
										text6 = array[5];
										text7 = array[6];
										text8 = array[10];
										text9 = array[7];
										text10 = array[8];
										text11 = array[11];
										text12 = array[12];
										text13 = array[13];
										text14 = array[14];
										text15 = array[9];
										text16 = array[15];
									}
									else
									{
										if ((Operators.CompareString(array[3], "#", TextCompare: false) != 0) & (Operators.CompareString(array[3], "", TextCompare: false) != 0))
										{
											text4 = text4 + "\\" + array[3];
										}
										if (Operators.CompareString(array[5], "", TextCompare: false) != 0)
										{
											text6 = text6 + "\\" + array[5];
										}
									}
								}
								if (Operators.CompareString(text, "", TextCompare: false) != 0)
								{
									array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
									array2[num] = "UPDATE peticionesL" + num4 + num9.ToString("00") + " SET " + text + "lineas= " + Conversions.ToString(num14 - 1) + " WHERE unico= " + Conversions.ToString(num11) + " AND linea= " + Conversions.ToString(num12);
									num++;
								}
							}
						}
					}
					if (num > 0)
					{
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						oleDbConnection3.Open();
						int num15 = num - 1;
						int num16 = 0;
						while (true)
						{
							int num17 = num16;
							num6 = num15;
							if (num17 > num6)
							{
								break;
							}
							OleDbCommand oleDbCommand2 = new OleDbCommand(array2[num16], oleDbConnection3);
							oleDbCommand2.ExecuteNonQuery();
							num16++;
						}
						oleDbConnection3.Close();
					}
					num9++;
				}
				num4++;
			}
			oleDbConnection.Close();
			PB.Value = 0;
			Button48.Enabled = true;
		}
	}

	private void Button49_Click(object sender, EventArgs e)
	{
		Button49.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + TBTabla.Text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(TBUnicoI.Text)) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(TBLinea.Text)), oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					int num = Conversions.ToInteger(oleDbDataReader["linea"]);
					string text = "INSERT INTO peticionesL" + TBTabla.Text + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, registro, alterado, etiquetas, condicion, lineas, ";
					text += "resultado1, resultado2, resultado3, resultado4, resultado5, resultado6, resultado7, resultado8, resultado9, resultado10, ";
					text += "resultado11, resultado12, resultado13, resultado14, resultado15, resultado16, resultado17, resultado18, resultado19, resultado20, ";
					text += "resultado21, resultado22, resultado23, resultado24, resultado25, resultado26, resultado27, resultado28, resultado29, resultado30, ";
					text += "resultado31, resultado32, resultado33, resultado34, resultado35, resultado36, resultado37, resultado38, resultado39, resultado40, ";
					text += "resultado41, resultado42, resultado43, resultado44, resultado45, resultado46, resultado47, resultado48, resultado49, resultado50) VALUES (";
					text = text + oleDbDataReader["unico"].ToString() + ", " + Conversions.ToString(num + 100) + ", '" + oleDbDataReader["examen"].ToString() + "', '" + oleDbDataReader["obs"].ToString() + "', '" + oleDbDataReader["muestra"].ToString() + "', '" + oleDbDataReader["estado"].ToString() + "', " + oleDbDataReader["impreso"].ToString() + ", " + oleDbDataReader["transmitido"].ToString() + ", " + oleDbDataReader["costo"].ToString() + ", " + oleDbDataReader["pago"].ToString() + ", '" + oleDbDataReader["forma"].ToString() + "', '" + oleDbDataReader["prestador"].ToString() + "', '" + oleDbDataReader["documento"].ToString() + "', '" + oleDbDataReader["fpago"].ToString() + "', '" + oleDbDataReader["registro"].ToString() + "', " + oleDbDataReader["alterado"].ToString() + ", '" + oleDbDataReader["etiquetas"].ToString() + "', '" + oleDbDataReader["condicion"].ToString() + "', " + oleDbDataReader["lineas"].ToString() + ", '";
					text = text + oleDbDataReader["resultado1"].ToString() + "', '" + oleDbDataReader["resultado2"].ToString() + "', '" + oleDbDataReader["resultado3"].ToString() + "', '" + oleDbDataReader["resultado4"].ToString() + "', '" + oleDbDataReader["resultado5"].ToString() + "', '" + oleDbDataReader["resultado6"].ToString() + "', '" + oleDbDataReader["resultado7"].ToString() + "', '" + oleDbDataReader["resultado8"].ToString() + "', '" + oleDbDataReader["resultado9"].ToString() + "', '" + oleDbDataReader["resultado10"].ToString() + "', '";
					text = text + oleDbDataReader["resultado11"].ToString() + "', '" + oleDbDataReader["resultado12"].ToString() + "', '" + oleDbDataReader["resultado13"].ToString() + "', '" + oleDbDataReader["resultado14"].ToString() + "', '" + oleDbDataReader["resultado15"].ToString() + "', '" + oleDbDataReader["resultado16"].ToString() + "', '" + oleDbDataReader["resultado17"].ToString() + "', '" + oleDbDataReader["resultado18"].ToString() + "', '" + oleDbDataReader["resultado19"].ToString() + "', '" + oleDbDataReader["resultado20"].ToString() + "', '";
					text = text + oleDbDataReader["resultado21"].ToString() + "', '" + oleDbDataReader["resultado22"].ToString() + "', '" + oleDbDataReader["resultado23"].ToString() + "', '" + oleDbDataReader["resultado24"].ToString() + "', '" + oleDbDataReader["resultado25"].ToString() + "', '" + oleDbDataReader["resultado26"].ToString() + "', '" + oleDbDataReader["resultado27"].ToString() + "', '" + oleDbDataReader["resultado28"].ToString() + "', '" + oleDbDataReader["resultado29"].ToString() + "', '" + oleDbDataReader["resultado30"].ToString() + "', '";
					text = text + oleDbDataReader["resultado31"].ToString() + "', '" + oleDbDataReader["resultado32"].ToString() + "', '" + oleDbDataReader["resultado33"].ToString() + "', '" + oleDbDataReader["resultado34"].ToString() + "', '" + oleDbDataReader["resultado35"].ToString() + "', '" + oleDbDataReader["resultado36"].ToString() + "', '" + oleDbDataReader["resultado37"].ToString() + "', '" + oleDbDataReader["resultado38"].ToString() + "', '" + oleDbDataReader["resultado39"].ToString() + "', '" + oleDbDataReader["resultado40"].ToString() + "', '";
					text = text + oleDbDataReader["resultado41"].ToString() + "', '" + oleDbDataReader["resultado42"].ToString() + "', '" + oleDbDataReader["resultado43"].ToString() + "', '" + oleDbDataReader["resultado44"].ToString() + "', '" + oleDbDataReader["resultado45"].ToString() + "', '" + oleDbDataReader["resultado46"].ToString() + "', '" + oleDbDataReader["resultado47"].ToString() + "', '" + oleDbDataReader["resultado48"].ToString() + "', '" + oleDbDataReader["resultado49"].ToString() + "', '" + oleDbDataReader["resultado50"].ToString() + "')";
					OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
					oleDbCommand2.ExecuteNonQuery();
					text = "DELETE FROM peticionesL" + TBTabla.Text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(TBUnicoI.Text)) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(TBLinea.Text));
					oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
					oleDbCommand2.ExecuteNonQuery();
					text = "UPDATE peticionesL" + TBTabla.Text + " SET linea= " + Conversions.ToString(Conversions.ToInteger(TBLinea.Text)) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(TBUnicoI.Text)) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(TBLinea.Text) + 100);
					oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
					oleDbCommand2.ExecuteNonQuery();
				}
			}
			oleDbConnection.Close();
			Button49.Enabled = true;
		}
	}

	private void Button50_Click(object sender, EventArgs e)
	{
		Button50.Enabled = false;
		string text = "201908";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE unico>=625918 and unico<= 634456 ORDER BY unico", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text2 = "";
						string text3 = "";
						int num = Conversions.ToInteger(oleDbDataReader["lineas"]);
						int num2 = 1;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							string text4 = oleDbDataReader[num2 + 16].ToString();
							string[] array = text4.Split('|');
							if (Operators.CompareString(array[0], "1", TextCompare: false) == 0)
							{
								text2 = array[3];
							}
							if ((Operators.CompareString(array[0], "2", TextCompare: false) == 0) & (Operators.CompareString(array[3], text2, TextCompare: false) == 0) & (Operators.CompareString(text2, "", TextCompare: false) != 0))
							{
								int i;
								for (i = 21; (Operators.CompareString(Strings.Mid(text4, i, 1), "|", TextCompare: false) != 0) & (i < text4.Length); i++)
								{
								}
								text3 = text3 + "resultado" + num2 + "= '" + Strings.Mid(text4, 1, 20) + Strings.Mid(text4, i) + "', ";
							}
							num2++;
						}
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							if (Operators.CompareString(Strings.Right(text3, 2), ", ", TextCompare: false) == 0)
							{
								text3 = Strings.Mid(text3, 1, text3.Length - 2);
							}
							text3 = "UPDATE peticionesL" + text + " SET " + text3 + " WHERE unico= " + oleDbDataReader["unico"].ToString() + " AND linea= " + oleDbDataReader["linea"].ToString();
							OleDbCommand oleDbCommand2 = new OleDbCommand(text3, oleDbConnection);
							oleDbCommand2.ExecuteNonQuery();
						}
					}
				}
			}
			oleDbConnection.Close();
			Button50.Enabled = true;
		}
	}

	private void Button51_Click(object sender, EventArgs e)
	{
		Button51.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT unico, count(unico) AS total FROM ordenesL WHERE unico>= " + Conversions.ToString(Conversions.ToInteger(TBUnicoI.Text)) + " AND unico<= " + Conversions.ToString(Conversions.ToInteger(TBUnicoT.Text)) + " GROUP BY unico ORDER BY unico", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					if (Conversions.ToInteger(oleDbDataReader["total"]) <= 1)
					{
						continue;
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							int num = 999;
							string text = "INSERT INTO ordenesL (interno, unico, diario, semanal, mensual, anual, gunico, gdiario, gsemanal, gmensual, ganual, externo, manual, dd, mm, aa, ss, idpaciente, tabla, fabsoluta) ";
							text = text + "VALUES (" + Conversions.ToString(num) + ", " + oleDbDataReader2["unico"].ToString() + ", " + oleDbDataReader2["diario"].ToString() + ", " + oleDbDataReader2["semanal"].ToString() + ", " + oleDbDataReader2["mensual"].ToString() + ", " + oleDbDataReader2["anual"].ToString() + ", " + oleDbDataReader2["gunico"].ToString() + ", " + oleDbDataReader2["gdiario"].ToString() + ", " + oleDbDataReader2["gsemanal"].ToString() + ", " + oleDbDataReader2["gmensual"].ToString() + ", " + oleDbDataReader2["ganual"].ToString() + ", " + oleDbDataReader2["externo"].ToString() + ", " + oleDbDataReader2["manual"].ToString() + ", " + oleDbDataReader2["dd"].ToString() + ", " + oleDbDataReader2["mm"].ToString() + ", " + oleDbDataReader2["aa"].ToString() + ", " + oleDbDataReader2["ss"].ToString() + ", " + oleDbDataReader2["idpaciente"].ToString() + ", '" + oleDbDataReader2["tabla"].ToString() + "', " + oleDbDataReader2["fabsoluta"].ToString() + ")";
							OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
							text = "DELETE FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND interno= 0";
							oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
							text = "UPDATE ordenesL SET interno= 0 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
							oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
						}
					}
				}
			}
		}
		oleDbConnection.Close();
		Button51.Enabled = true;
	}

	private void Button52_Click(object sender, EventArgs e)
	{
		Button52.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT unico, count(unico) AS total FROM ordenesL" + TBTabla.Text + " WHERE unico>= " + Conversions.ToString(Conversions.ToInteger(TBUnicoI.Text)) + " AND unico<= " + Conversions.ToString(Conversions.ToInteger(TBUnicoT.Text)) + " GROUP BY unico ORDER BY unico", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					if (Conversions.ToInteger(oleDbDataReader["total"]) <= 1)
					{
						continue;
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + TBTabla.Text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							int num = 10;
							string text = "INSERT INTO ordenesL" + TBTabla.Text + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, cuenta, obs, urgente, estado, examenes, transmitidos, validados, indiceweb, orden) ";
							text = text + "VALUES (" + oleDbDataReader2["idpaciente"].ToString() + ", " + oleDbDataReader2["fatencion"].ToString() + ", '" + oleDbDataReader2["fh3d"].ToString() + "', '" + oleDbDataReader2["fecha"].ToString() + "', " + oleDbDataReader2["unico"].ToString() + ", '" + oleDbDataReader2["elemento1"].ToString() + "', '" + oleDbDataReader2["elemento5"].ToString() + "', '" + oleDbDataReader2["elemento6"].ToString() + "', '" + oleDbDataReader2["elemento7"].ToString() + "', '" + oleDbDataReader2["elemento8"].ToString() + "', '" + oleDbDataReader2["elemento9"].ToString() + "', '" + oleDbDataReader2["elemento10"].ToString() + "', '" + oleDbDataReader2["elemento16"].ToString() + "', '" + oleDbDataReader2["cuenta"].ToString() + "', '" + oleDbDataReader2["obs"].ToString() + "', " + Conversions.ToString(num) + ", '" + oleDbDataReader2["estado"].ToString() + "', " + oleDbDataReader2["examenes"].ToString() + ", " + oleDbDataReader2["transmitidos"].ToString() + ", " + oleDbDataReader2["validados"].ToString() + ", " + oleDbDataReader2["indiceweb"].ToString() + ", " + oleDbDataReader2["orden"].ToString() + ")";
							OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
							text = "DELETE FROM ordenesL" + TBTabla.Text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND urgente= 0";
							oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
							text = "UPDATE ordenesL" + TBTabla.Text + " SET urgente= 0 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
							oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
						}
					}
				}
			}
		}
		oleDbConnection.Close();
		Button52.Enabled = true;
	}

	private void Button53_Click(object sender, EventArgs e)
	{
		Button53.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL" + TBTabla.Text + " WHERE accion= 'Impresión de Informe de Resultados' OR accion= 'Validación de Resultado' ORDER BY unico", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string left = oleDbDataReader["fecha"].ToString();
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + TBTabla.Text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND examen= 'PAP'", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							string text = "KREY";
							if ((Operators.CompareString(left, "201902040000", TextCompare: false) >= 0) & (Operators.CompareString(left, "201902185959", TextCompare: false) <= 0))
							{
								text = "ICON";
							}
							string cmdText = "UPDATE logsL" + TBTabla.Text + " SET usuario= '" + text + "' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND accion= 'Impresión de Informe de Resultados' OR accion= 'Validación de Resultado'";
							OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
						}
					}
				}
			}
		}
		oleDbConnection.Close();
		Button53.Enabled = true;
	}

	private void Button54_Click(object sender, EventArgs e)
	{
		Button54.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL" + TBTabla.Text + " WHERE accion= 'Validación de Resultado' ORDER BY unico", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM logsL" + TBTabla.Text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND accion= 'Envío a Web de Informe'", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (!oleDbDataReader2.HasRows)
						{
							string text = "INSERT INTO logsL" + TBTabla.Text + " (fecha, accion, detalle, unico, linea, usuario, estacion, version, secuencia) VALUES ('";
							text = text + oleDbDataReader["fecha"].ToString() + "', 'Envío a Web de Informe', '" + oleDbDataReader["detalle"].ToString() + "', " + oleDbDataReader["unico"].ToString() + ", " + oleDbDataReader["linea"].ToString() + ", '" + oleDbDataReader["usuario"].ToString() + "', '" + oleDbDataReader["estacion"].ToString() + "', '" + oleDbDataReader["version"].ToString() + "', " + oleDbDataReader["secuencia"].ToString() + ")";
							OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
							oleDbCommand3.ExecuteNonQuery();
						}
					}
				}
			}
		}
		oleDbConnection.Close();
		Button54.Enabled = true;
	}

	private void Button55_Click(object sender, EventArgs e)
	{
		Button55.Enabled = false;
		string text = "201908";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE examen= '0301041-P' ORDER BY unico", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text2 = "";
					string str = oleDbDataReader["resultado2"].ToString();
					if (Operators.CompareString(Strings.Mid(str, 21, 3), "1|P", TextCompare: false) == 0)
					{
						string str2 = oleDbDataReader["resultado11"].ToString();
						text2 = "UPDATE peticionesL" + text + " SET resultado2= '" + Strings.Mid(str, 1, 20) + Strings.Mid(str2, 21) + "' WHERE unico= " + oleDbDataReader["unico"].ToString() + " AND linea= " + oleDbDataReader["linea"].ToString();
						OleDbCommand oleDbCommand2 = new OleDbCommand(text2, oleDbConnection);
						oleDbCommand2.ExecuteNonQuery();
					}
				}
			}
		}
		oleDbConnection.Close();
		Button55.Enabled = true;
	}

	private void Button56_Click(object sender, EventArgs e)
	{
		Button56.Enabled = false;
		string text = "201908";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT unico, lista FROM ordenesL" + text + " WHERE elemento1= '" + TBLinea.Text + "'", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					int num = Conversions.ToInteger(oleDbDataReader["lista"]);
					if (num <= 0)
					{
						continue;
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT unico, examen, costo, pago FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							while (oleDbDataReader2.Read())
							{
								int num2 = CostoDe(num, oleDbDataReader2["examen"].ToString());
								string cmdText = "UPDATE peticionesL" + text + " SET costo= " + Conversions.ToString(num2) + ", pago= " + Conversions.ToString(num2) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"])) + " AND examen= '" + oleDbDataReader2["examen"].ToString() + "'";
								OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
								oleDbCommand3.ExecuteNonQuery();
							}
						}
					}
				}
			}
		}
		oleDbConnection.Close();
		Button56.Enabled = true;
	}

	public int CostoDe(int nlista, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenescosL WHERE codigo= '" + codigo + "' AND lista= " + Conversions.ToString(nlista), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["valor"]);
			}
			return 0;
		}
	}

	private void Button57_Click(object sender, EventArgs e)
	{
		Button57.Enabled = false;
		string text = "";
		if (Operators.CompareString(TBCodExa.Text, "", TextCompare: false) != 0)
		{
			text = "WHERE codigo= '" + TBCodExa.Text + "' ";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdetL " + text + "GROUP BY codigo ORDER BY codigo", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text12 = default;
					string text13 = default;
					while (oleDbDataReader.Read())
					{
						if (Existe(oleDbDataReader["codigo"].ToString()))
						{
							Quitar(oleDbDataReader["codigo"].ToString());
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico')", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								int num = 1;
								while (oleDbDataReader2.Read())
								{
									string text2 = "INSERT INTO examenesestL (codigo, posicionx, posiciony, posicioni, posicionp, estructura, interno, informe, habilitado, ";
									string text3 = "VALUES ('" + oleDbDataReader2["codigo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["posiciony"]) * 15) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ingresox"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ingresoy"])) + ", 1, '" + oleDbDataReader2["texto1"].ToString() + "', '" + oleDbDataReader2["texto3"].ToString() + "', " + oleDbDataReader2["num1"].ToString() + ", ";
									string text4 = oleDbDataReader2["numero1"].ToString();
									OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + oleDbDataReader2["codigo"].ToString() + "' AND pertenencia= " + oleDbDataReader2["pertenencia"].ToString(), oleDbConnection4);
									using (oleDbConnection4)
									{
										oleDbConnection4.Open();
										OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
										if (oleDbDataReader3.HasRows)
										{
											while (oleDbDataReader3.Read())
											{
												switch (oleDbDataReader3["tipo"].ToString())
												{
												case "Resultado":
												{
													text2 += "tipores, comportamiento, decimales, caracteres, predeterminado, imagen, formula, ";
													string text8 = text4;
													text8 = ((Operators.CompareString(oleDbDataReader3["num2"].ToString(), "1", TextCompare: false) != 0) ? (text8 + "0") : (text8 + "1"));
													if (Operators.CompareString(oleDbDataReader3["numero1"].ToString(), "0", TextCompare: false) == 0)
													{
														text8 += "00";
													}
													if (Operators.CompareString(oleDbDataReader3["numero1"].ToString(), "1", TextCompare: false) == 0)
													{
														text8 += "01";
													}
													if (Operators.CompareString(oleDbDataReader3["numero1"].ToString(), "2", TextCompare: false) == 0)
													{
														text8 += "10";
													}
													if (Operators.CompareString(oleDbDataReader3["numero1"].ToString(), "3", TextCompare: false) == 0)
													{
														text8 += "11";
													}
													text8 = ((Operators.CompareString(oleDbDataReader3["num3"].ToString(), "1", TextCompare: false) != 0) ? (text8 + "0") : (text8 + "1"));
													text8 = ((num != 1) ? (text8 + "0") : (text8 + "1"));
													text3 = text3 + "'" + oleDbDataReader3["texto1"].ToString() + "', '" + text8 + "', ";
													text3 = ((!Versioned.IsNumeric(oleDbDataReader3["numero3"].ToString())) ? (text3 + "0, ") : (text3 + oleDbDataReader3["numero3"].ToString() + ", "));
													text3 = ((!Versioned.IsNumeric(oleDbDataReader3["numero4"].ToString())) ? (text3 + "0, '") : (text3 + oleDbDataReader3["numero4"].ToString() + ", '"));
													text3 = text3 + oleDbDataReader3["texto2"].ToString() + "', '";
													text3 = text3 + oleDbDataReader3["texto3"].ToString() + ";" + oleDbDataReader3["numero3"].ToString() + "', '";
													string text9 = "";
													string text10 = "";
													string text11 = "";
													bool flag = false;
													int num4 = 1;
													int num8;
													int num7;
													do
													{
														if (num4 == 1)
														{
															text12 = oleDbDataReader3["txt1"].ToString();
														}
														if (num4 == 2)
														{
															text12 = oleDbDataReader3["txt2"].ToString();
														}
														if (num4 == 3)
														{
															text12 = oleDbDataReader3["txt3"].ToString();
														}
														int length = text12.Length;
														int num5 = 1;
														while (true)
														{
															int num6 = num5;
															num7 = length;
															if (num6 > num7)
															{
																break;
															}
															if (Operators.CompareString(Strings.Mid(text12, num5, 1), "[", TextCompare: false) == 0)
															{
																text13 = "";
																flag = true;
															}
															else if (Operators.CompareString(Strings.Mid(text12, num5, 1), "]", TextCompare: false) == 0)
															{
																OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
																OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT texto1 FROM examenesdetL WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "' AND elemento= " + Conversions.ToString(Conversions.ToInteger(text13)), oleDbConnection5);
																using (oleDbConnection5)
																{
																	oleDbConnection5.Open();
																	OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
																	if (oleDbDataReader4.HasRows)
																	{
																		oleDbDataReader4.Read();
																		if (num4 == 1)
																		{
																			text9 = text9 + "[" + Class4.NombreDe("P", oleDbDataReader4["texto1"].ToString(), "sigla") + "]";
																		}
																		if (num4 == 2)
																		{
																			text10 = text10 + "[" + Class4.NombreDe("P", oleDbDataReader4["texto1"].ToString(), "sigla") + "]";
																		}
																		if (num4 == 3)
																		{
																			text11 = text11 + "[" + Class4.NombreDe("P", oleDbDataReader4["texto1"].ToString(), "sigla") + "]";
																		}
																	}
																}
																flag = false;
															}
															else if (flag)
															{
																text13 += Strings.Mid(text12, num5, 1);
															}
															else
															{
																if (num4 == 1)
																{
																	text9 += Strings.Mid(text12, num5, 1);
																}
																if (num4 == 2)
																{
																	text10 += Strings.Mid(text12, num5, 1);
																}
																if (num4 == 3)
																{
																	text11 += Strings.Mid(text12, num5, 1);
																}
															}
															num5++;
														}
														num4++;
														num8 = num4;
														num7 = 3;
													}
													while (num8 <= num7);
													text3 = text3 + text9 + ";" + oleDbDataReader3["txt2"].ToString() + ";" + oleDbDataReader3["txt3"].ToString() + ";" + oleDbDataReader3["txt4"].ToString() + ";" + oleDbDataReader3["num4"].ToString() + ";" + oleDbDataReader3["num1"].ToString() + "', ";
													int num9 = 23;
													int num10;
													do
													{
														if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3[num9])) && Operators.CompareString(oleDbDataReader3[num9].ToString(), "", TextCompare: false) != 0) ? true : false)
														{
															text2 = text2 + "predef" + (num9 - 22) + ", ";
															text3 = text3 + "'" + oleDbDataReader3[num9].ToString() + "', ";
														}
														num9++;
														num10 = num9;
														num7 = 122;
													}
													while (num10 <= num7);
													break;
												}
												case "Unidad":
													text2 += "unidad, ";
													text3 = text3 + "'" + oleDbDataReader3["texto1"].ToString() + "', ";
													break;
												case "Método":
													text2 += "metodo, ";
													text3 = text3 + "'" + oleDbDataReader3["texto1"].ToString() + "', ";
													break;
												case "Texto":
													text2 += "texto, ";
													text3 = text3 + "'" + oleDbDataReader3["texto1"].ToString() + "', ";
													break;
												case "Valor de Referencia":
												{
													text2 = text2 + "referencia" + oleDbDataReader3["linea"].ToString() + ", ";
													string left = oleDbDataReader3["txt4"].ToString();
													if (Operators.CompareString(left, "", TextCompare: false) != 0)
													{
														string[] array = oleDbDataReader3["txt1"].ToString().Split('-');
														string text5 = oleDbDataReader3["txt2"].ToString();
														string text6 = oleDbDataReader3["txt2"].ToString();
														string text7 = oleDbDataReader3["txt3"].ToString();
														if (array != null)
														{
															if (Information.UBound(array) == 1)
															{
																if (Versioned.IsNumeric(array[0].Trim()) & Versioned.IsNumeric(array[1].Trim()) & (Operators.CompareString(text5, "", TextCompare: false) != 0))
																{
																	int num2 = Conversions.ToInteger(array[0].Trim());
																	int num3 = Conversions.ToInteger(array[1].Trim());
																	if (num2 == 1)
																	{
																		if (Operators.CompareString(text5, "Días", TextCompare: false) == 0)
																		{
																			text5 = "Día";
																		}
																		if (Operators.CompareString(text5, "Semanas", TextCompare: false) == 0)
																		{
																			text5 = "Semana";
																		}
																		if (Operators.CompareString(text5, "Meses", TextCompare: false) == 0)
																		{
																			text5 = "Mes";
																		}
																		if (Operators.CompareString(text5, "Años", TextCompare: false) == 0)
																		{
																			text5 = "Año";
																		}
																	}
																	if (num3 == 1)
																	{
																		if (Operators.CompareString(text6, "Días", TextCompare: false) == 0)
																		{
																			text6 = "Día";
																		}
																		if (Operators.CompareString(text6, "Semanas", TextCompare: false) == 0)
																		{
																			text6 = "Semana";
																		}
																		if (Operators.CompareString(text6, "Meses", TextCompare: false) == 0)
																		{
																			text6 = "Mes";
																		}
																		if (Operators.CompareString(text6, "Años", TextCompare: false) == 0)
																		{
																			text6 = "Año";
																		}
																	}
																	text3 = text3 + "'" + array[0].Trim() + ";" + text5 + ";" + array[1].Trim() + ";" + text6 + ";" + text7 + ";";
																}
																else
																{
																	text3 = text3 + "';;;;" + text7 + ";";
																}
															}
															else
															{
																text3 = text3 + "';;;;" + text7 + ";";
															}
														}
														else
														{
															text3 = text3 + "';;;;" + text7 + ";";
														}
														text3 = text3 + oleDbDataReader3["txt4"].ToString() + ";" + oleDbDataReader3["num1"].ToString() + ";" + oleDbDataReader3["num2"].ToString() + ";" + oleDbDataReader3["num3"].ToString() + ";" + oleDbDataReader3["num4"].ToString() + ";" + oleDbDataReader3["num5"].ToString() + ";" + oleDbDataReader3["num6"].ToString() + "', ";
													}
													else
													{
														text3 += "'', ";
													}
													break;
												}
												}
											}
										}
									}
									text2 += "elemento) ";
									text3 = text3 + Conversions.ToString(num) + ")";
									if (Operators.CompareString(Strings.Right(text3, 1), ")", TextCompare: false) == 0)
									{
										OleDbCommand oleDbCommand5 = new OleDbCommand(text2 + text3, oleDbConnection);
										oleDbCommand5.ExecuteNonQuery();
									}
									num++;
								}
							}
						}
						OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "' AND (tipo= 'Literal' OR tipo= 'Texto' OR tipo= 'Marco')", oleDbConnection6);
						using (oleDbConnection6)
						{
							oleDbConnection6.Open();
							OleDbDataReader oleDbDataReader5 = oleDbCommand6.ExecuteReader();
							if (!oleDbDataReader5.HasRows)
							{
								continue;
							}
							string text14 = "";
							string text15 = "";
							string text16 = "";
							string text17 = "";
							OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM examenesestL WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "' AND elemento= 1", oleDbConnection7);
							using (oleDbConnection7)
							{
								oleDbConnection7.Open();
								OleDbDataReader oleDbDataReader6 = oleDbCommand7.ExecuteReader();
								if (oleDbDataReader6.HasRows)
								{
									oleDbDataReader6.Read();
									string[] array2 = oleDbDataReader6["texto"].ToString().Split(';');
									if (array2 != null)
									{
										text17 = array2[0];
										if (Information.UBound(array2) >= 1)
										{
											text14 = array2[1];
										}
										if (Information.UBound(array2) >= 2)
										{
											text15 = array2[2];
										}
										if (Information.UBound(array2) >= 3)
										{
											text16 = array2[3];
										}
									}
								}
							}
							string text18 = "UPDATE examenesestL SET ";
							while (oleDbDataReader5.Read())
							{
								string left2 = oleDbDataReader5["tipo"].ToString();
								if (Operators.CompareString(left2, "Literal", TextCompare: false) == 0)
								{
									if (Operators.CompareString(oleDbDataReader5["texto1"].ToString(), "Título", TextCompare: false) == 0)
									{
										text14 = oleDbDataReader5["texto2"].ToString();
									}
									if (Operators.CompareString(oleDbDataReader5["texto1"].ToString(), "SubTítulo", TextCompare: false) == 0)
									{
										text15 = text15 + "~" + oleDbDataReader5["texto2"].ToString();
									}
									if (Operators.CompareString(oleDbDataReader5["texto1"].ToString(), "Pie de Página", TextCompare: false) == 0)
									{
										text16 = text16 + "~" + oleDbDataReader5["texto2"].ToString();
									}
									if (Operators.CompareString(oleDbDataReader5["texto1"].ToString(), "Texto", TextCompare: false) == 0)
									{
										text17 = text17 + "~" + oleDbDataReader5["texto2"].ToString();
									}
								}
								else if (Operators.CompareString(left2, "Texto", TextCompare: false) != 0)
								{
								}
							}
							text18 = text18 + "texto= '" + text17 + ";" + text14 + ";" + text15 + ";" + text16 + "' WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "' AND elemento= 1";
							if (Operators.CompareString(Strings.Right(text18, 1), " ", TextCompare: false) != 0)
							{
								OleDbCommand oleDbCommand8 = new OleDbCommand(text18, oleDbConnection);
								oleDbCommand8.ExecuteNonQuery();
							}
						}
					}
				}
			}
			oleDbConnection.Close();
			Button57.Enabled = true;
		}
	}

	public bool Existe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesestL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public void Quitar(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM examenesestL WHERE codigo= '" + codigo + "'", oleDbConnection);
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
	}
}
