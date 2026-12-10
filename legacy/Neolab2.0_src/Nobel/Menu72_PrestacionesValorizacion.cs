using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu72_PrestacionesValorizacion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PanelE1")]
	private Panel _PanelE1;

	[AccessedThroughProperty("BModificarL")]
	private System.Windows.Forms.Button _BModificarL;

	[AccessedThroughProperty("DGVListas")]
	private DataGridView _DGVListas;

	[AccessedThroughProperty("BCrearL")]
	private System.Windows.Forms.Button _BCrearL;

	[AccessedThroughProperty("CHBD")]
	private System.Windows.Forms.CheckBox _CHBD;

	[AccessedThroughProperty("TBPorcI")]
	private System.Windows.Forms.TextBox _TBPorcI;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("TBNombre")]
	private System.Windows.Forms.TextBox _TBNombre;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("TBNumero")]
	private System.Windows.Forms.TextBox _TBNumero;

	[AccessedThroughProperty("BCalcularL")]
	private System.Windows.Forms.Button _BCalcularL;

	[AccessedThroughProperty("BEliminarL")]
	private System.Windows.Forms.Button _BEliminarL;

	[AccessedThroughProperty("BCancelarL")]
	private System.Windows.Forms.Button _BCancelarL;

	[AccessedThroughProperty("BAceptarL")]
	private System.Windows.Forms.Button _BAceptarL;

	[AccessedThroughProperty("Label26")]
	private System.Windows.Forms.Label _Label26;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("CBLista")]
	private ComboBox _CBLista;

	[AccessedThroughProperty("BCancelarE")]
	private System.Windows.Forms.Button _BCancelarE;

	[AccessedThroughProperty("BAceptarE")]
	private System.Windows.Forms.Button _BAceptarE;

	[AccessedThroughProperty("BModificarE")]
	private System.Windows.Forms.Button _BModificarE;

	[AccessedThroughProperty("BModificarR")]
	private System.Windows.Forms.Button _BModificarR;

	[AccessedThroughProperty("DGVRelaciones")]
	private DataGridView _DGVRelaciones;

	[AccessedThroughProperty("BCrearR")]
	private System.Windows.Forms.Button _BCrearR;

	[AccessedThroughProperty("BEliminarR")]
	private System.Windows.Forms.Button _BEliminarR;

	[AccessedThroughProperty("BCancelarR")]
	private System.Windows.Forms.Button _BCancelarR;

	[AccessedThroughProperty("BAceptarR")]
	private System.Windows.Forms.Button _BAceptarR;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("Label25")]
	private System.Windows.Forms.Label _Label25;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("CBValor3")]
	private ComboBox _CBValor3;

	[AccessedThroughProperty("CBValor2")]
	private ComboBox _CBValor2;

	[AccessedThroughProperty("CBValor1")]
	private ComboBox _CBValor1;

	[AccessedThroughProperty("CBCondicion3")]
	private ComboBox _CBCondicion3;

	[AccessedThroughProperty("CBCondicion2")]
	private ComboBox _CBCondicion2;

	[AccessedThroughProperty("CBCondicion1")]
	private ComboBox _CBCondicion1;

	[AccessedThroughProperty("TBLista")]
	private System.Windows.Forms.TextBox _TBLista;

	[AccessedThroughProperty("Label31")]
	private System.Windows.Forms.Label _Label31;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("TBPorcF")]
	private System.Windows.Forms.TextBox _TBPorcF;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("BAplicar")]
	private System.Windows.Forms.Button _BAplicar;

	[AccessedThroughProperty("DGVSeleccion")]
	private DataGridView _DGVSeleccion;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("BImportar")]
	private System.Windows.Forms.Button _BImportar;

	[AccessedThroughProperty("TBIndice")]
	private System.Windows.Forms.TextBox _TBIndice;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("MSPrincipal")]
	private MenuStrip _MSPrincipal;

	[AccessedThroughProperty("TSMISesion")]
	private ToolStripMenuItem _TSMISesion;

	[AccessedThroughProperty("TSMIInicio")]
	private ToolStripMenuItem _TSMIInicio;

	[AccessedThroughProperty("TSMICierre")]
	private ToolStripMenuItem _TSMICierre;

	[AccessedThroughProperty("TSMISalida")]
	private ToolStripMenuItem _TSMISalida;

	[AccessedThroughProperty("TSMIPre")]
	private ToolStripMenuItem _TSMIPre;

	[AccessedThroughProperty("TSMICitaciones")]
	private ToolStripMenuItem _TSMICitaciones;

	[AccessedThroughProperty("TSMICotizaciones")]
	private ToolStripMenuItem _TSMICotizaciones;

	[AccessedThroughProperty("TSMIRutina")]
	private ToolStripMenuItem _TSMIRutina;

	[AccessedThroughProperty("TSMIToma")]
	private ToolStripMenuItem _TSMIToma;

	[AccessedThroughProperty("TSMIRecepcion")]
	private ToolStripMenuItem _TSMIRecepcion;

	[AccessedThroughProperty("TSMIAtencion")]
	private ToolStripMenuItem _TSMIAtencion;

	[AccessedThroughProperty("TSMIFlujo")]
	private ToolStripMenuItem _TSMIFlujo;

	[AccessedThroughProperty("TSMITransferencias")]
	private ToolStripMenuItem _TSMITransferencias;

	[AccessedThroughProperty("TSMIRespaldos")]
	private ToolStripMenuItem _TSMIRespaldos;

	[AccessedThroughProperty("TSMIEstadistica")]
	private ToolStripMenuItem _TSMIEstadistica;

	[AccessedThroughProperty("TSMIGeneral")]
	private ToolStripMenuItem _TSMIGeneral;

	[AccessedThroughProperty("TSMIValorizada")]
	private ToolStripMenuItem _TSMIValorizada;

	[AccessedThroughProperty("TSMICalidad")]
	private ToolStripMenuItem _TSMICalidad;

	[AccessedThroughProperty("TSMIParametrizacion")]
	private ToolStripMenuItem _TSMIParametrizacion;

	[AccessedThroughProperty("TSMISistema")]
	private ToolStripMenuItem _TSMISistema;

	[AccessedThroughProperty("TSMIGlobal")]
	private ToolStripMenuItem _TSMIGlobal;

	[AccessedThroughProperty("TSMILocal")]
	private ToolStripMenuItem _TSMILocal;

	[AccessedThroughProperty("TSMIFormatos")]
	private ToolStripMenuItem _TSMIFormatos;

	[AccessedThroughProperty("TSMIFormatosInf")]
	private ToolStripMenuItem _TSMIFormatosInf;

	[AccessedThroughProperty("TSMIPlanillas")]
	private ToolStripMenuItem _TSMIPlanillas;

	[AccessedThroughProperty("TSMIRecibos")]
	private ToolStripMenuItem _TSMIRecibos;

	[AccessedThroughProperty("TSMIEtiquetas")]
	private ToolStripMenuItem _TSMIEtiquetas;

	[AccessedThroughProperty("TSMIDefiniciones")]
	private ToolStripMenuItem _TSMIDefiniciones;

	[AccessedThroughProperty("TSMIBasicos")]
	private ToolStripMenuItem _TSMIBasicos;

	[AccessedThroughProperty("TSMIAdicionales")]
	private ToolStripMenuItem _TSMIAdicionales;

	[AccessedThroughProperty("TSMIConstituyentes")]
	private ToolStripMenuItem _TSMIConstituyentes;

	[AccessedThroughProperty("TSMICostos")]
	private ToolStripMenuItem _TSMICostos;

	[AccessedThroughProperty("TSMIPredefinidos")]
	private ToolStripMenuItem _TSMIPredefinidos;

	[AccessedThroughProperty("TSMIPrestaciones")]
	private ToolStripMenuItem _TSMIPrestaciones;

	[AccessedThroughProperty("TSMIPrestacionesDef")]
	private ToolStripMenuItem _TSMIPrestacionesDef;

	[AccessedThroughProperty("TSMIPrestacionesVal")]
	private ToolStripMenuItem _TSMIPrestacionesVal;

	[AccessedThroughProperty("TSMIConexion")]
	private ToolStripMenuItem _TSMIConexion;

	[AccessedThroughProperty("TSMIAyuda")]
	private ToolStripMenuItem _TSMIAyuda;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("GBImportar")]
	private System.Windows.Forms.GroupBox _GBImportar;

	[AccessedThroughProperty("TBCol")]
	private System.Windows.Forms.TextBox _TBCol;

	[AccessedThroughProperty("LFormato")]
	private System.Windows.Forms.Label _LFormato;

	[AccessedThroughProperty("BRutaO")]
	private System.Windows.Forms.Button _BRutaO;

	[AccessedThroughProperty("TBUbicacionO")]
	private System.Windows.Forms.TextBox _TBUbicacionO;

	[AccessedThroughProperty("TBNombreO")]
	private System.Windows.Forms.TextBox _TBNombreO;

	[AccessedThroughProperty("LUbicacionO")]
	private System.Windows.Forms.Label _LUbicacionO;

	[AccessedThroughProperty("LNombreO")]
	private System.Windows.Forms.Label _LNombreO;

	[AccessedThroughProperty("TBLis")]
	private System.Windows.Forms.TextBox _TBLis;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("chk")]
	private System.Windows.Forms.CheckBox _chk;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("STSPrincipal")]
	private StatusStrip _STSPrincipal;

	[AccessedThroughProperty("TSSLEstacionL")]
	private ToolStripStatusLabel _TSSLEstacionL;

	[AccessedThroughProperty("TSSLEstacion")]
	private ToolStripStatusLabel _TSSLEstacion;

	[AccessedThroughProperty("TSSLServidor")]
	private ToolStripStatusLabel _TSSLServidor;

	[AccessedThroughProperty("TSSLUsuarioL")]
	private ToolStripStatusLabel _TSSLUsuarioL;

	[AccessedThroughProperty("TSSLUsuario")]
	private ToolStripStatusLabel _TSSLUsuario;

	[AccessedThroughProperty("TSSLFechaL")]
	private ToolStripStatusLabel _TSSLFechaL;

	[AccessedThroughProperty("TSSLFecha")]
	private ToolStripStatusLabel _TSSLFecha;

	[AccessedThroughProperty("TSSLHoraL")]
	private ToolStripStatusLabel _TSSLHoraL;

	[AccessedThroughProperty("TSSLHora")]
	private ToolStripStatusLabel _TSSLHora;

	[AccessedThroughProperty("TSSLEstadoL")]
	private ToolStripStatusLabel _TSSLEstadoL;

	[AccessedThroughProperty("TSSLEstado")]
	private ToolStripStatusLabel _TSSLEstado;

	[AccessedThroughProperty("TSPB")]
	private ToolStripProgressBar _TSPB;

	[AccessedThroughProperty("BMenuP")]
	private System.Windows.Forms.Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("BExportar")]
	private System.Windows.Forms.Button _BExportar;

	[AccessedThroughProperty("DGVFonasa")]
	private DataGridView _DGVFonasa;

	[AccessedThroughProperty("BVisible")]
	private System.Windows.Forms.Button _BVisible;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("BRefresco")]
	private System.Windows.Forms.Button _BRefresco;

	[AccessedThroughProperty("BImportarLC")]
	private System.Windows.Forms.Button _BImportarLC;

	[AccessedThroughProperty("TBCod")]
	private System.Windows.Forms.TextBox _TBCod;

	[AccessedThroughProperty("Label15")]
	private System.Windows.Forms.Label _Label15;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("CBExamen1")]
	private ComboBox _CBExamen1;

	[AccessedThroughProperty("BAceptarD")]
	private System.Windows.Forms.Button _BAceptarD;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("BCancelarD")]
	private System.Windows.Forms.Button _BCancelarD;

	[AccessedThroughProperty("BEliminarD")]
	private System.Windows.Forms.Button _BEliminarD;

	[AccessedThroughProperty("TBValor1")]
	private System.Windows.Forms.TextBox _TBValor1;

	[AccessedThroughProperty("BCrearD")]
	private System.Windows.Forms.Button _BCrearD;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("DGVDescuentos")]
	private DataGridView _DGVDescuentos;

	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[AccessedThroughProperty("BModificarD")]
	private System.Windows.Forms.Button _BModificarD;

	[AccessedThroughProperty("Label21")]
	private System.Windows.Forms.Label _Label21;

	[AccessedThroughProperty("CBExamen2")]
	private ComboBox _CBExamen2;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("TBValor2")]
	private System.Windows.Forms.TextBox _TBValor2;

	[AccessedThroughProperty("CHDual")]
	private System.Windows.Forms.CheckBox _CHDual;

	private string servidorlab;

	private string perfil;

	private string sel;

	private bool nuevoL;

	private bool nuevoR;

	private bool nuevoD;

	private bool admin;

	private int[] listas;

	private BindingSource BindingSourceSel;

	internal virtual Panel PanelE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelE1 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BModificarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarL != null)
			{
				_BModificarL.Click -= BModificarL_Click;
			}
			_BModificarL = value;
			if (_BModificarL != null)
			{
				_BModificarL.Click += BModificarL_Click;
			}
		}
	}

	internal virtual DataGridView DGVListas
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVListas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVListas = value;
		}
	}

	internal virtual System.Windows.Forms.Button BCrearL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearL != null)
			{
				_BCrearL.Click -= BCrearL_Click;
			}
			_BCrearL = value;
			if (_BCrearL != null)
			{
				_BCrearL.Click += BCrearL_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHBD
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBD = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPorcI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPorcI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPorcI = value;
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

	internal virtual System.Windows.Forms.TextBox TBNumero
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNumero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNumero = value;
		}
	}

	internal virtual System.Windows.Forms.Button BCalcularL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCalcularL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCalcularL != null)
			{
				_BCalcularL.Click -= BCalcularL_Click;
			}
			_BCalcularL = value;
			if (_BCalcularL != null)
			{
				_BCalcularL.Click += BCalcularL_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BEliminarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarL != null)
			{
				_BEliminarL.Click -= BEliminarL_Click;
			}
			_BEliminarL = value;
			if (_BEliminarL != null)
			{
				_BEliminarL.Click += BEliminarL_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCancelarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarL != null)
			{
				_BCancelarL.Click -= BCancelarL_Click;
			}
			_BCancelarL = value;
			if (_BCancelarL != null)
			{
				_BCancelarL.Click += BCancelarL_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarL != null)
			{
				_BAceptarL.Click -= BAceptarL_Click;
			}
			_BAceptarL = value;
			if (_BAceptarL != null)
			{
				_BAceptarL.Click += BAceptarL_Click;
			}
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

	internal virtual ComboBox CBLista
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLista;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBLista = value;
		}
	}

	internal virtual System.Windows.Forms.Button BCancelarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE != null)
			{
				_BCancelarE.Click -= BCancelarE_Click;
			}
			_BCancelarE = value;
			if (_BCancelarE != null)
			{
				_BCancelarE.Click += BCancelarE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE != null)
			{
				_BAceptarE.Click -= BAceptarE_Click;
			}
			_BAceptarE = value;
			if (_BAceptarE != null)
			{
				_BAceptarE.Click += BAceptarE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BModificarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE != null)
			{
				_BModificarE.Click -= BModificarE_Click;
			}
			_BModificarE = value;
			if (_BModificarE != null)
			{
				_BModificarE.Click += BModificarE_Click;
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

	internal virtual DataGridView DGVRelaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRelaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVRelaciones = value;
		}
	}

	internal virtual System.Windows.Forms.Button BCrearR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearR != null)
			{
				_BCrearR.Click -= BCrearR_Click;
			}
			_BCrearR = value;
			if (_BCrearR != null)
			{
				_BCrearR.Click += BCrearR_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BEliminarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarR != null)
			{
				_BEliminarR.Click -= BEliminarR_Click;
			}
			_BEliminarR = value;
			if (_BEliminarR != null)
			{
				_BEliminarR.Click += BEliminarR_Click;
			}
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

	internal virtual ComboBox CBValor3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBValor3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBValor3 = value;
		}
	}

	internal virtual ComboBox CBValor2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBValor2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBValor2 = value;
		}
	}

	internal virtual ComboBox CBValor1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBValor1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBValor1 = value;
		}
	}

	internal virtual ComboBox CBCondicion3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCondicion3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBCondicion3 != null)
			{
				_CBCondicion3.SelectedIndexChanged -= CBCondicion3_SelectedIndexChanged;
			}
			_CBCondicion3 = value;
			if (_CBCondicion3 != null)
			{
				_CBCondicion3.SelectedIndexChanged += CBCondicion3_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBCondicion2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCondicion2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBCondicion2 != null)
			{
				_CBCondicion2.SelectedIndexChanged -= CBCondicion2_SelectedIndexChanged;
			}
			_CBCondicion2 = value;
			if (_CBCondicion2 != null)
			{
				_CBCondicion2.SelectedIndexChanged += CBCondicion2_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBCondicion1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCondicion1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBCondicion1 != null)
			{
				_CBCondicion1.SelectedIndexChanged -= CBCondicion1_SelectedIndexChanged;
			}
			_CBCondicion1 = value;
			if (_CBCondicion1 != null)
			{
				_CBCondicion1.SelectedIndexChanged += CBCondicion1_SelectedIndexChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBLista
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLista;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLista = value;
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

	internal virtual System.Windows.Forms.TextBox TBPorcF
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPorcF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPorcF = value;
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

	internal virtual System.Windows.Forms.Button BAplicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicar != null)
			{
				_BAplicar.Click -= BAplicar_Click;
			}
			_BAplicar = value;
			if (_BAplicar != null)
			{
				_BAplicar.Click += BAplicar_Click;
			}
		}
	}

	internal virtual DataGridView DGVSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVSeleccion = value;
		}
	}

	internal virtual DataGridView DGVExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVExamenes != null)
			{
				_DGVExamenes.CellBeginEdit -= DGVExamenes_CellBeginEdit;
			}
			_DGVExamenes = value;
			if (_DGVExamenes != null)
			{
				_DGVExamenes.CellBeginEdit += DGVExamenes_CellBeginEdit;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BImportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImportar != null)
			{
				_BImportar.Click -= BImportar_Click;
			}
			_BImportar = value;
			if (_BImportar != null)
			{
				_BImportar.Click += BImportar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBIndice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIndice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIndice = value;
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

	internal virtual MenuStrip MSPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _MSPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MSPrincipal = value;
		}
	}

	internal virtual ToolStripMenuItem TSMISesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMISesion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIInicio = value;
		}
	}

	internal virtual ToolStripMenuItem TSMICierre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICierre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICierre != null)
			{
				_TSMICierre.Click -= TSMICierre_Click;
			}
			_TSMICierre = value;
			if (_TSMICierre != null)
			{
				_TSMICierre.Click += TSMICierre_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMISalida
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISalida;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMISalida != null)
			{
				_TSMISalida.Click -= TSMISalida_Click;
			}
			_TSMISalida = value;
			if (_TSMISalida != null)
			{
				_TSMISalida.Click += TSMISalida_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPre = value;
		}
	}

	internal virtual ToolStripMenuItem TSMICitaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICitaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICitaciones != null)
			{
				_TSMICitaciones.Click -= TSMICitaciones_Click;
			}
			_TSMICitaciones = value;
			if (_TSMICitaciones != null)
			{
				_TSMICitaciones.Click += TSMICitaciones_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICotizaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICotizaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICotizaciones != null)
			{
				_TSMICotizaciones.Click -= TSMICotizaciones_Click;
			}
			_TSMICotizaciones = value;
			if (_TSMICotizaciones != null)
			{
				_TSMICotizaciones.Click += TSMICotizaciones_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRutina
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRutina;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIRutina = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIToma
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIToma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIToma != null)
			{
				_TSMIToma.Click -= TSMIToma_Click;
			}
			_TSMIToma = value;
			if (_TSMIToma != null)
			{
				_TSMIToma.Click += TSMIToma_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRecepcion != null)
			{
				_TSMIRecepcion.Click -= TSMIRecepcion_Click;
			}
			_TSMIRecepcion = value;
			if (_TSMIRecepcion != null)
			{
				_TSMIRecepcion.Click += TSMIRecepcion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAtencion != null)
			{
				_TSMIAtencion.Click -= TSMIAtencion_Click;
			}
			_TSMIAtencion = value;
			if (_TSMIAtencion != null)
			{
				_TSMIAtencion.Click += TSMIAtencion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIFlujo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFlujo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIFlujo = value;
		}
	}

	internal virtual ToolStripMenuItem TSMITransferencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMITransferencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMITransferencias != null)
			{
				_TSMITransferencias.Click -= TSMITransferencias_Click;
			}
			_TSMITransferencias = value;
			if (_TSMITransferencias != null)
			{
				_TSMITransferencias.Click += TSMITransferencias_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRespaldos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRespaldos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRespaldos != null)
			{
				_TSMIRespaldos.Click -= TSMIRespaldos_Click;
			}
			_TSMIRespaldos = value;
			if (_TSMIRespaldos != null)
			{
				_TSMIRespaldos.Click += TSMIRespaldos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEstadistica
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEstadistica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIEstadistica = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIGeneral
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIGeneral != null)
			{
				_TSMIGeneral.Click -= TSMIGeneral_Click;
			}
			_TSMIGeneral = value;
			if (_TSMIGeneral != null)
			{
				_TSMIGeneral.Click += TSMIGeneral_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIValorizada
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIValorizada;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIValorizada != null)
			{
				_TSMIValorizada.Click -= TSMIValorizada_Click;
			}
			_TSMIValorizada = value;
			if (_TSMIValorizada != null)
			{
				_TSMIValorizada.Click += TSMIValorizada_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICalidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICalidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICalidad != null)
			{
				_TSMICalidad.Click -= TSMICalidad_Click;
			}
			_TSMICalidad = value;
			if (_TSMICalidad != null)
			{
				_TSMICalidad.Click += TSMICalidad_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIParametrizacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIParametrizacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIParametrizacion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMISistema
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISistema;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMISistema = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIGlobal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIGlobal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIGlobal != null)
			{
				_TSMIGlobal.Click -= TSMIGlobal_Click;
			}
			_TSMIGlobal = value;
			if (_TSMIGlobal != null)
			{
				_TSMIGlobal.Click += TSMIGlobal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMILocal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMILocal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMILocal != null)
			{
				_TSMILocal.Click -= TSMILocal_Click;
			}
			_TSMILocal = value;
			if (_TSMILocal != null)
			{
				_TSMILocal.Click += TSMILocal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIFormatos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFormatos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIFormatos = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIFormatosInf
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFormatosInf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIFormatosInf != null)
			{
				_TSMIFormatosInf.Click -= TSMIFormatosInf_Click;
			}
			_TSMIFormatosInf = value;
			if (_TSMIFormatosInf != null)
			{
				_TSMIFormatosInf.Click += TSMIFormatosInf_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPlanillas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPlanillas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPlanillas != null)
			{
				_TSMIPlanillas.Click -= TSMIPlanillas_Click;
			}
			_TSMIPlanillas = value;
			if (_TSMIPlanillas != null)
			{
				_TSMIPlanillas.Click += TSMIPlanillas_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRecibos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRecibos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRecibos != null)
			{
				_TSMIRecibos.Click -= TSMIRecibos_Click;
			}
			_TSMIRecibos = value;
			if (_TSMIRecibos != null)
			{
				_TSMIRecibos.Click += TSMIRecibos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEtiquetas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEtiquetas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIEtiquetas != null)
			{
				_TSMIEtiquetas.Click -= TSMIEtiquetas_Click;
			}
			_TSMIEtiquetas = value;
			if (_TSMIEtiquetas != null)
			{
				_TSMIEtiquetas.Click += TSMIEtiquetas_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIDefiniciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIDefiniciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIDefiniciones = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIBasicos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIBasicos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIBasicos != null)
			{
				_TSMIBasicos.Click -= TSMIBasicos_Click;
			}
			_TSMIBasicos = value;
			if (_TSMIBasicos != null)
			{
				_TSMIBasicos.Click += TSMIBasicos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIAdicionales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAdicionales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click -= TSMIAdicionales_Click;
			}
			_TSMIAdicionales = value;
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click += TSMIAdicionales_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConstituyentes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConstituyentes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIConstituyentes != null)
			{
				_TSMIConstituyentes.Click -= TSMIConstituyentes_Click;
			}
			_TSMIConstituyentes = value;
			if (_TSMIConstituyentes != null)
			{
				_TSMIConstituyentes.Click += TSMIConstituyentes_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICostos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICostos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICostos != null)
			{
				_TSMICostos.Click -= TSMICostos_Click;
			}
			_TSMICostos = value;
			if (_TSMICostos != null)
			{
				_TSMICostos.Click += TSMICostos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPredefinidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPredefinidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPredefinidos = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPrestaciones = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestacionesDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestacionesDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPrestacionesDef != null)
			{
				_TSMIPrestacionesDef.Click -= TSMIPrestacionesDef_Click;
			}
			_TSMIPrestacionesDef = value;
			if (_TSMIPrestacionesDef != null)
			{
				_TSMIPrestacionesDef.Click += TSMIPrestacionesDef_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestacionesVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestacionesVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPrestacionesVal != null)
			{
				_TSMIPrestacionesVal.Click -= TSMIPrestacionesVal_Click;
			}
			_TSMIPrestacionesVal = value;
			if (_TSMIPrestacionesVal != null)
			{
				_TSMIPrestacionesVal.Click += TSMIPrestacionesVal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConexion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConexion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIConexion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIAyuda
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAyuda;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAyuda != null)
			{
				_TSMIAyuda.Click -= TSMIAyuda_Click;
			}
			_TSMIAyuda = value;
			if (_TSMIAyuda != null)
			{
				_TSMIAyuda.Click += TSMIAyuda_Click;
			}
		}
	}

	internal virtual Timer Timer
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Timer != null)
			{
				_Timer.Tick -= Timer_Tick;
			}
			_Timer = value;
			if (_Timer != null)
			{
				_Timer.Tick += Timer_Tick;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIUsuarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIUsuarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click -= TSMIUsuarios_Click_1;
			}
			_TSMIUsuarios = value;
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click += TSMIUsuarios_Click_1;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPacientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPacientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPacientes != null)
			{
				_TSMIPacientes.Click -= TSMIPacientes_Click;
			}
			_TSMIPacientes = value;
			if (_TSMIPacientes != null)
			{
				_TSMIPacientes.Click += TSMIPacientes_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIIntercambios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIIntercambios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIIntercambios != null)
			{
				_TSMIIntercambios.Click -= TSMIIntercambios_Click;
			}
			_TSMIIntercambios = value;
			if (_TSMIIntercambios != null)
			{
				_TSMIIntercambios.Click += TSMIIntercambios_Click;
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

	internal virtual System.Windows.Forms.GroupBox GBImportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBImportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBImportar = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCol
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCol;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCol = value;
		}
	}

	internal virtual System.Windows.Forms.Label LFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _LFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LFormato = value;
		}
	}

	internal virtual System.Windows.Forms.Button BRutaO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaO != null)
			{
				_BRutaO.Click -= BRuta_Click;
			}
			_BRutaO = value;
			if (_BRutaO != null)
			{
				_BRutaO.Click += BRuta_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUbicacionO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacionO = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNombreO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreO = value;
		}
	}

	internal virtual System.Windows.Forms.Label LUbicacionO
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUbicacionO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUbicacionO = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNombreO
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNombreO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNombreO = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLis = value;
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

	internal virtual System.Windows.Forms.CheckBox chk
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIEspecifica
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEspecifica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIEspecifica != null)
			{
				_TSMIEspecifica.Click -= TSMIEspecifica_Click;
			}
			_TSMIEspecifica = value;
			if (_TSMIEspecifica != null)
			{
				_TSMIEspecifica.Click += TSMIEspecifica_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConfiguracion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConfiguracion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIConfiguracion != null)
			{
				_TSMIConfiguracion.Click -= TSMIConfiguracion_Click;
			}
			_TSMIConfiguracion = value;
			if (_TSMIConfiguracion != null)
			{
				_TSMIConfiguracion.Click += TSMIConfiguracion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRegistro != null)
			{
				_TSMIRegistro.Click -= TSMIRegistro_Click;
			}
			_TSMIRegistro = value;
			if (_TSMIRegistro != null)
			{
				_TSMIRegistro.Click += TSMIRegistro_Click;
			}
		}
	}

	internal virtual StatusStrip STSPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _STSPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_STSPrincipal = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstacionL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstacionL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstacionL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstacion = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLServidor = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLUsuarioL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLUsuarioL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLUsuarioL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLUsuario = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLFechaL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLFechaL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLFechaL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLFecha = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLHoraL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLHoraL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLHoraL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLHora
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLHora;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLHora = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstadoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstadoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstadoL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstado
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstado = value;
		}
	}

	internal virtual ToolStripProgressBar TSPB
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSPB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSPB = value;
		}
	}

	internal virtual System.Windows.Forms.Button BMenuP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMenuP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMenuP != null)
			{
				_BMenuP.Click -= BMenuP_Click;
			}
			_BMenuP = value;
			if (_BMenuP != null)
			{
				_BMenuP.Click += BMenuP_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIComplementarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIComplementarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click -= TSMIComplementarios_Click;
			}
			_TSMIComplementarios = value;
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click += TSMIComplementarios_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIListados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIListados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIListados != null)
			{
				_TSMIListados.Click -= TSMIListados_Click;
			}
			_TSMIListados = value;
			if (_TSMIListados != null)
			{
				_TSMIListados.Click += TSMIListados_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BExportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BExportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BExportar != null)
			{
				_BExportar.Click -= BExportar_Click;
			}
			_BExportar = value;
			if (_BExportar != null)
			{
				_BExportar.Click += BExportar_Click;
			}
		}
	}

	internal virtual DataGridView DGVFonasa
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVFonasa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVFonasa = value;
		}
	}

	internal virtual System.Windows.Forms.Button BVisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _BVisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BVisible != null)
			{
				_BVisible.Click -= BVisible_Click;
			}
			_BVisible = value;
			if (_BVisible != null)
			{
				_BVisible.Click += BVisible_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRefresco
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRefresco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRefresco != null)
			{
				_TSMIRefresco.Click -= TSMIRefresco_Click;
			}
			_TSMIRefresco = value;
			if (_TSMIRefresco != null)
			{
				_TSMIRefresco.Click += TSMIRefresco_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BRefresco
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRefresco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRefresco != null)
			{
				_BRefresco.Click -= BRefresco_Click;
			}
			_BRefresco = value;
			if (_BRefresco != null)
			{
				_BRefresco.Click += BRefresco_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BImportarLC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImportarLC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImportarLC != null)
			{
				_BImportarLC.Click -= BImportarLC_Click;
			}
			_BImportarLC = value;
			if (_BImportarLC != null)
			{
				_BImportarLC.Click += BImportarLC_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCod
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCod = value;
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

	internal virtual ComboBox CBExamen1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamen1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBExamen1 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BAceptarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarD != null)
			{
				_BAceptarD.Click -= BAceptarD_Click;
			}
			_BAceptarD = value;
			if (_BAceptarD != null)
			{
				_BAceptarD.Click += BAceptarD_Click;
			}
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

	internal virtual System.Windows.Forms.Button BCancelarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarD != null)
			{
				_BCancelarD.Click -= BCancelarD_Click;
			}
			_BCancelarD = value;
			if (_BCancelarD != null)
			{
				_BCancelarD.Click += BCancelarD_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BEliminarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarD != null)
			{
				_BEliminarD.Click -= BEliminarD_Click;
			}
			_BEliminarD = value;
			if (_BEliminarD != null)
			{
				_BEliminarD.Click += BEliminarD_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBValor1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBValor1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBValor1 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BCrearD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearD != null)
			{
				_BCrearD.Click -= BCrearD_Click;
			}
			_BCrearD = value;
			if (_BCrearD != null)
			{
				_BCrearD.Click += BCrearD_Click;
			}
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

	internal virtual DataGridView DGVDescuentos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVDescuentos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVDescuentos = value;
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

	internal virtual System.Windows.Forms.Button BModificarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarD != null)
			{
				_BModificarD.Click -= BModificarD_Click;
			}
			_BModificarD = value;
			if (_BModificarD != null)
			{
				_BModificarD.Click += BModificarD_Click;
			}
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

	internal virtual ComboBox CBExamen2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamen2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBExamen2 = value;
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

	internal virtual System.Windows.Forms.TextBox TBValor2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBValor2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBValor2 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHDual
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDual = value;
		}
	}

	public Menu72_PrestacionesValorizacion()
	{
		Load += Prestaciones_Load;
		Activated += PrestaVal_Activated;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		BindingSourceSel = new BindingSource();
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu72_PrestacionesValorizacion));
		this.PanelE1 = new System.Windows.Forms.Panel();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBPorcF = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBPorcI = new System.Windows.Forms.TextBox();
		this.CBLista = new System.Windows.Forms.ComboBox();
		this._BModificarL = new System.Windows.Forms.Button();
		this._BModificarL.Click += new System.EventHandler(this.BModificarL_Click);
		this.CHBD = new System.Windows.Forms.CheckBox();
		this.DGVListas = new System.Windows.Forms.DataGridView();
		this._BCrearL = new System.Windows.Forms.Button();
		this._BCrearL.Click += new System.EventHandler(this.BCrearL_Click);
		this._BCalcularL = new System.Windows.Forms.Button();
		this._BCalcularL.Click += new System.EventHandler(this.BCalcularL_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this._BEliminarL = new System.Windows.Forms.Button();
		this._BEliminarL.Click += new System.EventHandler(this.BEliminarL_Click);
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BCancelarL = new System.Windows.Forms.Button();
		this._BCancelarL.Click += new System.EventHandler(this.BCancelarL_Click);
		this.TBNumero = new System.Windows.Forms.TextBox();
		this._BAceptarL = new System.Windows.Forms.Button();
		this._BAceptarL.Click += new System.EventHandler(this.BAceptarL_Click);
		this.Label26 = new System.Windows.Forms.Label();
		this._BCancelarE = new System.Windows.Forms.Button();
		this._BCancelarE.Click += new System.EventHandler(this.BCancelarE_Click);
		this._BAceptarE = new System.Windows.Forms.Button();
		this._BAceptarE.Click += new System.EventHandler(this.BAceptarE_Click);
		this._BModificarE = new System.Windows.Forms.Button();
		this._BModificarE.Click += new System.EventHandler(this.BModificarE_Click);
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBIndice = new System.Windows.Forms.TextBox();
		this.TBLista = new System.Windows.Forms.TextBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.CBValor3 = new System.Windows.Forms.ComboBox();
		this.CBValor2 = new System.Windows.Forms.ComboBox();
		this.CBValor1 = new System.Windows.Forms.ComboBox();
		this._CBCondicion3 = new System.Windows.Forms.ComboBox();
		this._CBCondicion3.SelectedIndexChanged += new System.EventHandler(this.CBCondicion3_SelectedIndexChanged);
		this._CBCondicion2 = new System.Windows.Forms.ComboBox();
		this._CBCondicion2.SelectedIndexChanged += new System.EventHandler(this.CBCondicion2_SelectedIndexChanged);
		this._CBCondicion1 = new System.Windows.Forms.ComboBox();
		this._CBCondicion1.SelectedIndexChanged += new System.EventHandler(this.CBCondicion1_SelectedIndexChanged);
		this.Label8 = new System.Windows.Forms.Label();
		this._BModificarR = new System.Windows.Forms.Button();
		this._BModificarR.Click += new System.EventHandler(this.BModificarR_Click);
		this.DGVRelaciones = new System.Windows.Forms.DataGridView();
		this._BCrearR = new System.Windows.Forms.Button();
		this._BCrearR.Click += new System.EventHandler(this.BCrearR_Click);
		this._BEliminarR = new System.Windows.Forms.Button();
		this._BEliminarR.Click += new System.EventHandler(this.BEliminarR_Click);
		this._BCancelarR = new System.Windows.Forms.Button();
		this._BCancelarR.Click += new System.EventHandler(this.BCancelarR_Click);
		this._BAceptarR = new System.Windows.Forms.Button();
		this._BAceptarR.Click += new System.EventHandler(this.BAceptarR_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.DGVSeleccion = new System.Windows.Forms.DataGridView();
		this._DGVExamenes = new System.Windows.Forms.DataGridView();
		this._DGVExamenes.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVExamenes_CellBeginEdit);
		this._BImportar = new System.Windows.Forms.Button();
		this._BImportar.Click += new System.EventHandler(this.BImportar_Click);
		this.MSPrincipal = new System.Windows.Forms.MenuStrip();
		this.TSMISesion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIInicio = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre.Click += new System.EventHandler(this.TSMICierre_Click);
		this._TSMISalida = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISalida.Click += new System.EventHandler(this.TSMISalida_Click);
		this.TSMIPre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones.Click += new System.EventHandler(this.TSMICitaciones_Click);
		this._TSMICotizaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones.Click += new System.EventHandler(this.TSMICotizaciones_Click);
		this.TSMIRutina = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIToma = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIToma.Click += new System.EventHandler(this.TSMIToma_Click);
		this._TSMIRecepcion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRecepcion.Click += new System.EventHandler(this.TSMIRecepcion_Click);
		this._TSMIAtencion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAtencion.Click += new System.EventHandler(this.TSMIAtencion_Click);
		this.TSMIFlujo = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMITransferencias = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMITransferencias.Click += new System.EventHandler(this.TSMITransferencias_Click);
		this._TSMIRespaldos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRespaldos.Click += new System.EventHandler(this.TSMIRespaldos_Click);
		this._TSMIIntercambios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIIntercambios.Click += new System.EventHandler(this.TSMIIntercambios_Click);
		this.TSMIEstadistica = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGeneral = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGeneral.Click += new System.EventHandler(this.TSMIGeneral_Click);
		this._TSMIEspecifica = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIEspecifica.Click += new System.EventHandler(this.TSMIEspecifica_Click);
		this._TSMIValorizada = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIValorizada.Click += new System.EventHandler(this.TSMIValorizada_Click);
		this._TSMICalidad = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICalidad.Click += new System.EventHandler(this.TSMICalidad_Click);
		this.TSMIParametrizacion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMISistema = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGlobal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGlobal.Click += new System.EventHandler(this.TSMIGlobal_Click);
		this._TSMILocal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMILocal.Click += new System.EventHandler(this.TSMILocal_Click);
		this.TSMIFormatos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIFormatosInf = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIFormatosInf.Click += new System.EventHandler(this.TSMIFormatosInf_Click);
		this._TSMIPlanillas = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPlanillas.Click += new System.EventHandler(this.TSMIPlanillas_Click);
		this._TSMIListados = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIListados.Click += new System.EventHandler(this.TSMIListados_Click);
		this._TSMIRecibos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRecibos.Click += new System.EventHandler(this.TSMIRecibos_Click);
		this._TSMIEtiquetas = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIEtiquetas.Click += new System.EventHandler(this.TSMIEtiquetas_Click);
		this.TSMIDefiniciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIBasicos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIBasicos.Click += new System.EventHandler(this.TSMIBasicos_Click);
		this._TSMIConstituyentes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConstituyentes.Click += new System.EventHandler(this.TSMIConstituyentes_Click);
		this._TSMIAdicionales = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAdicionales.Click += new System.EventHandler(this.TSMIAdicionales_Click);
		this._TSMIComplementarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIComplementarios.Click += new System.EventHandler(this.TSMIComplementarios_Click);
		this._TSMICostos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICostos.Click += new System.EventHandler(this.TSMICostos_Click);
		this.TSMIPredefinidos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios.Click += new System.EventHandler(this.TSMIUsuarios_Click_1);
		this._TSMIPacientes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPacientes.Click += new System.EventHandler(this.TSMIPacientes_Click);
		this.TSMIPrestaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesDef = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesDef.Click += new System.EventHandler(this.TSMIPrestacionesDef_Click);
		this._TSMIPrestacionesVal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesVal.Click += new System.EventHandler(this.TSMIPrestacionesVal_Click);
		this.TSMIConexion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion.Click += new System.EventHandler(this.TSMIConfiguracion_Click);
		this._TSMIRegistro = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRegistro.Click += new System.EventHandler(this.TSMIRegistro_Click);
		this._TSMIAyuda = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAyuda.Click += new System.EventHandler(this.TSMIAyuda_Click);
		this._TSMIRefresco = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRefresco.Click += new System.EventHandler(this.TSMIRefresco_Click);
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.GBImportar = new System.Windows.Forms.GroupBox();
		this.TBCod = new System.Windows.Forms.TextBox();
		this._BImportarLC = new System.Windows.Forms.Button();
		this._BImportarLC.Click += new System.EventHandler(this.BImportarLC_Click);
		this._BVisible = new System.Windows.Forms.Button();
		this._BVisible.Click += new System.EventHandler(this.BVisible_Click);
		this.chk = new System.Windows.Forms.CheckBox();
		this.TBLis = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBCol = new System.Windows.Forms.TextBox();
		this.LFormato = new System.Windows.Forms.Label();
		this._BRutaO = new System.Windows.Forms.Button();
		this._BRutaO.Click += new System.EventHandler(this.BRuta_Click);
		this.TBUbicacionO = new System.Windows.Forms.TextBox();
		this.TBNombreO = new System.Windows.Forms.TextBox();
		this.LUbicacionO = new System.Windows.Forms.Label();
		this.LNombreO = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.STSPrincipal = new System.Windows.Forms.StatusStrip();
		this.TSSLEstacionL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstacion = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLServidor = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLUsuarioL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLUsuario = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLFechaL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLFecha = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLHoraL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLHora = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstadoL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstado = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSPB = new System.Windows.Forms.ToolStripProgressBar();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BExportar = new System.Windows.Forms.Button();
		this._BExportar.Click += new System.EventHandler(this.BExportar_Click);
		this.DGVFonasa = new System.Windows.Forms.DataGridView();
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.TBValor2 = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.CBExamen1 = new System.Windows.Forms.ComboBox();
		this._BAceptarD = new System.Windows.Forms.Button();
		this._BAceptarD.Click += new System.EventHandler(this.BAceptarD_Click);
		this.Label17 = new System.Windows.Forms.Label();
		this._BCancelarD = new System.Windows.Forms.Button();
		this._BCancelarD.Click += new System.EventHandler(this.BCancelarD_Click);
		this._BEliminarD = new System.Windows.Forms.Button();
		this._BEliminarD.Click += new System.EventHandler(this.BEliminarD_Click);
		this.TBValor1 = new System.Windows.Forms.TextBox();
		this._BCrearD = new System.Windows.Forms.Button();
		this._BCrearD.Click += new System.EventHandler(this.BCrearD_Click);
		this.Label18 = new System.Windows.Forms.Label();
		this.DGVDescuentos = new System.Windows.Forms.DataGridView();
		this.Label19 = new System.Windows.Forms.Label();
		this._BModificarD = new System.Windows.Forms.Button();
		this._BModificarD.Click += new System.EventHandler(this.BModificarD_Click);
		this.Label21 = new System.Windows.Forms.Label();
		this.CBExamen2 = new System.Windows.Forms.ComboBox();
		this.CHDual = new System.Windows.Forms.CheckBox();
		this.PanelE1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVListas).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVRelaciones).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccion).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).BeginInit();
		this.MSPrincipal.SuspendLayout();
		this.GBImportar.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVFonasa).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVDescuentos).BeginInit();
		this.SuspendLayout();
		this.PanelE1.BackColor = System.Drawing.Color.Transparent;
		this.PanelE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelE1.Controls.Add(this.CHDual);
		this.PanelE1.Controls.Add(this.Label6);
		this.PanelE1.Controls.Add(this.Label3);
		this.PanelE1.Controls.Add(this.Label5);
		this.PanelE1.Controls.Add(this.TBPorcF);
		this.PanelE1.Controls.Add(this.Label4);
		this.PanelE1.Controls.Add(this.TBPorcI);
		this.PanelE1.Controls.Add(this.CBLista);
		this.PanelE1.Controls.Add(this._BModificarL);
		this.PanelE1.Controls.Add(this.CHBD);
		this.PanelE1.Controls.Add(this.DGVListas);
		this.PanelE1.Controls.Add(this._BCrearL);
		this.PanelE1.Controls.Add(this._BCalcularL);
		this.PanelE1.Controls.Add(this.Label2);
		this.PanelE1.Controls.Add(this._BEliminarL);
		this.PanelE1.Controls.Add(this.TBNombre);
		this.PanelE1.Controls.Add(this.Label1);
		this.PanelE1.Controls.Add(this._BCancelarL);
		this.PanelE1.Controls.Add(this.TBNumero);
		this.PanelE1.Controls.Add(this._BAceptarL);
		System.Windows.Forms.Panel panelE = this.PanelE1;
		System.Drawing.Point location = new System.Drawing.Point(32, 39);
		panelE.Location = location;
		this.PanelE1.Name = "PanelE1";
		System.Windows.Forms.Panel panelE2 = this.PanelE1;
		System.Drawing.Size size = new System.Drawing.Size(389, 310);
		panelE2.Size = size;
		this.PanelE1.TabIndex = 60;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(16, 68);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(100, 13);
		label2.Size = size;
		this.Label6.TabIndex = 73;
		this.Label6.Text = "Calcular Valor =";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(254, 93);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(107, 13);
		label4.Size = size;
		this.Label3.TabIndex = 72;
		this.Label3.Text = "% sobre el total )";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(92, 93);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(100, 13);
		label6.Size = size;
		this.Label5.TabIndex = 71;
		this.Label5.Text = "( y luego aplicar";
		this.TBPorcF.BackColor = System.Drawing.SystemColors.Control;
		this.TBPorcF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPorcF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPorcF = this.TBPorcF;
		location = new System.Drawing.Point(199, 89);
		tBPorcF.Location = location;
		this.TBPorcF.MaxLength = 25;
		this.TBPorcF.Name = "TBPorcF";
		this.TBPorcF.ReadOnly = true;
		System.Windows.Forms.TextBox tBPorcF2 = this.TBPorcF;
		size = new System.Drawing.Size(49, 23);
		tBPorcF2.Size = size;
		this.TBPorcF.TabIndex = 70;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(195, 68);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(37, 13);
		label8.Size = size;
		this.Label4.TabIndex = 66;
		this.Label4.Text = "% de";
		this.TBPorcI.BackColor = System.Drawing.SystemColors.Control;
		this.TBPorcI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPorcI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPorcI = this.TBPorcI;
		location = new System.Drawing.Point(143, 64);
		tBPorcI.Location = location;
		this.TBPorcI.MaxLength = 25;
		this.TBPorcI.Name = "TBPorcI";
		this.TBPorcI.ReadOnly = true;
		System.Windows.Forms.TextBox tBPorcI2 = this.TBPorcI;
		size = new System.Drawing.Size(49, 23);
		tBPorcI2.Size = size;
		this.TBPorcI.TabIndex = 59;
		this.CBLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLista.FormattingEnabled = true;
		this.CBLista.Items.AddRange(new object[1] { "Lista 1" });
		System.Windows.Forms.ComboBox cBLista = this.CBLista;
		location = new System.Drawing.Point(238, 65);
		cBLista.Location = location;
		this.CBLista.Name = "CBLista";
		System.Windows.Forms.ComboBox cBLista2 = this.CBLista;
		size = new System.Drawing.Size(81, 21);
		cBLista2.Size = size;
		this.CBLista.TabIndex = 64;
		System.Windows.Forms.Button bModificarL = this._BModificarL;
		location = new System.Drawing.Point(92, 274);
		bModificarL.Location = location;
		this._BModificarL.Name = "BModificarL";
		System.Windows.Forms.Button bModificarL2 = this._BModificarL;
		size = new System.Drawing.Size(67, 24);
		bModificarL2.Size = size;
		this._BModificarL.TabIndex = 61;
		this._BModificarL.Text = "Modificar";
		this._BModificarL.UseVisualStyleBackColor = true;
		this.CHBD.AutoSize = true;
		System.Windows.Forms.CheckBox cHBD = this.CHBD;
		location = new System.Drawing.Point(19, 115);
		cHBD.Location = location;
		this.CHBD.Name = "CHBD";
		System.Windows.Forms.CheckBox cHBD2 = this.CHBD;
		size = new System.Drawing.Size(152, 17);
		cHBD2.Size = size;
		this.CHBD.TabIndex = 62;
		this.CHBD.Text = "Redondear a Decenas";
		this.CHBD.UseVisualStyleBackColor = true;
		this.DGVListas.AllowUserToAddRows = false;
		this.DGVListas.AllowUserToDeleteRows = false;
		this.DGVListas.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVListas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVListas = this.DGVListas;
		location = new System.Drawing.Point(19, 136);
		dGVListas.Location = location;
		this.DGVListas.Name = "DGVListas";
		this.DGVListas.ReadOnly = true;
		this.DGVListas.RowHeadersWidth = 24;
		this.DGVListas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVListas2 = this.DGVListas;
		size = new System.Drawing.Size(350, 133);
		dGVListas2.Size = size;
		this.DGVListas.TabIndex = 59;
		System.Windows.Forms.Button bCrearL = this._BCrearL;
		location = new System.Drawing.Point(19, 274);
		bCrearL.Location = location;
		this._BCrearL.Name = "BCrearL";
		System.Windows.Forms.Button bCrearL2 = this._BCrearL;
		size = new System.Drawing.Size(67, 24);
		bCrearL2.Size = size;
		this._BCrearL.TabIndex = 58;
		this._BCrearL.Text = "Crear";
		this._BCrearL.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCalcularL = this._BCalcularL;
		location = new System.Drawing.Point(304, 274);
		bCalcularL.Location = location;
		this._BCalcularL.Name = "BCalcularL";
		System.Windows.Forms.Button bCalcularL2 = this._BCalcularL;
		size = new System.Drawing.Size(67, 24);
		bCalcularL2.Size = size;
		this._BCalcularL.TabIndex = 63;
		this._BCalcularL.Text = "Calcular";
		this._BCalcularL.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(16, 42);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label10.Size = size;
		this.Label2.TabIndex = 58;
		this.Label2.Text = "Nombre";
		System.Windows.Forms.Button bEliminarL = this._BEliminarL;
		location = new System.Drawing.Point(165, 274);
		bEliminarL.Location = location;
		this._BEliminarL.Name = "BEliminarL";
		System.Windows.Forms.Button bEliminarL2 = this._BEliminarL;
		size = new System.Drawing.Size(67, 24);
		bEliminarL2.Size = size;
		this._BEliminarL.TabIndex = 62;
		this._BEliminarL.Text = "Eliminar";
		this._BEliminarL.UseVisualStyleBackColor = true;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(81, 38);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(158, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 57;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(16, 17);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label1.TabIndex = 56;
		this.Label1.Text = "Número";
		System.Windows.Forms.Button bCancelarL = this._BCancelarL;
		location = new System.Drawing.Point(304, 274);
		bCancelarL.Location = location;
		this._BCancelarL.Name = "BCancelarL";
		System.Windows.Forms.Button bCancelarL2 = this._BCancelarL;
		size = new System.Drawing.Size(67, 24);
		bCancelarL2.Size = size;
		this._BCancelarL.TabIndex = 57;
		this._BCancelarL.Text = "Cancelar";
		this._BCancelarL.UseVisualStyleBackColor = true;
		this._BCancelarL.Visible = false;
		this.TBNumero.BackColor = System.Drawing.SystemColors.Control;
		this.TBNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNumero.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNumero = this.TBNumero;
		location = new System.Drawing.Point(81, 13);
		tBNumero.Location = location;
		this.TBNumero.MaxLength = 5;
		this.TBNumero.Name = "TBNumero";
		this.TBNumero.ReadOnly = true;
		System.Windows.Forms.TextBox tBNumero2 = this.TBNumero;
		size = new System.Drawing.Size(42, 23);
		tBNumero2.Size = size;
		this.TBNumero.TabIndex = 55;
		System.Windows.Forms.Button bAceptarL = this._BAceptarL;
		location = new System.Drawing.Point(231, 274);
		bAceptarL.Location = location;
		this._BAceptarL.Name = "BAceptarL";
		System.Windows.Forms.Button bAceptarL2 = this._BAceptarL;
		size = new System.Drawing.Size(67, 24);
		bAceptarL2.Size = size;
		this._BAceptarL.TabIndex = 56;
		this._BAceptarL.Text = "Aceptar";
		this._BAceptarL.UseVisualStyleBackColor = true;
		this._BAceptarL.Visible = false;
		this.Label26.AutoSize = true;
		this.Label26.BackColor = System.Drawing.Color.Transparent;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label26;
		location = new System.Drawing.Point(40, 31);
		label13.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label14 = this.Label26;
		size = new System.Drawing.Size(149, 13);
		label14.Size = size;
		this.Label26.TabIndex = 61;
		this.Label26.Text = "Listas de Valorización";
		System.Windows.Forms.Button bCancelarE = this._BCancelarE;
		location = new System.Drawing.Point(904, 643);
		bCancelarE.Location = location;
		this._BCancelarE.Name = "BCancelarE";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE;
		size = new System.Drawing.Size(71, 24);
		bCancelarE2.Size = size;
		this._BCancelarE.TabIndex = 64;
		this._BCancelarE.Text = "Cancelar";
		this._BCancelarE.UseVisualStyleBackColor = true;
		this._BCancelarE.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE;
		location = new System.Drawing.Point(827, 643);
		bAceptarE.Location = location;
		this._BAceptarE.Name = "BAceptarE";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE;
		size = new System.Drawing.Size(71, 24);
		bAceptarE2.Size = size;
		this._BAceptarE.TabIndex = 63;
		this._BAceptarE.Text = "Aceptar";
		this._BAceptarE.UseVisualStyleBackColor = true;
		this._BAceptarE.Visible = false;
		System.Windows.Forms.Button bModificarE = this._BModificarE;
		location = new System.Drawing.Point(374, 643);
		bModificarE.Location = location;
		this._BModificarE.Name = "BModificarE";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE;
		size = new System.Drawing.Size(71, 24);
		bModificarE2.Size = size;
		this._BModificarE.TabIndex = 62;
		this._BModificarE.Text = "Modificar";
		this._BModificarE.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(144, 62);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label16.Size = size;
		this.Label13.TabIndex = 99;
		this.Label13.Text = "es";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label12;
		location = new System.Drawing.Point(144, 38);
		label17.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label18 = this.Label12;
		size = new System.Drawing.Size(20, 13);
		label18.Size = size;
		this.Label12.TabIndex = 98;
		this.Label12.Text = "es";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(144, 14);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(20, 13);
		label20.Size = size;
		this.Label7.TabIndex = 97;
		this.Label7.Text = "es";
		this.TBIndice.BackColor = System.Drawing.SystemColors.Control;
		this.TBIndice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIndice.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIndice = this.TBIndice;
		location = new System.Drawing.Point(452, 58);
		tBIndice.Location = location;
		this.TBIndice.MaxLength = 5;
		this.TBIndice.Name = "TBIndice";
		this.TBIndice.ReadOnly = true;
		System.Windows.Forms.TextBox tBIndice2 = this.TBIndice;
		size = new System.Drawing.Size(42, 23);
		tBIndice2.Size = size;
		this.TBIndice.TabIndex = 96;
		this.TBIndice.Visible = false;
		this.TBLista.BackColor = System.Drawing.SystemColors.Control;
		this.TBLista.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLista.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLista = this.TBLista;
		location = new System.Drawing.Point(452, 10);
		tBLista.Location = location;
		this.TBLista.MaxLength = 5;
		this.TBLista.Name = "TBLista";
		this.TBLista.ReadOnly = true;
		System.Windows.Forms.TextBox tBLista2 = this.TBLista;
		size = new System.Drawing.Size(42, 23);
		tBLista2.Size = size;
		this.TBLista.TabIndex = 95;
		this.Label31.AutoSize = true;
		this.Label31.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label31;
		location = new System.Drawing.Point(359, 14);
		label21.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label22 = this.Label31;
		size = new System.Drawing.Size(11, 13);
		label22.Size = size;
		this.Label31.TabIndex = 94;
		this.Label31.Text = ";";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label11;
		location = new System.Drawing.Point(370, 14);
		label23.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label24 = this.Label11;
		size = new System.Drawing.Size(76, 13);
		label24.Size = size;
		this.Label11.TabIndex = 93;
		this.Label11.Text = "ocupar Lista";
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label25;
		location = new System.Drawing.Point(18, 62);
		label25.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label26 = this.Label25;
		size = new System.Drawing.Size(14, 13);
		label26.Size = size;
		this.Label25.TabIndex = 71;
		this.Label25.Text = "y";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label10;
		location = new System.Drawing.Point(18, 38);
		label27.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label28 = this.Label10;
		size = new System.Drawing.Size(14, 13);
		label28.Size = size;
		this.Label10.TabIndex = 70;
		this.Label10.Text = "y";
		this.CBValor3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBValor3.Enabled = false;
		this.CBValor3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBValor = this.CBValor3;
		location = new System.Drawing.Point(167, 59);
		cBValor.Location = location;
		this.CBValor3.Name = "CBValor3";
		System.Windows.Forms.ComboBox cBValor2 = this.CBValor3;
		size = new System.Drawing.Size(186, 21);
		cBValor2.Size = size;
		this.CBValor3.TabIndex = 69;
		this.CBValor2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBValor2.Enabled = false;
		this.CBValor2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBValor3 = this.CBValor2;
		location = new System.Drawing.Point(167, 35);
		cBValor3.Location = location;
		this.CBValor2.Name = "CBValor2";
		System.Windows.Forms.ComboBox cBValor4 = this.CBValor2;
		size = new System.Drawing.Size(186, 21);
		cBValor4.Size = size;
		this.CBValor2.TabIndex = 68;
		this.CBValor1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBValor1.Enabled = false;
		this.CBValor1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBValor5 = this.CBValor1;
		location = new System.Drawing.Point(167, 11);
		cBValor5.Location = location;
		this.CBValor1.Name = "CBValor1";
		System.Windows.Forms.ComboBox cBValor6 = this.CBValor1;
		size = new System.Drawing.Size(186, 21);
		cBValor6.Size = size;
		this.CBValor1.TabIndex = 67;
		this._CBCondicion3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBCondicion3.Enabled = false;
		this._CBCondicion3.FormattingEnabled = true;
		this._CBCondicion3.Items.AddRange(new object[8] { "Categoría", "Centro", "Médico", "Previsión", "Programa", "Sección", "Servicio", "SubSección" });
		System.Windows.Forms.ComboBox cBCondicion = this._CBCondicion3;
		location = new System.Drawing.Point(38, 59);
		cBCondicion.Location = location;
		this._CBCondicion3.Name = "CBCondicion3";
		System.Windows.Forms.ComboBox cBCondicion2 = this._CBCondicion3;
		size = new System.Drawing.Size(103, 21);
		cBCondicion2.Size = size;
		this._CBCondicion3.TabIndex = 66;
		this._CBCondicion2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBCondicion2.Enabled = false;
		this._CBCondicion2.FormattingEnabled = true;
		this._CBCondicion2.Items.AddRange(new object[8] { "Categoría", "Centro", "Médico", "Previsión", "Programa", "Sección", "Servicio", "SubSección" });
		System.Windows.Forms.ComboBox cBCondicion3 = this._CBCondicion2;
		location = new System.Drawing.Point(38, 35);
		cBCondicion3.Location = location;
		this._CBCondicion2.Name = "CBCondicion2";
		System.Windows.Forms.ComboBox cBCondicion4 = this._CBCondicion2;
		size = new System.Drawing.Size(103, 21);
		cBCondicion4.Size = size;
		this._CBCondicion2.TabIndex = 65;
		this._CBCondicion1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBCondicion1.Enabled = false;
		this._CBCondicion1.FormattingEnabled = true;
		this._CBCondicion1.Items.AddRange(new object[8] { "Categoría", "Centro", "Médico", "Previsión", "Programa", "Sección", "Servicio", "SubSección" });
		System.Windows.Forms.ComboBox cBCondicion5 = this._CBCondicion1;
		location = new System.Drawing.Point(38, 11);
		cBCondicion5.Location = location;
		this._CBCondicion1.Name = "CBCondicion1";
		System.Windows.Forms.ComboBox cBCondicion6 = this._CBCondicion1;
		size = new System.Drawing.Size(103, 21);
		cBCondicion6.Size = size;
		this._CBCondicion1.TabIndex = 64;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label8;
		location = new System.Drawing.Point(15, 14);
		label29.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label30 = this.Label8;
		size = new System.Drawing.Size(18, 13);
		label30.Size = size;
		this.Label8.TabIndex = 63;
		this.Label8.Text = "Si";
		System.Windows.Forms.Button bModificarR = this._BModificarR;
		location = new System.Drawing.Point(91, 252);
		bModificarR.Location = location;
		this._BModificarR.Name = "BModificarR";
		System.Windows.Forms.Button bModificarR2 = this._BModificarR;
		size = new System.Drawing.Size(67, 24);
		bModificarR2.Size = size;
		this._BModificarR.TabIndex = 61;
		this._BModificarR.Text = "Modificar";
		this._BModificarR.UseVisualStyleBackColor = true;
		this.DGVRelaciones.AllowUserToAddRows = false;
		this.DGVRelaciones.AllowUserToDeleteRows = false;
		this.DGVRelaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVRelaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRelaciones = this.DGVRelaciones;
		location = new System.Drawing.Point(18, 91);
		dGVRelaciones.Location = location;
		this.DGVRelaciones.Name = "DGVRelaciones";
		this.DGVRelaciones.ReadOnly = true;
		this.DGVRelaciones.RowHeadersWidth = 24;
		this.DGVRelaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVRelaciones2 = this.DGVRelaciones;
		size = new System.Drawing.Size(476, 155);
		dGVRelaciones2.Size = size;
		this.DGVRelaciones.TabIndex = 59;
		System.Windows.Forms.Button bCrearR = this._BCrearR;
		location = new System.Drawing.Point(18, 252);
		bCrearR.Location = location;
		this._BCrearR.Name = "BCrearR";
		System.Windows.Forms.Button bCrearR2 = this._BCrearR;
		size = new System.Drawing.Size(67, 24);
		bCrearR2.Size = size;
		this._BCrearR.TabIndex = 58;
		this._BCrearR.Text = "Crear";
		this._BCrearR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarR = this._BEliminarR;
		location = new System.Drawing.Point(164, 252);
		bEliminarR.Location = location;
		this._BEliminarR.Name = "BEliminarR";
		System.Windows.Forms.Button bEliminarR2 = this._BEliminarR;
		size = new System.Drawing.Size(67, 24);
		bEliminarR2.Size = size;
		this._BEliminarR.TabIndex = 62;
		this._BEliminarR.Text = "Eliminar";
		this._BEliminarR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarR = this._BCancelarR;
		location = new System.Drawing.Point(427, 252);
		bCancelarR.Location = location;
		this._BCancelarR.Name = "BCancelarR";
		System.Windows.Forms.Button bCancelarR2 = this._BCancelarR;
		size = new System.Drawing.Size(67, 24);
		bCancelarR2.Size = size;
		this._BCancelarR.TabIndex = 57;
		this._BCancelarR.Text = "Cancelar";
		this._BCancelarR.UseVisualStyleBackColor = true;
		this._BCancelarR.Visible = false;
		System.Windows.Forms.Button bAceptarR = this._BAceptarR;
		location = new System.Drawing.Point(354, 252);
		bAceptarR.Location = location;
		this._BAceptarR.Name = "BAceptarR";
		System.Windows.Forms.Button bAceptarR2 = this._BAceptarR;
		size = new System.Drawing.Size(67, 24);
		bAceptarR2.Size = size;
		this._BAceptarR.TabIndex = 56;
		this._BAceptarR.Text = "Aceptar";
		this._BAceptarR.UseVisualStyleBackColor = true;
		this._BAceptarR.Visible = false;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._BAplicar);
		this.GroupBox1.Controls.Add(this.DGVSeleccion);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(100, 354);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(260, 188);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 67;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Selección";
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(179, 84);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(71, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 67;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		this.DGVSeleccion.AllowUserToAddRows = false;
		this.DGVSeleccion.AllowUserToDeleteRows = false;
		this.DGVSeleccion.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVSeleccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccion = this.DGVSeleccion;
		location = new System.Drawing.Point(26, 21);
		dGVSeleccion.Location = location;
		this.DGVSeleccion.Name = "DGVSeleccion";
		this.DGVSeleccion.RowHeadersWidth = 24;
		this.DGVSeleccion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVSeleccion2 = this.DGVSeleccion;
		size = new System.Drawing.Size(140, 155);
		dGVSeleccion2.Size = size;
		this.DGVSeleccion.TabIndex = 66;
		this._DGVExamenes.AllowUserToAddRows = false;
		this._DGVExamenes.AllowUserToDeleteRows = false;
		this._DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this._DGVExamenes;
		location = new System.Drawing.Point(374, 361);
		dGVExamenes.Location = location;
		this._DGVExamenes.Name = "DGVExamenes";
		this._DGVExamenes.ReadOnly = true;
		this._DGVExamenes.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVExamenes2 = this._DGVExamenes;
		size = new System.Drawing.Size(601, 276);
		dGVExamenes2.Size = size;
		this._DGVExamenes.TabIndex = 68;
		System.Windows.Forms.Button bImportar = this._BImportar;
		location = new System.Drawing.Point(241, 65);
		bImportar.Location = location;
		this._BImportar.Name = "BImportar";
		System.Windows.Forms.Button bImportar2 = this._BImportar;
		size = new System.Drawing.Size(71, 24);
		bImportar2.Size = size;
		this._BImportar.TabIndex = 69;
		this._BImportar.Text = "Importar";
		this._BImportar.UseVisualStyleBackColor = true;
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[11]
		{
			this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda,
			this._TSMIRefresco
		});
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 70;
		this.MSPrincipal.Text = "MenuStrip1";
		this.TSMISesion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.TSMIInicio, this._TSMICierre, this._TSMISalida });
		this.TSMISesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSMISesion.Name = "TSMISesion";
		this.TSMISesion.ShortcutKeys = System.Windows.Forms.Keys.F10 | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem tSMISesion = this.TSMISesion;
		size = new System.Drawing.Size(62, 20);
		tSMISesion.Size = size;
		this.TSMISesion.Text = "Sesión";
		this.TSMIInicio.Enabled = false;
		this.TSMIInicio.Name = "TSMIInicio";
		System.Windows.Forms.ToolStripMenuItem tSMIInicio = this.TSMIInicio;
		size = new System.Drawing.Size(115, 22);
		tSMIInicio.Size = size;
		this.TSMIInicio.Text = "Inicio";
		this._TSMICierre.Name = "TSMICierre";
		System.Windows.Forms.ToolStripMenuItem tSMICierre = this._TSMICierre;
		size = new System.Drawing.Size(115, 22);
		tSMICierre.Size = size;
		this._TSMICierre.Text = "Cierre";
		this._TSMISalida.Name = "TSMISalida";
		System.Windows.Forms.ToolStripMenuItem tSMISalida = this._TSMISalida;
		size = new System.Drawing.Size(115, 22);
		tSMISalida.Size = size;
		this._TSMISalida.Text = "Salida";
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICitaciones, this._TSMICotizaciones });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(104, 20);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(58, 20);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(219, 22);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(219, 22);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(219, 22);
		tSMIAtencion.Size = size;
		this._TSMIAtencion.Text = "Atención";
		this.TSMIFlujo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMITransferencias, this._TSMIRespaldos, this._TSMIIntercambios });
		this.TSMIFlujo.Name = "TSMIFlujo";
		System.Windows.Forms.ToolStripMenuItem tSMIFlujo = this.TSMIFlujo;
		size = new System.Drawing.Size(89, 20);
		tSMIFlujo.Size = size;
		this.TSMIFlujo.Text = "Movimiento";
		this._TSMITransferencias.Name = "TSMITransferencias";
		System.Windows.Forms.ToolStripMenuItem tSMITransferencias = this._TSMITransferencias;
		size = new System.Drawing.Size(166, 22);
		tSMITransferencias.Size = size;
		this._TSMITransferencias.Text = "Transferencias";
		this._TSMIRespaldos.Name = "TSMIRespaldos";
		System.Windows.Forms.ToolStripMenuItem tSMIRespaldos = this._TSMIRespaldos;
		size = new System.Drawing.Size(166, 22);
		tSMIRespaldos.Size = size;
		this._TSMIRespaldos.Text = "Respaldos";
		this._TSMIIntercambios.Name = "TSMIIntercambios";
		System.Windows.Forms.ToolStripMenuItem tSMIIntercambios = this._TSMIIntercambios;
		size = new System.Drawing.Size(166, 22);
		tSMIIntercambios.Size = size;
		this._TSMIIntercambios.Text = "Intercambios";
		this.TSMIEstadistica.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIGeneral, this._TSMIEspecifica, this._TSMIValorizada, this._TSMICalidad });
		this.TSMIEstadistica.Name = "TSMIEstadistica";
		System.Windows.Forms.ToolStripMenuItem tSMIEstadistica = this.TSMIEstadistica;
		size = new System.Drawing.Size(86, 20);
		tSMIEstadistica.Size = size;
		this.TSMIEstadistica.Text = "Estadística";
		this._TSMIGeneral.Name = "TSMIGeneral";
		System.Windows.Forms.ToolStripMenuItem tSMIGeneral = this._TSMIGeneral;
		size = new System.Drawing.Size(187, 22);
		tSMIGeneral.Size = size;
		this._TSMIGeneral.Text = "General";
		this._TSMIEspecifica.Name = "TSMIEspecifica";
		System.Windows.Forms.ToolStripMenuItem tSMIEspecifica = this._TSMIEspecifica;
		size = new System.Drawing.Size(187, 22);
		tSMIEspecifica.Size = size;
		this._TSMIEspecifica.Text = "Específica";
		this._TSMIValorizada.Name = "TSMIValorizada";
		System.Windows.Forms.ToolStripMenuItem tSMIValorizada = this._TSMIValorizada;
		size = new System.Drawing.Size(187, 22);
		tSMIValorizada.Size = size;
		this._TSMIValorizada.Text = "Valorizada";
		this._TSMICalidad.Name = "TSMICalidad";
		System.Windows.Forms.ToolStripMenuItem tSMICalidad = this._TSMICalidad;
		size = new System.Drawing.Size(187, 22);
		tSMICalidad.Size = size;
		this._TSMICalidad.Text = "Control de Calidad";
		this.TSMIParametrizacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.TSMISistema, this.TSMIFormatos });
		this.TSMIParametrizacion.Name = "TSMIParametrizacion";
		System.Windows.Forms.ToolStripMenuItem tSMIParametrizacion = this.TSMIParametrizacion;
		size = new System.Drawing.Size(117, 20);
		tSMIParametrizacion.Size = size;
		this.TSMIParametrizacion.Text = "Parametrización";
		this.TSMISistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIGlobal, this._TSMILocal });
		this.TSMISistema.Name = "TSMISistema";
		System.Windows.Forms.ToolStripMenuItem tSMISistema = this.TSMISistema;
		size = new System.Drawing.Size(133, 22);
		tSMISistema.Size = size;
		this.TSMISistema.Text = "Sistema";
		this._TSMIGlobal.Name = "TSMIGlobal";
		System.Windows.Forms.ToolStripMenuItem tSMIGlobal = this._TSMIGlobal;
		size = new System.Drawing.Size(201, 22);
		tSMIGlobal.Size = size;
		this._TSMIGlobal.Text = "Configuración Global";
		this._TSMILocal.Name = "TSMILocal";
		System.Windows.Forms.ToolStripMenuItem tSMILocal = this._TSMILocal;
		size = new System.Drawing.Size(201, 22);
		tSMILocal.Size = size;
		this._TSMILocal.Text = "Configuración Local";
		this.TSMIFormatos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._TSMIFormatosInf, this._TSMIPlanillas, this._TSMIListados, this._TSMIRecibos, this._TSMIEtiquetas });
		this.TSMIFormatos.Name = "TSMIFormatos";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatos = this.TSMIFormatos;
		size = new System.Drawing.Size(133, 22);
		tSMIFormatos.Size = size;
		this.TSMIFormatos.Text = "Formatos";
		this._TSMIFormatosInf.Name = "TSMIFormatosInf";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatosInf = this._TSMIFormatosInf;
		size = new System.Drawing.Size(218, 22);
		tSMIFormatosInf.Size = size;
		this._TSMIFormatosInf.Text = "Informes de Resultados";
		this._TSMIPlanillas.Name = "TSMIPlanillas";
		System.Windows.Forms.ToolStripMenuItem tSMIPlanillas = this._TSMIPlanillas;
		size = new System.Drawing.Size(218, 22);
		tSMIPlanillas.Size = size;
		this._TSMIPlanillas.Text = "Planillas de Trabajo";
		this._TSMIListados.Name = "TSMIListados";
		System.Windows.Forms.ToolStripMenuItem tSMIListados = this._TSMIListados;
		size = new System.Drawing.Size(218, 22);
		tSMIListados.Size = size;
		this._TSMIListados.Text = "Listados Resumen";
		this._TSMIRecibos.Name = "TSMIRecibos";
		System.Windows.Forms.ToolStripMenuItem tSMIRecibos = this._TSMIRecibos;
		size = new System.Drawing.Size(218, 22);
		tSMIRecibos.Size = size;
		this._TSMIRecibos.Text = "Recibos";
		this._TSMIEtiquetas.Name = "TSMIEtiquetas";
		System.Windows.Forms.ToolStripMenuItem tSMIEtiquetas = this._TSMIEtiquetas;
		size = new System.Drawing.Size(218, 22);
		tSMIEtiquetas.Size = size;
		this._TSMIEtiquetas.Text = "Etiquetas";
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this._TSMIComplementarios, this._TSMICostos, this.TSMIPredefinidos, this._TSMIUsuarios, this._TSMIPacientes });
		this.TSMIDefiniciones.Name = "TSMIDefiniciones";
		System.Windows.Forms.ToolStripMenuItem tSMIDefiniciones = this.TSMIDefiniciones;
		size = new System.Drawing.Size(94, 20);
		tSMIDefiniciones.Size = size;
		this.TSMIDefiniciones.Text = "Definiciones";
		this._TSMIBasicos.Name = "TSMIBasicos";
		System.Windows.Forms.ToolStripMenuItem tSMIBasicos = this._TSMIBasicos;
		size = new System.Drawing.Size(249, 22);
		tSMIBasicos.Size = size;
		this._TSMIBasicos.Text = "Elementos Básicos";
		this._TSMIConstituyentes.Name = "TSMIConstituyentes";
		System.Windows.Forms.ToolStripMenuItem tSMIConstituyentes = this._TSMIConstituyentes;
		size = new System.Drawing.Size(249, 22);
		tSMIConstituyentes.Size = size;
		this._TSMIConstituyentes.Text = "Elementos Constituyentes";
		this._TSMIAdicionales.Name = "TSMIAdicionales";
		System.Windows.Forms.ToolStripMenuItem tSMIAdicionales = this._TSMIAdicionales;
		size = new System.Drawing.Size(249, 22);
		tSMIAdicionales.Size = size;
		this._TSMIAdicionales.Text = "Elementos Adicionales";
		this._TSMIComplementarios.Name = "TSMIComplementarios";
		System.Windows.Forms.ToolStripMenuItem tSMIComplementarios = this._TSMIComplementarios;
		size = new System.Drawing.Size(249, 22);
		tSMIComplementarios.Size = size;
		this._TSMIComplementarios.Text = "Elementos Complementarios";
		this._TSMICostos.Name = "TSMICostos";
		System.Windows.Forms.ToolStripMenuItem tSMICostos = this._TSMICostos;
		size = new System.Drawing.Size(249, 22);
		tSMICostos.Size = size;
		this._TSMICostos.Text = "Elementos de Costos";
		this.TSMIPredefinidos.Name = "TSMIPredefinidos";
		System.Windows.Forms.ToolStripMenuItem tSMIPredefinidos = this.TSMIPredefinidos;
		size = new System.Drawing.Size(249, 22);
		tSMIPredefinidos.Size = size;
		this.TSMIPredefinidos.Text = "Resultados Predefinidos";
		this.TSMIPredefinidos.Visible = false;
		this._TSMIUsuarios.Name = "TSMIUsuarios";
		System.Windows.Forms.ToolStripMenuItem tSMIUsuarios = this._TSMIUsuarios;
		size = new System.Drawing.Size(249, 22);
		tSMIUsuarios.Size = size;
		this._TSMIUsuarios.Text = "Usuarios";
		this._TSMIPacientes.Name = "TSMIPacientes";
		System.Windows.Forms.ToolStripMenuItem tSMIPacientes = this._TSMIPacientes;
		size = new System.Drawing.Size(249, 22);
		tSMIPacientes.Size = size;
		this._TSMIPacientes.Text = "Pacientes";
		this.TSMIPrestaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIPrestacionesDef, this._TSMIPrestacionesVal });
		this.TSMIPrestaciones.Name = "TSMIPrestaciones";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestaciones = this.TSMIPrestaciones;
		size = new System.Drawing.Size(99, 20);
		tSMIPrestaciones.Size = size;
		this.TSMIPrestaciones.Text = "Prestaciones";
		this._TSMIPrestacionesDef.Name = "TSMIPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesDef = this._TSMIPrestacionesDef;
		size = new System.Drawing.Size(150, 22);
		tSMIPrestacionesDef.Size = size;
		this._TSMIPrestacionesDef.Text = "Definición";
		this._TSMIPrestacionesVal.Enabled = false;
		this._TSMIPrestacionesVal.Name = "TSMIPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesVal = this._TSMIPrestacionesVal;
		size = new System.Drawing.Size(150, 22);
		tSMIPrestacionesVal.Size = size;
		this._TSMIPrestacionesVal.Text = "Valorización";
		this.TSMIConexion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIConfiguracion, this._TSMIRegistro });
		this.TSMIConexion.Name = "TSMIConexion";
		System.Windows.Forms.ToolStripMenuItem tSMIConexion = this.TSMIConexion;
		size = new System.Drawing.Size(126, 20);
		tSMIConexion.Size = size;
		this.TSMIConexion.Text = "AutoAnalizadores";
		this._TSMIConfiguracion.Name = "TSMIConfiguracion";
		System.Windows.Forms.ToolStripMenuItem tSMIConfiguracion = this._TSMIConfiguracion;
		size = new System.Drawing.Size(234, 22);
		tSMIConfiguracion.Size = size;
		this._TSMIConfiguracion.Text = "Configuración";
		this._TSMIRegistro.Name = "TSMIRegistro";
		System.Windows.Forms.ToolStripMenuItem tSMIRegistro = this._TSMIRegistro;
		size = new System.Drawing.Size(234, 22);
		tSMIRegistro.Size = size;
		this._TSMIRegistro.Text = "Registro de Comunicación";
		this._TSMIAyuda.Name = "TSMIAyuda";
		System.Windows.Forms.ToolStripMenuItem tSMIAyuda = this._TSMIAyuda;
		size = new System.Drawing.Size(59, 20);
		tSMIAyuda.Size = size;
		this._TSMIAyuda.Text = "Ayuda";
		this._TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this._TSMIRefresco;
		size = new System.Drawing.Size(34, 20);
		tSMIRefresco.Size = size;
		this._TSMIRefresco.Text = "@";
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.GBImportar.BackColor = System.Drawing.Color.Transparent;
		this.GBImportar.Controls.Add(this.TBCod);
		this.GBImportar.Controls.Add(this._BImportarLC);
		this.GBImportar.Controls.Add(this._BVisible);
		this.GBImportar.Controls.Add(this.chk);
		this.GBImportar.Controls.Add(this.TBLis);
		this.GBImportar.Controls.Add(this.Label14);
		this.GBImportar.Controls.Add(this.TBCol);
		this.GBImportar.Controls.Add(this._BImportar);
		this.GBImportar.Controls.Add(this.LFormato);
		this.GBImportar.Controls.Add(this._BRutaO);
		this.GBImportar.Controls.Add(this.TBUbicacionO);
		this.GBImportar.Controls.Add(this.TBNombreO);
		this.GBImportar.Controls.Add(this.LUbicacionO);
		this.GBImportar.Controls.Add(this.LNombreO);
		this.GBImportar.Controls.Add(this.Label15);
		System.Windows.Forms.GroupBox gBImportar = this.GBImportar;
		location = new System.Drawing.Point(32, 544);
		gBImportar.Location = location;
		this.GBImportar.Name = "GBImportar";
		System.Windows.Forms.GroupBox gBImportar2 = this.GBImportar;
		size = new System.Drawing.Size(328, 101);
		gBImportar2.Size = size;
		this.GBImportar.TabIndex = 92;
		this.GBImportar.TabStop = false;
		this.TBCod.BackColor = System.Drawing.SystemColors.Control;
		this.TBCod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCod.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCod = this.TBCod;
		location = new System.Drawing.Point(76, 65);
		tBCod.Location = location;
		this.TBCod.MaxLength = 50;
		this.TBCod.Name = "TBCod";
		System.Windows.Forms.TextBox tBCod2 = this.TBCod;
		size = new System.Drawing.Size(36, 23);
		tBCod2.Size = size;
		this.TBCod.TabIndex = 73;
		this.TBCod.Text = "1";
		this.TBCod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Button bImportarLC = this._BImportarLC;
		location = new System.Drawing.Point(241, 65);
		bImportarLC.Location = location;
		this._BImportarLC.Name = "BImportarLC";
		System.Windows.Forms.Button bImportarLC2 = this._BImportarLC;
		size = new System.Drawing.Size(71, 24);
		bImportarLC2.Size = size;
		this._BImportarLC.TabIndex = 72;
		this._BImportarLC.Text = "Importar";
		this._BImportarLC.UseVisualStyleBackColor = true;
		this._BImportarLC.Visible = false;
		this._BVisible.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bVisible = this._BVisible;
		location = new System.Drawing.Point(284, 38);
		bVisible.Location = location;
		this._BVisible.Name = "BVisible";
		System.Windows.Forms.Button bVisible2 = this._BVisible;
		size = new System.Drawing.Size(28, 25);
		bVisible2.Size = size;
		this._BVisible.TabIndex = 71;
		this._BVisible.Text = "?";
		this._BVisible.UseVisualStyleBackColor = true;
		this.chk.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chk;
		location = new System.Drawing.Point(243, 16);
		checkBox.Location = location;
		this.chk.Name = "chk";
		System.Windows.Forms.CheckBox checkBox2 = this.chk;
		size = new System.Drawing.Size(78, 17);
		checkBox2.Size = size;
		this.chk.TabIndex = 70;
		this.chk.Text = "Codigo/3";
		this.chk.UseVisualStyleBackColor = true;
		this.TBLis.BackColor = System.Drawing.SystemColors.Control;
		this.TBLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLis.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLis = this.TBLis;
		location = new System.Drawing.Point(199, 65);
		tBLis.Location = location;
		this.TBLis.MaxLength = 50;
		this.TBLis.Name = "TBLis";
		System.Windows.Forms.TextBox tBLis2 = this.TBLis;
		size = new System.Drawing.Size(36, 23);
		tBLis2.Size = size;
		this.TBLis.TabIndex = 67;
		this.TBLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label14;
		location = new System.Drawing.Point(167, 69);
		label31.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label32 = this.Label14;
		size = new System.Drawing.Size(33, 13);
		label32.Size = size;
		this.Label14.TabIndex = 66;
		this.Label14.Text = "Lista";
		this.TBCol.BackColor = System.Drawing.SystemColors.Control;
		this.TBCol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCol.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCol = this.TBCol;
		location = new System.Drawing.Point(115, 65);
		tBCol.Location = location;
		this.TBCol.MaxLength = 50;
		this.TBCol.Name = "TBCol";
		System.Windows.Forms.TextBox tBCol2 = this.TBCol;
		size = new System.Drawing.Size(36, 23);
		tBCol2.Size = size;
		this.TBCol.TabIndex = 65;
		this.TBCol.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LFormato.AutoSize = true;
		System.Windows.Forms.Label lFormato = this.LFormato;
		location = new System.Drawing.Point(13, 69);
		lFormato.Location = location;
		this.LFormato.Name = "LFormato";
		System.Windows.Forms.Label lFormato2 = this.LFormato;
		size = new System.Drawing.Size(58, 13);
		lFormato2.Size = size;
		this.LFormato.TabIndex = 64;
		this.LFormato.Text = "Columna";
		this._BRutaO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaO = this._BRutaO;
		location = new System.Drawing.Point(241, 38);
		bRutaO.Location = location;
		this._BRutaO.Name = "BRutaO";
		System.Windows.Forms.Button bRutaO2 = this._BRutaO;
		size = new System.Drawing.Size(28, 25);
		bRutaO2.Size = size;
		this._BRutaO.TabIndex = 62;
		this._BRutaO.Text = "...";
		this._BRutaO.UseVisualStyleBackColor = true;
		this.TBUbicacionO.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacionO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacionO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionO = this.TBUbicacionO;
		location = new System.Drawing.Point(76, 39);
		tBUbicacionO.Location = location;
		this.TBUbicacionO.MaxLength = 50;
		this.TBUbicacionO.Name = "TBUbicacionO";
		System.Windows.Forms.TextBox tBUbicacionO2 = this.TBUbicacionO;
		size = new System.Drawing.Size(159, 23);
		tBUbicacionO2.Size = size;
		this.TBUbicacionO.TabIndex = 51;
		this.TBNombreO.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreO = this.TBNombreO;
		location = new System.Drawing.Point(76, 13);
		tBNombreO.Location = location;
		this.TBNombreO.MaxLength = 50;
		this.TBNombreO.Name = "TBNombreO";
		System.Windows.Forms.TextBox tBNombreO2 = this.TBNombreO;
		size = new System.Drawing.Size(159, 23);
		tBNombreO2.Size = size;
		this.TBNombreO.TabIndex = 50;
		this.LUbicacionO.AutoSize = true;
		System.Windows.Forms.Label lUbicacionO = this.LUbicacionO;
		location = new System.Drawing.Point(11, 43);
		lUbicacionO.Location = location;
		this.LUbicacionO.Name = "LUbicacionO";
		System.Windows.Forms.Label lUbicacionO2 = this.LUbicacionO;
		size = new System.Drawing.Size(61, 13);
		lUbicacionO2.Size = size;
		this.LUbicacionO.TabIndex = 49;
		this.LUbicacionO.Text = "Ubicación";
		this.LNombreO.AutoSize = true;
		System.Windows.Forms.Label lNombreO = this.LNombreO;
		location = new System.Drawing.Point(13, 17);
		lNombreO.Location = location;
		this.LNombreO.Name = "LNombreO";
		System.Windows.Forms.Label lNombreO2 = this.LNombreO;
		size = new System.Drawing.Size(52, 13);
		lNombreO2.Size = size;
		this.LNombreO.TabIndex = 47;
		this.LNombreO.Text = "Nombre";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Centaur", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label15;
		location = new System.Drawing.Point(77, 86);
		label33.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label34 = this.Label15;
		size = new System.Drawing.Size(70, 15);
		label34.Size = size;
		this.Label15.TabIndex = 74;
		this.Label15.Text = "código    valor";
		this.STSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.STSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.STSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.TSSLEstacionL, this.TSSLEstacion, this.TSSLServidor, this.TSSLUsuarioL, this.TSSLUsuario, this.TSSLFechaL, this.TSSLFecha, this.TSSLHoraL, this.TSSLHora, this.TSSLEstadoL,
			this.TSSLEstado, this.TSPB
		});
		System.Windows.Forms.StatusStrip sTSPrincipal = this.STSPrincipal;
		location = new System.Drawing.Point(0, 677);
		sTSPrincipal.Location = location;
		this.STSPrincipal.Name = "STSPrincipal";
		this.STSPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
		System.Windows.Forms.StatusStrip sTSPrincipal2 = this.STSPrincipal;
		size = new System.Drawing.Size(1008, 25);
		sTSPrincipal2.Size = size;
		this.STSPrincipal.Stretch = false;
		this.STSPrincipal.TabIndex = 183;
		this.STSPrincipal.Text = "StatusStrip1";
		this.TSSLEstacionL.AutoSize = false;
		this.TSSLEstacionL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacionL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacionL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacionL.Name = "TSSLEstacionL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacionL = this.TSSLEstacionL;
		size = new System.Drawing.Size(65, 20);
		tSSLEstacionL.Size = size;
		this.TSSLEstacionL.Text = "Estación:";
		this.TSSLEstacionL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstacion.AutoSize = false;
		this.TSSLEstacion.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacion.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacion.Name = "TSSLEstacion";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacion = this.TSSLEstacion;
		size = new System.Drawing.Size(30, 20);
		tSSLEstacion.Size = size;
		this.TSSLEstacion.Text = "nn";
		this.TSSLEstacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLServidor.AutoSize = false;
		this.TSSLServidor.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLServidor.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLServidor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLServidor.Name = "TSSLServidor";
		System.Windows.Forms.ToolStripStatusLabel tSSLServidor = this.TSSLServidor;
		size = new System.Drawing.Size(35, 20);
		tSSLServidor.Size = size;
		this.TSSLServidor.Text = "?";
		this.TSSLServidor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLUsuarioL.AutoSize = false;
		this.TSSLUsuarioL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLUsuarioL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLUsuarioL.Name = "TSSLUsuarioL";
		System.Windows.Forms.ToolStripStatusLabel tSSLUsuarioL = this.TSSLUsuarioL;
		size = new System.Drawing.Size(60, 20);
		tSSLUsuarioL.Size = size;
		this.TSSLUsuarioL.Text = "Usuario:";
		this.TSSLUsuarioL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLUsuario.AutoSize = false;
		this.TSSLUsuario.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLUsuario.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLUsuario.Name = "TSSLUsuario";
		System.Windows.Forms.ToolStripStatusLabel tSSLUsuario = this.TSSLUsuario;
		size = new System.Drawing.Size(140, 20);
		tSSLUsuario.Size = size;
		this.TSSLUsuario.Text = "???";
		this.TSSLUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLFechaL.AutoSize = false;
		this.TSSLFechaL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLFechaL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLFechaL.Name = "TSSLFechaL";
		System.Windows.Forms.ToolStripStatusLabel tSSLFechaL = this.TSSLFechaL;
		size = new System.Drawing.Size(50, 20);
		tSSLFechaL.Size = size;
		this.TSSLFechaL.Text = "Fecha:";
		this.TSSLFechaL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLFecha.AutoSize = false;
		this.TSSLFecha.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLFecha.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLFecha.Name = "TSSLFecha";
		System.Windows.Forms.ToolStripStatusLabel tSSLFecha = this.TSSLFecha;
		size = new System.Drawing.Size(80, 20);
		tSSLFecha.Size = size;
		this.TSSLFecha.Text = "10/10/2012";
		this.TSSLFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLHoraL.AutoSize = false;
		this.TSSLHoraL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLHoraL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLHoraL.Name = "TSSLHoraL";
		System.Windows.Forms.ToolStripStatusLabel tSSLHoraL = this.TSSLHoraL;
		size = new System.Drawing.Size(60, 20);
		tSSLHoraL.Size = size;
		this.TSSLHoraL.Text = "Sesión:";
		this.TSSLHoraL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLHora.AutoSize = false;
		this.TSSLHora.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLHora.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLHora.Name = "TSSLHora";
		System.Windows.Forms.ToolStripStatusLabel tSSLHora = this.TSSLHora;
		size = new System.Drawing.Size(60, 20);
		tSSLHora.Size = size;
		this.TSSLHora.Text = "0:00:00";
		this.TSSLHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstadoL.AutoSize = false;
		this.TSSLEstadoL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstadoL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstadoL.Name = "TSSLEstadoL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstadoL = this.TSSLEstadoL;
		size = new System.Drawing.Size(60, 20);
		tSSLEstadoL.Size = size;
		this.TSSLEstadoL.Text = "Estado:";
		this.TSSLEstadoL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstado.AutoSize = false;
		this.TSSLEstado.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstado.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstado.Name = "TSSLEstado";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstado = this.TSSLEstado;
		size = new System.Drawing.Size(150, 20);
		tSSLEstado.Size = size;
		this.TSSLEstado.Text = "?";
		this.TSSLEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSPB.AutoSize = false;
		this.TSPB.MarqueeAnimationSpeed = 1;
		this.TSPB.Name = "TSPB";
		System.Windows.Forms.ToolStripProgressBar tSPB = this.TSPB;
		size = new System.Drawing.Size(200, 19);
		tSPB.Size = size;
		this._BMenuP.BackColor = System.Drawing.Color.WhiteSmoke;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 2);
		bMenuP.Location = location;
		this._BMenuP.Name = "BMenuP";
		System.Windows.Forms.Button bMenuP2 = this._BMenuP;
		size = new System.Drawing.Size(124, 24);
		bMenuP2.Size = size;
		this._BMenuP.TabIndex = 220;
		this._BMenuP.Tag = "";
		this._BMenuP.Text = "Ir a Menú Principal";
		this._BMenuP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMenuP.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button bExportar = this._BExportar;
		location = new System.Drawing.Point(475, 643);
		bExportar.Location = location;
		this._BExportar.Name = "BExportar";
		System.Windows.Forms.Button bExportar2 = this._BExportar;
		size = new System.Drawing.Size(71, 24);
		bExportar2.Size = size;
		this._BExportar.TabIndex = 221;
		this._BExportar.Text = "Exportar";
		this._BExportar.UseVisualStyleBackColor = true;
		this.DGVFonasa.AllowUserToAddRows = false;
		this.DGVFonasa.AllowUserToDeleteRows = false;
		this.DGVFonasa.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVFonasa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVFonasa = this.DGVFonasa;
		location = new System.Drawing.Point(32, 361);
		dGVFonasa.Location = location;
		this.DGVFonasa.Name = "DGVFonasa";
		this.DGVFonasa.ReadOnly = true;
		System.Windows.Forms.DataGridView dGVFonasa2 = this.DGVFonasa;
		size = new System.Drawing.Size(328, 179);
		dGVFonasa2.Size = size;
		this.DGVFonasa.TabIndex = 222;
		this.DGVFonasa.Visible = false;
		this._BRefresco.BackColor = System.Drawing.Color.Honeydew;
		this._BRefresco.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRefresco = this._BRefresco;
		location = new System.Drawing.Point(960, 2);
		bRefresco.Location = location;
		this._BRefresco.Name = "BRefresco";
		System.Windows.Forms.Button bRefresco2 = this._BRefresco;
		size = new System.Drawing.Size(37, 24);
		bRefresco2.Size = size;
		this._BRefresco.TabIndex = 223;
		this._BRefresco.Tag = "";
		this._BRefresco.Text = "@";
		this._BRefresco.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BRefresco.UseVisualStyleBackColor = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(454, 42);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(525, 311);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 224;
		this.TabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TabPage1.Controls.Add(this.Label13);
		this.TabPage1.Controls.Add(this._CBCondicion1);
		this.TabPage1.Controls.Add(this.Label12);
		this.TabPage1.Controls.Add(this._BAceptarR);
		this.TabPage1.Controls.Add(this.Label7);
		this.TabPage1.Controls.Add(this._BCancelarR);
		this.TabPage1.Controls.Add(this.TBIndice);
		this.TabPage1.Controls.Add(this._BEliminarR);
		this.TabPage1.Controls.Add(this.TBLista);
		this.TabPage1.Controls.Add(this._BCrearR);
		this.TabPage1.Controls.Add(this.Label31);
		this.TabPage1.Controls.Add(this.DGVRelaciones);
		this.TabPage1.Controls.Add(this.Label11);
		this.TabPage1.Controls.Add(this._BModificarR);
		this.TabPage1.Controls.Add(this.Label25);
		this.TabPage1.Controls.Add(this.Label8);
		this.TabPage1.Controls.Add(this.Label10);
		this.TabPage1.Controls.Add(this._CBCondicion2);
		this.TabPage1.Controls.Add(this.CBValor3);
		this.TabPage1.Controls.Add(this._CBCondicion3);
		this.TabPage1.Controls.Add(this.CBValor2);
		this.TabPage1.Controls.Add(this.CBValor1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(517, 285);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Determinación de Lista";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TabPage2.Controls.Add(this.TBValor2);
		this.TabPage2.Controls.Add(this.Label9);
		this.TabPage2.Controls.Add(this.CBExamen1);
		this.TabPage2.Controls.Add(this._BAceptarD);
		this.TabPage2.Controls.Add(this.Label17);
		this.TabPage2.Controls.Add(this._BCancelarD);
		this.TabPage2.Controls.Add(this._BEliminarD);
		this.TabPage2.Controls.Add(this.TBValor1);
		this.TabPage2.Controls.Add(this._BCrearD);
		this.TabPage2.Controls.Add(this.Label18);
		this.TabPage2.Controls.Add(this.DGVDescuentos);
		this.TabPage2.Controls.Add(this.Label19);
		this.TabPage2.Controls.Add(this._BModificarD);
		this.TabPage2.Controls.Add(this.Label21);
		this.TabPage2.Controls.Add(this.CBExamen2);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(517, 285);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Determinación de Descuentos";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.TBValor2.BackColor = System.Drawing.SystemColors.Control;
		this.TBValor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBValor2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBValor = this.TBValor2;
		location = new System.Drawing.Point(392, 61);
		tBValor.Location = location;
		this.TBValor2.MaxLength = 5;
		this.TBValor2.Name = "TBValor2";
		this.TBValor2.ReadOnly = true;
		System.Windows.Forms.TextBox tBValor2 = this.TBValor2;
		size = new System.Drawing.Size(66, 23);
		tBValor2.Size = size;
		this.TBValor2.TabIndex = 123;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label9;
		location = new System.Drawing.Point(218, 67);
		label35.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label36 = this.Label9;
		size = new System.Drawing.Size(168, 13);
		label36.Size = size;
		this.Label9.TabIndex = 122;
		this.Label9.Text = "entonces dejar con costo de";
		this.CBExamen1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamen1.Enabled = false;
		this.CBExamen1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen = this.CBExamen1;
		location = new System.Drawing.Point(196, 11);
		cBExamen.Location = location;
		this.CBExamen1.Name = "CBExamen1";
		System.Windows.Forms.ComboBox cBExamen2 = this.CBExamen1;
		size = new System.Drawing.Size(186, 21);
		cBExamen2.Size = size;
		this.CBExamen1.TabIndex = 120;
		System.Windows.Forms.Button bAceptarD = this._BAceptarD;
		location = new System.Drawing.Point(355, 253);
		bAceptarD.Location = location;
		this._BAceptarD.Name = "BAceptarD";
		System.Windows.Forms.Button bAceptarD2 = this._BAceptarD;
		size = new System.Drawing.Size(67, 24);
		bAceptarD2.Size = size;
		this._BAceptarD.TabIndex = 100;
		this._BAceptarD.Text = "Aceptar";
		this._BAceptarD.UseVisualStyleBackColor = true;
		this._BAceptarD.Visible = false;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label17;
		location = new System.Drawing.Point(47, 41);
		label37.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label38 = this.Label17;
		size = new System.Drawing.Size(134, 13);
		label38.Size = size;
		this.Label17.TabIndex = 119;
		this.Label17.Text = "es solicitado junto con";
		System.Windows.Forms.Button bCancelarD = this._BCancelarD;
		location = new System.Drawing.Point(428, 253);
		bCancelarD.Location = location;
		this._BCancelarD.Name = "BCancelarD";
		System.Windows.Forms.Button bCancelarD2 = this._BCancelarD;
		size = new System.Drawing.Size(67, 24);
		bCancelarD2.Size = size;
		this._BCancelarD.TabIndex = 101;
		this._BCancelarD.Text = "Cancelar";
		this._BCancelarD.UseVisualStyleBackColor = true;
		this._BCancelarD.Visible = false;
		System.Windows.Forms.Button bEliminarD = this._BEliminarD;
		location = new System.Drawing.Point(165, 253);
		bEliminarD.Location = location;
		this._BEliminarD.Name = "BEliminarD";
		System.Windows.Forms.Button bEliminarD2 = this._BEliminarD;
		size = new System.Drawing.Size(67, 24);
		bEliminarD2.Size = size;
		this._BEliminarD.TabIndex = 105;
		this._BEliminarD.Text = "Eliminar";
		this._BEliminarD.UseVisualStyleBackColor = true;
		this.TBValor1.BackColor = System.Drawing.SystemColors.Control;
		this.TBValor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBValor1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBValor3 = this.TBValor1;
		location = new System.Drawing.Point(132, 61);
		tBValor3.Location = location;
		this.TBValor1.MaxLength = 5;
		this.TBValor1.Name = "TBValor1";
		this.TBValor1.ReadOnly = true;
		System.Windows.Forms.TextBox tBValor4 = this.TBValor1;
		size = new System.Drawing.Size(66, 23);
		tBValor4.Size = size;
		this.TBValor1.TabIndex = 117;
		System.Windows.Forms.Button bCrearD = this._BCrearD;
		location = new System.Drawing.Point(19, 253);
		bCrearD.Location = location;
		this._BCrearD.Name = "BCrearD";
		System.Windows.Forms.Button bCrearD2 = this._BCrearD;
		size = new System.Drawing.Size(67, 24);
		bCrearD2.Size = size;
		this._BCrearD.TabIndex = 102;
		this._BCrearD.Text = "Crear";
		this._BCrearD.UseVisualStyleBackColor = true;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label18;
		location = new System.Drawing.Point(206, 68);
		label39.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label40 = this.Label18;
		size = new System.Drawing.Size(11, 13);
		label40.Size = size;
		this.Label18.TabIndex = 116;
		this.Label18.Text = ";";
		this.DGVDescuentos.AllowUserToAddRows = false;
		this.DGVDescuentos.AllowUserToDeleteRows = false;
		this.DGVDescuentos.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVDescuentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVDescuentos = this.DGVDescuentos;
		location = new System.Drawing.Point(19, 92);
		dGVDescuentos.Location = location;
		this.DGVDescuentos.Name = "DGVDescuentos";
		this.DGVDescuentos.ReadOnly = true;
		this.DGVDescuentos.RowHeadersWidth = 24;
		this.DGVDescuentos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVDescuentos2 = this.DGVDescuentos;
		size = new System.Drawing.Size(476, 155);
		dGVDescuentos2.Size = size;
		this.DGVDescuentos.TabIndex = 103;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label19;
		location = new System.Drawing.Point(48, 67);
		label41.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label42 = this.Label19;
		size = new System.Drawing.Size(79, 13);
		label42.Size = size;
		this.Label19.TabIndex = 115;
		this.Label19.Text = "con costo de";
		System.Windows.Forms.Button bModificarD = this._BModificarD;
		location = new System.Drawing.Point(92, 253);
		bModificarD.Location = location;
		this._BModificarD.Name = "BModificarD";
		System.Windows.Forms.Button bModificarD2 = this._BModificarD;
		size = new System.Drawing.Size(67, 24);
		bModificarD2.Size = size;
		this._BModificarD.TabIndex = 104;
		this._BModificarD.Text = "Modificar";
		this._BModificarD.UseVisualStyleBackColor = true;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label21;
		location = new System.Drawing.Point(163, 17);
		label43.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label44 = this.Label21;
		size = new System.Drawing.Size(18, 13);
		label44.Size = size;
		this.Label21.TabIndex = 106;
		this.Label21.Text = "Si";
		this.CBExamen2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamen2.Enabled = false;
		this.CBExamen2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen3 = this.CBExamen2;
		location = new System.Drawing.Point(196, 36);
		cBExamen3.Location = location;
		this.CBExamen2.Name = "CBExamen2";
		System.Windows.Forms.ComboBox cBExamen4 = this.CBExamen2;
		size = new System.Drawing.Size(186, 21);
		cBExamen4.Size = size;
		this.CBExamen2.TabIndex = 110;
		this.CHDual.AutoSize = true;
		System.Windows.Forms.CheckBox cHDual = this.CHDual;
		location = new System.Drawing.Point(197, 16);
		cHDual.Location = location;
		this.CHDual.Name = "CHDual";
		System.Windows.Forms.CheckBox cHDual2 = this.CHDual;
		size = new System.Drawing.Size(50, 17);
		cHDual2.Size = size;
		this.CHDual.TabIndex = 74;
		this.CHDual.Text = "dual";
		this.CHDual.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this.DGVFonasa);
		this.Controls.Add(this._BExportar);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.GBImportar);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this._DGVExamenes);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BModificarE);
		this.Controls.Add(this._BCancelarE);
		this.Controls.Add(this._BAceptarE);
		this.Controls.Add(this.Label26);
		this.Controls.Add(this.PanelE1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu72_PrestacionesValorizacion";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Valorización de Prestaciones]";
		this.PanelE1.ResumeLayout(false);
		this.PanelE1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVListas).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVRelaciones).EndInit();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccion).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).EndInit();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GBImportar.ResumeLayout(false);
		this.GBImportar.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVFonasa).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVDescuentos).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Prestaciones_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Valorización de Prestaciones]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Valorización de Prestaciones]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarColumnas();
		LeerCombos();
		LeerCondiciones();
		LeerRelaciones();
		LeerDescuentos();
		LeerListas();
		if ((Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0) & servidorlab.Contains("10.10.1.31"))
		{
			BImportarLC.Visible = true;
			BImportar.Visible = false;
		}
		else
		{
			BImportarLC.Visible = false;
			BImportar.Visible = true;
		}
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
	}

	private void Me_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión y Salir del Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			ProjectData.EndApp();
		}
		e.Cancel = true;
	}

	private void PrestaVal_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void LeerAtributos(string atributo)
	{
		if (Operators.CompareString(Strings.Mid(atributo, 1, 4), "0000", TextCompare: false) == 0)
		{
			TSMIPre.Enabled = false;
		}
		else
		{
			TSMIPre.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
			{
				TSMICitaciones.Enabled = false;
			}
			else
			{
				TSMICitaciones.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
			{
				TSMICotizaciones.Enabled = false;
			}
			else
			{
				TSMICotizaciones.Enabled = true;
			}
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0))
		{
			TSMIRutina.Enabled = false;
		}
		else
		{
			TSMIRutina.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIToma.Enabled = false;
			}
			else
			{
				TSMIToma.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIRecepcion.Enabled = false;
			}
			else
			{
				TSMIRecepcion.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0)
			{
				TSMIAtencion.Enabled = false;
			}
			else
			{
				TSMIAtencion.Enabled = true;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 28, 3), "000", TextCompare: false) == 0)
		{
			TSMIFlujo.Enabled = false;
		}
		else
		{
			TSMIFlujo.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 28, 1), "1", TextCompare: false) == 0)
			{
				TSMITransferencias.Enabled = true;
			}
			else
			{
				TSMITransferencias.Enabled = false;
			}
			if ((Operators.CompareString(Strings.Mid(atributo, 29, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(atributo, 68, 1), "1", TextCompare: false) == 0))
			{
				TSMIRespaldos.Enabled = true;
			}
			else
			{
				TSMIRespaldos.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 30, 1), "1", TextCompare: false) == 0)
			{
				TSMIIntercambios.Enabled = true;
			}
			else
			{
				TSMIIntercambios.Enabled = false;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 59, 4), "0000", TextCompare: false) == 0)
		{
			TSMIEstadistica.Enabled = false;
		}
		else
		{
			TSMIEstadistica.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 59, 1), "1", TextCompare: false) == 0)
			{
				TSMIGeneral.Enabled = true;
			}
			else
			{
				TSMIGeneral.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 60, 1), "1", TextCompare: false) == 0)
			{
				TSMIEspecifica.Enabled = true;
			}
			else
			{
				TSMIEspecifica.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 61, 1), "1", TextCompare: false) == 0)
			{
				TSMIValorizada.Enabled = true;
			}
			else
			{
				TSMIValorizada.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 62, 1), "1", TextCompare: false) == 0)
			{
				TSMICalidad.Enabled = true;
			}
			else
			{
				TSMICalidad.Enabled = false;
			}
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIParametrizacion.Enabled = true;
			TSMISistema.Enabled = true;
			TSMIGlobal.Enabled = true;
			TSMILocal.Enabled = true;
		}
		else
		{
			TSMISistema.Enabled = false;
			if ((Operators.CompareString(Strings.Mid(atributo, 32, 4), "0000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 48, 1), "0", TextCompare: false) == 0))
			{
				TSMIParametrizacion.Enabled = false;
				TSMIFormatos.Enabled = false;
			}
			else
			{
				if (Operators.CompareString(Strings.Mid(atributo, 32, 1), "1", TextCompare: false) == 0)
				{
					TSMIFormatosInf.Enabled = true;
				}
				else
				{
					TSMIFormatosInf.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 33, 1), "1", TextCompare: false) == 0)
				{
					TSMIPlanillas.Enabled = true;
				}
				else
				{
					TSMIPlanillas.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 34, 1), "1", TextCompare: false) == 0)
				{
					TSMIListados.Enabled = true;
				}
				else
				{
					TSMIListados.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 48, 1), "1", TextCompare: false) == 0)
				{
					TSMIRecibos.Enabled = true;
				}
				else
				{
					TSMIRecibos.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 35, 1), "1", TextCompare: false) == 0)
				{
					TSMIEtiquetas.Enabled = true;
				}
				else
				{
					TSMIEtiquetas.Enabled = false;
				}
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 36, 18), "000000000000000000", TextCompare: false) == 0)
		{
			TSMIDefiniciones.Enabled = false;
		}
		else
		{
			TSMIDefiniciones.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 36, 1), "0", TextCompare: false) == 0)
			{
				TSMIBasicos.Enabled = false;
			}
			else
			{
				TSMIBasicos.Enabled = true;
			}
			if ((Operators.CompareString(Strings.Mid(atributo, 37, 3), "000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 47, 1), "0", TextCompare: false) == 0))
			{
				TSMIConstituyentes.Enabled = false;
			}
			else
			{
				TSMIConstituyentes.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 40, 3), "000", TextCompare: false) == 0)
			{
				TSMIAdicionales.Enabled = false;
			}
			else
			{
				TSMIAdicionales.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 43, 4), "0000", TextCompare: false) == 0)
			{
				TSMIComplementarios.Enabled = false;
			}
			else
			{
				TSMIComplementarios.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 51, 1), "0", TextCompare: false) == 0)
			{
				TSMICostos.Enabled = false;
			}
			else
			{
				TSMICostos.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 52, 1), "0", TextCompare: false) == 0)
			{
				TSMIUsuarios.Enabled = false;
			}
			else
			{
				TSMIUsuarios.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 53, 1), "0", TextCompare: false) == 0)
			{
				TSMIPacientes.Enabled = false;
			}
			else
			{
				TSMIPacientes.Enabled = true;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 54, 5), "00000", TextCompare: false) == 0)
		{
			TSMIPrestaciones.Enabled = false;
		}
		else
		{
			TSMIPrestaciones.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 54, 4), "0000", TextCompare: false) == 0)
			{
				TSMIPrestacionesDef.Enabled = false;
			}
			else
			{
				TSMIPrestacionesDef.Enabled = true;
			}
			TSMIPrestacionesVal.Enabled = false;
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIConexion.Enabled = true;
			TSMIConfiguracion.Enabled = true;
			TSMIRegistro.Enabled = true;
		}
		else
		{
			TSMIConexion.Enabled = false;
			TSMIConfiguracion.Enabled = false;
			TSMIRegistro.Enabled = false;
		}
		TSMIAyuda.Enabled = true;
	}

	public void Refrescar()
	{
		LeerCombos();
		LeerCondiciones();
		LeerRelaciones();
		LeerDescuentos();
		LeerListas();
	}

	private void BCrearL_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesL();
		nuevoL = true;
		HabilitarTextosL();
		TBNumero.Focus();
	}

	private void BCrearR_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesR();
		nuevoR = true;
		HabilitarTextosR();
		TBIndice.Text = "";
		CBCondicion1.Focus();
	}

	private void BCrearD_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesD();
		nuevoD = true;
		LimpiarTextosDescuentos();
		HabilitarTextosD();
		TBIndice.Text = "";
		CBExamen1.Focus();
	}

	private void BModificarL_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesL();
		nuevoL = false;
		HabilitarTextosL();
		TBNumero.Text = Conversions.ToString(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[0].Value);
		TBNombre.Text = Conversions.ToString(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[1].Value);
		CBLista.Text = Conversions.ToString(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[2].Value);
		TBPorcI.Text = Conversions.ToString(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[3].Value);
		TBPorcF.Text = Conversions.ToString(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[4].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[5].Value, "1", TextCompare: false))
		{
			CHBD.Checked = true;
		}
		else
		{
			CHBD.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[6].Value, "1", TextCompare: false))
		{
			CHDual.Checked = true;
		}
		else
		{
			CHDual.Checked = false;
		}
		TBNombre.Focus();
	}

	private void BModificarR_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesR();
		nuevoR = false;
		HabilitarTextosR();
		CBCondicion1.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[0].Value);
		CBValor1.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[1].Value);
		CBCondicion2.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[2].Value);
		CBValor2.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[3].Value);
		CBCondicion3.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[4].Value);
		CBValor3.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[5].Value);
		TBLista.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[6].Value);
		TBIndice.Text = Conversions.ToString(DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[7].Value);
		CBCondicion1.Focus();
	}

	private void BModificarD_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesD();
		nuevoD = false;
		HabilitarTextosD();
		CBExamen1.Text = Conversions.ToString(DGVDescuentos.Rows[DGVDescuentos.CurrentRow.Index].Cells[0].Value);
		CBExamen2.Text = Conversions.ToString(DGVDescuentos.Rows[DGVDescuentos.CurrentRow.Index].Cells[1].Value);
		TBValor1.Text = Conversions.ToString(DGVDescuentos.Rows[DGVDescuentos.CurrentRow.Index].Cells[2].Value);
		TBValor2.Text = Conversions.ToString(DGVDescuentos.Rows[DGVDescuentos.CurrentRow.Index].Cells[3].Value);
		TBIndice.Text = Conversions.ToString(DGVDescuentos.Rows[DGVDescuentos.CurrentRow.Index].Cells[4].Value);
		CBExamen1.Focus();
	}

	private void BModificarE_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesE();
		DGVExamenes.ReadOnly = false;
		DGVExamenes.Focus();
	}

	private void BAceptarL_Click(object sender, EventArgs e)
	{
		if (nuevoL & (Operators.CompareString(TBNumero.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("el Número no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNumero.Focus();
			return;
		}
		if (nuevoL & ExisteLista(Conversions.ToInteger(TBNumero.Text)))
		{
			MessageBox.Show("este Número ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNumero.Focus();
			return;
		}
		int num = 0;
		if (CBLista.Text.Length > 5)
		{
			num = Conversions.ToInteger(Strings.Right(CBLista.Text, checked(CBLista.Text.Length - 5)));
		}
		int num2 = (CHBD.Checked ? 1 : 0);
		int num3 = (CHDual.Checked ? 1 : 0);
		string text;
		if (nuevoL)
		{
			text = "INSERT INTO listasL (numero, nombre, dependencia, primario, secundario, decenas, dual) VALUES (";
			text = text + Conversions.ToString(Conversions.ToInteger(TBNumero.Text)) + ", '" + TBNombre.Text + "', " + Conversions.ToString(num) + ", '" + TBPorcI.Text + "', '" + TBPorcF.Text + "', " + Conversions.ToString(num2) + ", " + Conversions.ToString(num3) + ")";
		}
		else
		{
			text = "UPDATE listasL SET nombre= '" + TBNombre.Text + "', dependencia= " + Conversions.ToString(num) + ", primario= '" + TBPorcI.Text + "', secundario= '" + TBPorcF.Text + "', decenas= " + Conversions.ToString(num2) + ", dual= " + Conversions.ToString(num3) + " WHERE numero= " + Conversions.ToString(Conversion.Val(TBNumero.Text));
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LimpiarTextosListas();
		LeerListas();
		HabilitarBotonesL();
		DesHabilitarTextosL();
	}

	private void BAceptarR_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(CBCondicion1.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBValor1.Text, "", TextCompare: false) == 0) | ((Operators.CompareString(CBCondicion2.Text, "", TextCompare: false) == 0) & (Operators.CompareString(CBValor2.Text, "", TextCompare: false) != 0)) | ((Operators.CompareString(CBCondicion2.Text, "", TextCompare: false) != 0) & (Operators.CompareString(CBValor2.Text, "", TextCompare: false) == 0)) | ((Operators.CompareString(CBCondicion3.Text, "", TextCompare: false) == 0) & (Operators.CompareString(CBValor3.Text, "", TextCompare: false) != 0)) | ((Operators.CompareString(CBCondicion3.Text, "", TextCompare: false) != 0) & (Operators.CompareString(CBValor3.Text, "", TextCompare: false) == 0)))
		{
			MessageBox.Show("hay datos que no pueden quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBCondicion1.Focus();
			return;
		}
		if (!Versioned.IsNumeric(TBLista.Text))
		{
			TBLista.Text = "1";
		}
		string text = Conversions.ToString(NumeroDeCondicion(CBCondicion1.Text));
		string text2 = Conversions.ToString(NumeroDeCondicion(CBCondicion2.Text));
		string text3 = Conversions.ToString(NumeroDeCondicion(CBCondicion3.Text));
		string text4 = CodigoDeElemento(Conversions.ToInteger(text), CBValor1.Text);
		string text5 = CodigoDeElemento(Conversions.ToInteger(text2), CBValor2.Text);
		string text6 = CodigoDeElemento(Conversions.ToInteger(text3), CBValor3.Text);
		string text7;
		if (nuevoR)
		{
			text7 = "INSERT INTO relacionesL (indice, condicion1, valor1, condicion2, valor2, condicion3, valor3, lista, tipo) VALUES (";
			text7 = text7 + Conversions.ToString(SgteDisponible()) + ", " + text + ", '" + text4 + "', " + text2 + ", '" + text5 + "', " + text3 + ", '" + text6 + "', " + Conversions.ToString(Conversions.ToInteger(TBLista.Text)) + ", 'R')";
		}
		else
		{
			text7 = "UPDATE relacionesL SET condicion1= " + text + ", valor1= '" + text4 + "', condicion2= " + text2 + ", valor2= '" + text5 + "', ";
			text7 = text7 + "condicion3= " + text3 + ", valor3= '" + text6 + "', lista= " + Conversions.ToString(Conversions.ToInteger(TBLista.Text)) + " WHERE indice= " + Conversions.ToString(Conversions.ToInteger(TBIndice.Text));
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(text7, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LimpiarTextosRelaciones();
		LeerRelaciones();
		HabilitarBotonesR();
		DesHabilitarTextosR();
	}

	private void BAceptarD_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(CBExamen1.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBExamen2.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBValor1.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBValor2.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("hay datos que no pueden quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBExamen1.Focus();
			return;
		}
		if (!Versioned.IsNumeric(TBValor1.Text))
		{
			TBValor1.Text = "0";
		}
		if (!Versioned.IsNumeric(TBValor2.Text))
		{
			TBValor2.Text = "0";
		}
		string text;
		if (nuevoD)
		{
			text = "INSERT INTO relacionesL (indice, condicion1, valor1, condicion2, valor2, condicion3, valor3, lista, costo1, costo2, tipo) VALUES (";
			text = text + Conversions.ToString(SgteDisponible()) + ", 0, '" + Class4.CodigoDe("P", CBExamen1.Text, "compacto") + "', 0, '" + Class4.CodigoDe("P", CBExamen2.Text, "compacto") + "', 0, '', 0, " + TBValor1.Text + ", " + TBValor2.Text + ", 'D')";
		}
		else
		{
			text = "UPDATE relacionesL SET valor1= '" + Class4.CodigoDe("P", CBExamen1.Text, "compacto") + "', valor2= '" + Class4.CodigoDe("P", CBExamen2.Text, "compacto") + "', ";
			text = text + "costo1= " + TBValor1.Text + ", costo2= " + TBValor2.Text + " WHERE indice= " + Conversions.ToString(Conversions.ToInteger(TBIndice.Text));
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LimpiarTextosDescuentos();
		LeerDescuentos();
		HabilitarBotonesD();
		DesHabilitarTextosD();
	}

	private void BAceptarE_Click(object sender, EventArgs e)
	{
		int num = 0;
		checked
		{
			int num2 = DGVExamenes.Rows.Count - 1;
			int num3 = 0;
			string[] array = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				TSPB.Value = (int)Math.Round((double)num3 / (double)DGVExamenes.Rows.Count * 100.0);
				int num6 = DGVExamenes.Columns.Count - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					string name = DGVExamenes.Columns[num7].Name;
					if (Operators.CompareString(Strings.Left(name, 5), "Lista", TextCompare: false) == 0)
					{
						int num9 = Conversions.ToInteger(Strings.Mid(name, 6, name.Length - 5));
						if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVExamenes.Rows[num3].Cells[num7].Value, "", TextCompare: false))))
						{
							string text = Conversions.ToString(DGVExamenes.Rows[num3].Cells[0].Value);
							array = (string[])Utils.CopyArray(array, new string[num + 1]);
							if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVExamenes.Rows[num3].Cells[num7].Value)))
							{
								int num10 = Conversions.ToInteger(DGVExamenes.Rows[num3].Cells[num7].Value);
								if (!ExisteValor(text, num9))
								{
									array[num] = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + text + "', " + Conversions.ToString(num9) + ", " + Conversions.ToString(num10) + ")";
								}
								else
								{
									array[num] = "UPDATE examenescosL SET valor= " + Conversions.ToString(num10) + " WHERE codigo= '" + text + "' AND lista= " + Conversions.ToString(num9);
								}
							}
							else
							{
								array[num] = "DELETE FROM examenescosL WHERE codigo= '" + text + "' AND lista= " + Conversions.ToString(num9);
							}
							num++;
						}
					}
					num7++;
				}
				num3++;
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num11 = num - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num5 = num11;
					if (num13 > num5)
					{
						break;
					}
					TSPB.Value = (int)Math.Round((double)num12 / (double)num * 100.0);
					OleDbCommand oleDbCommand = new OleDbCommand(array[num12], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num12++;
				}
				oleDbConnection.Close();
				TSPB.Value = 0;
			}
			TSPB.Value = 0;
			LeerExamenes();
			HabilitarBotonesE();
			DGVExamenes.ReadOnly = true;
		}
	}

	private void BCancelarL_Click(object sender, EventArgs e)
	{
		LimpiarTextosListas();
		HabilitarBotonesL();
		DesHabilitarTextosL();
	}

	private void BCancelarR_Click(object sender, EventArgs e)
	{
		LimpiarTextosRelaciones();
		HabilitarBotonesR();
		DesHabilitarTextosR();
	}

	private void BCancelarD_Click(object sender, EventArgs e)
	{
		LimpiarTextosDescuentos();
		HabilitarBotonesD();
		DesHabilitarTextosD();
	}

	private void BCancelarE_Click(object sender, EventArgs e)
	{
		HabilitarBotonesE();
		DGVExamenes.ReadOnly = true;
		LeerExamenes();
	}

	private void BEliminarL_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar Lista ", DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[0].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject("DELETE FROM listasL WHERE numero= ", DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[0].Value));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerListas();
		}
	}

	private void BEliminarR_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar relación de listas?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject("DELETE FROM relacionesL WHERE indice= ", DGVRelaciones.Rows[DGVRelaciones.CurrentRow.Index].Cells[7].Value));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerRelaciones();
		}
	}

	private void BEliminarD_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar descuento?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject("DELETE FROM relacionesL WHERE indice= ", DGVDescuentos.Rows[DGVDescuentos.CurrentRow.Index].Cells[4].Value));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerDescuentos();
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		LeerExamenes();
	}

	private void BCalcularL_Click(object sender, EventArgs e)
	{
		int num = Conversions.ToInteger(DGVListas.Rows[DGVListas.CurrentRow.Index].Cells[0].Value);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM listasL WHERE numero= " + Conversions.ToString(num), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				int num2 = Conversions.ToInteger(oleDbDataReader["dependencia"]);
				if (num2 > 0)
				{
					int num3 = Conversions.ToInteger(oleDbDataReader["decenas"]);
					string text = oleDbDataReader["primario"].ToString();
					string text2 = oleDbDataReader["secundario"].ToString();
					if (Operators.CompareString(text2, "", TextCompare: false) == 0)
					{
						text2 = "100";
					}
					if (Versioned.IsNumeric(text))
					{
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdefL WHERE valorizado= 1", oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									string text3 = oleDbDataReader2["codigo"].ToString();
									int num4 = ValorDe(text3, num2);
									if (num4 > 0)
									{
										int num5 = Conversions.ToInteger(Strings.Format((double)num4 * (Conversion.Val(text) / 100.0) * (Conversion.Val(text2) / 100.0), "#####0"));
										if (num3 == 1)
										{
											num5 = checked(Conversions.ToInteger(Strings.Format((double)num5 / 10.0, "####0")) * 10);
										}
										if (num5 > 0)
										{
											if (!ExisteValor(text3, num))
											{
												sel = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + text3 + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num5) + ")";
											}
											else
											{
												sel = "UPDATE examenescosL SET valor= " + Conversions.ToString(num5) + " WHERE codigo= '" + text3 + "' AND lista= " + Conversions.ToString(num);
											}
											OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
											oleDbConnection3.Open();
											object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
											oleDbConnection3.Close();
										}
									}
									else
									{
										sel = "DELETE FROM examenescosL WHERE codigo= '" + text3 + "' AND lista= " + Conversions.ToString(num);
										OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand4 = new OleDbCommand(sel, oleDbConnection4);
										oleDbConnection4.Open();
										object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										oleDbConnection4.Close();
									}
								}
							}
						}
					}
				}
			}
		}
		LeerExamenes();
	}

	private void BRuta_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
		MyProject.Forms.Ventana_Archivos.TBTipo.Text = "xls";
		MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
		MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
		MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
		MyProject.Forms.Ventana_Archivos.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBUbicacionO.Text = MyProject.Forms.Ventana_Archivos.TBRuta.Text;
			TBNombreO.Text = MyProject.Forms.Ventana_Archivos.TBImagen.Text;
		}
		MyProject.Forms.Ventana_Archivos.Dispose();
	}

	private void BImportar_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBUbicacionO.Focus();
			return;
		}
		if ((Operators.CompareString(TBCol.Text, "", TextCompare: false) == 0) | !Versioned.IsNumeric(TBCol.Text))
		{
			MessageBox.Show("falta indicar número de Columna", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCol.Focus();
			return;
		}
		if ((Operators.CompareString(TBLis.Text, "", TextCompare: false) == 0) | !Versioned.IsNumeric(TBLis.Text))
		{
			MessageBox.Show("falta indicar número de Lista", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBLis.Focus();
			return;
		}
		string text = (chk.Checked ? ("La planilla Excel debe tener como estructura en 'Hoja1': \r1°, 2° y 3° columna: código\r" + TBCol.Text + "° columna: lista " + TBLis.Text) : ("La planilla Excel debe tener como estructura en 'Hoja1': \r" + TBCod.Text + "° columna: código\r" + TBCol.Text + "° columna: lista " + TBLis.Text));
		text += "\r\rproceder?";
		if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		BImportar.Enabled = false;
		int num = 0;
		int num2 = Conversions.ToInteger(TBCol.Text);
		int num3 = Conversions.ToInteger(TBLis.Text);
		int num4 = Conversions.ToInteger(TBCod.Text);
		int i = 1;
		string filename = TBUbicacionO.Text + "\\" + TBNombreO.Text;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			for (; i < 500; i++)
			{
				string text2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, num4], null, "Value", new object[0], null, null, null));
				if (chk.Checked)
				{
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text2, NewLateBinding.LateGet(worksheet.Cells[i, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[i, 3], null, "Value", new object[0], null, null, null)));
				}
				if (!((Operators.CompareString(text2, "", TextCompare: false) != 0) & (Operators.CompareString(text2, "0", TextCompare: false) != 0)))
				{
					continue;
				}
				string text3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, num2], null, "Value", new object[0], null, null, null));
				if (!Versioned.IsNumeric(text3))
				{
					text3 = Conversions.ToString(0);
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE generico= '" + text2 + "'", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						continue;
					}
					while (oleDbDataReader.Read())
					{
						string text4 = oleDbDataReader["codigo"].ToString();
						if (ExisteValor(text4, num3))
						{
							sel = "UPDATE examenescosL SET valor= " + Conversions.ToString(Conversions.ToInteger(text3)) + " WHERE codigo= '" + text4 + "' AND lista= " + Conversions.ToString(num3);
						}
						else
						{
							sel = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + text4 + "', " + Conversions.ToString(num3) + ", " + Conversions.ToString(Conversions.ToInteger(text3)) + ")";
						}
						OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection);
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						num = (int)Math.Round((double)i / 500.0 * 100.0);
						TSPB.Value = num;
					}
				}
			}
			oleDbConnection.Close();
			LeerExamenes();
			TSPB.Value = 0;
			BImportar.Enabled = true;
			MessageBox.Show("proceso finalizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BImportarLC_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBUbicacionO.Focus();
			return;
		}
		if ((Operators.CompareString(TBCol.Text, "", TextCompare: false) == 0) | !Versioned.IsNumeric(TBCol.Text))
		{
			MessageBox.Show("falta indicar número de Columna", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCol.Focus();
			return;
		}
		if ((Operators.CompareString(TBLis.Text, "", TextCompare: false) == 0) | !Versioned.IsNumeric(TBLis.Text))
		{
			MessageBox.Show("falta indicar número de Lista", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBLis.Focus();
			return;
		}
		string text = (chk.Checked ? ("La planilla Excel debe tener como estructura en 'Hoja1': \r1°, 2° y 3° columna: código\r" + TBCol.Text + "° columna: lista " + TBLis.Text) : ("La planilla Excel debe tener como estructura en 'Hoja1': \r" + TBCod.Text + "° columna: código\r" + TBCol.Text + "° columna: lista " + TBLis.Text));
		text += "\r\rproceder?";
		if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		BImportar.Enabled = false;
		int num = 0;
		int num2 = Conversions.ToInteger(TBCol.Text);
		int num3 = Conversions.ToInteger(TBLis.Text);
		int num4 = Conversions.ToInteger(TBCod.Text);
		int i = 1;
		string filename = TBUbicacionO.Text + "\\" + TBNombreO.Text;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			for (; i < 550; i++)
			{
				string text2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, num4], null, "Value", new object[0], null, null, null));
				if (Operators.CompareString(text2, "", TextCompare: false) != 0)
				{
					string text3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, num2], null, "Value", new object[0], null, null, null));
					if (!Versioned.IsNumeric(text3))
					{
						text3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[i, num2 + 1], null, "Value", new object[0], null, null, null));
					}
					if (!Versioned.IsNumeric(text3))
					{
						text3 = Conversions.ToString(0);
					}
					if (ExisteValor(text2, num3))
					{
						sel = "UPDATE examenescosL SET valor= " + Conversions.ToString(Conversions.ToInteger(text3)) + " WHERE codigo= '" + text2 + "' AND lista= " + Conversions.ToString(num3);
					}
					else
					{
						sel = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + text2 + "', " + Conversions.ToString(num3) + ", " + Conversions.ToString(Conversions.ToInteger(text3)) + ")";
					}
					OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num = (int)Math.Round((double)i / 550.0 * 100.0);
					TSPB.Value = num;
				}
			}
			oleDbConnection.Close();
			LeerExamenes();
			TSPB.Value = 0;
			BImportar.Enabled = true;
			MessageBox.Show("proceso finalizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BExportar_Click(object sender, EventArgs e)
	{
		if (DGVExamenes.Rows.Count == 0)
		{
			return;
		}
		checked
		{
			try
			{
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				worksheet.Cells[1, 1] = "Listado valorizado de Prestaciones";
				worksheet.Cells[3, 1] = "Código";
				worksheet.Cells[3, 2] = "Prestación";
				int num = DGVExamenes.Columns.Count - 1;
				int num2 = 3;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					worksheet.Cells[3, num2] = DGVExamenes.Columns[num2].Name;
					num2++;
				}
				int num5 = DGVExamenes.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					worksheet.Cells[4 + num6, 1] = Operators.ConcatenateObject("'", DGVExamenes.Rows[num6].Cells[0].Value);
					worksheet.Cells[4 + num6, 2] = RuntimeHelpers.GetObjectValue(DGVExamenes.Rows[num6].Cells[1].Value);
					int num8 = DGVExamenes.Columns.Count - 1;
					int num9 = 3;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						worksheet.Cells[4 + num6, num9] = RuntimeHelpers.GetObjectValue(DGVExamenes.Rows[num6].Cells[num9].Value);
						num9++;
					}
					num6++;
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\nobel1.0\\informes\\listasdeprecios.xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
					MessageBox.Show("listado generado en carpeta c:\\nobel1.0\\informes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\neolab2.0\\informes\\listasdeprecios.xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
					MessageBox.Show("listado generado en carpeta c:\\neolab2.0\\informes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BVisible_Click(object sender, EventArgs e)
	{
		if (DGVFonasa.Visible)
		{
			DGVFonasa.Visible = false;
			return;
		}
		try
		{
			bool flag = false;
			string text = TBUbicacionO.Text + "\\" + TBNombreO.Text;
			if (Operators.CompareString(Strings.Right(TBNombreO.Text, 5), ".xlsx", TextCompare: false) == 0)
			{
				flag = true;
			}
			string text2 = "hoja1";
			string connectionString = ((!flag) ? ("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties='Excel 12.0 Xml;HDR=Yes';Data Source=" + text));
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			string selectCommandText = "SELECT * FROM [" + text2 + "$]";
			using (OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString))
			{
				oleDbConnection2.Open();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection2);
				System.Data.DataTable dataTable = new System.Data.DataTable();
				oleDbDataAdapter.Fill(dataTable);
				BindingSourceSel.DataSource = dataTable;
				DGVFonasa.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
			}
			DGVFonasa.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Interrupción al mostrar planilla", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void CBCondicion1_SelectedIndexChanged(object sender, EventArgs e)
	{
		int num = NumeroDeCondicion(CBCondicion1.Text);
		CBValor1.Items.Clear();
		string cmdText = ((num != 1) ? ("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY nombre") : "SELECT * FROM elementos1L ORDER BY nombre");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBValor1.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
		CBValor1.Items.Add("");
	}

	private void CBCondicion2_SelectedIndexChanged(object sender, EventArgs e)
	{
		int num = NumeroDeCondicion(CBCondicion2.Text);
		CBValor2.Items.Clear();
		string cmdText = ((num != 1) ? ("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY nombre") : "SELECT * FROM elementos1L ORDER BY nombre");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBValor2.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
		CBValor2.Items.Add("");
	}

	private void CBCondicion3_SelectedIndexChanged(object sender, EventArgs e)
	{
		int num = NumeroDeCondicion(CBCondicion3.Text);
		CBValor3.Items.Clear();
		string cmdText = ((num != 1) ? ("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY nombre") : "SELECT * FROM elementos1L ORDER BY nombre");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBValor3.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
		CBValor3.Items.Add("");
	}

	private void DGVExamenes_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex == 0) | (e.ColumnIndex == 1) | (e.ColumnIndex == 2))
		{
			e.Cancel = true;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVListas = DGVListas;
		dGVListas.Columns.Clear();
		dGVListas.Columns.Add("#", "#");
		dGVListas.Columns.Add("Nombre", "Nombre");
		dGVListas.Columns.Add("Dependencia", "Dependencia");
		dGVListas.Columns.Add("%1", "%1");
		dGVListas.Columns.Add("%2", "%2");
		dGVListas.Columns.Add("10", "10");
		dGVListas.Columns.Add("2", "2");
		dGVListas.Columns[0].Width = 35;
		dGVListas.Columns[1].Width = 95;
		dGVListas.Columns[2].Width = 85;
		dGVListas.Columns[3].Width = 45;
		dGVListas.Columns[4].Width = 45;
		dGVListas.Columns[5].Visible = false;
		dGVListas.Columns[6].Visible = false;
		dGVListas.RowsDefaultCellStyle.BackColor = Color.White;
		dGVListas.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVListas = null;
		DataGridView dGVRelaciones = DGVRelaciones;
		dGVRelaciones.Columns.Clear();
		dGVRelaciones.Columns.Add("Condicion1", "Condicion1");
		dGVRelaciones.Columns.Add("Valor1", "Valor1");
		dGVRelaciones.Columns.Add("Cond.2", "C.2");
		dGVRelaciones.Columns.Add("Valor2", "V.2");
		dGVRelaciones.Columns.Add("Cond.3", "C.3");
		dGVRelaciones.Columns.Add("Valor3", "V.3");
		dGVRelaciones.Columns.Add("Lista", "Lista");
		dGVRelaciones.Columns.Add("indice", "indice");
		dGVRelaciones.Columns[0].Width = 90;
		dGVRelaciones.Columns[1].Width = 180;
		dGVRelaciones.Columns[2].Width = 30;
		dGVRelaciones.Columns[3].Width = 30;
		dGVRelaciones.Columns[4].Width = 30;
		dGVRelaciones.Columns[5].Width = 30;
		dGVRelaciones.Columns[6].Width = 43;
		dGVRelaciones.Columns[7].Visible = false;
		dGVRelaciones.Columns.Add("", "");
		dGVRelaciones.Columns[8].Width = 15;
		dGVRelaciones.RowsDefaultCellStyle.BackColor = Color.White;
		dGVRelaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVRelaciones = null;
		DataGridView dGVDescuentos = DGVDescuentos;
		dGVDescuentos.Columns.Clear();
		dGVDescuentos.Columns.Add("Examen1", "Examen1");
		dGVDescuentos.Columns.Add("Examen2", "Examen2");
		dGVDescuentos.Columns.Add("inicial", "inicial");
		dGVDescuentos.Columns.Add("final", "final");
		dGVDescuentos.Columns.Add("indice", "indice");
		dGVDescuentos.Columns[0].Width = 165;
		dGVDescuentos.Columns[1].Width = 165;
		dGVDescuentos.Columns[2].Width = 50;
		dGVDescuentos.Columns[3].Width = 50;
		dGVDescuentos.Columns[4].Visible = false;
		dGVDescuentos.Columns.Add("", "");
		dGVDescuentos.Columns[5].Width = 20;
		dGVDescuentos.RowsDefaultCellStyle.BackColor = Color.White;
		dGVDescuentos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVDescuentos = null;
		DataGridView dGVSeleccion = DGVSeleccion;
		dGVSeleccion.Columns.Clear();
		dGVSeleccion.Columns.Add("Lista", "Lista");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = " ";
		dataGridViewCheckBoxColumn.HeaderText = " ";
		dGVSeleccion.Columns.Add(dataGridViewCheckBoxColumn);
		dGVSeleccion.Columns[0].Width = 70;
		dGVSeleccion.Columns[1].Width = 30;
		dGVSeleccion.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVSeleccion.RowsDefaultCellStyle.BackColor = Color.White;
		dGVSeleccion.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVSeleccion = null;
	}

	public void LeerCondiciones()
	{
		CBCondicion1.Items.Clear();
		CBCondicion2.Items.Clear();
		CBCondicion3.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE costo= 1 ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBCondicion1.Items.Add(oleDbDataReader["nombre"].ToString());
					CBCondicion2.Items.Add(oleDbDataReader["nombre"].ToString());
					CBCondicion3.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
		CBCondicion1.Items.Add("");
		CBCondicion2.Items.Add("");
		CBCondicion3.Items.Add("");
	}

	public void LeerRelaciones()
	{
		DGVRelaciones.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM relacionesL WHERE tipo= 'R' ORDER BY indice", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					int numero = Conversions.ToInteger(oleDbDataReader["condicion1"]);
					int numero2 = Conversions.ToInteger(oleDbDataReader["condicion2"]);
					int numero3 = Conversions.ToInteger(oleDbDataReader["condicion3"]);
					DGVRelaciones.Rows.Add(NombreDeCondicion(numero), NombreDeElemento(numero, oleDbDataReader["valor1"].ToString()), NombreDeCondicion(numero2), NombreDeElemento(numero2, oleDbDataReader["valor2"].ToString()), NombreDeCondicion(numero3), NombreDeElemento(numero3, oleDbDataReader["valor3"].ToString()), oleDbDataReader["lista"].ToString(), oleDbDataReader["indice"].ToString());
				}
			}
		}
	}

	public void LeerDescuentos()
	{
		DGVDescuentos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM relacionesL WHERE tipo= 'D' ORDER BY indice", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVDescuentos.Rows.Add(Class4.NombreDe("P", oleDbDataReader["valor1"].ToString(), "compacto"), Class4.NombreDe("P", oleDbDataReader["valor2"].ToString(), "compacto"), oleDbDataReader["costo1"].ToString(), oleDbDataReader["costo2"].ToString(), oleDbDataReader["indice"].ToString());
				}
			}
		}
	}

	public void LeerListas()
	{
		DGVListas.Rows.Clear();
		CBLista.Items.Clear();
		DGVSeleccion.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM listasL ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text = "";
					if (Conversions.ToInteger(oleDbDataReader["dependencia"]) > 0)
					{
						text = "Lista " + oleDbDataReader["dependencia"].ToString();
					}
					DGVListas.Rows.Add(oleDbDataReader["numero"].ToString(), oleDbDataReader["nombre"].ToString(), text, oleDbDataReader["primario"].ToString(), oleDbDataReader["secundario"].ToString(), oleDbDataReader["decenas"].ToString(), oleDbDataReader["dual"].ToString());
					CBLista.Items.Add("Lista " + oleDbDataReader["numero"].ToString());
					DGVSeleccion.Rows.Add("Lista " + oleDbDataReader["numero"].ToString(), 1);
				}
			}
		}
		CBLista.Items.Add("");
	}

	public void LeerCombos()
	{
		CBExamen1.Items.Clear();
		CBExamen2.Items.Clear();
		CBExamen1.Items.Add("");
		CBExamen2.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE (valorizado= 1 OR tipo= 'I') ORDER BY compacto", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string codigo = oleDbDataReader["codigo"].ToString();
					CBExamen1.Items.Add(Class4.NombreDe("P", codigo, "compacto"));
					CBExamen2.Items.Add(Class4.NombreDe("P", codigo, "compacto"));
				}
			}
		}
	}

	public void LeerExamenes()
	{
		//Discarded unreachable code: IL_0431, IL_04e3
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("Codigo", "Codigo");
		dGVExamenes.Columns.Add("Nombre", "Nombre");
		dGVExamenes.Columns.Add("Generico", "Generico");
		dGVExamenes.Columns[0].Width = 75;
		dGVExamenes.Columns[1].Width = 150;
		dGVExamenes.Columns[2].Width = 80;
		dGVExamenes.Columns[2].Frozen = true;
		checked
		{
			int num = DGVSeleccion.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text = Conversions.ToString(DGVSeleccion.Rows[num2].Cells[0].Value);
				int num5 = 0;
				if (text.Length > 5)
				{
					num5 = Conversions.ToInteger(Strings.Right(text, text.Length - 5));
				}
				dGVExamenes.Columns.Add(text, text);
				dGVExamenes.Columns[num2 + 3].Width = 50;
				dGVExamenes.Columns[num2 + 3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				listas = (int[])Utils.CopyArray(listas, new int[num2 + 1]);
				listas[num2] = num5;
				if (Operators.ConditionalCompareObjectEqual(DGVSeleccion.Rows[num2].Cells[1].Value, 1, TextCompare: false))
				{
					dGVExamenes.Columns[num2 + 3].Visible = true;
				}
				else
				{
					dGVExamenes.Columns[num2 + 3].Visible = false;
				}
				num2++;
			}
			dGVExamenes.RowsDefaultCellStyle.BackColor = Color.White;
			dGVExamenes.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVExamenes = null;
			DGVExamenes.Rows.Clear();
			if (listas == null)
			{
				return;
			}
			int num6 = 0;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE (valorizado= 1 OR tipo= 'I') ORDER BY nombre", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				while (oleDbDataReader.Read())
				{
					string text2 = oleDbDataReader["codigo"].ToString();
					DGVExamenes.Rows.Add(text2, oleDbDataReader["nombre"].ToString(), oleDbDataReader["generico"].ToString());
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenescosL WHERE codigo= '" + text2 + "'", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							while (oleDbDataReader2.Read())
							{
								int num7 = Array.IndexOf(listas, Conversions.ToInteger(oleDbDataReader2["lista"]));
								if (num7 != -1)
								{
									DGVExamenes.Rows[num6].Cells[num7 + 3].Value = oleDbDataReader2["valor"].ToString();
								}
							}
						}
					}
					num6++;
				}
			}
		}
	}

	private void DesHabilitarTextosL()
	{
		TBNumero.ReadOnly = true;
		TBNombre.ReadOnly = true;
		CBLista.Enabled = false;
		TBPorcI.ReadOnly = true;
		TBPorcF.ReadOnly = true;
		CHBD.Enabled = false;
		CHDual.Enabled = false;
		DGVListas.Enabled = true;
	}

	private void DesHabilitarTextosR()
	{
		CBCondicion1.Enabled = false;
		CBValor1.Enabled = false;
		CBCondicion2.Enabled = false;
		CBValor2.Enabled = false;
		CBCondicion3.Enabled = false;
		CBValor3.Enabled = false;
		TBLista.ReadOnly = true;
		DGVRelaciones.Enabled = true;
	}

	private void DesHabilitarTextosD()
	{
		CBExamen1.Enabled = false;
		CBExamen2.Enabled = false;
		TBValor1.ReadOnly = true;
		TBValor2.ReadOnly = true;
		DGVDescuentos.Enabled = true;
	}

	private void HabilitarTextosL()
	{
		TBNumero.ReadOnly = false;
		TBNombre.ReadOnly = false;
		CBLista.Enabled = true;
		TBPorcI.ReadOnly = false;
		TBPorcF.ReadOnly = false;
		CHBD.Enabled = true;
		CHDual.Enabled = true;
		DGVListas.Enabled = false;
	}

	private void HabilitarTextosR()
	{
		CBCondicion1.Enabled = true;
		CBValor1.Enabled = true;
		CBCondicion2.Enabled = true;
		CBValor2.Enabled = true;
		CBCondicion3.Enabled = true;
		CBValor3.Enabled = true;
		TBLista.ReadOnly = false;
		DGVRelaciones.Enabled = false;
	}

	private void HabilitarTextosD()
	{
		CBExamen1.Enabled = true;
		CBExamen2.Enabled = true;
		TBValor1.ReadOnly = false;
		TBValor2.ReadOnly = false;
		DGVDescuentos.Enabled = false;
	}

	private void DesHabilitarBotonesL()
	{
		BCrearL.Visible = false;
		BModificarL.Visible = false;
		BEliminarL.Visible = false;
		BCalcularL.Visible = false;
		BAceptarL.Visible = true;
		BCancelarL.Visible = true;
	}

	private void DesHabilitarBotonesR()
	{
		BCrearR.Visible = false;
		BModificarR.Visible = false;
		BEliminarR.Visible = false;
		BAceptarR.Visible = true;
		BCancelarR.Visible = true;
	}

	private void DesHabilitarBotonesD()
	{
		BCrearD.Visible = false;
		BModificarD.Visible = false;
		BEliminarD.Visible = false;
		BAceptarD.Visible = true;
		BCancelarD.Visible = true;
	}

	private void DesHabilitarBotonesE()
	{
		BModificarE.Visible = false;
		BExportar.Visible = false;
		BAceptarE.Visible = true;
		BCancelarE.Visible = true;
	}

	private void HabilitarBotonesL()
	{
		BCrearL.Visible = true;
		BModificarL.Visible = true;
		BEliminarL.Visible = true;
		BCalcularL.Visible = true;
		BAceptarL.Visible = false;
		BCancelarL.Visible = false;
	}

	private void HabilitarBotonesR()
	{
		BCrearR.Visible = true;
		BModificarR.Visible = true;
		BEliminarR.Visible = true;
		BAceptarR.Visible = false;
		BCancelarR.Visible = false;
	}

	private void HabilitarBotonesD()
	{
		BCrearD.Visible = true;
		BModificarD.Visible = true;
		BEliminarD.Visible = true;
		BAceptarD.Visible = false;
		BCancelarD.Visible = false;
	}

	private void HabilitarBotonesE()
	{
		BModificarE.Visible = true;
		BExportar.Visible = true;
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
	}

	public void LimpiarTextosListas()
	{
		TBNumero.Text = "";
		TBNombre.Text = "";
		CBLista.Text = "";
		TBPorcI.Text = "";
		TBPorcF.Text = "";
		CHBD.Checked = false;
		CHDual.Checked = false;
	}

	public void LimpiarTextosRelaciones()
	{
		CBCondicion1.Text = "";
		CBValor1.Text = "";
		CBCondicion2.Text = "";
		CBValor2.Text = "";
		CBCondicion3.Text = "";
		CBValor3.Text = "";
		TBLista.Text = "";
	}

	public void LimpiarTextosDescuentos()
	{
		CBExamen1.Text = "";
		CBExamen2.Text = "";
		TBValor1.Text = "";
		TBValor2.Text = "";
	}

	public int NumeroDeCondicion(string condicion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM elementosdefL WHERE nombre= '" + condicion + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["numero"]);
			}
			return 0;
		}
	}

	public string NombreDeCondicion(int numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM elementosdefL WHERE numero= " + Conversions.ToString(numero), oleDbConnection);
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

	public string CodigoDeElemento(int numero, string nombre)
	{
		string cmdText = ((numero != 1) ? ("SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND nombre= '" + nombre + "'") : ("SELECT codigo FROM elementos1L WHERE nombre= '" + nombre + "'"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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

	public string NombreDeElemento(int numero, string codigo)
	{
		string cmdText = ((numero != 1) ? ("SELECT nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND codigo= '" + codigo + "'") : ("SELECT nombre FROM elementos1L WHERE codigo= '" + codigo + "'"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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

	public int SgteDisponible()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT indice FROM relacionesL ORDER BY indice DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["indice"]) + 1);
			}
			return 1;
		}
	}

	public bool ExisteLista(int numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM listasL WHERE numero= " + Conversions.ToString(numero), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteValor(string codigo, int lista)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT valor FROM examenescosL WHERE codigo= '" + codigo + "' AND lista= " + Conversions.ToString(lista), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int ValorDe(string codigo, int lista)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT valor FROM examenescosL WHERE codigo= '" + codigo + "' AND lista= " + Conversions.ToString(lista), oleDbConnection);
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

	private void Timer_Tick(object sender, EventArgs e)
	{
		string right = TSSLFecha.Text;
		TSSLFecha.Text = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
		string text = TSSLHora.Text;
		checked
		{
			int num = Conversions.ToInteger(Strings.Mid(text, text.Length - 1, 2));
			int num2 = Conversions.ToInteger(Strings.Mid(text, text.Length - 4, 2));
			int num3 = Conversions.ToInteger(Strings.Mid(text, 1, text.Length - 6));
			num++;
			if (num == 60)
			{
				num = 0;
				num2++;
			}
			if (num2 == 24)
			{
				num2 = 0;
				num3++;
			}
			TSSLHora.Text = num3 + ":" + num2.ToString("00") + ":" + num.ToString("00");
			if (Visible && ((Operators.CompareString(TSSLFecha.Text, right, TextCompare: false) != 0) | Class4.CierrePara(TSSLEstacion.Text, Conversions.ToInteger(MyProject.Forms.Menu00_Base.LSesion.Text))))
			{
				Class4.CerrarSesion();
				Hide();
				MyProject.Forms.Menu00_Base.LEstado.Text = "N";
				MyProject.Forms.Menu00_Base.Show();
			}
		}
	}

	private void TSMICierre_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión Usuario " + TSSLUsuario.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			Hide();
			MyProject.Forms.Menu00_Base.LEstado.Text = "N";
			MyProject.Forms.Menu00_Base.Show();
		}
	}

	private void TSMISalida_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión y Salir del Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			ProjectData.EndApp();
		}
	}

	private void TSMICitaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu11_Citaciones.Show();
		Hide();
	}

	private void TSMICotizaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu12_Cotizaciones.Show();
		Hide();
	}

	private void TSMIToma_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu21_TomadeMuestras.Show();
		Hide();
	}

	private void TSMIRecepcion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu22_Recepcion.Show();
		Hide();
	}

	private void TSMIAtencion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu23_Atencion.Show();
		Hide();
	}

	private void TSMITransferencias_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu31_Transferencias.Show();
		Hide();
	}

	private void TSMIRespaldos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu32_Respaldos.Show();
		Hide();
	}

	private void TSMIIntercambios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu33_Intercambios.Show();
		Hide();
	}

	private void TSMIGeneral_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu41_EstadisticaGeneral.Show();
		Hide();
	}

	private void TSMIEspecifica_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu42_EstadisticaEspecifica.Show();
		Hide();
	}

	private void TSMIValorizada_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu43_EstadisticaValorizada.Show();
		Hide();
	}

	private void TSMICalidad_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu44_ControldeCalidad.Show();
		Hide();
	}

	private void TSMIGlobal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu51_ParametrizacionSistema.Show();
		Hide();
	}

	private void TSMILocal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu52_ParametrizacionLocal.Show();
		Hide();
	}

	private void TSMIFormatosInf_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu54_FormatoInformes.Show();
		Hide();
	}

	private void TSMIPlanillas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu55_FormatoPlanillas.Show();
		Hide();
	}

	private void TSMIListados_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu56_FormatoListados.Show();
		Hide();
	}

	private void TSMIRecibos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu58_FormatoComprobantes.Show();
		Hide();
	}

	private void TSMIEtiquetas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu57_FormatoEtiquetas.Show();
		Hide();
	}

	private void TSMIBasicos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu61_DefinicionesBasicas.Show();
		Hide();
	}

	private void TSMIAdicionales_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu62_DefinicionesAdicionales.Show();
		Hide();
	}

	private void TSMIComplementarios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu65_DefinicionesComplementarias.Show();
		Hide();
	}

	private void TSMIConstituyentes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu63_DefinicionesConstituyentes.Show();
		Hide();
	}

	private void TSMICostos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu64_DefinicionesdeCostos.Show();
		Hide();
	}

	private void TSMIUsuarios_Click_1(object sender, EventArgs e)
	{
		MyProject.Forms.Menu66_Usuarios.Show();
		Hide();
	}

	private void TSMIPacientes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu67_Pacientes.Show();
		Hide();
	}

	private void TSMIPrestacionesDef_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu71_PrestacionesDefinicion.Show();
		Hide();
	}

	private void TSMIPrestacionesVal_Click(object sender, EventArgs e)
	{
	}

	private void TSMIConfiguracion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu81_ConexionEquipos.Show();
		Hide();
	}

	private void TSMIRegistro_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu82_ComunicacionEquipos.Show();
		Hide();
	}

	private void TSMIAyuda_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu91_Ayuda.Show();
		Hide();
	}

	private void BMenuP_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.Menu00_Base.Show();
	}

	private void TSMIRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}

	private void BRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}
}
