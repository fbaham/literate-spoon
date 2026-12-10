using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_ConfiguracionWebFtp : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TBSubDom")]
	private TextBox _TBSubDom;

	[AccessedThroughProperty("Label99")]
	private Label _Label99;

	[AccessedThroughProperty("TBAccesoBD")]
	private TextBox _TBAccesoBD;

	[AccessedThroughProperty("Label98")]
	private Label _Label98;

	[AccessedThroughProperty("TBUsuarioBD")]
	private TextBox _TBUsuarioBD;

	[AccessedThroughProperty("Label97")]
	private Label _Label97;

	[AccessedThroughProperty("TBID")]
	private TextBox _TBID;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBIPbd")]
	private TextBox _TBIPbd;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TBAccesoFtp")]
	private TextBox _TBAccesoFtp;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBUsuarioFtp")]
	private TextBox _TBUsuarioFtp;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBIPFtp")]
	private TextBox _TBIPFtp;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBFrecuencia1")]
	private TextBox _TBFrecuencia1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TBFrecuencia4")]
	private TextBox _TBFrecuencia4;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("TBFrecuencia3")]
	private TextBox _TBFrecuencia3;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("TBFrecuencia2")]
	private TextBox _TBFrecuencia2;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("CBF1")]
	private ComboBox _CBF1;

	[AccessedThroughProperty("CBF3")]
	private ComboBox _CBF3;

	[AccessedThroughProperty("CBF2")]
	private ComboBox _CBF2;

	[AccessedThroughProperty("CBF4")]
	private ComboBox _CBF4;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("TBAccesoBD2")]
	private TextBox _TBAccesoBD2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBUsuarioBD2")]
	private TextBox _TBUsuarioBD2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBID2")]
	private TextBox _TBID2;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TBIPbd2")]
	private TextBox _TBIPbd2;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("TBSubDom2")]
	private TextBox _TBSubDom2;

	[AccessedThroughProperty("TBAccesoFtp2")]
	private TextBox _TBAccesoFtp2;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBUsuarioFtp2")]
	private TextBox _TBUsuarioFtp2;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("TBIPFtp2")]
	private TextBox _TBIPFtp2;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("TBSubDom3")]
	private TextBox _TBSubDom3;

	[AccessedThroughProperty("TBAccesoFtp3")]
	private TextBox _TBAccesoFtp3;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TBUsuarioFtp3")]
	private TextBox _TBUsuarioFtp3;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TBIPFtp3")]
	private TextBox _TBIPFtp3;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("TBAccesoBD3")]
	private TextBox _TBAccesoBD3;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TBUsuarioBD3")]
	private TextBox _TBUsuarioBD3;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("TBID3")]
	private TextBox _TBID3;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("TBIpBd3")]
	private TextBox _TBIpBd3;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("BBd2")]
	private Button _BBd2;

	[AccessedThroughProperty("BBd1")]
	private Button _BBd1;

	[AccessedThroughProperty("BFtp1")]
	private Button _BFtp1;

	[AccessedThroughProperty("BFtp2")]
	private Button _BFtp2;

	[AccessedThroughProperty("BFtp3")]
	private Button _BFtp3;

	[AccessedThroughProperty("BBd3")]
	private Button _BBd3;

	private string servidorlab;

	private string perfil;

	internal virtual GroupBox GroupBox3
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

	internal virtual TextBox TBSubDom
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubDom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSubDom = value;
		}
	}

	internal virtual Label Label99
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label99;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label99 = value;
		}
	}

	internal virtual TextBox TBAccesoBD
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoBD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoBD = value;
		}
	}

	internal virtual Label Label98
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label98;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label98 = value;
		}
	}

	internal virtual TextBox TBUsuarioBD
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioBD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioBD = value;
		}
	}

	internal virtual Label Label97
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label97;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label97 = value;
		}
	}

	internal virtual TextBox TBID
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBID = value;
		}
	}

	internal virtual Label Label7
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

	internal virtual TextBox TBIPbd
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIPbd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIPbd = value;
		}
	}

	internal virtual Label Label2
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

	internal virtual GroupBox GroupBox1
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

	internal virtual TextBox TBAccesoFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoFtp = value;
		}
	}

	internal virtual Label Label3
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

	internal virtual TextBox TBUsuarioFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioFtp = value;
		}
	}

	internal virtual Label Label4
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

	internal virtual TextBox TBIPFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIPFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIPFtp = value;
		}
	}

	internal virtual Label Label6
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

	internal virtual Button BCancelar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelar != null)
			{
				_BCancelar.Click -= BCancelar_Click;
			}
			_BCancelar = value;
			if (_BCancelar != null)
			{
				_BCancelar.Click += BCancelar_Click;
			}
		}
	}

	internal virtual Button BAceptar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptar != null)
			{
				_BAceptar.Click -= BAceptar_Click;
			}
			_BAceptar = value;
			if (_BAceptar != null)
			{
				_BAceptar.Click += BAceptar_Click;
			}
		}
	}

	internal virtual TextBox TBFrecuencia1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFrecuencia1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBFrecuencia1 != null)
			{
				_TBFrecuencia1.KeyPress -= TBFrecuencia_KeyPress;
			}
			_TBFrecuencia1 = value;
			if (_TBFrecuencia1 != null)
			{
				_TBFrecuencia1.KeyPress += TBFrecuencia_KeyPress;
			}
		}
	}

	internal virtual Label Label1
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

	internal virtual GroupBox GroupBox2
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

	internal virtual TextBox TBFrecuencia4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFrecuencia4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBFrecuencia4 != null)
			{
				_TBFrecuencia4.KeyPress -= TBFrecuencia_KeyPress;
			}
			_TBFrecuencia4 = value;
			if (_TBFrecuencia4 != null)
			{
				_TBFrecuencia4.KeyPress += TBFrecuencia_KeyPress;
			}
		}
	}

	internal virtual Label Label13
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

	internal virtual TextBox TBFrecuencia3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFrecuencia3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBFrecuencia3 != null)
			{
				_TBFrecuencia3.KeyPress -= TBFrecuencia_KeyPress;
			}
			_TBFrecuencia3 = value;
			if (_TBFrecuencia3 != null)
			{
				_TBFrecuencia3.KeyPress += TBFrecuencia_KeyPress;
			}
		}
	}

	internal virtual Label Label11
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

	internal virtual TextBox TBFrecuencia2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFrecuencia2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBFrecuencia2 != null)
			{
				_TBFrecuencia2.KeyPress -= TBFrecuencia_KeyPress;
			}
			_TBFrecuencia2 = value;
			if (_TBFrecuencia2 != null)
			{
				_TBFrecuencia2.KeyPress += TBFrecuencia_KeyPress;
			}
		}
	}

	internal virtual Label Label9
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

	internal virtual ComboBox CBF1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBF1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBF1 = value;
		}
	}

	internal virtual ComboBox CBF3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBF3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBF3 = value;
		}
	}

	internal virtual ComboBox CBF2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBF2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBF2 = value;
		}
	}

	internal virtual ComboBox CBF4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBF4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBF4 = value;
		}
	}

	internal virtual GroupBox GroupBox4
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

	internal virtual TextBox TBAccesoBD2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoBD2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoBD2 = value;
		}
	}

	internal virtual Label Label5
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

	internal virtual TextBox TBUsuarioBD2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioBD2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioBD2 = value;
		}
	}

	internal virtual Label Label8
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

	internal virtual TextBox TBID2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBID2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBID2 = value;
		}
	}

	internal virtual Label Label10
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

	internal virtual TextBox TBIPbd2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIPbd2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIPbd2 = value;
		}
	}

	internal virtual Label Label12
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

	internal virtual GroupBox GroupBox5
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

	internal virtual Label Label14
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

	internal virtual TextBox TBSubDom2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubDom2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSubDom2 = value;
		}
	}

	internal virtual TextBox TBAccesoFtp2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoFtp2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoFtp2 = value;
		}
	}

	internal virtual Label Label15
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

	internal virtual TextBox TBUsuarioFtp2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioFtp2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioFtp2 = value;
		}
	}

	internal virtual Label Label16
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

	internal virtual TextBox TBIPFtp2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIPFtp2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIPFtp2 = value;
		}
	}

	internal virtual Label Label17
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

	internal virtual GroupBox GroupBox6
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

	internal virtual Label Label18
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

	internal virtual TextBox TBSubDom3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubDom3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSubDom3 = value;
		}
	}

	internal virtual TextBox TBAccesoFtp3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoFtp3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoFtp3 = value;
		}
	}

	internal virtual Label Label19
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

	internal virtual TextBox TBUsuarioFtp3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioFtp3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioFtp3 = value;
		}
	}

	internal virtual Label Label20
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

	internal virtual TextBox TBIPFtp3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIPFtp3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIPFtp3 = value;
		}
	}

	internal virtual Label Label21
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

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual TextBox TBAccesoBD3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoBD3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoBD3 = value;
		}
	}

	internal virtual Label Label22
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

	internal virtual TextBox TBUsuarioBD3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioBD3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioBD3 = value;
		}
	}

	internal virtual Label Label23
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

	internal virtual TextBox TBID3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBID3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBID3 = value;
		}
	}

	internal virtual Label Label24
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

	internal virtual TextBox TBIpBd3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIpBd3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIpBd3 = value;
		}
	}

	internal virtual Label Label25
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

	internal virtual Button BBd2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBd2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBd2 != null)
			{
				_BBd2.Click -= BBd2_Click;
			}
			_BBd2 = value;
			if (_BBd2 != null)
			{
				_BBd2.Click += BBd2_Click;
			}
		}
	}

	internal virtual Button BBd1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBd1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBd1 != null)
			{
				_BBd1.Click -= BBd1_Click;
			}
			_BBd1 = value;
			if (_BBd1 != null)
			{
				_BBd1.Click += BBd1_Click;
			}
		}
	}

	internal virtual Button BFtp1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFtp1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFtp1 != null)
			{
				_BFtp1.Click -= BFtp1_Click;
			}
			_BFtp1 = value;
			if (_BFtp1 != null)
			{
				_BFtp1.Click += BFtp1_Click;
			}
		}
	}

	internal virtual Button BFtp2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFtp2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFtp2 != null)
			{
				_BFtp2.Click -= BFtp2_Click;
			}
			_BFtp2 = value;
			if (_BFtp2 != null)
			{
				_BFtp2.Click += BFtp2_Click;
			}
		}
	}

	internal virtual Button BFtp3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFtp3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFtp3 != null)
			{
				_BFtp3.Click -= BFtp3_Click;
			}
			_BFtp3 = value;
			if (_BFtp3 != null)
			{
				_BFtp3.Click += BFtp3_Click;
			}
		}
	}

	internal virtual Button BBd3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBd3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBd3 != null)
			{
				_BBd3.Click -= BBd3_Click;
			}
			_BBd3 = value;
			if (_BBd3 != null)
			{
				_BBd3.Click += BBd3_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_ConfiguracionWebFtp()
	{
		Load += Configuracion_Load;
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this._BBd1 = new System.Windows.Forms.Button();
		this._BBd1.Click += new System.EventHandler(this.BBd1_Click);
		this.TBAccesoBD = new System.Windows.Forms.TextBox();
		this.Label98 = new System.Windows.Forms.Label();
		this.TBUsuarioBD = new System.Windows.Forms.TextBox();
		this.Label97 = new System.Windows.Forms.Label();
		this.TBID = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBIPbd = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBSubDom = new System.Windows.Forms.TextBox();
		this.Label99 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BFtp1 = new System.Windows.Forms.Button();
		this._BFtp1.Click += new System.EventHandler(this.BFtp1_Click);
		this.TBAccesoFtp = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBUsuarioFtp = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBIPFtp = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._TBFrecuencia1 = new System.Windows.Forms.TextBox();
		this._TBFrecuencia1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBFrecuencia_KeyPress);
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.CBF4 = new System.Windows.Forms.ComboBox();
		this.CBF3 = new System.Windows.Forms.ComboBox();
		this.CBF2 = new System.Windows.Forms.ComboBox();
		this.CBF1 = new System.Windows.Forms.ComboBox();
		this._TBFrecuencia4 = new System.Windows.Forms.TextBox();
		this._TBFrecuencia4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBFrecuencia_KeyPress);
		this.Label13 = new System.Windows.Forms.Label();
		this._TBFrecuencia3 = new System.Windows.Forms.TextBox();
		this._TBFrecuencia3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBFrecuencia_KeyPress);
		this.Label11 = new System.Windows.Forms.Label();
		this._TBFrecuencia2 = new System.Windows.Forms.TextBox();
		this._TBFrecuencia2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBFrecuencia_KeyPress);
		this.Label9 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this._BBd2 = new System.Windows.Forms.Button();
		this._BBd2.Click += new System.EventHandler(this.BBd2_Click);
		this.TBAccesoBD2 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBUsuarioBD2 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBID2 = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TBIPbd2 = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this._BFtp2 = new System.Windows.Forms.Button();
		this._BFtp2.Click += new System.EventHandler(this.BFtp2_Click);
		this.Label14 = new System.Windows.Forms.Label();
		this.TBSubDom2 = new System.Windows.Forms.TextBox();
		this.TBAccesoFtp2 = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBUsuarioFtp2 = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.TBIPFtp2 = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this._BFtp3 = new System.Windows.Forms.Button();
		this._BFtp3.Click += new System.EventHandler(this.BFtp3_Click);
		this.Label18 = new System.Windows.Forms.Label();
		this.TBSubDom3 = new System.Windows.Forms.TextBox();
		this.TBAccesoFtp3 = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.TBUsuarioFtp3 = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.TBIPFtp3 = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this._BBd3 = new System.Windows.Forms.Button();
		this._BBd3.Click += new System.EventHandler(this.BBd3_Click);
		this.TBAccesoBD3 = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBUsuarioBD3 = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.TBID3 = new System.Windows.Forms.TextBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.TBIpBd3 = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this._BBd1);
		this.GroupBox3.Controls.Add(this.TBAccesoBD);
		this.GroupBox3.Controls.Add(this.Label98);
		this.GroupBox3.Controls.Add(this.TBUsuarioBD);
		this.GroupBox3.Controls.Add(this.Label97);
		this.GroupBox3.Controls.Add(this.TBID);
		this.GroupBox3.Controls.Add(this.Label7);
		this.GroupBox3.Controls.Add(this.TBIPbd);
		this.GroupBox3.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		System.Drawing.Point location = new System.Drawing.Point(23, 21);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		System.Drawing.Size size = new System.Drawing.Size(306, 133);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 56;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Servidor Base de Datos";
		this._BBd1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBd = this._BBd1;
		location = new System.Drawing.Point(96, 99);
		bBd.Location = location;
		this._BBd1.Name = "BBd1";
		System.Windows.Forms.Button bBd2 = this._BBd1;
		size = new System.Drawing.Size(22, 25);
		bBd2.Size = size;
		this._BBd1.TabIndex = 132;
		this._BBd1.Text = "?";
		this._BBd1.UseVisualStyleBackColor = true;
		this.TBAccesoBD.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoBD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoBD = this.TBAccesoBD;
		location = new System.Drawing.Point(120, 100);
		tBAccesoBD.Location = location;
		this.TBAccesoBD.MaxLength = 25;
		this.TBAccesoBD.Name = "TBAccesoBD";
		System.Windows.Forms.TextBox tBAccesoBD2 = this.TBAccesoBD;
		size = new System.Drawing.Size(162, 23);
		tBAccesoBD2.Size = size;
		this.TBAccesoBD.TabIndex = 52;
		this.TBAccesoBD.UseSystemPasswordChar = true;
		this.Label98.AutoSize = true;
		System.Windows.Forms.Label label = this.Label98;
		location = new System.Drawing.Point(21, 103);
		label.Location = location;
		this.Label98.Name = "Label98";
		System.Windows.Forms.Label label2 = this.Label98;
		size = new System.Drawing.Size(47, 13);
		label2.Size = size;
		this.Label98.TabIndex = 51;
		this.Label98.Text = "Acceso";
		this.TBUsuarioBD.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuarioBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuarioBD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuarioBD = this.TBUsuarioBD;
		location = new System.Drawing.Point(120, 75);
		tBUsuarioBD.Location = location;
		this.TBUsuarioBD.MaxLength = 25;
		this.TBUsuarioBD.Name = "TBUsuarioBD";
		System.Windows.Forms.TextBox tBUsuarioBD2 = this.TBUsuarioBD;
		size = new System.Drawing.Size(162, 23);
		tBUsuarioBD2.Size = size;
		this.TBUsuarioBD.TabIndex = 50;
		this.Label97.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label97;
		location = new System.Drawing.Point(21, 78);
		label3.Location = location;
		this.Label97.Name = "Label97";
		System.Windows.Forms.Label label4 = this.Label97;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label97.TabIndex = 49;
		this.Label97.Text = "Usuario";
		this.TBID.BackColor = System.Drawing.SystemColors.Control;
		this.TBID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBID.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBID = this.TBID;
		location = new System.Drawing.Point(120, 50);
		tBID.Location = location;
		this.TBID.MaxLength = 25;
		this.TBID.Name = "TBID";
		System.Windows.Forms.TextBox tBID2 = this.TBID;
		size = new System.Drawing.Size(162, 23);
		tBID2.Size = size;
		this.TBID.TabIndex = 48;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label7;
		location = new System.Drawing.Point(21, 53);
		label5.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label6 = this.Label7;
		size = new System.Drawing.Size(81, 13);
		label6.Size = size;
		this.Label7.TabIndex = 47;
		this.Label7.Text = "Nombre B.D.";
		this.TBIPbd.BackColor = System.Drawing.SystemColors.Control;
		this.TBIPbd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIPbd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIPbd = this.TBIPbd;
		location = new System.Drawing.Point(120, 25);
		tBIPbd.Location = location;
		this.TBIPbd.MaxLength = 25;
		this.TBIPbd.Name = "TBIPbd";
		System.Windows.Forms.TextBox tBIPbd2 = this.TBIPbd;
		size = new System.Drawing.Size(162, 23);
		tBIPbd2.Size = size;
		this.TBIPbd.TabIndex = 46;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(21, 28);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(76, 13);
		label8.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Dirección IP";
		this.TBSubDom.BackColor = System.Drawing.SystemColors.Control;
		this.TBSubDom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSubDom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSubDom = this.TBSubDom;
		location = new System.Drawing.Point(120, 50);
		tBSubDom.Location = location;
		this.TBSubDom.MaxLength = 50;
		this.TBSubDom.Name = "TBSubDom";
		System.Windows.Forms.TextBox tBSubDom2 = this.TBSubDom;
		size = new System.Drawing.Size(162, 23);
		tBSubDom2.Size = size;
		this.TBSubDom.TabIndex = 54;
		this.Label99.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label99;
		location = new System.Drawing.Point(21, 54);
		label9.Location = location;
		this.Label99.Name = "Label99";
		System.Windows.Forms.Label label10 = this.Label99;
		size = new System.Drawing.Size(76, 13);
		label10.Size = size;
		this.Label99.TabIndex = 53;
		this.Label99.Text = "SubDominio";
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._BFtp1);
		this.GroupBox1.Controls.Add(this.Label99);
		this.GroupBox1.Controls.Add(this.TBSubDom);
		this.GroupBox1.Controls.Add(this.TBAccesoFtp);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.TBUsuarioFtp);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.TBIPFtp);
		this.GroupBox1.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(344, 21);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(306, 133);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 57;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Servidor FTP";
		this._BFtp1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFtp = this._BFtp1;
		location = new System.Drawing.Point(96, 99);
		bFtp.Location = location;
		this._BFtp1.Name = "BFtp1";
		System.Windows.Forms.Button bFtp2 = this._BFtp1;
		size = new System.Drawing.Size(22, 25);
		bFtp2.Size = size;
		this._BFtp1.TabIndex = 132;
		this._BFtp1.Text = "?";
		this._BFtp1.UseVisualStyleBackColor = true;
		this.TBAccesoFtp.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoFtp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoFtp.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoFtp = this.TBAccesoFtp;
		location = new System.Drawing.Point(120, 100);
		tBAccesoFtp.Location = location;
		this.TBAccesoFtp.MaxLength = 25;
		this.TBAccesoFtp.Name = "TBAccesoFtp";
		System.Windows.Forms.TextBox tBAccesoFtp2 = this.TBAccesoFtp;
		size = new System.Drawing.Size(162, 23);
		tBAccesoFtp2.Size = size;
		this.TBAccesoFtp.TabIndex = 52;
		this.TBAccesoFtp.UseSystemPasswordChar = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(21, 104);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(47, 13);
		label12.Size = size;
		this.Label3.TabIndex = 51;
		this.Label3.Text = "Acceso";
		this.TBUsuarioFtp.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuarioFtp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuarioFtp.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuarioFtp = this.TBUsuarioFtp;
		location = new System.Drawing.Point(120, 75);
		tBUsuarioFtp.Location = location;
		this.TBUsuarioFtp.MaxLength = 25;
		this.TBUsuarioFtp.Name = "TBUsuarioFtp";
		System.Windows.Forms.TextBox tBUsuarioFtp2 = this.TBUsuarioFtp;
		size = new System.Drawing.Size(162, 23);
		tBUsuarioFtp2.Size = size;
		this.TBUsuarioFtp.TabIndex = 50;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(21, 79);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(50, 13);
		label14.Size = size;
		this.Label4.TabIndex = 49;
		this.Label4.Text = "Usuario";
		this.TBIPFtp.BackColor = System.Drawing.SystemColors.Control;
		this.TBIPFtp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIPFtp.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIPFtp = this.TBIPFtp;
		location = new System.Drawing.Point(120, 25);
		tBIPFtp.Location = location;
		this.TBIPFtp.MaxLength = 25;
		this.TBIPFtp.Name = "TBIPFtp";
		System.Windows.Forms.TextBox tBIPFtp2 = this.TBIPFtp;
		size = new System.Drawing.Size(162, 23);
		tBIPFtp2.Size = size;
		this.TBIPFtp.TabIndex = 46;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label6;
		location = new System.Drawing.Point(21, 29);
		label15.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label16 = this.Label6;
		size = new System.Drawing.Size(76, 13);
		label16.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "Dirección IP";
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(524, 604);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(69, 22);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 81;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(447, 604);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(69, 22);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 80;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._TBFrecuencia1.BackColor = System.Drawing.SystemColors.Control;
		this._TBFrecuencia1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBFrecuencia1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFrecuencia = this._TBFrecuencia1;
		location = new System.Drawing.Point(195, 21);
		tBFrecuencia.Location = location;
		this._TBFrecuencia1.MaxLength = 5;
		this._TBFrecuencia1.Name = "TBFrecuencia1";
		System.Windows.Forms.TextBox tBFrecuencia2 = this._TBFrecuencia1;
		size = new System.Drawing.Size(47, 23);
		tBFrecuencia2.Size = size;
		this._TBFrecuencia1.TabIndex = 83;
		this._TBFrecuencia1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(21, 25);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(134, 13);
		label18.Size = size;
		this.Label1.TabIndex = 82;
		this.Label1.Text = "Incorporar desde Web";
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.CBF4);
		this.GroupBox2.Controls.Add(this.CBF3);
		this.GroupBox2.Controls.Add(this.CBF2);
		this.GroupBox2.Controls.Add(this.CBF1);
		this.GroupBox2.Controls.Add(this._TBFrecuencia4);
		this.GroupBox2.Controls.Add(this.Label13);
		this.GroupBox2.Controls.Add(this._TBFrecuencia3);
		this.GroupBox2.Controls.Add(this.Label11);
		this.GroupBox2.Controls.Add(this._TBFrecuencia2);
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this._TBFrecuencia1);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(143, 461);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(375, 132);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 85;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Frecuencias para Auto";
		this.CBF4.BackColor = System.Drawing.SystemColors.Window;
		this.CBF4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBF4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBF4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBF4.FormattingEnabled = true;
		this.CBF4.Items.AddRange(new object[3] { "", "minutos", "horas (diario)" });
		System.Windows.Forms.ComboBox cBF = this.CBF4;
		location = new System.Drawing.Point(251, 96);
		cBF.Location = location;
		this.CBF4.Name = "CBF4";
		System.Windows.Forms.ComboBox cBF2 = this.CBF4;
		size = new System.Drawing.Size(100, 22);
		cBF2.Size = size;
		this.CBF4.TabIndex = 139;
		this.CBF3.BackColor = System.Drawing.SystemColors.Window;
		this.CBF3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBF3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBF3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBF3.FormattingEnabled = true;
		this.CBF3.Items.AddRange(new object[3] { "", "minutos", "horas (diario)" });
		System.Windows.Forms.ComboBox cBF3 = this.CBF3;
		location = new System.Drawing.Point(251, 71);
		cBF3.Location = location;
		this.CBF3.Name = "CBF3";
		System.Windows.Forms.ComboBox cBF4 = this.CBF3;
		size = new System.Drawing.Size(100, 22);
		cBF4.Size = size;
		this.CBF3.TabIndex = 138;
		this.CBF2.BackColor = System.Drawing.SystemColors.Window;
		this.CBF2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBF2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBF2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBF2.FormattingEnabled = true;
		this.CBF2.Items.AddRange(new object[3] { "", "minutos", "horas (diario)" });
		System.Windows.Forms.ComboBox cBF5 = this.CBF2;
		location = new System.Drawing.Point(251, 46);
		cBF5.Location = location;
		this.CBF2.Name = "CBF2";
		System.Windows.Forms.ComboBox cBF6 = this.CBF2;
		size = new System.Drawing.Size(100, 22);
		cBF6.Size = size;
		this.CBF2.TabIndex = 137;
		this.CBF1.BackColor = System.Drawing.SystemColors.Window;
		this.CBF1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBF1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBF1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBF1.FormattingEnabled = true;
		this.CBF1.Items.AddRange(new object[3] { "", "minutos", "horas (diario)" });
		System.Windows.Forms.ComboBox cBF7 = this.CBF1;
		location = new System.Drawing.Point(251, 21);
		cBF7.Location = location;
		this.CBF1.Name = "CBF1";
		System.Windows.Forms.ComboBox cBF8 = this.CBF1;
		size = new System.Drawing.Size(100, 22);
		cBF8.Size = size;
		this.CBF1.TabIndex = 136;
		this._TBFrecuencia4.BackColor = System.Drawing.SystemColors.Control;
		this._TBFrecuencia4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBFrecuencia4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFrecuencia3 = this._TBFrecuencia4;
		location = new System.Drawing.Point(195, 96);
		tBFrecuencia3.Location = location;
		this._TBFrecuencia4.MaxLength = 5;
		this._TBFrecuencia4.Name = "TBFrecuencia4";
		System.Windows.Forms.TextBox tBFrecuencia4 = this._TBFrecuencia4;
		size = new System.Drawing.Size(47, 23);
		tBFrecuencia4.Size = size;
		this._TBFrecuencia4.TabIndex = 92;
		this._TBFrecuencia4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label13.AutoSize = true;
		this.Label13.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label19 = this.Label13;
		location = new System.Drawing.Point(21, 100);
		label19.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label20 = this.Label13;
		size = new System.Drawing.Size(140, 13);
		label20.Size = size;
		this.Label13.TabIndex = 91;
		this.Label13.Text = "Enviar Rechazos a Web";
		this._TBFrecuencia3.BackColor = System.Drawing.SystemColors.Control;
		this._TBFrecuencia3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBFrecuencia3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFrecuencia5 = this._TBFrecuencia3;
		location = new System.Drawing.Point(195, 71);
		tBFrecuencia5.Location = location;
		this._TBFrecuencia3.MaxLength = 5;
		this._TBFrecuencia3.Name = "TBFrecuencia3";
		System.Windows.Forms.TextBox tBFrecuencia6 = this._TBFrecuencia3;
		size = new System.Drawing.Size(47, 23);
		tBFrecuencia6.Size = size;
		this._TBFrecuencia3.TabIndex = 89;
		this._TBFrecuencia3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label11.AutoSize = true;
		this.Label11.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label21 = this.Label11;
		location = new System.Drawing.Point(21, 75);
		label21.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label22 = this.Label11;
		size = new System.Drawing.Size(164, 13);
		label22.Size = size;
		this.Label11.TabIndex = 88;
		this.Label11.Text = "Actualizar desde/hacia Web";
		this._TBFrecuencia2.BackColor = System.Drawing.SystemColors.Control;
		this._TBFrecuencia2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBFrecuencia2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFrecuencia7 = this._TBFrecuencia2;
		location = new System.Drawing.Point(195, 46);
		tBFrecuencia7.Location = location;
		this._TBFrecuencia2.MaxLength = 5;
		this._TBFrecuencia2.Name = "TBFrecuencia2";
		System.Windows.Forms.TextBox tBFrecuencia8 = this._TBFrecuencia2;
		size = new System.Drawing.Size(47, 23);
		tBFrecuencia8.Size = size;
		this._TBFrecuencia2.TabIndex = 86;
		this._TBFrecuencia2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label9.AutoSize = true;
		this.Label9.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label23 = this.Label9;
		location = new System.Drawing.Point(21, 50);
		label23.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label24 = this.Label9;
		size = new System.Drawing.Size(142, 13);
		label24.Size = size;
		this.Label9.TabIndex = 85;
		this.Label9.Text = "Subir Resultados a Web";
		this.GroupBox4.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox4.Controls.Add(this._BBd2);
		this.GroupBox4.Controls.Add(this.TBAccesoBD2);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.TBUsuarioBD2);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.TBID2);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Controls.Add(this.TBIPbd2);
		this.GroupBox4.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(23, 163);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(306, 133);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 86;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Servidor Base de Datos Alternativo";
		this._BBd2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBd3 = this._BBd2;
		location = new System.Drawing.Point(96, 99);
		bBd3.Location = location;
		this._BBd2.Name = "BBd2";
		System.Windows.Forms.Button bBd4 = this._BBd2;
		size = new System.Drawing.Size(22, 25);
		bBd4.Size = size;
		this._BBd2.TabIndex = 131;
		this._BBd2.Text = "?";
		this._BBd2.UseVisualStyleBackColor = true;
		this.TBAccesoBD2.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoBD2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoBD2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoBD3 = this.TBAccesoBD2;
		location = new System.Drawing.Point(120, 100);
		tBAccesoBD3.Location = location;
		this.TBAccesoBD2.MaxLength = 25;
		this.TBAccesoBD2.Name = "TBAccesoBD2";
		System.Windows.Forms.TextBox tBAccesoBD4 = this.TBAccesoBD2;
		size = new System.Drawing.Size(162, 23);
		tBAccesoBD4.Size = size;
		this.TBAccesoBD2.TabIndex = 52;
		this.TBAccesoBD2.UseSystemPasswordChar = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(21, 103);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(47, 13);
		label26.Size = size;
		this.Label5.TabIndex = 51;
		this.Label5.Text = "Acceso";
		this.TBUsuarioBD2.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuarioBD2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuarioBD2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuarioBD3 = this.TBUsuarioBD2;
		location = new System.Drawing.Point(120, 75);
		tBUsuarioBD3.Location = location;
		this.TBUsuarioBD2.MaxLength = 25;
		this.TBUsuarioBD2.Name = "TBUsuarioBD2";
		System.Windows.Forms.TextBox tBUsuarioBD4 = this.TBUsuarioBD2;
		size = new System.Drawing.Size(162, 23);
		tBUsuarioBD4.Size = size;
		this.TBUsuarioBD2.TabIndex = 50;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label8;
		location = new System.Drawing.Point(21, 78);
		label27.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label28 = this.Label8;
		size = new System.Drawing.Size(50, 13);
		label28.Size = size;
		this.Label8.TabIndex = 49;
		this.Label8.Text = "Usuario";
		this.TBID2.BackColor = System.Drawing.SystemColors.Control;
		this.TBID2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBID2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBID3 = this.TBID2;
		location = new System.Drawing.Point(120, 50);
		tBID3.Location = location;
		this.TBID2.MaxLength = 25;
		this.TBID2.Name = "TBID2";
		System.Windows.Forms.TextBox tBID4 = this.TBID2;
		size = new System.Drawing.Size(162, 23);
		tBID4.Size = size;
		this.TBID2.TabIndex = 48;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label10;
		location = new System.Drawing.Point(21, 53);
		label29.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label30 = this.Label10;
		size = new System.Drawing.Size(81, 13);
		label30.Size = size;
		this.Label10.TabIndex = 47;
		this.Label10.Text = "Nombre B.D.";
		this.TBIPbd2.BackColor = System.Drawing.SystemColors.Control;
		this.TBIPbd2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIPbd2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIPbd3 = this.TBIPbd2;
		location = new System.Drawing.Point(120, 25);
		tBIPbd3.Location = location;
		this.TBIPbd2.MaxLength = 25;
		this.TBIPbd2.Name = "TBIPbd2";
		System.Windows.Forms.TextBox tBIPbd4 = this.TBIPbd2;
		size = new System.Drawing.Size(162, 23);
		tBIPbd4.Size = size;
		this.TBIPbd2.TabIndex = 46;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label12;
		location = new System.Drawing.Point(21, 28);
		label31.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label32 = this.Label12;
		size = new System.Drawing.Size(76, 13);
		label32.Size = size;
		this.Label12.TabIndex = 2;
		this.Label12.Text = "Dirección IP";
		this.GroupBox5.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox5.Controls.Add(this._BFtp2);
		this.GroupBox5.Controls.Add(this.Label14);
		this.GroupBox5.Controls.Add(this.TBSubDom2);
		this.GroupBox5.Controls.Add(this.TBAccesoFtp2);
		this.GroupBox5.Controls.Add(this.Label15);
		this.GroupBox5.Controls.Add(this.TBUsuarioFtp2);
		this.GroupBox5.Controls.Add(this.Label16);
		this.GroupBox5.Controls.Add(this.TBIPFtp2);
		this.GroupBox5.Controls.Add(this.Label17);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(344, 163);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(306, 133);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 87;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Servidor FTP Alternativo";
		this._BFtp2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFtp3 = this._BFtp2;
		location = new System.Drawing.Point(96, 99);
		bFtp3.Location = location;
		this._BFtp2.Name = "BFtp2";
		System.Windows.Forms.Button bFtp4 = this._BFtp2;
		size = new System.Drawing.Size(22, 25);
		bFtp4.Size = size;
		this._BFtp2.TabIndex = 132;
		this._BFtp2.Text = "?";
		this._BFtp2.UseVisualStyleBackColor = true;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label14;
		location = new System.Drawing.Point(21, 54);
		label33.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label34 = this.Label14;
		size = new System.Drawing.Size(76, 13);
		label34.Size = size;
		this.Label14.TabIndex = 53;
		this.Label14.Text = "SubDominio";
		this.TBSubDom2.BackColor = System.Drawing.SystemColors.Control;
		this.TBSubDom2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSubDom2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSubDom3 = this.TBSubDom2;
		location = new System.Drawing.Point(120, 50);
		tBSubDom3.Location = location;
		this.TBSubDom2.MaxLength = 50;
		this.TBSubDom2.Name = "TBSubDom2";
		System.Windows.Forms.TextBox tBSubDom4 = this.TBSubDom2;
		size = new System.Drawing.Size(162, 23);
		tBSubDom4.Size = size;
		this.TBSubDom2.TabIndex = 54;
		this.TBAccesoFtp2.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoFtp2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoFtp2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoFtp3 = this.TBAccesoFtp2;
		location = new System.Drawing.Point(120, 100);
		tBAccesoFtp3.Location = location;
		this.TBAccesoFtp2.MaxLength = 25;
		this.TBAccesoFtp2.Name = "TBAccesoFtp2";
		System.Windows.Forms.TextBox tBAccesoFtp4 = this.TBAccesoFtp2;
		size = new System.Drawing.Size(162, 23);
		tBAccesoFtp4.Size = size;
		this.TBAccesoFtp2.TabIndex = 52;
		this.TBAccesoFtp2.UseSystemPasswordChar = true;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label15;
		location = new System.Drawing.Point(21, 104);
		label35.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label36 = this.Label15;
		size = new System.Drawing.Size(47, 13);
		label36.Size = size;
		this.Label15.TabIndex = 51;
		this.Label15.Text = "Acceso";
		this.TBUsuarioFtp2.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuarioFtp2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuarioFtp2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuarioFtp3 = this.TBUsuarioFtp2;
		location = new System.Drawing.Point(120, 75);
		tBUsuarioFtp3.Location = location;
		this.TBUsuarioFtp2.MaxLength = 25;
		this.TBUsuarioFtp2.Name = "TBUsuarioFtp2";
		System.Windows.Forms.TextBox tBUsuarioFtp4 = this.TBUsuarioFtp2;
		size = new System.Drawing.Size(162, 23);
		tBUsuarioFtp4.Size = size;
		this.TBUsuarioFtp2.TabIndex = 50;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label16;
		location = new System.Drawing.Point(21, 79);
		label37.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label38 = this.Label16;
		size = new System.Drawing.Size(50, 13);
		label38.Size = size;
		this.Label16.TabIndex = 49;
		this.Label16.Text = "Usuario";
		this.TBIPFtp2.BackColor = System.Drawing.SystemColors.Control;
		this.TBIPFtp2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIPFtp2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIPFtp3 = this.TBIPFtp2;
		location = new System.Drawing.Point(120, 25);
		tBIPFtp3.Location = location;
		this.TBIPFtp2.MaxLength = 25;
		this.TBIPFtp2.Name = "TBIPFtp2";
		System.Windows.Forms.TextBox tBIPFtp4 = this.TBIPFtp2;
		size = new System.Drawing.Size(162, 23);
		tBIPFtp4.Size = size;
		this.TBIPFtp2.TabIndex = 46;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label17;
		location = new System.Drawing.Point(21, 29);
		label39.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label40 = this.Label17;
		size = new System.Drawing.Size(76, 13);
		label40.Size = size;
		this.Label17.TabIndex = 2;
		this.Label17.Text = "Dirección IP";
		this.GroupBox6.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox6.Controls.Add(this._BFtp3);
		this.GroupBox6.Controls.Add(this.Label18);
		this.GroupBox6.Controls.Add(this.TBSubDom3);
		this.GroupBox6.Controls.Add(this.TBAccesoFtp3);
		this.GroupBox6.Controls.Add(this.Label19);
		this.GroupBox6.Controls.Add(this.TBUsuarioFtp3);
		this.GroupBox6.Controls.Add(this.Label20);
		this.GroupBox6.Controls.Add(this.TBIPFtp3);
		this.GroupBox6.Controls.Add(this.Label21);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(344, 306);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(306, 133);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 88;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Servidor FTP Común";
		this._BFtp3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFtp5 = this._BFtp3;
		location = new System.Drawing.Point(96, 99);
		bFtp5.Location = location;
		this._BFtp3.Name = "BFtp3";
		System.Windows.Forms.Button bFtp6 = this._BFtp3;
		size = new System.Drawing.Size(22, 25);
		bFtp6.Size = size;
		this._BFtp3.TabIndex = 132;
		this._BFtp3.Text = "?";
		this._BFtp3.UseVisualStyleBackColor = true;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label18;
		location = new System.Drawing.Point(21, 54);
		label41.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label42 = this.Label18;
		size = new System.Drawing.Size(76, 13);
		label42.Size = size;
		this.Label18.TabIndex = 53;
		this.Label18.Text = "SubDominio";
		this.TBSubDom3.BackColor = System.Drawing.SystemColors.Control;
		this.TBSubDom3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSubDom3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSubDom5 = this.TBSubDom3;
		location = new System.Drawing.Point(120, 50);
		tBSubDom5.Location = location;
		this.TBSubDom3.MaxLength = 50;
		this.TBSubDom3.Name = "TBSubDom3";
		System.Windows.Forms.TextBox tBSubDom6 = this.TBSubDom3;
		size = new System.Drawing.Size(162, 23);
		tBSubDom6.Size = size;
		this.TBSubDom3.TabIndex = 54;
		this.TBAccesoFtp3.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoFtp3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoFtp3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoFtp5 = this.TBAccesoFtp3;
		location = new System.Drawing.Point(120, 100);
		tBAccesoFtp5.Location = location;
		this.TBAccesoFtp3.MaxLength = 25;
		this.TBAccesoFtp3.Name = "TBAccesoFtp3";
		System.Windows.Forms.TextBox tBAccesoFtp6 = this.TBAccesoFtp3;
		size = new System.Drawing.Size(162, 23);
		tBAccesoFtp6.Size = size;
		this.TBAccesoFtp3.TabIndex = 52;
		this.TBAccesoFtp3.UseSystemPasswordChar = true;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label19;
		location = new System.Drawing.Point(21, 104);
		label43.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label44 = this.Label19;
		size = new System.Drawing.Size(47, 13);
		label44.Size = size;
		this.Label19.TabIndex = 51;
		this.Label19.Text = "Acceso";
		this.TBUsuarioFtp3.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuarioFtp3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuarioFtp3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuarioFtp5 = this.TBUsuarioFtp3;
		location = new System.Drawing.Point(120, 75);
		tBUsuarioFtp5.Location = location;
		this.TBUsuarioFtp3.MaxLength = 25;
		this.TBUsuarioFtp3.Name = "TBUsuarioFtp3";
		System.Windows.Forms.TextBox tBUsuarioFtp6 = this.TBUsuarioFtp3;
		size = new System.Drawing.Size(162, 23);
		tBUsuarioFtp6.Size = size;
		this.TBUsuarioFtp3.TabIndex = 50;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label20;
		location = new System.Drawing.Point(21, 79);
		label45.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label46 = this.Label20;
		size = new System.Drawing.Size(50, 13);
		label46.Size = size;
		this.Label20.TabIndex = 49;
		this.Label20.Text = "Usuario";
		this.TBIPFtp3.BackColor = System.Drawing.SystemColors.Control;
		this.TBIPFtp3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIPFtp3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIPFtp5 = this.TBIPFtp3;
		location = new System.Drawing.Point(120, 25);
		tBIPFtp5.Location = location;
		this.TBIPFtp3.MaxLength = 25;
		this.TBIPFtp3.Name = "TBIPFtp3";
		System.Windows.Forms.TextBox tBIPFtp6 = this.TBIPFtp3;
		size = new System.Drawing.Size(162, 23);
		tBIPFtp6.Size = size;
		this.TBIPFtp3.TabIndex = 46;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label21;
		location = new System.Drawing.Point(21, 29);
		label47.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label48 = this.Label21;
		size = new System.Drawing.Size(76, 13);
		label48.Size = size;
		this.Label21.TabIndex = 2;
		this.Label21.Text = "Dirección IP";
		this.GroupBox7.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox7.Controls.Add(this._BBd3);
		this.GroupBox7.Controls.Add(this.TBAccesoBD3);
		this.GroupBox7.Controls.Add(this.Label22);
		this.GroupBox7.Controls.Add(this.TBUsuarioBD3);
		this.GroupBox7.Controls.Add(this.Label23);
		this.GroupBox7.Controls.Add(this.TBID3);
		this.GroupBox7.Controls.Add(this.Label24);
		this.GroupBox7.Controls.Add(this.TBIpBd3);
		this.GroupBox7.Controls.Add(this.Label25);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox7;
		location = new System.Drawing.Point(23, 306);
		groupBox13.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox7;
		size = new System.Drawing.Size(306, 133);
		groupBox14.Size = size;
		this.GroupBox7.TabIndex = 89;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Servidor Base de Datos Común";
		this._BBd3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBd5 = this._BBd3;
		location = new System.Drawing.Point(96, 99);
		bBd5.Location = location;
		this._BBd3.Name = "BBd3";
		System.Windows.Forms.Button bBd6 = this._BBd3;
		size = new System.Drawing.Size(22, 25);
		bBd6.Size = size;
		this._BBd3.TabIndex = 132;
		this._BBd3.Text = "?";
		this._BBd3.UseVisualStyleBackColor = true;
		this.TBAccesoBD3.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoBD3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoBD3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoBD5 = this.TBAccesoBD3;
		location = new System.Drawing.Point(120, 100);
		tBAccesoBD5.Location = location;
		this.TBAccesoBD3.MaxLength = 25;
		this.TBAccesoBD3.Name = "TBAccesoBD3";
		System.Windows.Forms.TextBox tBAccesoBD6 = this.TBAccesoBD3;
		size = new System.Drawing.Size(162, 23);
		tBAccesoBD6.Size = size;
		this.TBAccesoBD3.TabIndex = 52;
		this.TBAccesoBD3.UseSystemPasswordChar = true;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label22;
		location = new System.Drawing.Point(21, 103);
		label49.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label50 = this.Label22;
		size = new System.Drawing.Size(47, 13);
		label50.Size = size;
		this.Label22.TabIndex = 51;
		this.Label22.Text = "Acceso";
		this.TBUsuarioBD3.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuarioBD3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuarioBD3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuarioBD5 = this.TBUsuarioBD3;
		location = new System.Drawing.Point(120, 75);
		tBUsuarioBD5.Location = location;
		this.TBUsuarioBD3.MaxLength = 25;
		this.TBUsuarioBD3.Name = "TBUsuarioBD3";
		System.Windows.Forms.TextBox tBUsuarioBD6 = this.TBUsuarioBD3;
		size = new System.Drawing.Size(162, 23);
		tBUsuarioBD6.Size = size;
		this.TBUsuarioBD3.TabIndex = 50;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label23;
		location = new System.Drawing.Point(21, 78);
		label51.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label52 = this.Label23;
		size = new System.Drawing.Size(50, 13);
		label52.Size = size;
		this.Label23.TabIndex = 49;
		this.Label23.Text = "Usuario";
		this.TBID3.BackColor = System.Drawing.SystemColors.Control;
		this.TBID3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBID3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBID5 = this.TBID3;
		location = new System.Drawing.Point(120, 50);
		tBID5.Location = location;
		this.TBID3.MaxLength = 25;
		this.TBID3.Name = "TBID3";
		System.Windows.Forms.TextBox tBID6 = this.TBID3;
		size = new System.Drawing.Size(162, 23);
		tBID6.Size = size;
		this.TBID3.TabIndex = 48;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label24;
		location = new System.Drawing.Point(21, 53);
		label53.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label54 = this.Label24;
		size = new System.Drawing.Size(81, 13);
		label54.Size = size;
		this.Label24.TabIndex = 47;
		this.Label24.Text = "Nombre B.D.";
		this.TBIpBd3.BackColor = System.Drawing.SystemColors.Control;
		this.TBIpBd3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIpBd3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIpBd = this.TBIpBd3;
		location = new System.Drawing.Point(120, 25);
		tBIpBd.Location = location;
		this.TBIpBd3.MaxLength = 25;
		this.TBIpBd3.Name = "TBIpBd3";
		System.Windows.Forms.TextBox tBIpBd2 = this.TBIpBd3;
		size = new System.Drawing.Size(162, 23);
		tBIpBd2.Size = size;
		this.TBIpBd3.TabIndex = 46;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label25;
		location = new System.Drawing.Point(21, 28);
		label55.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label56 = this.Label25;
		size = new System.Drawing.Size(76, 13);
		label56.Size = size;
		this.Label25.TabIndex = 2;
		this.Label25.Text = "Dirección IP";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(674, 640);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox7);
		this.Controls.Add(this.GroupBox6);
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox3);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_ConfiguracionWebFtp";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Configuración Acceso Remoto";
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.ResumeLayout(false);
	}

	private void Configuracion_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		LeerParametrizacion();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		string text = TBIPbd.Text + ";" + TBID.Text + ";" + TBUsuarioBD.Text + ";" + TBAccesoBD.Text;
		string text2 = TBIPbd2.Text + ";" + TBID2.Text + ";" + TBUsuarioBD2.Text + ";" + TBAccesoBD2.Text;
		string text3 = TBIpBd3.Text + ";" + TBID3.Text + ";" + TBUsuarioBD3.Text + ";" + TBAccesoBD3.Text;
		string text4 = TBIPFtp.Text + ";" + TBSubDom.Text + ";" + TBUsuarioFtp.Text + ";" + TBAccesoFtp.Text;
		string text5 = TBIPFtp2.Text + ";" + TBSubDom2.Text + ";" + TBUsuarioFtp2.Text + ";" + TBAccesoFtp2.Text;
		string text6 = TBIPFtp3.Text + ";" + TBSubDom3.Text + ";" + TBUsuarioFtp3.Text + ";" + TBAccesoFtp3.Text;
		string text7;
		if (Versioned.IsNumeric(TBFrecuencia1.Text))
		{
			text7 = Conversions.ToInteger(TBFrecuencia1.Text).ToString("00000");
		}
		else
		{
			text7 = ((!Information.IsDate(TBFrecuencia1.Text)) ? "00000" : Strings.Right("00000" + TBFrecuencia1.Text, 5));
		}
		if (Versioned.IsNumeric(TBFrecuencia2.Text))
		{
			text7 += Conversions.ToInteger(TBFrecuencia2.Text).ToString("00000");
		}
		else
		{
			text7 = ((!Information.IsDate(TBFrecuencia2.Text)) ? (text7 + "00000") : (text7 + Strings.Right("00000" + TBFrecuencia2.Text, 5)));
		}
		if (Versioned.IsNumeric(TBFrecuencia3.Text))
		{
			text7 += Conversions.ToInteger(TBFrecuencia3.Text).ToString("00000");
		}
		else
		{
			text7 = ((!Information.IsDate(TBFrecuencia3.Text)) ? (text7 + "00000") : (text7 + Strings.Right("00000" + TBFrecuencia3.Text, 5)));
		}
		if (Versioned.IsNumeric(TBFrecuencia4.Text))
		{
			text7 += Conversions.ToInteger(TBFrecuencia4.Text).ToString("00000");
		}
		else
		{
			text7 = ((!Information.IsDate(TBFrecuencia4.Text)) ? (text7 + "00000") : (text7 + Strings.Right("00000" + TBFrecuencia4.Text, 5)));
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametrosgloL SET bdweb= '" + text + "', bdweb2= '" + text2 + "', bdweb0= '" + text3 + "', ftpweb= '" + text4 + "', ftpweb2= '" + text5 + "', ftpweb0= '" + text6 + "', frecuencias= '" + text7 + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		Hide();
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BBd1_Click(object sender, EventArgs e)
	{
		if (TBAccesoBD.UseSystemPasswordChar)
		{
			TBAccesoBD.UseSystemPasswordChar = false;
		}
		else
		{
			TBAccesoBD.UseSystemPasswordChar = true;
		}
	}

	private void BBd2_Click(object sender, EventArgs e)
	{
		if (TBAccesoBD2.UseSystemPasswordChar)
		{
			TBAccesoBD2.UseSystemPasswordChar = false;
		}
		else
		{
			TBAccesoBD2.UseSystemPasswordChar = true;
		}
	}

	private void BBd3_Click(object sender, EventArgs e)
	{
		if (TBAccesoBD3.UseSystemPasswordChar)
		{
			TBAccesoBD3.UseSystemPasswordChar = false;
		}
		else
		{
			TBAccesoBD3.UseSystemPasswordChar = true;
		}
	}

	private void BFtp1_Click(object sender, EventArgs e)
	{
		if (TBAccesoFtp.UseSystemPasswordChar)
		{
			TBAccesoFtp.UseSystemPasswordChar = false;
		}
		else
		{
			TBAccesoFtp.UseSystemPasswordChar = true;
		}
	}

	private void BFtp2_Click(object sender, EventArgs e)
	{
		if (TBAccesoFtp2.UseSystemPasswordChar)
		{
			TBAccesoFtp2.UseSystemPasswordChar = false;
		}
		else
		{
			TBAccesoFtp2.UseSystemPasswordChar = true;
		}
	}

	private void BFtp3_Click(object sender, EventArgs e)
	{
		if (TBAccesoFtp3.UseSystemPasswordChar)
		{
			TBAccesoFtp3.UseSystemPasswordChar = false;
		}
		else
		{
			TBAccesoFtp3.UseSystemPasswordChar = true;
		}
	}

	private void LeerParametrizacion()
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
				string[] array = oleDbDataReader["bdweb"].ToString().Split(';');
				string[] array2 = oleDbDataReader["bdweb2"].ToString().Split(';');
				string[] array3 = oleDbDataReader["bdweb0"].ToString().Split(';');
				string[] array4 = oleDbDataReader["ftpweb"].ToString().Split(';');
				string[] array5 = oleDbDataReader["ftpweb2"].ToString().Split(';');
				string[] array6 = oleDbDataReader["ftpweb0"].ToString().Split(';');
				TBIPbd.Text = array[0];
				TBID.Text = array[1];
				TBUsuarioBD.Text = array[2];
				TBAccesoBD.Text = array[3];
				TBIPbd2.Text = array2[0];
				TBID2.Text = array2[1];
				TBUsuarioBD2.Text = array2[2];
				TBAccesoBD2.Text = array2[3];
				TBIpBd3.Text = array3[0];
				TBID3.Text = array3[1];
				TBUsuarioBD3.Text = array3[2];
				TBAccesoBD3.Text = array3[3];
				TBIPFtp.Text = array4[0];
				TBSubDom.Text = array4[1];
				TBUsuarioFtp.Text = array4[2];
				TBAccesoFtp.Text = array4[3];
				TBIPFtp2.Text = array5[0];
				TBSubDom2.Text = array5[1];
				TBUsuarioFtp2.Text = array5[2];
				TBAccesoFtp2.Text = array5[3];
				TBIPFtp3.Text = array6[0];
				TBSubDom3.Text = array6[1];
				TBUsuarioFtp3.Text = array6[2];
				TBAccesoFtp3.Text = array6[3];
				string str = oleDbDataReader["frecuencias"].ToString();
				if (Versioned.IsNumeric(Strings.Mid(str, 1, 5)) & (Operators.CompareString(Strings.Mid(str, 1, 5), "00000", TextCompare: false) != 0))
				{
					TBFrecuencia1.Text = Conversions.ToInteger(Strings.Mid(str, 1, 5)).ToString();
					CBF1.Text = "minutos";
				}
				else if (Information.IsDate(Strings.Mid(str, 1, 5)))
				{
					TBFrecuencia1.Text = Strings.Mid(str, 1, 5);
					CBF1.Text = "horas (diario)";
				}
				else
				{
					TBFrecuencia1.Text = "";
					CBF1.Text = "";
				}
				if (Versioned.IsNumeric(Strings.Mid(str, 6, 5)) & (Operators.CompareString(Strings.Mid(str, 6, 5), "00000", TextCompare: false) != 0))
				{
					TBFrecuencia2.Text = Conversions.ToInteger(Strings.Mid(str, 6, 5)).ToString();
					CBF2.Text = "minutos";
				}
				else if (Information.IsDate(Strings.Mid(str, 6, 5)))
				{
					TBFrecuencia2.Text = Strings.Mid(str, 6, 5);
					CBF2.Text = "horas (diario)";
				}
				else
				{
					TBFrecuencia2.Text = "";
					CBF2.Text = "";
				}
				if (Versioned.IsNumeric(Strings.Mid(str, 11, 5)) & (Operators.CompareString(Strings.Mid(str, 11, 5), "00000", TextCompare: false) != 0))
				{
					TBFrecuencia3.Text = Conversions.ToInteger(Strings.Mid(str, 11, 5)).ToString();
					CBF3.Text = "minutos";
				}
				else if (Information.IsDate(Strings.Mid(str, 11, 5)))
				{
					TBFrecuencia3.Text = Strings.Mid(str, 11, 5);
					CBF3.Text = "horas (diario)";
				}
				else
				{
					TBFrecuencia3.Text = "";
					CBF3.Text = "";
				}
				if (Versioned.IsNumeric(Strings.Mid(str, 16, 5)) & (Operators.CompareString(Strings.Mid(str, 16, 5), "00000", TextCompare: false) != 0))
				{
					TBFrecuencia4.Text = Conversions.ToInteger(Strings.Mid(str, 16, 5)).ToString();
					CBF4.Text = "minutos";
				}
				else if (Information.IsDate(Strings.Mid(str, 16, 5)))
				{
					TBFrecuencia4.Text = Strings.Mid(str, 16, 5);
					CBF4.Text = "horas (diario)";
				}
				else
				{
					TBFrecuencia4.Text = "";
					CBF4.Text = "";
				}
			}
		}
	}

	private void TBFrecuencia_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789:\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}
}
