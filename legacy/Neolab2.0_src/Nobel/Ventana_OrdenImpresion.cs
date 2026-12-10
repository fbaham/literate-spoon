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
public class Ventana_OrdenImpresion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LCodigo")]
	private Label _LCodigo;

	[AccessedThroughProperty("LRegistros")]
	private Label _LRegistros;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Button150")]
	private Button _Button150;

	[AccessedThroughProperty("Button149")]
	private Button _Button149;

	[AccessedThroughProperty("Button148")]
	private Button _Button148;

	[AccessedThroughProperty("Button147")]
	private Button _Button147;

	[AccessedThroughProperty("Button146")]
	private Button _Button146;

	[AccessedThroughProperty("Button145")]
	private Button _Button145;

	[AccessedThroughProperty("Button144")]
	private Button _Button144;

	[AccessedThroughProperty("Button143")]
	private Button _Button143;

	[AccessedThroughProperty("Button142")]
	private Button _Button142;

	[AccessedThroughProperty("Button141")]
	private Button _Button141;

	[AccessedThroughProperty("Button140")]
	private Button _Button140;

	[AccessedThroughProperty("Button139")]
	private Button _Button139;

	[AccessedThroughProperty("Button138")]
	private Button _Button138;

	[AccessedThroughProperty("Button137")]
	private Button _Button137;

	[AccessedThroughProperty("Button136")]
	private Button _Button136;

	[AccessedThroughProperty("Button135")]
	private Button _Button135;

	[AccessedThroughProperty("Button134")]
	private Button _Button134;

	[AccessedThroughProperty("Button133")]
	private Button _Button133;

	[AccessedThroughProperty("Button132")]
	private Button _Button132;

	[AccessedThroughProperty("Button131")]
	private Button _Button131;

	[AccessedThroughProperty("Button130")]
	private Button _Button130;

	[AccessedThroughProperty("Button129")]
	private Button _Button129;

	[AccessedThroughProperty("Button128")]
	private Button _Button128;

	[AccessedThroughProperty("Button127")]
	private Button _Button127;

	[AccessedThroughProperty("Button126")]
	private Button _Button126;

	[AccessedThroughProperty("Button125")]
	private Button _Button125;

	[AccessedThroughProperty("Button124")]
	private Button _Button124;

	[AccessedThroughProperty("Button123")]
	private Button _Button123;

	[AccessedThroughProperty("Button122")]
	private Button _Button122;

	[AccessedThroughProperty("Button121")]
	private Button _Button121;

	[AccessedThroughProperty("Button120")]
	private Button _Button120;

	[AccessedThroughProperty("Button119")]
	private Button _Button119;

	[AccessedThroughProperty("Button118")]
	private Button _Button118;

	[AccessedThroughProperty("Button117")]
	private Button _Button117;

	[AccessedThroughProperty("Button116")]
	private Button _Button116;

	[AccessedThroughProperty("Button115")]
	private Button _Button115;

	[AccessedThroughProperty("Button114")]
	private Button _Button114;

	[AccessedThroughProperty("Button113")]
	private Button _Button113;

	[AccessedThroughProperty("Button112")]
	private Button _Button112;

	[AccessedThroughProperty("Button111")]
	private Button _Button111;

	[AccessedThroughProperty("Button110")]
	private Button _Button110;

	[AccessedThroughProperty("Button109")]
	private Button _Button109;

	[AccessedThroughProperty("Button108")]
	private Button _Button108;

	[AccessedThroughProperty("Button107")]
	private Button _Button107;

	[AccessedThroughProperty("Button106")]
	private Button _Button106;

	[AccessedThroughProperty("Button105")]
	private Button _Button105;

	[AccessedThroughProperty("Button104")]
	private Button _Button104;

	[AccessedThroughProperty("Button103")]
	private Button _Button103;

	[AccessedThroughProperty("Button102")]
	private Button _Button102;

	[AccessedThroughProperty("Button101")]
	private Button _Button101;

	[AccessedThroughProperty("Button100")]
	private Button _Button100;

	[AccessedThroughProperty("Button099")]
	private Button _Button099;

	[AccessedThroughProperty("Button091")]
	private Button _Button091;

	[AccessedThroughProperty("Button092")]
	private Button _Button092;

	[AccessedThroughProperty("Button050")]
	private Button _Button050;

	[AccessedThroughProperty("Button093")]
	private Button _Button093;

	[AccessedThroughProperty("Button036")]
	private Button _Button036;

	[AccessedThroughProperty("Button094")]
	private Button _Button094;

	[AccessedThroughProperty("Button035")]
	private Button _Button035;

	[AccessedThroughProperty("Button095")]
	private Button _Button095;

	[AccessedThroughProperty("Button034")]
	private Button _Button034;

	[AccessedThroughProperty("Button096")]
	private Button _Button096;

	[AccessedThroughProperty("Button033")]
	private Button _Button033;

	[AccessedThroughProperty("Button097")]
	private Button _Button097;

	[AccessedThroughProperty("Button032")]
	private Button _Button032;

	[AccessedThroughProperty("Button098")]
	private Button _Button098;

	[AccessedThroughProperty("Button031")]
	private Button _Button031;

	[AccessedThroughProperty("Button089")]
	private Button _Button089;

	[AccessedThroughProperty("Button030")]
	private Button _Button030;

	[AccessedThroughProperty("Button090")]
	private Button _Button090;

	[AccessedThroughProperty("Button029")]
	private Button _Button029;

	[AccessedThroughProperty("Button051")]
	private Button _Button051;

	[AccessedThroughProperty("Button028")]
	private Button _Button028;

	[AccessedThroughProperty("Button052")]
	private Button _Button052;

	[AccessedThroughProperty("Button027")]
	private Button _Button027;

	[AccessedThroughProperty("Button053")]
	private Button _Button053;

	[AccessedThroughProperty("Button026")]
	private Button _Button026;

	[AccessedThroughProperty("Button054")]
	private Button _Button054;

	[AccessedThroughProperty("Button025")]
	private Button _Button025;

	[AccessedThroughProperty("Button055")]
	private Button _Button055;

	[AccessedThroughProperty("Button024")]
	private Button _Button024;

	[AccessedThroughProperty("Button056")]
	private Button _Button056;

	[AccessedThroughProperty("Button023")]
	private Button _Button023;

	[AccessedThroughProperty("Button057")]
	private Button _Button057;

	[AccessedThroughProperty("Button022")]
	private Button _Button022;

	[AccessedThroughProperty("Button058")]
	private Button _Button058;

	[AccessedThroughProperty("Button021")]
	private Button _Button021;

	[AccessedThroughProperty("Button059")]
	private Button _Button059;

	[AccessedThroughProperty("Button020")]
	private Button _Button020;

	[AccessedThroughProperty("Button060")]
	private Button _Button060;

	[AccessedThroughProperty("Button019")]
	private Button _Button019;

	[AccessedThroughProperty("Button061")]
	private Button _Button061;

	[AccessedThroughProperty("Button018")]
	private Button _Button018;

	[AccessedThroughProperty("Button002")]
	private Button _Button002;

	[AccessedThroughProperty("Button062")]
	private Button _Button062;

	[AccessedThroughProperty("Button017")]
	private Button _Button017;

	[AccessedThroughProperty("Button063")]
	private Button _Button063;

	[AccessedThroughProperty("Button016")]
	private Button _Button016;

	[AccessedThroughProperty("Button064")]
	private Button _Button064;

	[AccessedThroughProperty("Button015")]
	private Button _Button015;

	[AccessedThroughProperty("Button065")]
	private Button _Button065;

	[AccessedThroughProperty("Button014")]
	private Button _Button014;

	[AccessedThroughProperty("Button066")]
	private Button _Button066;

	[AccessedThroughProperty("Button043")]
	private Button _Button043;

	[AccessedThroughProperty("Button067")]
	private Button _Button067;

	[AccessedThroughProperty("Button042")]
	private Button _Button042;

	[AccessedThroughProperty("Button068")]
	private Button _Button068;

	[AccessedThroughProperty("Button041")]
	private Button _Button041;

	[AccessedThroughProperty("Button069")]
	private Button _Button069;

	[AccessedThroughProperty("Button040")]
	private Button _Button040;

	[AccessedThroughProperty("Button070")]
	private Button _Button070;

	[AccessedThroughProperty("Button049")]
	private Button _Button049;

	[AccessedThroughProperty("Button071")]
	private Button _Button071;

	[AccessedThroughProperty("Button048")]
	private Button _Button048;

	[AccessedThroughProperty("Button072")]
	private Button _Button072;

	[AccessedThroughProperty("Button047")]
	private Button _Button047;

	[AccessedThroughProperty("Button073")]
	private Button _Button073;

	[AccessedThroughProperty("Button046")]
	private Button _Button046;

	[AccessedThroughProperty("Button074")]
	private Button _Button074;

	[AccessedThroughProperty("Button045")]
	private Button _Button045;

	[AccessedThroughProperty("Button075")]
	private Button _Button075;

	[AccessedThroughProperty("Button044")]
	private Button _Button044;

	[AccessedThroughProperty("Button076")]
	private Button _Button076;

	[AccessedThroughProperty("Button039")]
	private Button _Button039;

	[AccessedThroughProperty("Button077")]
	private Button _Button077;

	[AccessedThroughProperty("Button038")]
	private Button _Button038;

	[AccessedThroughProperty("Button078")]
	private Button _Button078;

	[AccessedThroughProperty("Button037")]
	private Button _Button037;

	[AccessedThroughProperty("Button079")]
	private Button _Button079;

	[AccessedThroughProperty("Button013")]
	private Button _Button013;

	[AccessedThroughProperty("Button080")]
	private Button _Button080;

	[AccessedThroughProperty("Button012")]
	private Button _Button012;

	[AccessedThroughProperty("Button081")]
	private Button _Button081;

	[AccessedThroughProperty("Button011")]
	private Button _Button011;

	[AccessedThroughProperty("Button082")]
	private Button _Button082;

	[AccessedThroughProperty("Button010")]
	private Button _Button010;

	[AccessedThroughProperty("Button083")]
	private Button _Button083;

	[AccessedThroughProperty("Button009")]
	private Button _Button009;

	[AccessedThroughProperty("Button084")]
	private Button _Button084;

	[AccessedThroughProperty("Button008")]
	private Button _Button008;

	[AccessedThroughProperty("Button085")]
	private Button _Button085;

	[AccessedThroughProperty("Button007")]
	private Button _Button007;

	[AccessedThroughProperty("Button086")]
	private Button _Button086;

	[AccessedThroughProperty("Button006")]
	private Button _Button006;

	[AccessedThroughProperty("Button087")]
	private Button _Button087;

	[AccessedThroughProperty("Button005")]
	private Button _Button005;

	[AccessedThroughProperty("Button088")]
	private Button _Button088;

	[AccessedThroughProperty("Button003")]
	private Button _Button003;

	[AccessedThroughProperty("Button004")]
	private Button _Button004;

	[AccessedThroughProperty("Button001")]
	private Button _Button001;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CHHab")]
	private CheckBox _CHHab;

	[AccessedThroughProperty("LSeccion")]
	private Label _LSeccion;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	private const int pasoXB = 150;

	private const int pasoYB = 19;

	private const int ajusteXB = 35;

	private const int ajusteYB = 65;

	private string servidorlab;

	private int elemento;

	private int numero;

	private int[] posicionx;

	private int[] posiciony;

	private string[] codigo;

	private string[] nombre;

	private Color colorelemento;

	private Color colorliteral;

	internal virtual Label LCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCodigo = value;
		}
	}

	internal virtual Label LRegistros
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRegistros;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRegistros = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Panel1 != null)
			{
				_Panel1.DragOver -= Panel1_DragOver;
				_Panel1.DragEnter -= Panel1_DragEnter;
			}
			_Panel1 = value;
			if (_Panel1 != null)
			{
				_Panel1.DragOver += Panel1_DragOver;
				_Panel1.DragEnter += Panel1_DragEnter;
			}
		}
	}

	internal virtual Button Button150
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button150;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button150 != null)
			{
				_Button150.MouseDown -= Buttons_MouseDown;
			}
			_Button150 = value;
			if (_Button150 != null)
			{
				_Button150.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button149
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button149;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button149 != null)
			{
				_Button149.MouseDown -= Buttons_MouseDown;
			}
			_Button149 = value;
			if (_Button149 != null)
			{
				_Button149.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button148
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button148;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button148 != null)
			{
				_Button148.MouseDown -= Buttons_MouseDown;
			}
			_Button148 = value;
			if (_Button148 != null)
			{
				_Button148.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button147
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button147;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button147 != null)
			{
				_Button147.MouseDown -= Buttons_MouseDown;
			}
			_Button147 = value;
			if (_Button147 != null)
			{
				_Button147.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button146
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button146;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button146 != null)
			{
				_Button146.MouseDown -= Buttons_MouseDown;
			}
			_Button146 = value;
			if (_Button146 != null)
			{
				_Button146.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button145
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button145;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button145 != null)
			{
				_Button145.MouseDown -= Buttons_MouseDown;
			}
			_Button145 = value;
			if (_Button145 != null)
			{
				_Button145.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button144
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button144;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button144 != null)
			{
				_Button144.MouseDown -= Buttons_MouseDown;
			}
			_Button144 = value;
			if (_Button144 != null)
			{
				_Button144.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button143
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button143;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button143 != null)
			{
				_Button143.MouseDown -= Buttons_MouseDown;
			}
			_Button143 = value;
			if (_Button143 != null)
			{
				_Button143.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button142
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button142;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button142 != null)
			{
				_Button142.MouseDown -= Buttons_MouseDown;
			}
			_Button142 = value;
			if (_Button142 != null)
			{
				_Button142.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button141
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button141;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button141 != null)
			{
				_Button141.MouseDown -= Buttons_MouseDown;
			}
			_Button141 = value;
			if (_Button141 != null)
			{
				_Button141.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button140
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button140;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button140 != null)
			{
				_Button140.MouseDown -= Buttons_MouseDown;
			}
			_Button140 = value;
			if (_Button140 != null)
			{
				_Button140.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button139
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button139;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button139 != null)
			{
				_Button139.MouseDown -= Buttons_MouseDown;
			}
			_Button139 = value;
			if (_Button139 != null)
			{
				_Button139.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button138
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button138;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button138 != null)
			{
				_Button138.MouseDown -= Buttons_MouseDown;
			}
			_Button138 = value;
			if (_Button138 != null)
			{
				_Button138.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button137
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button137;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button137 != null)
			{
				_Button137.MouseDown -= Buttons_MouseDown;
			}
			_Button137 = value;
			if (_Button137 != null)
			{
				_Button137.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button136
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button136;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button136 != null)
			{
				_Button136.MouseDown -= Buttons_MouseDown;
			}
			_Button136 = value;
			if (_Button136 != null)
			{
				_Button136.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button135
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button135;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button135 != null)
			{
				_Button135.MouseDown -= Buttons_MouseDown;
			}
			_Button135 = value;
			if (_Button135 != null)
			{
				_Button135.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button134
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button134;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button134 != null)
			{
				_Button134.MouseDown -= Buttons_MouseDown;
			}
			_Button134 = value;
			if (_Button134 != null)
			{
				_Button134.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button133
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button133;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button133 = value;
		}
	}

	internal virtual Button Button132
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button132;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button132 != null)
			{
				_Button132.MouseDown -= Buttons_MouseDown;
			}
			_Button132 = value;
			if (_Button132 != null)
			{
				_Button132.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button131
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button131;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button131 != null)
			{
				_Button131.MouseDown -= Buttons_MouseDown;
				_Button131.MouseDown -= Buttons_MouseDown;
			}
			_Button131 = value;
			if (_Button131 != null)
			{
				_Button131.MouseDown += Buttons_MouseDown;
				_Button131.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button130
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button130;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button130 != null)
			{
				_Button130.MouseDown -= Buttons_MouseDown;
			}
			_Button130 = value;
			if (_Button130 != null)
			{
				_Button130.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button129
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button129;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button129 != null)
			{
				_Button129.MouseDown -= Buttons_MouseDown;
			}
			_Button129 = value;
			if (_Button129 != null)
			{
				_Button129.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button128
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button128;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button128 != null)
			{
				_Button128.MouseDown -= Buttons_MouseDown;
			}
			_Button128 = value;
			if (_Button128 != null)
			{
				_Button128.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button127
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button127;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button127 != null)
			{
				_Button127.MouseDown -= Buttons_MouseDown;
			}
			_Button127 = value;
			if (_Button127 != null)
			{
				_Button127.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button126
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button126;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button126 != null)
			{
				_Button126.MouseDown -= Buttons_MouseDown;
			}
			_Button126 = value;
			if (_Button126 != null)
			{
				_Button126.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button125
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button125;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button125 != null)
			{
				_Button125.MouseDown -= Buttons_MouseDown;
			}
			_Button125 = value;
			if (_Button125 != null)
			{
				_Button125.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button124
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button124;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button124 != null)
			{
				_Button124.MouseDown -= Buttons_MouseDown;
			}
			_Button124 = value;
			if (_Button124 != null)
			{
				_Button124.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button123
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button123;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button123 != null)
			{
				_Button123.MouseDown -= Buttons_MouseDown;
			}
			_Button123 = value;
			if (_Button123 != null)
			{
				_Button123.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button122
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button122;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button122 != null)
			{
				_Button122.MouseDown -= Buttons_MouseDown;
			}
			_Button122 = value;
			if (_Button122 != null)
			{
				_Button122.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button121
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button121;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button121 != null)
			{
				_Button121.MouseDown -= Buttons_MouseDown;
			}
			_Button121 = value;
			if (_Button121 != null)
			{
				_Button121.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button120
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button120;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button120 != null)
			{
				_Button120.MouseDown -= Buttons_MouseDown;
			}
			_Button120 = value;
			if (_Button120 != null)
			{
				_Button120.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button119
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button119;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button119 != null)
			{
				_Button119.MouseDown -= Buttons_MouseDown;
			}
			_Button119 = value;
			if (_Button119 != null)
			{
				_Button119.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button118
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button118;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button118 != null)
			{
				_Button118.MouseDown -= Buttons_MouseDown;
			}
			_Button118 = value;
			if (_Button118 != null)
			{
				_Button118.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button117
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button117;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button117 != null)
			{
				_Button117.MouseDown -= Buttons_MouseDown;
			}
			_Button117 = value;
			if (_Button117 != null)
			{
				_Button117.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button116
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button116;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button116 != null)
			{
				_Button116.MouseDown -= Buttons_MouseDown;
			}
			_Button116 = value;
			if (_Button116 != null)
			{
				_Button116.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button115
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button115;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button115 != null)
			{
				_Button115.MouseDown -= Buttons_MouseDown;
			}
			_Button115 = value;
			if (_Button115 != null)
			{
				_Button115.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button114
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button114;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button114 != null)
			{
				_Button114.MouseDown -= Buttons_MouseDown;
			}
			_Button114 = value;
			if (_Button114 != null)
			{
				_Button114.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button113
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button113;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button113 != null)
			{
				_Button113.MouseDown -= Buttons_MouseDown;
			}
			_Button113 = value;
			if (_Button113 != null)
			{
				_Button113.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button112
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button112;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button112 != null)
			{
				_Button112.MouseDown -= Buttons_MouseDown;
			}
			_Button112 = value;
			if (_Button112 != null)
			{
				_Button112.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button111
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button111;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button111 != null)
			{
				_Button111.MouseDown -= Buttons_MouseDown;
			}
			_Button111 = value;
			if (_Button111 != null)
			{
				_Button111.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button110
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button110;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button110 != null)
			{
				_Button110.MouseDown -= Buttons_MouseDown;
			}
			_Button110 = value;
			if (_Button110 != null)
			{
				_Button110.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button109
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button109;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button109 != null)
			{
				_Button109.MouseDown -= Buttons_MouseDown;
			}
			_Button109 = value;
			if (_Button109 != null)
			{
				_Button109.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button108
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button108;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button108 != null)
			{
				_Button108.MouseDown -= Buttons_MouseDown;
			}
			_Button108 = value;
			if (_Button108 != null)
			{
				_Button108.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button107
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button107;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button107 != null)
			{
				_Button107.MouseDown -= Buttons_MouseDown;
			}
			_Button107 = value;
			if (_Button107 != null)
			{
				_Button107.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button106
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button106;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button106 != null)
			{
				_Button106.MouseDown -= Buttons_MouseDown;
			}
			_Button106 = value;
			if (_Button106 != null)
			{
				_Button106.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button105
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button105;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button105 != null)
			{
				_Button105.MouseDown -= Buttons_MouseDown;
			}
			_Button105 = value;
			if (_Button105 != null)
			{
				_Button105.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button104
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button104;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button104 != null)
			{
				_Button104.MouseDown -= Buttons_MouseDown;
			}
			_Button104 = value;
			if (_Button104 != null)
			{
				_Button104.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button103
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button103;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button103 != null)
			{
				_Button103.MouseDown -= Buttons_MouseDown;
			}
			_Button103 = value;
			if (_Button103 != null)
			{
				_Button103.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button102
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button102;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button102 != null)
			{
				_Button102.MouseDown -= Buttons_MouseDown;
			}
			_Button102 = value;
			if (_Button102 != null)
			{
				_Button102.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button101
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button101;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button101 != null)
			{
				_Button101.MouseDown -= Buttons_MouseDown;
			}
			_Button101 = value;
			if (_Button101 != null)
			{
				_Button101.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button100
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button100;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button100 != null)
			{
				_Button100.MouseDown -= Buttons_MouseDown;
			}
			_Button100 = value;
			if (_Button100 != null)
			{
				_Button100.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button099
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button099;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button099 != null)
			{
				_Button099.MouseDown -= Buttons_MouseDown;
			}
			_Button099 = value;
			if (_Button099 != null)
			{
				_Button099.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button091
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button091;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button091 != null)
			{
				_Button091.MouseDown -= Buttons_MouseDown;
			}
			_Button091 = value;
			if (_Button091 != null)
			{
				_Button091.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button092
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button092;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button092 != null)
			{
				_Button092.MouseDown -= Buttons_MouseDown;
			}
			_Button092 = value;
			if (_Button092 != null)
			{
				_Button092.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button050
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button050;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button050 != null)
			{
				_Button050.MouseDown -= Buttons_MouseDown;
			}
			_Button050 = value;
			if (_Button050 != null)
			{
				_Button050.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button093
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button093;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button093 != null)
			{
				_Button093.MouseDown -= Buttons_MouseDown;
			}
			_Button093 = value;
			if (_Button093 != null)
			{
				_Button093.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button036
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button036;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button036 != null)
			{
				_Button036.MouseDown -= Buttons_MouseDown;
			}
			_Button036 = value;
			if (_Button036 != null)
			{
				_Button036.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button094
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button094;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button094 != null)
			{
				_Button094.MouseDown -= Buttons_MouseDown;
			}
			_Button094 = value;
			if (_Button094 != null)
			{
				_Button094.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button035
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button035;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button035 != null)
			{
				_Button035.MouseDown -= Buttons_MouseDown;
			}
			_Button035 = value;
			if (_Button035 != null)
			{
				_Button035.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button095
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button095;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button095 != null)
			{
				_Button095.MouseDown -= Buttons_MouseDown;
			}
			_Button095 = value;
			if (_Button095 != null)
			{
				_Button095.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button034
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button034;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button034 != null)
			{
				_Button034.MouseDown -= Buttons_MouseDown;
			}
			_Button034 = value;
			if (_Button034 != null)
			{
				_Button034.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button096
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button096;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button096 != null)
			{
				_Button096.MouseDown -= Buttons_MouseDown;
			}
			_Button096 = value;
			if (_Button096 != null)
			{
				_Button096.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button033
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button033;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button033 != null)
			{
				_Button033.MouseDown -= Buttons_MouseDown;
			}
			_Button033 = value;
			if (_Button033 != null)
			{
				_Button033.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button097
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button097;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button097 != null)
			{
				_Button097.MouseDown -= Buttons_MouseDown;
			}
			_Button097 = value;
			if (_Button097 != null)
			{
				_Button097.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button032
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button032;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button032 != null)
			{
				_Button032.MouseDown -= Buttons_MouseDown;
			}
			_Button032 = value;
			if (_Button032 != null)
			{
				_Button032.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button098
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button098;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button098 != null)
			{
				_Button098.MouseDown -= Buttons_MouseDown;
			}
			_Button098 = value;
			if (_Button098 != null)
			{
				_Button098.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button031
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button031;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button031 != null)
			{
				_Button031.MouseDown -= Buttons_MouseDown;
			}
			_Button031 = value;
			if (_Button031 != null)
			{
				_Button031.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button089
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button089;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button089 != null)
			{
				_Button089.MouseDown -= Buttons_MouseDown;
			}
			_Button089 = value;
			if (_Button089 != null)
			{
				_Button089.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button030
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button030;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button030 != null)
			{
				_Button030.MouseDown -= Buttons_MouseDown;
			}
			_Button030 = value;
			if (_Button030 != null)
			{
				_Button030.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button090
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button090;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button090 != null)
			{
				_Button090.MouseDown -= Buttons_MouseDown;
			}
			_Button090 = value;
			if (_Button090 != null)
			{
				_Button090.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button029
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button029;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button029 != null)
			{
				_Button029.MouseDown -= Buttons_MouseDown;
			}
			_Button029 = value;
			if (_Button029 != null)
			{
				_Button029.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button051
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button051;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button051 != null)
			{
				_Button051.MouseDown -= Buttons_MouseDown;
			}
			_Button051 = value;
			if (_Button051 != null)
			{
				_Button051.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button028
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button028;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button028 != null)
			{
				_Button028.MouseDown -= Buttons_MouseDown;
			}
			_Button028 = value;
			if (_Button028 != null)
			{
				_Button028.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button052
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button052;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button052 != null)
			{
				_Button052.MouseDown -= Buttons_MouseDown;
			}
			_Button052 = value;
			if (_Button052 != null)
			{
				_Button052.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button027
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button027;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button027 != null)
			{
				_Button027.MouseDown -= Buttons_MouseDown;
			}
			_Button027 = value;
			if (_Button027 != null)
			{
				_Button027.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button053
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button053;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button053 != null)
			{
				_Button053.MouseDown -= Buttons_MouseDown;
			}
			_Button053 = value;
			if (_Button053 != null)
			{
				_Button053.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button026
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button026;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button026 != null)
			{
				_Button026.MouseDown -= Buttons_MouseDown;
			}
			_Button026 = value;
			if (_Button026 != null)
			{
				_Button026.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button054
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button054;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button054 != null)
			{
				_Button054.MouseDown -= Buttons_MouseDown;
			}
			_Button054 = value;
			if (_Button054 != null)
			{
				_Button054.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button025
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button025;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button025 != null)
			{
				_Button025.MouseDown -= Buttons_MouseDown;
			}
			_Button025 = value;
			if (_Button025 != null)
			{
				_Button025.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button055
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button055;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button055 != null)
			{
				_Button055.MouseDown -= Buttons_MouseDown;
			}
			_Button055 = value;
			if (_Button055 != null)
			{
				_Button055.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button024
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button024;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button024 != null)
			{
				_Button024.MouseDown -= Buttons_MouseDown;
			}
			_Button024 = value;
			if (_Button024 != null)
			{
				_Button024.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button056
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button056;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button056 != null)
			{
				_Button056.MouseDown -= Buttons_MouseDown;
			}
			_Button056 = value;
			if (_Button056 != null)
			{
				_Button056.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button023
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button023;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button023 != null)
			{
				_Button023.MouseDown -= Buttons_MouseDown;
			}
			_Button023 = value;
			if (_Button023 != null)
			{
				_Button023.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button057
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button057;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button057 != null)
			{
				_Button057.MouseDown -= Buttons_MouseDown;
			}
			_Button057 = value;
			if (_Button057 != null)
			{
				_Button057.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button022
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button022;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button022 != null)
			{
				_Button022.MouseDown -= Buttons_MouseDown;
			}
			_Button022 = value;
			if (_Button022 != null)
			{
				_Button022.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button058
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button058;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button058 != null)
			{
				_Button058.MouseDown -= Buttons_MouseDown;
			}
			_Button058 = value;
			if (_Button058 != null)
			{
				_Button058.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button021
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button021;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button021 != null)
			{
				_Button021.MouseDown -= Buttons_MouseDown;
			}
			_Button021 = value;
			if (_Button021 != null)
			{
				_Button021.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button059
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button059;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button059 != null)
			{
				_Button059.MouseDown -= Buttons_MouseDown;
			}
			_Button059 = value;
			if (_Button059 != null)
			{
				_Button059.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button020
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button020;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button020 != null)
			{
				_Button020.MouseDown -= Buttons_MouseDown;
			}
			_Button020 = value;
			if (_Button020 != null)
			{
				_Button020.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button060
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button060;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button060 != null)
			{
				_Button060.MouseDown -= Buttons_MouseDown;
			}
			_Button060 = value;
			if (_Button060 != null)
			{
				_Button060.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button019
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button019;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button019 != null)
			{
				_Button019.MouseDown -= Buttons_MouseDown;
			}
			_Button019 = value;
			if (_Button019 != null)
			{
				_Button019.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button061
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button061;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button061 != null)
			{
				_Button061.MouseDown -= Buttons_MouseDown;
			}
			_Button061 = value;
			if (_Button061 != null)
			{
				_Button061.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button018
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button018;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button018 != null)
			{
				_Button018.MouseDown -= Buttons_MouseDown;
			}
			_Button018 = value;
			if (_Button018 != null)
			{
				_Button018.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button002
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button002;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button002 != null)
			{
				_Button002.MouseDown -= Buttons_MouseDown;
			}
			_Button002 = value;
			if (_Button002 != null)
			{
				_Button002.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button062
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button062;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button062 != null)
			{
				_Button062.MouseDown -= Buttons_MouseDown;
			}
			_Button062 = value;
			if (_Button062 != null)
			{
				_Button062.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button017
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button017;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button017 != null)
			{
				_Button017.MouseDown -= Buttons_MouseDown;
			}
			_Button017 = value;
			if (_Button017 != null)
			{
				_Button017.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button063
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button063;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button063 != null)
			{
				_Button063.MouseDown -= Buttons_MouseDown;
			}
			_Button063 = value;
			if (_Button063 != null)
			{
				_Button063.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button016
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button016;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button016 != null)
			{
				_Button016.MouseDown -= Buttons_MouseDown;
			}
			_Button016 = value;
			if (_Button016 != null)
			{
				_Button016.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button064
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button064;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button064 != null)
			{
				_Button064.MouseDown -= Buttons_MouseDown;
			}
			_Button064 = value;
			if (_Button064 != null)
			{
				_Button064.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button015
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button015;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button015 != null)
			{
				_Button015.MouseDown -= Buttons_MouseDown;
			}
			_Button015 = value;
			if (_Button015 != null)
			{
				_Button015.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button065
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button065;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button065 != null)
			{
				_Button065.MouseDown -= Buttons_MouseDown;
			}
			_Button065 = value;
			if (_Button065 != null)
			{
				_Button065.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button014
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button014;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button014 != null)
			{
				_Button014.MouseDown -= Buttons_MouseDown;
			}
			_Button014 = value;
			if (_Button014 != null)
			{
				_Button014.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button066
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button066;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button066 != null)
			{
				_Button066.MouseDown -= Buttons_MouseDown;
			}
			_Button066 = value;
			if (_Button066 != null)
			{
				_Button066.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button043
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button043;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button043 != null)
			{
				_Button043.MouseDown -= Buttons_MouseDown;
			}
			_Button043 = value;
			if (_Button043 != null)
			{
				_Button043.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button067
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button067;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button067 != null)
			{
				_Button067.MouseDown -= Buttons_MouseDown;
			}
			_Button067 = value;
			if (_Button067 != null)
			{
				_Button067.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button042
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button042;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button042 != null)
			{
				_Button042.MouseDown -= Buttons_MouseDown;
			}
			_Button042 = value;
			if (_Button042 != null)
			{
				_Button042.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button068
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button068;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button068 != null)
			{
				_Button068.MouseDown -= Buttons_MouseDown;
			}
			_Button068 = value;
			if (_Button068 != null)
			{
				_Button068.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button041
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button041;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button041 != null)
			{
				_Button041.MouseDown -= Buttons_MouseDown;
			}
			_Button041 = value;
			if (_Button041 != null)
			{
				_Button041.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button069
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button069;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button069 != null)
			{
				_Button069.MouseDown -= Buttons_MouseDown;
			}
			_Button069 = value;
			if (_Button069 != null)
			{
				_Button069.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button040
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button040;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button040 != null)
			{
				_Button040.MouseDown -= Buttons_MouseDown;
			}
			_Button040 = value;
			if (_Button040 != null)
			{
				_Button040.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button070
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button070;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button070 != null)
			{
				_Button070.MouseDown -= Buttons_MouseDown;
			}
			_Button070 = value;
			if (_Button070 != null)
			{
				_Button070.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button049
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button049;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button049 != null)
			{
				_Button049.MouseDown -= Buttons_MouseDown;
			}
			_Button049 = value;
			if (_Button049 != null)
			{
				_Button049.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button071
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button071;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button071 != null)
			{
				_Button071.MouseDown -= Buttons_MouseDown;
			}
			_Button071 = value;
			if (_Button071 != null)
			{
				_Button071.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button048
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button048;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button048 != null)
			{
				_Button048.MouseDown -= Buttons_MouseDown;
			}
			_Button048 = value;
			if (_Button048 != null)
			{
				_Button048.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button072
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button072;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button072 != null)
			{
				_Button072.MouseDown -= Buttons_MouseDown;
			}
			_Button072 = value;
			if (_Button072 != null)
			{
				_Button072.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button047
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button047;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button047 != null)
			{
				_Button047.MouseDown -= Buttons_MouseDown;
			}
			_Button047 = value;
			if (_Button047 != null)
			{
				_Button047.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button073
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button073;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button073 != null)
			{
				_Button073.MouseDown -= Buttons_MouseDown;
			}
			_Button073 = value;
			if (_Button073 != null)
			{
				_Button073.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button046
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button046;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button046 != null)
			{
				_Button046.MouseDown -= Buttons_MouseDown;
			}
			_Button046 = value;
			if (_Button046 != null)
			{
				_Button046.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button074
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button074;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button074 != null)
			{
				_Button074.MouseDown -= Buttons_MouseDown;
			}
			_Button074 = value;
			if (_Button074 != null)
			{
				_Button074.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button045
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button045;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button045 != null)
			{
				_Button045.MouseDown -= Buttons_MouseDown;
			}
			_Button045 = value;
			if (_Button045 != null)
			{
				_Button045.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button075
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button075;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button075 != null)
			{
				_Button075.MouseDown -= Buttons_MouseDown;
			}
			_Button075 = value;
			if (_Button075 != null)
			{
				_Button075.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button044
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button044;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button044 != null)
			{
				_Button044.MouseDown -= Buttons_MouseDown;
			}
			_Button044 = value;
			if (_Button044 != null)
			{
				_Button044.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button076
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button076;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button076 != null)
			{
				_Button076.MouseDown -= Buttons_MouseDown;
			}
			_Button076 = value;
			if (_Button076 != null)
			{
				_Button076.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button039
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button039;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button039 != null)
			{
				_Button039.MouseDown -= Buttons_MouseDown;
			}
			_Button039 = value;
			if (_Button039 != null)
			{
				_Button039.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button077
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button077;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button077 != null)
			{
				_Button077.MouseDown -= Buttons_MouseDown;
			}
			_Button077 = value;
			if (_Button077 != null)
			{
				_Button077.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button038
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button038;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button038 != null)
			{
				_Button038.MouseDown -= Buttons_MouseDown;
			}
			_Button038 = value;
			if (_Button038 != null)
			{
				_Button038.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button078
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button078;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button078 != null)
			{
				_Button078.MouseDown -= Buttons_MouseDown;
			}
			_Button078 = value;
			if (_Button078 != null)
			{
				_Button078.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button037
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button037;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button037 != null)
			{
				_Button037.MouseDown -= Buttons_MouseDown;
			}
			_Button037 = value;
			if (_Button037 != null)
			{
				_Button037.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button079
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button079;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button079 != null)
			{
				_Button079.MouseDown -= Buttons_MouseDown;
			}
			_Button079 = value;
			if (_Button079 != null)
			{
				_Button079.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button013
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button013;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button013 != null)
			{
				_Button013.MouseDown -= Buttons_MouseDown;
			}
			_Button013 = value;
			if (_Button013 != null)
			{
				_Button013.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button080
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button080;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button080 != null)
			{
				_Button080.MouseDown -= Buttons_MouseDown;
			}
			_Button080 = value;
			if (_Button080 != null)
			{
				_Button080.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button012
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button012;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button012 != null)
			{
				_Button012.MouseDown -= Buttons_MouseDown;
			}
			_Button012 = value;
			if (_Button012 != null)
			{
				_Button012.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button081
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button081;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button081 != null)
			{
				_Button081.MouseDown -= Buttons_MouseDown;
			}
			_Button081 = value;
			if (_Button081 != null)
			{
				_Button081.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button011
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button011;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button011 != null)
			{
				_Button011.MouseDown -= Buttons_MouseDown;
			}
			_Button011 = value;
			if (_Button011 != null)
			{
				_Button011.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button082
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button082;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button082 != null)
			{
				_Button082.MouseDown -= Buttons_MouseDown;
			}
			_Button082 = value;
			if (_Button082 != null)
			{
				_Button082.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button010
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button010;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button010 != null)
			{
				_Button010.MouseDown -= Buttons_MouseDown;
			}
			_Button010 = value;
			if (_Button010 != null)
			{
				_Button010.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button083
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button083;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button083 != null)
			{
				_Button083.MouseDown -= Buttons_MouseDown;
			}
			_Button083 = value;
			if (_Button083 != null)
			{
				_Button083.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button009
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button009;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button009 != null)
			{
				_Button009.MouseDown -= Buttons_MouseDown;
			}
			_Button009 = value;
			if (_Button009 != null)
			{
				_Button009.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button084
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button084;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button084 != null)
			{
				_Button084.MouseDown -= Buttons_MouseDown;
			}
			_Button084 = value;
			if (_Button084 != null)
			{
				_Button084.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button008
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button008;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button008 != null)
			{
				_Button008.MouseDown -= Buttons_MouseDown;
			}
			_Button008 = value;
			if (_Button008 != null)
			{
				_Button008.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button085
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button085;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button085 != null)
			{
				_Button085.MouseDown -= Buttons_MouseDown;
			}
			_Button085 = value;
			if (_Button085 != null)
			{
				_Button085.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button007
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button007;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button007 != null)
			{
				_Button007.MouseDown -= Buttons_MouseDown;
			}
			_Button007 = value;
			if (_Button007 != null)
			{
				_Button007.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button086
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button086;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button086 != null)
			{
				_Button086.MouseDown -= Buttons_MouseDown;
			}
			_Button086 = value;
			if (_Button086 != null)
			{
				_Button086.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button006
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button006;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button006 != null)
			{
				_Button006.MouseDown -= Buttons_MouseDown;
			}
			_Button006 = value;
			if (_Button006 != null)
			{
				_Button006.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button087
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button087;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button087 != null)
			{
				_Button087.MouseDown -= Buttons_MouseDown;
			}
			_Button087 = value;
			if (_Button087 != null)
			{
				_Button087.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button005
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button005;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button005 != null)
			{
				_Button005.MouseDown -= Buttons_MouseDown;
			}
			_Button005 = value;
			if (_Button005 != null)
			{
				_Button005.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button088
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button088;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button088 != null)
			{
				_Button088.MouseDown -= Buttons_MouseDown;
			}
			_Button088 = value;
			if (_Button088 != null)
			{
				_Button088.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button003
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button003;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button003 != null)
			{
				_Button003.MouseDown -= Buttons_MouseDown;
			}
			_Button003 = value;
			if (_Button003 != null)
			{
				_Button003.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button004
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button004;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button004 != null)
			{
				_Button004.MouseDown -= Buttons_MouseDown;
			}
			_Button004 = value;
			if (_Button004 != null)
			{
				_Button004.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button001
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button001;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button001 != null)
			{
				_Button001.MouseDown -= Buttons_MouseDown;
			}
			_Button001 = value;
			if (_Button001 != null)
			{
				_Button001.MouseDown += Buttons_MouseDown;
			}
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

	internal virtual CheckBox CHHab
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHHab != null)
			{
				_CHHab.CheckedChanged -= CHHab_CheckedChanged;
			}
			_CHHab = value;
			if (_CHHab != null)
			{
				_CHHab.CheckedChanged += CHHab_CheckedChanged;
			}
		}
	}

	internal virtual Label LSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSeccion = value;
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

	public Ventana_OrdenImpresion()
	{
		Load += OrdenImpresion_Load;
		FormClosed += FormatoPantalla_FormClosed;
		KeyUp += FormatoPantalla_KeyUp;
		__ENCList.Add(new WeakReference(this));
		posicionx = new int[151];
		posiciony = new int[151];
		codigo = new string[151];
		nombre = new string[151];
		colorelemento = Color.MintCream;
		colorliteral = Color.OldLace;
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
		this.LCodigo = new System.Windows.Forms.Label();
		this.LRegistros = new System.Windows.Forms.Label();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._Panel1.DragOver += new System.Windows.Forms.DragEventHandler(this.Panel1_DragOver);
		this._Panel1.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button150 = new System.Windows.Forms.Button();
		this._Button150.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button149 = new System.Windows.Forms.Button();
		this._Button149.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button148 = new System.Windows.Forms.Button();
		this._Button148.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button147 = new System.Windows.Forms.Button();
		this._Button147.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button146 = new System.Windows.Forms.Button();
		this._Button146.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button145 = new System.Windows.Forms.Button();
		this._Button145.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button144 = new System.Windows.Forms.Button();
		this._Button144.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button143 = new System.Windows.Forms.Button();
		this._Button143.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button142 = new System.Windows.Forms.Button();
		this._Button142.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button141 = new System.Windows.Forms.Button();
		this._Button141.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button140 = new System.Windows.Forms.Button();
		this._Button140.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button139 = new System.Windows.Forms.Button();
		this._Button139.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button138 = new System.Windows.Forms.Button();
		this._Button138.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button137 = new System.Windows.Forms.Button();
		this._Button137.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button136 = new System.Windows.Forms.Button();
		this._Button136.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button135 = new System.Windows.Forms.Button();
		this._Button135.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button134 = new System.Windows.Forms.Button();
		this._Button134.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.Button133 = new System.Windows.Forms.Button();
		this._Button132 = new System.Windows.Forms.Button();
		this._Button132.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button131 = new System.Windows.Forms.Button();
		this._Button131.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button131.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button130 = new System.Windows.Forms.Button();
		this._Button130.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button129 = new System.Windows.Forms.Button();
		this._Button129.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button128 = new System.Windows.Forms.Button();
		this._Button128.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button127 = new System.Windows.Forms.Button();
		this._Button127.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button126 = new System.Windows.Forms.Button();
		this._Button126.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button125 = new System.Windows.Forms.Button();
		this._Button125.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button124 = new System.Windows.Forms.Button();
		this._Button124.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button123 = new System.Windows.Forms.Button();
		this._Button123.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button122 = new System.Windows.Forms.Button();
		this._Button122.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button121 = new System.Windows.Forms.Button();
		this._Button121.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button120 = new System.Windows.Forms.Button();
		this._Button120.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button119 = new System.Windows.Forms.Button();
		this._Button119.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button118 = new System.Windows.Forms.Button();
		this._Button118.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button117 = new System.Windows.Forms.Button();
		this._Button117.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button116 = new System.Windows.Forms.Button();
		this._Button116.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button115 = new System.Windows.Forms.Button();
		this._Button115.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button114 = new System.Windows.Forms.Button();
		this._Button114.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button113 = new System.Windows.Forms.Button();
		this._Button113.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button112 = new System.Windows.Forms.Button();
		this._Button112.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button111 = new System.Windows.Forms.Button();
		this._Button111.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button110 = new System.Windows.Forms.Button();
		this._Button110.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button109 = new System.Windows.Forms.Button();
		this._Button109.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button108 = new System.Windows.Forms.Button();
		this._Button108.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button107 = new System.Windows.Forms.Button();
		this._Button107.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button106 = new System.Windows.Forms.Button();
		this._Button106.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button105 = new System.Windows.Forms.Button();
		this._Button105.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button104 = new System.Windows.Forms.Button();
		this._Button104.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button103 = new System.Windows.Forms.Button();
		this._Button103.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button102 = new System.Windows.Forms.Button();
		this._Button102.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button101 = new System.Windows.Forms.Button();
		this._Button101.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button100 = new System.Windows.Forms.Button();
		this._Button100.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button099 = new System.Windows.Forms.Button();
		this._Button099.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button091 = new System.Windows.Forms.Button();
		this._Button091.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button092 = new System.Windows.Forms.Button();
		this._Button092.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button050 = new System.Windows.Forms.Button();
		this._Button050.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button093 = new System.Windows.Forms.Button();
		this._Button093.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button036 = new System.Windows.Forms.Button();
		this._Button036.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button094 = new System.Windows.Forms.Button();
		this._Button094.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button035 = new System.Windows.Forms.Button();
		this._Button035.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button095 = new System.Windows.Forms.Button();
		this._Button095.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button034 = new System.Windows.Forms.Button();
		this._Button034.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button096 = new System.Windows.Forms.Button();
		this._Button096.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button033 = new System.Windows.Forms.Button();
		this._Button033.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button097 = new System.Windows.Forms.Button();
		this._Button097.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button032 = new System.Windows.Forms.Button();
		this._Button032.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button098 = new System.Windows.Forms.Button();
		this._Button098.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button031 = new System.Windows.Forms.Button();
		this._Button031.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button089 = new System.Windows.Forms.Button();
		this._Button089.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button030 = new System.Windows.Forms.Button();
		this._Button030.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button090 = new System.Windows.Forms.Button();
		this._Button090.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button029 = new System.Windows.Forms.Button();
		this._Button029.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button051 = new System.Windows.Forms.Button();
		this._Button051.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button028 = new System.Windows.Forms.Button();
		this._Button028.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button052 = new System.Windows.Forms.Button();
		this._Button052.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button027 = new System.Windows.Forms.Button();
		this._Button027.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button053 = new System.Windows.Forms.Button();
		this._Button053.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button026 = new System.Windows.Forms.Button();
		this._Button026.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button054 = new System.Windows.Forms.Button();
		this._Button054.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button025 = new System.Windows.Forms.Button();
		this._Button025.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button055 = new System.Windows.Forms.Button();
		this._Button055.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button024 = new System.Windows.Forms.Button();
		this._Button024.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button056 = new System.Windows.Forms.Button();
		this._Button056.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button023 = new System.Windows.Forms.Button();
		this._Button023.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button057 = new System.Windows.Forms.Button();
		this._Button057.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button022 = new System.Windows.Forms.Button();
		this._Button022.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button058 = new System.Windows.Forms.Button();
		this._Button058.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button021 = new System.Windows.Forms.Button();
		this._Button021.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button059 = new System.Windows.Forms.Button();
		this._Button059.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button020 = new System.Windows.Forms.Button();
		this._Button020.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button060 = new System.Windows.Forms.Button();
		this._Button060.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button019 = new System.Windows.Forms.Button();
		this._Button019.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button061 = new System.Windows.Forms.Button();
		this._Button061.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button018 = new System.Windows.Forms.Button();
		this._Button018.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button002 = new System.Windows.Forms.Button();
		this._Button002.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button062 = new System.Windows.Forms.Button();
		this._Button062.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button017 = new System.Windows.Forms.Button();
		this._Button017.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button063 = new System.Windows.Forms.Button();
		this._Button063.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button016 = new System.Windows.Forms.Button();
		this._Button016.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button064 = new System.Windows.Forms.Button();
		this._Button064.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button015 = new System.Windows.Forms.Button();
		this._Button015.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button065 = new System.Windows.Forms.Button();
		this._Button065.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button014 = new System.Windows.Forms.Button();
		this._Button014.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button066 = new System.Windows.Forms.Button();
		this._Button066.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button043 = new System.Windows.Forms.Button();
		this._Button043.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button067 = new System.Windows.Forms.Button();
		this._Button067.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button042 = new System.Windows.Forms.Button();
		this._Button042.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button068 = new System.Windows.Forms.Button();
		this._Button068.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button041 = new System.Windows.Forms.Button();
		this._Button041.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button069 = new System.Windows.Forms.Button();
		this._Button069.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button040 = new System.Windows.Forms.Button();
		this._Button040.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button070 = new System.Windows.Forms.Button();
		this._Button070.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button049 = new System.Windows.Forms.Button();
		this._Button049.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button071 = new System.Windows.Forms.Button();
		this._Button071.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button048 = new System.Windows.Forms.Button();
		this._Button048.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button072 = new System.Windows.Forms.Button();
		this._Button072.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button047 = new System.Windows.Forms.Button();
		this._Button047.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button073 = new System.Windows.Forms.Button();
		this._Button073.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button046 = new System.Windows.Forms.Button();
		this._Button046.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button074 = new System.Windows.Forms.Button();
		this._Button074.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button045 = new System.Windows.Forms.Button();
		this._Button045.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button075 = new System.Windows.Forms.Button();
		this._Button075.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button044 = new System.Windows.Forms.Button();
		this._Button044.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button076 = new System.Windows.Forms.Button();
		this._Button076.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button039 = new System.Windows.Forms.Button();
		this._Button039.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button077 = new System.Windows.Forms.Button();
		this._Button077.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button038 = new System.Windows.Forms.Button();
		this._Button038.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button078 = new System.Windows.Forms.Button();
		this._Button078.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button037 = new System.Windows.Forms.Button();
		this._Button037.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button079 = new System.Windows.Forms.Button();
		this._Button079.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button013 = new System.Windows.Forms.Button();
		this._Button013.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button080 = new System.Windows.Forms.Button();
		this._Button080.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button012 = new System.Windows.Forms.Button();
		this._Button012.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button081 = new System.Windows.Forms.Button();
		this._Button081.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button011 = new System.Windows.Forms.Button();
		this._Button011.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button082 = new System.Windows.Forms.Button();
		this._Button082.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button010 = new System.Windows.Forms.Button();
		this._Button010.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button083 = new System.Windows.Forms.Button();
		this._Button083.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button009 = new System.Windows.Forms.Button();
		this._Button009.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button084 = new System.Windows.Forms.Button();
		this._Button084.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button008 = new System.Windows.Forms.Button();
		this._Button008.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button085 = new System.Windows.Forms.Button();
		this._Button085.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button007 = new System.Windows.Forms.Button();
		this._Button007.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button086 = new System.Windows.Forms.Button();
		this._Button086.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button006 = new System.Windows.Forms.Button();
		this._Button006.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button087 = new System.Windows.Forms.Button();
		this._Button087.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button005 = new System.Windows.Forms.Button();
		this._Button005.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button088 = new System.Windows.Forms.Button();
		this._Button088.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button003 = new System.Windows.Forms.Button();
		this._Button003.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button004 = new System.Windows.Forms.Button();
		this._Button004.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button001 = new System.Windows.Forms.Button();
		this._Button001.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.Label2 = new System.Windows.Forms.Label();
		this._CHHab = new System.Windows.Forms.CheckBox();
		this._CHHab.CheckedChanged += new System.EventHandler(this.CHHab_CheckedChanged);
		this.LSeccion = new System.Windows.Forms.Label();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._Panel1.SuspendLayout();
		this.SuspendLayout();
		this.LCodigo.AutoSize = true;
		System.Windows.Forms.Label lCodigo = this.LCodigo;
		System.Drawing.Point location = new System.Drawing.Point(2, 3);
		lCodigo.Location = location;
		this.LCodigo.Name = "LCodigo";
		System.Windows.Forms.Label lCodigo2 = this.LCodigo;
		System.Drawing.Size size = new System.Drawing.Size(12, 13);
		lCodigo2.Size = size;
		this.LCodigo.TabIndex = 296;
		this.LCodigo.Text = "?";
		this.LCodigo.Visible = false;
		this.LRegistros.AutoSize = true;
		this.LRegistros.BackColor = System.Drawing.Color.Transparent;
		this.LRegistros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LRegistros.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lRegistros = this.LRegistros;
		location = new System.Drawing.Point(21, 20);
		lRegistros.Location = location;
		this.LRegistros.Name = "LRegistros";
		System.Windows.Forms.Label lRegistros2 = this.LRegistros;
		size = new System.Drawing.Size(49, 17);
		lRegistros2.Size = size;
		this.LRegistros.TabIndex = 295;
		this.LRegistros.Text = "Sección";
		this._Panel1.AllowDrop = true;
		this._Panel1.BackColor = System.Drawing.Color.Transparent;
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._Button150);
		this._Panel1.Controls.Add(this._Button149);
		this._Panel1.Controls.Add(this._Button148);
		this._Panel1.Controls.Add(this._Button147);
		this._Panel1.Controls.Add(this._Button146);
		this._Panel1.Controls.Add(this._Button145);
		this._Panel1.Controls.Add(this._Button144);
		this._Panel1.Controls.Add(this._Button143);
		this._Panel1.Controls.Add(this._Button142);
		this._Panel1.Controls.Add(this._Button141);
		this._Panel1.Controls.Add(this._Button140);
		this._Panel1.Controls.Add(this._Button139);
		this._Panel1.Controls.Add(this._Button138);
		this._Panel1.Controls.Add(this._Button137);
		this._Panel1.Controls.Add(this._Button136);
		this._Panel1.Controls.Add(this._Button135);
		this._Panel1.Controls.Add(this._Button134);
		this._Panel1.Controls.Add(this.Button133);
		this._Panel1.Controls.Add(this._Button132);
		this._Panel1.Controls.Add(this._Button131);
		this._Panel1.Controls.Add(this._Button130);
		this._Panel1.Controls.Add(this._Button129);
		this._Panel1.Controls.Add(this._Button128);
		this._Panel1.Controls.Add(this._Button127);
		this._Panel1.Controls.Add(this._Button126);
		this._Panel1.Controls.Add(this._Button125);
		this._Panel1.Controls.Add(this._Button124);
		this._Panel1.Controls.Add(this._Button123);
		this._Panel1.Controls.Add(this._Button122);
		this._Panel1.Controls.Add(this._Button121);
		this._Panel1.Controls.Add(this._Button120);
		this._Panel1.Controls.Add(this._Button119);
		this._Panel1.Controls.Add(this._Button118);
		this._Panel1.Controls.Add(this._Button117);
		this._Panel1.Controls.Add(this._Button116);
		this._Panel1.Controls.Add(this._Button115);
		this._Panel1.Controls.Add(this._Button114);
		this._Panel1.Controls.Add(this._Button113);
		this._Panel1.Controls.Add(this._Button112);
		this._Panel1.Controls.Add(this._Button111);
		this._Panel1.Controls.Add(this._Button110);
		this._Panel1.Controls.Add(this._Button109);
		this._Panel1.Controls.Add(this._Button108);
		this._Panel1.Controls.Add(this._Button107);
		this._Panel1.Controls.Add(this._Button106);
		this._Panel1.Controls.Add(this._Button105);
		this._Panel1.Controls.Add(this._Button104);
		this._Panel1.Controls.Add(this._Button103);
		this._Panel1.Controls.Add(this._Button102);
		this._Panel1.Controls.Add(this._Button101);
		this._Panel1.Controls.Add(this._Button100);
		this._Panel1.Controls.Add(this._Button099);
		this._Panel1.Controls.Add(this._Button091);
		this._Panel1.Controls.Add(this._Button092);
		this._Panel1.Controls.Add(this._Button050);
		this._Panel1.Controls.Add(this._Button093);
		this._Panel1.Controls.Add(this._Button036);
		this._Panel1.Controls.Add(this._Button094);
		this._Panel1.Controls.Add(this._Button035);
		this._Panel1.Controls.Add(this._Button095);
		this._Panel1.Controls.Add(this._Button034);
		this._Panel1.Controls.Add(this._Button096);
		this._Panel1.Controls.Add(this._Button033);
		this._Panel1.Controls.Add(this._Button097);
		this._Panel1.Controls.Add(this._Button032);
		this._Panel1.Controls.Add(this._Button098);
		this._Panel1.Controls.Add(this._Button031);
		this._Panel1.Controls.Add(this._Button089);
		this._Panel1.Controls.Add(this._Button030);
		this._Panel1.Controls.Add(this._Button090);
		this._Panel1.Controls.Add(this._Button029);
		this._Panel1.Controls.Add(this._Button051);
		this._Panel1.Controls.Add(this._Button028);
		this._Panel1.Controls.Add(this._Button052);
		this._Panel1.Controls.Add(this._Button027);
		this._Panel1.Controls.Add(this._Button053);
		this._Panel1.Controls.Add(this._Button026);
		this._Panel1.Controls.Add(this._Button054);
		this._Panel1.Controls.Add(this._Button025);
		this._Panel1.Controls.Add(this._Button055);
		this._Panel1.Controls.Add(this._Button024);
		this._Panel1.Controls.Add(this._Button056);
		this._Panel1.Controls.Add(this._Button023);
		this._Panel1.Controls.Add(this._Button057);
		this._Panel1.Controls.Add(this._Button022);
		this._Panel1.Controls.Add(this._Button058);
		this._Panel1.Controls.Add(this._Button021);
		this._Panel1.Controls.Add(this._Button059);
		this._Panel1.Controls.Add(this._Button020);
		this._Panel1.Controls.Add(this._Button060);
		this._Panel1.Controls.Add(this._Button019);
		this._Panel1.Controls.Add(this._Button061);
		this._Panel1.Controls.Add(this._Button018);
		this._Panel1.Controls.Add(this._Button002);
		this._Panel1.Controls.Add(this._Button062);
		this._Panel1.Controls.Add(this._Button017);
		this._Panel1.Controls.Add(this._Button063);
		this._Panel1.Controls.Add(this._Button016);
		this._Panel1.Controls.Add(this._Button064);
		this._Panel1.Controls.Add(this._Button015);
		this._Panel1.Controls.Add(this._Button065);
		this._Panel1.Controls.Add(this._Button014);
		this._Panel1.Controls.Add(this._Button066);
		this._Panel1.Controls.Add(this._Button043);
		this._Panel1.Controls.Add(this._Button067);
		this._Panel1.Controls.Add(this._Button042);
		this._Panel1.Controls.Add(this._Button068);
		this._Panel1.Controls.Add(this._Button041);
		this._Panel1.Controls.Add(this._Button069);
		this._Panel1.Controls.Add(this._Button040);
		this._Panel1.Controls.Add(this._Button070);
		this._Panel1.Controls.Add(this._Button049);
		this._Panel1.Controls.Add(this._Button071);
		this._Panel1.Controls.Add(this._Button048);
		this._Panel1.Controls.Add(this._Button072);
		this._Panel1.Controls.Add(this._Button047);
		this._Panel1.Controls.Add(this._Button073);
		this._Panel1.Controls.Add(this._Button046);
		this._Panel1.Controls.Add(this._Button074);
		this._Panel1.Controls.Add(this._Button045);
		this._Panel1.Controls.Add(this._Button075);
		this._Panel1.Controls.Add(this._Button044);
		this._Panel1.Controls.Add(this._Button076);
		this._Panel1.Controls.Add(this._Button039);
		this._Panel1.Controls.Add(this._Button077);
		this._Panel1.Controls.Add(this._Button038);
		this._Panel1.Controls.Add(this._Button078);
		this._Panel1.Controls.Add(this._Button037);
		this._Panel1.Controls.Add(this._Button079);
		this._Panel1.Controls.Add(this._Button013);
		this._Panel1.Controls.Add(this._Button080);
		this._Panel1.Controls.Add(this._Button012);
		this._Panel1.Controls.Add(this._Button081);
		this._Panel1.Controls.Add(this._Button011);
		this._Panel1.Controls.Add(this._Button082);
		this._Panel1.Controls.Add(this._Button010);
		this._Panel1.Controls.Add(this._Button083);
		this._Panel1.Controls.Add(this._Button009);
		this._Panel1.Controls.Add(this._Button084);
		this._Panel1.Controls.Add(this._Button008);
		this._Panel1.Controls.Add(this._Button085);
		this._Panel1.Controls.Add(this._Button007);
		this._Panel1.Controls.Add(this._Button086);
		this._Panel1.Controls.Add(this._Button006);
		this._Panel1.Controls.Add(this._Button087);
		this._Panel1.Controls.Add(this._Button005);
		this._Panel1.Controls.Add(this._Button088);
		this._Panel1.Controls.Add(this._Button003);
		this._Panel1.Controls.Add(this._Button004);
		this._Panel1.Controls.Add(this._Button001);
		System.Windows.Forms.Panel panel = this._Panel1;
		location = new System.Drawing.Point(21, 36);
		panel.Location = location;
		this._Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this._Panel1;
		size = new System.Drawing.Size(902, 477);
		panel2.Size = size;
		this._Panel1.TabIndex = 260;
		this._Button150.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button150.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button150;
		location = new System.Drawing.Point(302, 273);
		button.Location = location;
		this._Button150.Name = "Button150";
		System.Windows.Forms.Button button2 = this._Button150;
		size = new System.Drawing.Size(150, 19);
		button2.Size = size;
		this._Button150.TabIndex = 350;
		this._Button150.Text = "Elemento 50";
		this._Button150.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button150.UseVisualStyleBackColor = true;
		this._Button150.Visible = false;
		this._Button149.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button149.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this._Button149;
		location = new System.Drawing.Point(302, 255);
		button3.Location = location;
		this._Button149.Name = "Button149";
		System.Windows.Forms.Button button4 = this._Button149;
		size = new System.Drawing.Size(150, 19);
		button4.Size = size;
		this._Button149.TabIndex = 349;
		this._Button149.Text = "Elemento 50";
		this._Button149.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button149.UseVisualStyleBackColor = true;
		this._Button149.Visible = false;
		this._Button148.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button148.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this._Button148;
		location = new System.Drawing.Point(302, 238);
		button5.Location = location;
		this._Button148.Name = "Button148";
		System.Windows.Forms.Button button6 = this._Button148;
		size = new System.Drawing.Size(150, 19);
		button6.Size = size;
		this._Button148.TabIndex = 348;
		this._Button148.Text = "Elemento 50";
		this._Button148.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button148.UseVisualStyleBackColor = true;
		this._Button148.Visible = false;
		this._Button147.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button147.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this._Button147;
		location = new System.Drawing.Point(302, 220);
		button7.Location = location;
		this._Button147.Name = "Button147";
		System.Windows.Forms.Button button8 = this._Button147;
		size = new System.Drawing.Size(150, 19);
		button8.Size = size;
		this._Button147.TabIndex = 347;
		this._Button147.Text = "Elemento 50";
		this._Button147.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button147.UseVisualStyleBackColor = true;
		this._Button147.Visible = false;
		this._Button146.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button146.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this._Button146;
		location = new System.Drawing.Point(303, 201);
		button9.Location = location;
		this._Button146.Name = "Button146";
		System.Windows.Forms.Button button10 = this._Button146;
		size = new System.Drawing.Size(150, 19);
		button10.Size = size;
		this._Button146.TabIndex = 346;
		this._Button146.Text = "Elemento 50";
		this._Button146.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button146.UseVisualStyleBackColor = true;
		this._Button146.Visible = false;
		this._Button145.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button145.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this._Button145;
		location = new System.Drawing.Point(302, 183);
		button11.Location = location;
		this._Button145.Name = "Button145";
		System.Windows.Forms.Button button12 = this._Button145;
		size = new System.Drawing.Size(150, 19);
		button12.Size = size;
		this._Button145.TabIndex = 345;
		this._Button145.Text = "Elemento 50";
		this._Button145.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button145.UseVisualStyleBackColor = true;
		this._Button145.Visible = false;
		this._Button144.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button144.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this._Button144;
		location = new System.Drawing.Point(302, 165);
		button13.Location = location;
		this._Button144.Name = "Button144";
		System.Windows.Forms.Button button14 = this._Button144;
		size = new System.Drawing.Size(150, 19);
		button14.Size = size;
		this._Button144.TabIndex = 344;
		this._Button144.Text = "Elemento 50";
		this._Button144.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button144.UseVisualStyleBackColor = true;
		this._Button144.Visible = false;
		this._Button143.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button143.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this._Button143;
		location = new System.Drawing.Point(303, 148);
		button15.Location = location;
		this._Button143.Name = "Button143";
		System.Windows.Forms.Button button16 = this._Button143;
		size = new System.Drawing.Size(150, 19);
		button16.Size = size;
		this._Button143.TabIndex = 343;
		this._Button143.Text = "Elemento 50";
		this._Button143.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button143.UseVisualStyleBackColor = true;
		this._Button143.Visible = false;
		this._Button142.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button142.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this._Button142;
		location = new System.Drawing.Point(302, 131);
		button17.Location = location;
		this._Button142.Name = "Button142";
		System.Windows.Forms.Button button18 = this._Button142;
		size = new System.Drawing.Size(150, 19);
		button18.Size = size;
		this._Button142.TabIndex = 342;
		this._Button142.Text = "Elemento 50";
		this._Button142.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button142.UseVisualStyleBackColor = true;
		this._Button142.Visible = false;
		this._Button141.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button141.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this._Button141;
		location = new System.Drawing.Point(302, 114);
		button19.Location = location;
		this._Button141.Name = "Button141";
		System.Windows.Forms.Button button20 = this._Button141;
		size = new System.Drawing.Size(150, 19);
		button20.Size = size;
		this._Button141.TabIndex = 341;
		this._Button141.Text = "Elemento 50";
		this._Button141.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button141.UseVisualStyleBackColor = true;
		this._Button141.Visible = false;
		this._Button140.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button140.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this._Button140;
		location = new System.Drawing.Point(303, 97);
		button21.Location = location;
		this._Button140.Name = "Button140";
		System.Windows.Forms.Button button22 = this._Button140;
		size = new System.Drawing.Size(150, 19);
		button22.Size = size;
		this._Button140.TabIndex = 340;
		this._Button140.Text = "Elemento 50";
		this._Button140.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button140.UseVisualStyleBackColor = true;
		this._Button140.Visible = false;
		this._Button139.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button139.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this._Button139;
		location = new System.Drawing.Point(302, 79);
		button23.Location = location;
		this._Button139.Name = "Button139";
		System.Windows.Forms.Button button24 = this._Button139;
		size = new System.Drawing.Size(150, 19);
		button24.Size = size;
		this._Button139.TabIndex = 339;
		this._Button139.Text = "Elemento 50";
		this._Button139.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button139.UseVisualStyleBackColor = true;
		this._Button139.Visible = false;
		this._Button138.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button138.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this._Button138;
		location = new System.Drawing.Point(302, 61);
		button25.Location = location;
		this._Button138.Name = "Button138";
		System.Windows.Forms.Button button26 = this._Button138;
		size = new System.Drawing.Size(150, 19);
		button26.Size = size;
		this._Button138.TabIndex = 338;
		this._Button138.Text = "Elemento 50";
		this._Button138.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button138.UseVisualStyleBackColor = true;
		this._Button138.Visible = false;
		this._Button137.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button137.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this._Button137;
		location = new System.Drawing.Point(303, 43);
		button27.Location = location;
		this._Button137.Name = "Button137";
		System.Windows.Forms.Button button28 = this._Button137;
		size = new System.Drawing.Size(150, 19);
		button28.Size = size;
		this._Button137.TabIndex = 337;
		this._Button137.Text = "Elemento 50";
		this._Button137.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button137.UseVisualStyleBackColor = true;
		this._Button137.Visible = false;
		this._Button136.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button136.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this._Button136;
		location = new System.Drawing.Point(303, 25);
		button29.Location = location;
		this._Button136.Name = "Button136";
		System.Windows.Forms.Button button30 = this._Button136;
		size = new System.Drawing.Size(150, 19);
		button30.Size = size;
		this._Button136.TabIndex = 336;
		this._Button136.Text = "Elemento 50";
		this._Button136.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button136.UseVisualStyleBackColor = true;
		this._Button136.Visible = false;
		this._Button135.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button135.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this._Button135;
		location = new System.Drawing.Point(303, 3);
		button31.Location = location;
		this._Button135.Name = "Button135";
		System.Windows.Forms.Button button32 = this._Button135;
		size = new System.Drawing.Size(150, 19);
		button32.Size = size;
		this._Button135.TabIndex = 335;
		this._Button135.Text = "Elemento 50";
		this._Button135.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button135.UseVisualStyleBackColor = true;
		this._Button135.Visible = false;
		this._Button134.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button134.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this._Button134;
		location = new System.Drawing.Point(131, 451);
		button33.Location = location;
		this._Button134.Name = "Button134";
		System.Windows.Forms.Button button34 = this._Button134;
		size = new System.Drawing.Size(150, 19);
		button34.Size = size;
		this._Button134.TabIndex = 334;
		this._Button134.Text = "Elemento 50";
		this._Button134.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button134.UseVisualStyleBackColor = true;
		this._Button134.Visible = false;
		this.Button133.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button133.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this.Button133;
		location = new System.Drawing.Point(131, 432);
		button35.Location = location;
		this.Button133.Name = "Button133";
		System.Windows.Forms.Button button36 = this.Button133;
		size = new System.Drawing.Size(150, 19);
		button36.Size = size;
		this.Button133.TabIndex = 333;
		this.Button133.Text = "Elemento 50";
		this.Button133.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button133.UseVisualStyleBackColor = true;
		this.Button133.Visible = false;
		this._Button132.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button132.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this._Button132;
		location = new System.Drawing.Point(131, 415);
		button37.Location = location;
		this._Button132.Name = "Button132";
		System.Windows.Forms.Button button38 = this._Button132;
		size = new System.Drawing.Size(150, 19);
		button38.Size = size;
		this._Button132.TabIndex = 332;
		this._Button132.Text = "Elemento 50";
		this._Button132.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button132.UseVisualStyleBackColor = true;
		this._Button132.Visible = false;
		this._Button131.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button131.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this._Button131;
		location = new System.Drawing.Point(131, 397);
		button39.Location = location;
		this._Button131.Name = "Button131";
		System.Windows.Forms.Button button40 = this._Button131;
		size = new System.Drawing.Size(150, 19);
		button40.Size = size;
		this._Button131.TabIndex = 331;
		this._Button131.Text = "Elemento 50";
		this._Button131.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button131.UseVisualStyleBackColor = true;
		this._Button131.Visible = false;
		this._Button130.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button130.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this._Button130;
		location = new System.Drawing.Point(131, 378);
		button41.Location = location;
		this._Button130.Name = "Button130";
		System.Windows.Forms.Button button42 = this._Button130;
		size = new System.Drawing.Size(150, 19);
		button42.Size = size;
		this._Button130.TabIndex = 330;
		this._Button130.Text = "Elemento 50";
		this._Button130.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button130.UseVisualStyleBackColor = true;
		this._Button130.Visible = false;
		this._Button129.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button129.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this._Button129;
		location = new System.Drawing.Point(130, 359);
		button43.Location = location;
		this._Button129.Name = "Button129";
		System.Windows.Forms.Button button44 = this._Button129;
		size = new System.Drawing.Size(150, 19);
		button44.Size = size;
		this._Button129.TabIndex = 329;
		this._Button129.Text = "Elemento 50";
		this._Button129.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button129.UseVisualStyleBackColor = true;
		this._Button129.Visible = false;
		this._Button128.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button128.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button45 = this._Button128;
		location = new System.Drawing.Point(131, 343);
		button45.Location = location;
		this._Button128.Name = "Button128";
		System.Windows.Forms.Button button46 = this._Button128;
		size = new System.Drawing.Size(150, 19);
		button46.Size = size;
		this._Button128.TabIndex = 328;
		this._Button128.Text = "Elemento 50";
		this._Button128.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button128.UseVisualStyleBackColor = true;
		this._Button128.Visible = false;
		this._Button127.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button127.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this._Button127;
		location = new System.Drawing.Point(130, 327);
		button47.Location = location;
		this._Button127.Name = "Button127";
		System.Windows.Forms.Button button48 = this._Button127;
		size = new System.Drawing.Size(150, 19);
		button48.Size = size;
		this._Button127.TabIndex = 327;
		this._Button127.Text = "Elemento 50";
		this._Button127.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button127.UseVisualStyleBackColor = true;
		this._Button127.Visible = false;
		this._Button126.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button126.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this._Button126;
		location = new System.Drawing.Point(131, 309);
		button49.Location = location;
		this._Button126.Name = "Button126";
		System.Windows.Forms.Button button50 = this._Button126;
		size = new System.Drawing.Size(150, 19);
		button50.Size = size;
		this._Button126.TabIndex = 326;
		this._Button126.Text = "Elemento 50";
		this._Button126.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button126.UseVisualStyleBackColor = true;
		this._Button126.Visible = false;
		this._Button125.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button125.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this._Button125;
		location = new System.Drawing.Point(131, 291);
		button51.Location = location;
		this._Button125.Name = "Button125";
		System.Windows.Forms.Button button52 = this._Button125;
		size = new System.Drawing.Size(150, 19);
		button52.Size = size;
		this._Button125.TabIndex = 325;
		this._Button125.Text = "Elemento 50";
		this._Button125.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button125.UseVisualStyleBackColor = true;
		this._Button125.Visible = false;
		this._Button124.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button124.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button53 = this._Button124;
		location = new System.Drawing.Point(131, 273);
		button53.Location = location;
		this._Button124.Name = "Button124";
		System.Windows.Forms.Button button54 = this._Button124;
		size = new System.Drawing.Size(150, 19);
		button54.Size = size;
		this._Button124.TabIndex = 324;
		this._Button124.Text = "Elemento 50";
		this._Button124.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button124.UseVisualStyleBackColor = true;
		this._Button124.Visible = false;
		this._Button123.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button123.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this._Button123;
		location = new System.Drawing.Point(131, 255);
		button55.Location = location;
		this._Button123.Name = "Button123";
		System.Windows.Forms.Button button56 = this._Button123;
		size = new System.Drawing.Size(150, 19);
		button56.Size = size;
		this._Button123.TabIndex = 323;
		this._Button123.Text = "Elemento 50";
		this._Button123.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button123.UseVisualStyleBackColor = true;
		this._Button123.Visible = false;
		this._Button122.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button122.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button57 = this._Button122;
		location = new System.Drawing.Point(131, 238);
		button57.Location = location;
		this._Button122.Name = "Button122";
		System.Windows.Forms.Button button58 = this._Button122;
		size = new System.Drawing.Size(150, 19);
		button58.Size = size;
		this._Button122.TabIndex = 322;
		this._Button122.Text = "Elemento 50";
		this._Button122.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button122.UseVisualStyleBackColor = true;
		this._Button122.Visible = false;
		this._Button121.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button121.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button59 = this._Button121;
		location = new System.Drawing.Point(131, 220);
		button59.Location = location;
		this._Button121.Name = "Button121";
		System.Windows.Forms.Button button60 = this._Button121;
		size = new System.Drawing.Size(150, 19);
		button60.Size = size;
		this._Button121.TabIndex = 321;
		this._Button121.Text = "Elemento 50";
		this._Button121.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button121.UseVisualStyleBackColor = true;
		this._Button121.Visible = false;
		this._Button120.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button120.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this._Button120;
		location = new System.Drawing.Point(131, 201);
		button61.Location = location;
		this._Button120.Name = "Button120";
		System.Windows.Forms.Button button62 = this._Button120;
		size = new System.Drawing.Size(150, 19);
		button62.Size = size;
		this._Button120.TabIndex = 320;
		this._Button120.Text = "Elemento 50";
		this._Button120.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button120.UseVisualStyleBackColor = true;
		this._Button120.Visible = false;
		this._Button119.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button119.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button63 = this._Button119;
		location = new System.Drawing.Point(131, 183);
		button63.Location = location;
		this._Button119.Name = "Button119";
		System.Windows.Forms.Button button64 = this._Button119;
		size = new System.Drawing.Size(150, 19);
		button64.Size = size;
		this._Button119.TabIndex = 319;
		this._Button119.Text = "Elemento 50";
		this._Button119.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button119.UseVisualStyleBackColor = true;
		this._Button119.Visible = false;
		this._Button118.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button118.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button65 = this._Button118;
		location = new System.Drawing.Point(131, 165);
		button65.Location = location;
		this._Button118.Name = "Button118";
		System.Windows.Forms.Button button66 = this._Button118;
		size = new System.Drawing.Size(150, 19);
		button66.Size = size;
		this._Button118.TabIndex = 318;
		this._Button118.Text = "Elemento 50";
		this._Button118.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button118.UseVisualStyleBackColor = true;
		this._Button118.Visible = false;
		this._Button117.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button117.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button67 = this._Button117;
		location = new System.Drawing.Point(132, 148);
		button67.Location = location;
		this._Button117.Name = "Button117";
		System.Windows.Forms.Button button68 = this._Button117;
		size = new System.Drawing.Size(150, 19);
		button68.Size = size;
		this._Button117.TabIndex = 317;
		this._Button117.Text = "Elemento 50";
		this._Button117.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button117.UseVisualStyleBackColor = true;
		this._Button117.Visible = false;
		this._Button116.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button116.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button69 = this._Button116;
		location = new System.Drawing.Point(131, 131);
		button69.Location = location;
		this._Button116.Name = "Button116";
		System.Windows.Forms.Button button70 = this._Button116;
		size = new System.Drawing.Size(150, 19);
		button70.Size = size;
		this._Button116.TabIndex = 316;
		this._Button116.Text = "Elemento 50";
		this._Button116.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button116.UseVisualStyleBackColor = true;
		this._Button116.Visible = false;
		this._Button115.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button115.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button71 = this._Button115;
		location = new System.Drawing.Point(132, 112);
		button71.Location = location;
		this._Button115.Name = "Button115";
		System.Windows.Forms.Button button72 = this._Button115;
		size = new System.Drawing.Size(150, 19);
		button72.Size = size;
		this._Button115.TabIndex = 315;
		this._Button115.Text = "Elemento 50";
		this._Button115.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button115.UseVisualStyleBackColor = true;
		this._Button115.Visible = false;
		this._Button114.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button114.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button73 = this._Button114;
		location = new System.Drawing.Point(131, 93);
		button73.Location = location;
		this._Button114.Name = "Button114";
		System.Windows.Forms.Button button74 = this._Button114;
		size = new System.Drawing.Size(150, 19);
		button74.Size = size;
		this._Button114.TabIndex = 314;
		this._Button114.Text = "Elemento 50";
		this._Button114.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button114.UseVisualStyleBackColor = true;
		this._Button114.Visible = false;
		this._Button113.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button113.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button75 = this._Button113;
		location = new System.Drawing.Point(131, 75);
		button75.Location = location;
		this._Button113.Name = "Button113";
		System.Windows.Forms.Button button76 = this._Button113;
		size = new System.Drawing.Size(150, 19);
		button76.Size = size;
		this._Button113.TabIndex = 313;
		this._Button113.Text = "Elemento 50";
		this._Button113.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button113.UseVisualStyleBackColor = true;
		this._Button113.Visible = false;
		this._Button112.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button112.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button77 = this._Button112;
		location = new System.Drawing.Point(131, 56);
		button77.Location = location;
		this._Button112.Name = "Button112";
		System.Windows.Forms.Button button78 = this._Button112;
		size = new System.Drawing.Size(150, 19);
		button78.Size = size;
		this._Button112.TabIndex = 312;
		this._Button112.Text = "Elemento 50";
		this._Button112.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button112.UseVisualStyleBackColor = true;
		this._Button112.Visible = false;
		this._Button111.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button111.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button79 = this._Button111;
		location = new System.Drawing.Point(131, 38);
		button79.Location = location;
		this._Button111.Name = "Button111";
		System.Windows.Forms.Button button80 = this._Button111;
		size = new System.Drawing.Size(150, 19);
		button80.Size = size;
		this._Button111.TabIndex = 311;
		this._Button111.Text = "Elemento 50";
		this._Button111.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button111.UseVisualStyleBackColor = true;
		this._Button111.Visible = false;
		this._Button110.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button110.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button81 = this._Button110;
		location = new System.Drawing.Point(132, 18);
		button81.Location = location;
		this._Button110.Name = "Button110";
		System.Windows.Forms.Button button82 = this._Button110;
		size = new System.Drawing.Size(150, 19);
		button82.Size = size;
		this._Button110.TabIndex = 310;
		this._Button110.Text = "Elemento 50";
		this._Button110.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button110.UseVisualStyleBackColor = true;
		this._Button110.Visible = false;
		this._Button109.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button109.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button83 = this._Button109;
		location = new System.Drawing.Point(132, 18);
		button83.Location = location;
		this._Button109.Name = "Button109";
		System.Windows.Forms.Button button84 = this._Button109;
		size = new System.Drawing.Size(150, 19);
		button84.Size = size;
		this._Button109.TabIndex = 310;
		this._Button109.Text = "Elemento 50";
		this._Button109.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button109.UseVisualStyleBackColor = true;
		this._Button109.Visible = false;
		this._Button108.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button108.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button85 = this._Button108;
		location = new System.Drawing.Point(132, 18);
		button85.Location = location;
		this._Button108.Name = "Button108";
		System.Windows.Forms.Button button86 = this._Button108;
		size = new System.Drawing.Size(150, 19);
		button86.Size = size;
		this._Button108.TabIndex = 310;
		this._Button108.Text = "Elemento 50";
		this._Button108.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button108.UseVisualStyleBackColor = true;
		this._Button108.Visible = false;
		this._Button107.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button107.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button87 = this._Button107;
		location = new System.Drawing.Point(132, 19);
		button87.Location = location;
		this._Button107.Name = "Button107";
		System.Windows.Forms.Button button88 = this._Button107;
		size = new System.Drawing.Size(150, 19);
		button88.Size = size;
		this._Button107.TabIndex = 310;
		this._Button107.Text = "Elemento 50";
		this._Button107.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button107.UseVisualStyleBackColor = true;
		this._Button107.Visible = false;
		this._Button106.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button106.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button89 = this._Button106;
		location = new System.Drawing.Point(132, 18);
		button89.Location = location;
		this._Button106.Name = "Button106";
		System.Windows.Forms.Button button90 = this._Button106;
		size = new System.Drawing.Size(150, 19);
		button90.Size = size;
		this._Button106.TabIndex = 310;
		this._Button106.Text = "Elemento 50";
		this._Button106.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button106.UseVisualStyleBackColor = true;
		this._Button106.Visible = false;
		this._Button105.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button105.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button91 = this._Button105;
		location = new System.Drawing.Point(132, 18);
		button91.Location = location;
		this._Button105.Name = "Button105";
		System.Windows.Forms.Button button92 = this._Button105;
		size = new System.Drawing.Size(150, 19);
		button92.Size = size;
		this._Button105.TabIndex = 310;
		this._Button105.Text = "Elemento 50";
		this._Button105.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button105.UseVisualStyleBackColor = true;
		this._Button105.Visible = false;
		this._Button104.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button104.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button93 = this._Button104;
		location = new System.Drawing.Point(133, 18);
		button93.Location = location;
		this._Button104.Name = "Button104";
		System.Windows.Forms.Button button94 = this._Button104;
		size = new System.Drawing.Size(150, 19);
		button94.Size = size;
		this._Button104.TabIndex = 310;
		this._Button104.Text = "Elemento 50";
		this._Button104.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button104.UseVisualStyleBackColor = true;
		this._Button104.Visible = false;
		this._Button103.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button103.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button95 = this._Button103;
		location = new System.Drawing.Point(132, 18);
		button95.Location = location;
		this._Button103.Name = "Button103";
		System.Windows.Forms.Button button96 = this._Button103;
		size = new System.Drawing.Size(150, 19);
		button96.Size = size;
		this._Button103.TabIndex = 310;
		this._Button103.Text = "Elemento 50";
		this._Button103.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button103.UseVisualStyleBackColor = true;
		this._Button103.Visible = false;
		this._Button102.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button102.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button97 = this._Button102;
		location = new System.Drawing.Point(133, 18);
		button97.Location = location;
		this._Button102.Name = "Button102";
		System.Windows.Forms.Button button98 = this._Button102;
		size = new System.Drawing.Size(150, 19);
		button98.Size = size;
		this._Button102.TabIndex = 310;
		this._Button102.Text = "Elemento 50";
		this._Button102.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button102.UseVisualStyleBackColor = true;
		this._Button102.Visible = false;
		this._Button101.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button101.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button99 = this._Button101;
		location = new System.Drawing.Point(132, 18);
		button99.Location = location;
		this._Button101.Name = "Button101";
		System.Windows.Forms.Button button100 = this._Button101;
		size = new System.Drawing.Size(150, 19);
		button100.Size = size;
		this._Button101.TabIndex = 310;
		this._Button101.Text = "Elemento 101";
		this._Button101.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button101.UseVisualStyleBackColor = true;
		this._Button101.Visible = false;
		this._Button100.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button100.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button101 = this._Button100;
		location = new System.Drawing.Point(131, -1);
		button101.Location = location;
		this._Button100.Name = "Button100";
		System.Windows.Forms.Button button102 = this._Button100;
		size = new System.Drawing.Size(150, 19);
		button102.Size = size;
		this._Button100.TabIndex = 309;
		this._Button100.Text = "Elemento 50";
		this._Button100.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button100.UseVisualStyleBackColor = true;
		this._Button100.Visible = false;
		this._Button099.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button099.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button103 = this._Button099;
		location = new System.Drawing.Point(131, -1);
		button103.Location = location;
		this._Button099.Name = "Button099";
		System.Windows.Forms.Button button104 = this._Button099;
		size = new System.Drawing.Size(150, 19);
		button104.Size = size;
		this._Button099.TabIndex = 308;
		this._Button099.Text = "Elemento 50";
		this._Button099.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button099.UseVisualStyleBackColor = true;
		this._Button099.Visible = false;
		this._Button091.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button091.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button105 = this._Button091;
		location = new System.Drawing.Point(132, 0);
		button105.Location = location;
		this._Button091.Name = "Button091";
		System.Windows.Forms.Button button106 = this._Button091;
		size = new System.Drawing.Size(150, 19);
		button106.Size = size;
		this._Button091.TabIndex = 307;
		this._Button091.Text = "Elemento 50";
		this._Button091.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button091.UseVisualStyleBackColor = true;
		this._Button091.Visible = false;
		this._Button092.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button092.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button107 = this._Button092;
		location = new System.Drawing.Point(132, 0);
		button107.Location = location;
		this._Button092.Name = "Button092";
		System.Windows.Forms.Button button108 = this._Button092;
		size = new System.Drawing.Size(150, 19);
		button108.Size = size;
		this._Button092.TabIndex = 306;
		this._Button092.Text = "Elemento 36";
		this._Button092.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button092.UseVisualStyleBackColor = true;
		this._Button092.Visible = false;
		this._Button050.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button050.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button109 = this._Button050;
		location = new System.Drawing.Point(132, 0);
		button109.Location = location;
		this._Button050.Name = "Button050";
		System.Windows.Forms.Button button110 = this._Button050;
		size = new System.Drawing.Size(150, 19);
		button110.Size = size;
		this._Button050.TabIndex = 53;
		this._Button050.Text = "Elemento 50";
		this._Button050.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button050.UseVisualStyleBackColor = true;
		this._Button050.Visible = false;
		this._Button093.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button093.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button111 = this._Button093;
		location = new System.Drawing.Point(132, 0);
		button111.Location = location;
		this._Button093.Name = "Button093";
		System.Windows.Forms.Button button112 = this._Button093;
		size = new System.Drawing.Size(150, 19);
		button112.Size = size;
		this._Button093.TabIndex = 305;
		this._Button093.Text = "Elemento 35";
		this._Button093.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button093.UseVisualStyleBackColor = true;
		this._Button093.Visible = false;
		this._Button036.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button036.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button113 = this._Button036;
		location = new System.Drawing.Point(132, 0);
		button113.Location = location;
		this._Button036.Name = "Button036";
		System.Windows.Forms.Button button114 = this._Button036;
		size = new System.Drawing.Size(150, 19);
		button114.Size = size;
		this._Button036.TabIndex = 52;
		this._Button036.Text = "Elemento 36";
		this._Button036.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button036.UseVisualStyleBackColor = true;
		this._Button036.Visible = false;
		this._Button094.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button094.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button115 = this._Button094;
		location = new System.Drawing.Point(132, 0);
		button115.Location = location;
		this._Button094.Name = "Button094";
		System.Windows.Forms.Button button116 = this._Button094;
		size = new System.Drawing.Size(150, 19);
		button116.Size = size;
		this._Button094.TabIndex = 304;
		this._Button094.Text = "Elemento 34";
		this._Button094.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button094.UseVisualStyleBackColor = true;
		this._Button094.Visible = false;
		this._Button035.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button035.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button117 = this._Button035;
		location = new System.Drawing.Point(132, 0);
		button117.Location = location;
		this._Button035.Name = "Button035";
		System.Windows.Forms.Button button118 = this._Button035;
		size = new System.Drawing.Size(150, 19);
		button118.Size = size;
		this._Button035.TabIndex = 51;
		this._Button035.Text = "Elemento 35";
		this._Button035.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button035.UseVisualStyleBackColor = true;
		this._Button035.Visible = false;
		this._Button095.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button095.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button119 = this._Button095;
		location = new System.Drawing.Point(132, 0);
		button119.Location = location;
		this._Button095.Name = "Button095";
		System.Windows.Forms.Button button120 = this._Button095;
		size = new System.Drawing.Size(150, 19);
		button120.Size = size;
		this._Button095.TabIndex = 303;
		this._Button095.Text = "Elemento 33";
		this._Button095.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button095.UseVisualStyleBackColor = true;
		this._Button095.Visible = false;
		this._Button034.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button034.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button121 = this._Button034;
		location = new System.Drawing.Point(132, 0);
		button121.Location = location;
		this._Button034.Name = "Button034";
		System.Windows.Forms.Button button122 = this._Button034;
		size = new System.Drawing.Size(150, 19);
		button122.Size = size;
		this._Button034.TabIndex = 50;
		this._Button034.Text = "Elemento 34";
		this._Button034.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button034.UseVisualStyleBackColor = true;
		this._Button034.Visible = false;
		this._Button096.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button096.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button123 = this._Button096;
		location = new System.Drawing.Point(132, 0);
		button123.Location = location;
		this._Button096.Name = "Button096";
		System.Windows.Forms.Button button124 = this._Button096;
		size = new System.Drawing.Size(150, 19);
		button124.Size = size;
		this._Button096.TabIndex = 302;
		this._Button096.Text = "Elemento 32";
		this._Button096.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button096.UseVisualStyleBackColor = true;
		this._Button096.Visible = false;
		this._Button033.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button033.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button125 = this._Button033;
		location = new System.Drawing.Point(132, 0);
		button125.Location = location;
		this._Button033.Name = "Button033";
		System.Windows.Forms.Button button126 = this._Button033;
		size = new System.Drawing.Size(150, 19);
		button126.Size = size;
		this._Button033.TabIndex = 49;
		this._Button033.Text = "Elemento 33";
		this._Button033.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button033.UseVisualStyleBackColor = true;
		this._Button033.Visible = false;
		this._Button097.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button097.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button127 = this._Button097;
		location = new System.Drawing.Point(132, 0);
		button127.Location = location;
		this._Button097.Name = "Button097";
		System.Windows.Forms.Button button128 = this._Button097;
		size = new System.Drawing.Size(150, 19);
		button128.Size = size;
		this._Button097.TabIndex = 301;
		this._Button097.Text = "Elemento 31";
		this._Button097.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button097.UseVisualStyleBackColor = true;
		this._Button097.Visible = false;
		this._Button032.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button032.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button129 = this._Button032;
		location = new System.Drawing.Point(132, 0);
		button129.Location = location;
		this._Button032.Name = "Button032";
		System.Windows.Forms.Button button130 = this._Button032;
		size = new System.Drawing.Size(150, 19);
		button130.Size = size;
		this._Button032.TabIndex = 48;
		this._Button032.Text = "Elemento 32";
		this._Button032.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button032.UseVisualStyleBackColor = true;
		this._Button032.Visible = false;
		this._Button098.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button098.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button131 = this._Button098;
		location = new System.Drawing.Point(132, 0);
		button131.Location = location;
		this._Button098.Name = "Button098";
		System.Windows.Forms.Button button132 = this._Button098;
		size = new System.Drawing.Size(150, 19);
		button132.Size = size;
		this._Button098.TabIndex = 300;
		this._Button098.Text = "Elemento 30";
		this._Button098.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button098.UseVisualStyleBackColor = true;
		this._Button098.Visible = false;
		this._Button031.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button031.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button133 = this._Button031;
		location = new System.Drawing.Point(132, 0);
		button133.Location = location;
		this._Button031.Name = "Button031";
		System.Windows.Forms.Button button134 = this._Button031;
		size = new System.Drawing.Size(150, 19);
		button134.Size = size;
		this._Button031.TabIndex = 47;
		this._Button031.Text = "Elemento 31";
		this._Button031.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button031.UseVisualStyleBackColor = true;
		this._Button031.Visible = false;
		this._Button089.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button089.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button135 = this._Button089;
		location = new System.Drawing.Point(132, 0);
		button135.Location = location;
		this._Button089.Name = "Button089";
		System.Windows.Forms.Button button136 = this._Button089;
		size = new System.Drawing.Size(150, 19);
		button136.Size = size;
		this._Button089.TabIndex = 299;
		this._Button089.Text = "Elemento 29";
		this._Button089.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button089.UseVisualStyleBackColor = true;
		this._Button089.Visible = false;
		this._Button030.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button030.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button137 = this._Button030;
		location = new System.Drawing.Point(132, 0);
		button137.Location = location;
		this._Button030.Name = "Button030";
		System.Windows.Forms.Button button138 = this._Button030;
		size = new System.Drawing.Size(150, 19);
		button138.Size = size;
		this._Button030.TabIndex = 46;
		this._Button030.Text = "Elemento 30";
		this._Button030.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button030.UseVisualStyleBackColor = true;
		this._Button030.Visible = false;
		this._Button090.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button090.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button139 = this._Button090;
		location = new System.Drawing.Point(132, 0);
		button139.Location = location;
		this._Button090.Name = "Button090";
		System.Windows.Forms.Button button140 = this._Button090;
		size = new System.Drawing.Size(150, 19);
		button140.Size = size;
		this._Button090.TabIndex = 298;
		this._Button090.Text = "Elemento 28";
		this._Button090.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button090.UseVisualStyleBackColor = true;
		this._Button090.Visible = false;
		this._Button029.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button029.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button141 = this._Button029;
		location = new System.Drawing.Point(132, 0);
		button141.Location = location;
		this._Button029.Name = "Button029";
		System.Windows.Forms.Button button142 = this._Button029;
		size = new System.Drawing.Size(150, 19);
		button142.Size = size;
		this._Button029.TabIndex = 45;
		this._Button029.Text = "Elemento 29";
		this._Button029.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button029.UseVisualStyleBackColor = true;
		this._Button029.Visible = false;
		this._Button051.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button051.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button143 = this._Button051;
		location = new System.Drawing.Point(132, 0);
		button143.Location = location;
		this._Button051.Name = "Button051";
		System.Windows.Forms.Button button144 = this._Button051;
		size = new System.Drawing.Size(150, 19);
		button144.Size = size;
		this._Button051.TabIndex = 297;
		this._Button051.Text = "Elemento 27";
		this._Button051.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button051.UseVisualStyleBackColor = true;
		this._Button051.Visible = false;
		this._Button028.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button028.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button145 = this._Button028;
		location = new System.Drawing.Point(132, 0);
		button145.Location = location;
		this._Button028.Name = "Button028";
		System.Windows.Forms.Button button146 = this._Button028;
		size = new System.Drawing.Size(150, 19);
		button146.Size = size;
		this._Button028.TabIndex = 44;
		this._Button028.Text = "Elemento 28";
		this._Button028.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button028.UseVisualStyleBackColor = true;
		this._Button028.Visible = false;
		this._Button052.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button052.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button147 = this._Button052;
		location = new System.Drawing.Point(132, 0);
		button147.Location = location;
		this._Button052.Name = "Button052";
		System.Windows.Forms.Button button148 = this._Button052;
		size = new System.Drawing.Size(150, 19);
		button148.Size = size;
		this._Button052.TabIndex = 296;
		this._Button052.Text = "Elemento 26";
		this._Button052.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button052.UseVisualStyleBackColor = true;
		this._Button052.Visible = false;
		this._Button027.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button027.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button149 = this._Button027;
		location = new System.Drawing.Point(132, 0);
		button149.Location = location;
		this._Button027.Name = "Button027";
		System.Windows.Forms.Button button150 = this._Button027;
		size = new System.Drawing.Size(150, 19);
		button150.Size = size;
		this._Button027.TabIndex = 43;
		this._Button027.Text = "Elemento 27";
		this._Button027.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button027.UseVisualStyleBackColor = true;
		this._Button027.Visible = false;
		this._Button053.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button053.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button151 = this._Button053;
		location = new System.Drawing.Point(132, 0);
		button151.Location = location;
		this._Button053.Name = "Button053";
		System.Windows.Forms.Button button152 = this._Button053;
		size = new System.Drawing.Size(150, 19);
		button152.Size = size;
		this._Button053.TabIndex = 295;
		this._Button053.Text = "Elemento 25\r\n";
		this._Button053.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button053.UseVisualStyleBackColor = true;
		this._Button053.Visible = false;
		this._Button026.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button026.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button153 = this._Button026;
		location = new System.Drawing.Point(132, 0);
		button153.Location = location;
		this._Button026.Name = "Button026";
		System.Windows.Forms.Button button154 = this._Button026;
		size = new System.Drawing.Size(150, 19);
		button154.Size = size;
		this._Button026.TabIndex = 42;
		this._Button026.Text = "Elemento 26";
		this._Button026.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button026.UseVisualStyleBackColor = true;
		this._Button026.Visible = false;
		this._Button054.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button054.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button155 = this._Button054;
		location = new System.Drawing.Point(132, 0);
		button155.Location = location;
		this._Button054.Name = "Button054";
		System.Windows.Forms.Button button156 = this._Button054;
		size = new System.Drawing.Size(150, 19);
		button156.Size = size;
		this._Button054.TabIndex = 294;
		this._Button054.Text = "Elemento 24";
		this._Button054.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button054.UseVisualStyleBackColor = true;
		this._Button054.Visible = false;
		this._Button025.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button025.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button157 = this._Button025;
		location = new System.Drawing.Point(132, 0);
		button157.Location = location;
		this._Button025.Name = "Button025";
		System.Windows.Forms.Button button158 = this._Button025;
		size = new System.Drawing.Size(150, 19);
		button158.Size = size;
		this._Button025.TabIndex = 41;
		this._Button025.Text = "Elemento 25\r\n";
		this._Button025.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button025.UseVisualStyleBackColor = true;
		this._Button025.Visible = false;
		this._Button055.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button055.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button159 = this._Button055;
		location = new System.Drawing.Point(132, 0);
		button159.Location = location;
		this._Button055.Name = "Button055";
		System.Windows.Forms.Button button160 = this._Button055;
		size = new System.Drawing.Size(150, 19);
		button160.Size = size;
		this._Button055.TabIndex = 293;
		this._Button055.Text = "Elemento 23";
		this._Button055.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button055.UseVisualStyleBackColor = true;
		this._Button055.Visible = false;
		this._Button024.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button024.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button161 = this._Button024;
		location = new System.Drawing.Point(132, 0);
		button161.Location = location;
		this._Button024.Name = "Button024";
		System.Windows.Forms.Button button162 = this._Button024;
		size = new System.Drawing.Size(150, 19);
		button162.Size = size;
		this._Button024.TabIndex = 40;
		this._Button024.Text = "Elemento 24";
		this._Button024.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button024.UseVisualStyleBackColor = true;
		this._Button024.Visible = false;
		this._Button056.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button056.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button163 = this._Button056;
		location = new System.Drawing.Point(132, 0);
		button163.Location = location;
		this._Button056.Name = "Button056";
		System.Windows.Forms.Button button164 = this._Button056;
		size = new System.Drawing.Size(150, 19);
		button164.Size = size;
		this._Button056.TabIndex = 292;
		this._Button056.Text = "Elemento 22";
		this._Button056.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button056.UseVisualStyleBackColor = true;
		this._Button056.Visible = false;
		this._Button023.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button023.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button165 = this._Button023;
		location = new System.Drawing.Point(132, 0);
		button165.Location = location;
		this._Button023.Name = "Button023";
		System.Windows.Forms.Button button166 = this._Button023;
		size = new System.Drawing.Size(150, 19);
		button166.Size = size;
		this._Button023.TabIndex = 39;
		this._Button023.Text = "Elemento 23";
		this._Button023.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button023.UseVisualStyleBackColor = true;
		this._Button023.Visible = false;
		this._Button057.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button057.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button167 = this._Button057;
		location = new System.Drawing.Point(132, 0);
		button167.Location = location;
		this._Button057.Name = "Button057";
		System.Windows.Forms.Button button168 = this._Button057;
		size = new System.Drawing.Size(150, 19);
		button168.Size = size;
		this._Button057.TabIndex = 291;
		this._Button057.Text = "Elemento 21";
		this._Button057.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button057.UseVisualStyleBackColor = true;
		this._Button057.Visible = false;
		this._Button022.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button022.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button169 = this._Button022;
		location = new System.Drawing.Point(132, 0);
		button169.Location = location;
		this._Button022.Name = "Button022";
		System.Windows.Forms.Button button170 = this._Button022;
		size = new System.Drawing.Size(150, 19);
		button170.Size = size;
		this._Button022.TabIndex = 38;
		this._Button022.Text = "Elemento 22";
		this._Button022.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button022.UseVisualStyleBackColor = true;
		this._Button022.Visible = false;
		this._Button058.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button058.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button171 = this._Button058;
		location = new System.Drawing.Point(132, 0);
		button171.Location = location;
		this._Button058.Name = "Button058";
		System.Windows.Forms.Button button172 = this._Button058;
		size = new System.Drawing.Size(150, 19);
		button172.Size = size;
		this._Button058.TabIndex = 290;
		this._Button058.Text = "Elemento 20";
		this._Button058.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button058.UseVisualStyleBackColor = true;
		this._Button058.Visible = false;
		this._Button021.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button021.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button173 = this._Button021;
		location = new System.Drawing.Point(132, 0);
		button173.Location = location;
		this._Button021.Name = "Button021";
		System.Windows.Forms.Button button174 = this._Button021;
		size = new System.Drawing.Size(150, 19);
		button174.Size = size;
		this._Button021.TabIndex = 37;
		this._Button021.Text = "Elemento 21";
		this._Button021.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button021.UseVisualStyleBackColor = true;
		this._Button021.Visible = false;
		this._Button059.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button059.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button175 = this._Button059;
		location = new System.Drawing.Point(132, 0);
		button175.Location = location;
		this._Button059.Name = "Button059";
		System.Windows.Forms.Button button176 = this._Button059;
		size = new System.Drawing.Size(150, 19);
		button176.Size = size;
		this._Button059.TabIndex = 289;
		this._Button059.Text = "Elemento 19";
		this._Button059.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button059.UseVisualStyleBackColor = true;
		this._Button059.Visible = false;
		this._Button020.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button020.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button177 = this._Button020;
		location = new System.Drawing.Point(132, 0);
		button177.Location = location;
		this._Button020.Name = "Button020";
		System.Windows.Forms.Button button178 = this._Button020;
		size = new System.Drawing.Size(150, 19);
		button178.Size = size;
		this._Button020.TabIndex = 36;
		this._Button020.Text = "Elemento 20";
		this._Button020.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button020.UseVisualStyleBackColor = true;
		this._Button020.Visible = false;
		this._Button060.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button060.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button179 = this._Button060;
		location = new System.Drawing.Point(132, 0);
		button179.Location = location;
		this._Button060.Name = "Button060";
		System.Windows.Forms.Button button180 = this._Button060;
		size = new System.Drawing.Size(150, 19);
		button180.Size = size;
		this._Button060.TabIndex = 288;
		this._Button060.Text = "Elemento 18";
		this._Button060.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button060.UseVisualStyleBackColor = true;
		this._Button060.Visible = false;
		this._Button019.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button019.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button181 = this._Button019;
		location = new System.Drawing.Point(132, 0);
		button181.Location = location;
		this._Button019.Name = "Button019";
		System.Windows.Forms.Button button182 = this._Button019;
		size = new System.Drawing.Size(150, 19);
		button182.Size = size;
		this._Button019.TabIndex = 35;
		this._Button019.Text = "Elemento 19";
		this._Button019.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button019.UseVisualStyleBackColor = true;
		this._Button019.Visible = false;
		this._Button061.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button061.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button183 = this._Button061;
		location = new System.Drawing.Point(132, 0);
		button183.Location = location;
		this._Button061.Name = "Button061";
		System.Windows.Forms.Button button184 = this._Button061;
		size = new System.Drawing.Size(150, 19);
		button184.Size = size;
		this._Button061.TabIndex = 287;
		this._Button061.Text = "Elemento 17";
		this._Button061.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button061.UseVisualStyleBackColor = true;
		this._Button061.Visible = false;
		this._Button018.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button018.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button185 = this._Button018;
		location = new System.Drawing.Point(132, 0);
		button185.Location = location;
		this._Button018.Name = "Button018";
		System.Windows.Forms.Button button186 = this._Button018;
		size = new System.Drawing.Size(150, 19);
		button186.Size = size;
		this._Button018.TabIndex = 34;
		this._Button018.Text = "Elemento 18";
		this._Button018.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button018.UseVisualStyleBackColor = true;
		this._Button018.Visible = false;
		this._Button002.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button002.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button002.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button187 = this._Button002;
		location = new System.Drawing.Point(2, 18);
		button187.Location = location;
		this._Button002.Name = "Button002";
		System.Windows.Forms.Button button188 = this._Button002;
		size = new System.Drawing.Size(150, 19);
		button188.Size = size;
		this._Button002.TabIndex = 6;
		this._Button002.Text = "Elemento 2";
		this._Button002.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button002.UseVisualStyleBackColor = true;
		this._Button002.Visible = false;
		this._Button062.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button062.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button189 = this._Button062;
		location = new System.Drawing.Point(132, 0);
		button189.Location = location;
		this._Button062.Name = "Button062";
		System.Windows.Forms.Button button190 = this._Button062;
		size = new System.Drawing.Size(150, 19);
		button190.Size = size;
		this._Button062.TabIndex = 286;
		this._Button062.Text = "Elemento 16";
		this._Button062.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button062.UseVisualStyleBackColor = true;
		this._Button062.Visible = false;
		this._Button017.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button017.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button191 = this._Button017;
		location = new System.Drawing.Point(132, 0);
		button191.Location = location;
		this._Button017.Name = "Button017";
		System.Windows.Forms.Button button192 = this._Button017;
		size = new System.Drawing.Size(150, 19);
		button192.Size = size;
		this._Button017.TabIndex = 33;
		this._Button017.Text = "Elemento 17";
		this._Button017.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button017.UseVisualStyleBackColor = true;
		this._Button017.Visible = false;
		this._Button063.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button063.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button193 = this._Button063;
		location = new System.Drawing.Point(132, 0);
		button193.Location = location;
		this._Button063.Name = "Button063";
		System.Windows.Forms.Button button194 = this._Button063;
		size = new System.Drawing.Size(150, 19);
		button194.Size = size;
		this._Button063.TabIndex = 285;
		this._Button063.Text = "Elemento 15";
		this._Button063.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button063.UseVisualStyleBackColor = true;
		this._Button063.Visible = false;
		this._Button016.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button016.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button195 = this._Button016;
		location = new System.Drawing.Point(132, 0);
		button195.Location = location;
		this._Button016.Name = "Button016";
		System.Windows.Forms.Button button196 = this._Button016;
		size = new System.Drawing.Size(150, 19);
		button196.Size = size;
		this._Button016.TabIndex = 32;
		this._Button016.Text = "Elemento 16";
		this._Button016.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button016.UseVisualStyleBackColor = true;
		this._Button016.Visible = false;
		this._Button064.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button064.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button197 = this._Button064;
		location = new System.Drawing.Point(132, 0);
		button197.Location = location;
		this._Button064.Name = "Button064";
		System.Windows.Forms.Button button198 = this._Button064;
		size = new System.Drawing.Size(150, 19);
		button198.Size = size;
		this._Button064.TabIndex = 284;
		this._Button064.Text = "Elemento 14";
		this._Button064.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button064.UseVisualStyleBackColor = true;
		this._Button064.Visible = false;
		this._Button015.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button015.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button199 = this._Button015;
		location = new System.Drawing.Point(132, 0);
		button199.Location = location;
		this._Button015.Name = "Button015";
		System.Windows.Forms.Button button200 = this._Button015;
		size = new System.Drawing.Size(150, 19);
		button200.Size = size;
		this._Button015.TabIndex = 31;
		this._Button015.Text = "Elemento 15";
		this._Button015.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button015.UseVisualStyleBackColor = true;
		this._Button015.Visible = false;
		this._Button065.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button065.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button201 = this._Button065;
		location = new System.Drawing.Point(132, 0);
		button201.Location = location;
		this._Button065.Name = "Button065";
		System.Windows.Forms.Button button202 = this._Button065;
		size = new System.Drawing.Size(150, 19);
		button202.Size = size;
		this._Button065.TabIndex = 283;
		this._Button065.Text = "Elemento 43";
		this._Button065.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button065.UseVisualStyleBackColor = true;
		this._Button065.Visible = false;
		this._Button014.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button014.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button203 = this._Button014;
		location = new System.Drawing.Point(132, 0);
		button203.Location = location;
		this._Button014.Name = "Button014";
		System.Windows.Forms.Button button204 = this._Button014;
		size = new System.Drawing.Size(150, 19);
		button204.Size = size;
		this._Button014.TabIndex = 30;
		this._Button014.Text = "Elemento 14";
		this._Button014.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button014.UseVisualStyleBackColor = true;
		this._Button014.Visible = false;
		this._Button066.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button066.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button205 = this._Button066;
		location = new System.Drawing.Point(132, 0);
		button205.Location = location;
		this._Button066.Name = "Button066";
		System.Windows.Forms.Button button206 = this._Button066;
		size = new System.Drawing.Size(150, 19);
		button206.Size = size;
		this._Button066.TabIndex = 282;
		this._Button066.Text = "Elemento 42";
		this._Button066.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button066.UseVisualStyleBackColor = true;
		this._Button066.Visible = false;
		this._Button043.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button043.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button207 = this._Button043;
		location = new System.Drawing.Point(132, 0);
		button207.Location = location;
		this._Button043.Name = "Button043";
		System.Windows.Forms.Button button208 = this._Button043;
		size = new System.Drawing.Size(150, 19);
		button208.Size = size;
		this._Button043.TabIndex = 29;
		this._Button043.Text = "Elemento 43";
		this._Button043.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button043.UseVisualStyleBackColor = true;
		this._Button043.Visible = false;
		this._Button067.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button067.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button209 = this._Button067;
		location = new System.Drawing.Point(132, 0);
		button209.Location = location;
		this._Button067.Name = "Button067";
		System.Windows.Forms.Button button210 = this._Button067;
		size = new System.Drawing.Size(150, 19);
		button210.Size = size;
		this._Button067.TabIndex = 281;
		this._Button067.Text = "Elemento 41";
		this._Button067.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button067.UseVisualStyleBackColor = true;
		this._Button067.Visible = false;
		this._Button042.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button042.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button211 = this._Button042;
		location = new System.Drawing.Point(132, 0);
		button211.Location = location;
		this._Button042.Name = "Button042";
		System.Windows.Forms.Button button212 = this._Button042;
		size = new System.Drawing.Size(150, 19);
		button212.Size = size;
		this._Button042.TabIndex = 28;
		this._Button042.Text = "Elemento 42";
		this._Button042.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button042.UseVisualStyleBackColor = true;
		this._Button042.Visible = false;
		this._Button068.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button068.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button213 = this._Button068;
		location = new System.Drawing.Point(132, 0);
		button213.Location = location;
		this._Button068.Name = "Button068";
		System.Windows.Forms.Button button214 = this._Button068;
		size = new System.Drawing.Size(150, 19);
		button214.Size = size;
		this._Button068.TabIndex = 280;
		this._Button068.Text = "Elemento 40";
		this._Button068.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button068.UseVisualStyleBackColor = true;
		this._Button068.Visible = false;
		this._Button041.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button041.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button215 = this._Button041;
		location = new System.Drawing.Point(132, 0);
		button215.Location = location;
		this._Button041.Name = "Button041";
		System.Windows.Forms.Button button216 = this._Button041;
		size = new System.Drawing.Size(150, 19);
		button216.Size = size;
		this._Button041.TabIndex = 27;
		this._Button041.Text = "Elemento 41";
		this._Button041.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button041.UseVisualStyleBackColor = true;
		this._Button041.Visible = false;
		this._Button069.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button069.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button217 = this._Button069;
		location = new System.Drawing.Point(132, 0);
		button217.Location = location;
		this._Button069.Name = "Button069";
		System.Windows.Forms.Button button218 = this._Button069;
		size = new System.Drawing.Size(150, 19);
		button218.Size = size;
		this._Button069.TabIndex = 279;
		this._Button069.Text = "Elemento 49";
		this._Button069.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button069.UseVisualStyleBackColor = true;
		this._Button069.Visible = false;
		this._Button040.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button040.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button219 = this._Button040;
		location = new System.Drawing.Point(132, 0);
		button219.Location = location;
		this._Button040.Name = "Button040";
		System.Windows.Forms.Button button220 = this._Button040;
		size = new System.Drawing.Size(150, 19);
		button220.Size = size;
		this._Button040.TabIndex = 26;
		this._Button040.Text = "Elemento 40";
		this._Button040.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button040.UseVisualStyleBackColor = true;
		this._Button040.Visible = false;
		this._Button070.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button070.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button221 = this._Button070;
		location = new System.Drawing.Point(132, 0);
		button221.Location = location;
		this._Button070.Name = "Button070";
		System.Windows.Forms.Button button222 = this._Button070;
		size = new System.Drawing.Size(150, 19);
		button222.Size = size;
		this._Button070.TabIndex = 278;
		this._Button070.Text = "Elemento 48";
		this._Button070.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button070.UseVisualStyleBackColor = true;
		this._Button070.Visible = false;
		this._Button049.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button049.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button223 = this._Button049;
		location = new System.Drawing.Point(132, 0);
		button223.Location = location;
		this._Button049.Name = "Button049";
		System.Windows.Forms.Button button224 = this._Button049;
		size = new System.Drawing.Size(150, 19);
		button224.Size = size;
		this._Button049.TabIndex = 25;
		this._Button049.Text = "Elemento 49";
		this._Button049.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button049.UseVisualStyleBackColor = true;
		this._Button049.Visible = false;
		this._Button071.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button071.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button225 = this._Button071;
		location = new System.Drawing.Point(132, 0);
		button225.Location = location;
		this._Button071.Name = "Button071";
		System.Windows.Forms.Button button226 = this._Button071;
		size = new System.Drawing.Size(150, 19);
		button226.Size = size;
		this._Button071.TabIndex = 277;
		this._Button071.Text = "Elemento 47";
		this._Button071.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button071.UseVisualStyleBackColor = true;
		this._Button071.Visible = false;
		this._Button048.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button048.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button227 = this._Button048;
		location = new System.Drawing.Point(132, 0);
		button227.Location = location;
		this._Button048.Name = "Button048";
		System.Windows.Forms.Button button228 = this._Button048;
		size = new System.Drawing.Size(150, 19);
		button228.Size = size;
		this._Button048.TabIndex = 24;
		this._Button048.Text = "Elemento 48";
		this._Button048.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button048.UseVisualStyleBackColor = true;
		this._Button048.Visible = false;
		this._Button072.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button072.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button229 = this._Button072;
		location = new System.Drawing.Point(132, 0);
		button229.Location = location;
		this._Button072.Name = "Button072";
		System.Windows.Forms.Button button230 = this._Button072;
		size = new System.Drawing.Size(150, 19);
		button230.Size = size;
		this._Button072.TabIndex = 276;
		this._Button072.Text = "Elemento 46";
		this._Button072.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button072.UseVisualStyleBackColor = true;
		this._Button072.Visible = false;
		this._Button047.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button047.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button231 = this._Button047;
		location = new System.Drawing.Point(132, 0);
		button231.Location = location;
		this._Button047.Name = "Button047";
		System.Windows.Forms.Button button232 = this._Button047;
		size = new System.Drawing.Size(150, 19);
		button232.Size = size;
		this._Button047.TabIndex = 23;
		this._Button047.Text = "Elemento 47";
		this._Button047.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button047.UseVisualStyleBackColor = true;
		this._Button047.Visible = false;
		this._Button073.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button073.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button233 = this._Button073;
		location = new System.Drawing.Point(132, 0);
		button233.Location = location;
		this._Button073.Name = "Button073";
		System.Windows.Forms.Button button234 = this._Button073;
		size = new System.Drawing.Size(150, 19);
		button234.Size = size;
		this._Button073.TabIndex = 275;
		this._Button073.Text = "Elemento 45";
		this._Button073.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button073.UseVisualStyleBackColor = true;
		this._Button073.Visible = false;
		this._Button046.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button046.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button235 = this._Button046;
		location = new System.Drawing.Point(132, 0);
		button235.Location = location;
		this._Button046.Name = "Button046";
		System.Windows.Forms.Button button236 = this._Button046;
		size = new System.Drawing.Size(150, 19);
		button236.Size = size;
		this._Button046.TabIndex = 22;
		this._Button046.Text = "Elemento 46";
		this._Button046.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button046.UseVisualStyleBackColor = true;
		this._Button046.Visible = false;
		this._Button074.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button074.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button237 = this._Button074;
		location = new System.Drawing.Point(132, 0);
		button237.Location = location;
		this._Button074.Name = "Button074";
		System.Windows.Forms.Button button238 = this._Button074;
		size = new System.Drawing.Size(150, 19);
		button238.Size = size;
		this._Button074.TabIndex = 274;
		this._Button074.Text = "Elemento 44";
		this._Button074.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button074.UseVisualStyleBackColor = true;
		this._Button074.Visible = false;
		this._Button045.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button045.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button239 = this._Button045;
		location = new System.Drawing.Point(132, 0);
		button239.Location = location;
		this._Button045.Name = "Button045";
		System.Windows.Forms.Button button240 = this._Button045;
		size = new System.Drawing.Size(150, 19);
		button240.Size = size;
		this._Button045.TabIndex = 21;
		this._Button045.Text = "Elemento 45";
		this._Button045.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button045.UseVisualStyleBackColor = true;
		this._Button045.Visible = false;
		this._Button075.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button075.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button241 = this._Button075;
		location = new System.Drawing.Point(132, 0);
		button241.Location = location;
		this._Button075.Name = "Button075";
		System.Windows.Forms.Button button242 = this._Button075;
		size = new System.Drawing.Size(150, 19);
		button242.Size = size;
		this._Button075.TabIndex = 273;
		this._Button075.Text = "Elemento 39";
		this._Button075.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button075.UseVisualStyleBackColor = true;
		this._Button075.Visible = false;
		this._Button044.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button044.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button243 = this._Button044;
		location = new System.Drawing.Point(132, 0);
		button243.Location = location;
		this._Button044.Name = "Button044";
		System.Windows.Forms.Button button244 = this._Button044;
		size = new System.Drawing.Size(150, 19);
		button244.Size = size;
		this._Button044.TabIndex = 20;
		this._Button044.Text = "Elemento 44";
		this._Button044.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button044.UseVisualStyleBackColor = true;
		this._Button044.Visible = false;
		this._Button076.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button076.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button245 = this._Button076;
		location = new System.Drawing.Point(132, 0);
		button245.Location = location;
		this._Button076.Name = "Button076";
		System.Windows.Forms.Button button246 = this._Button076;
		size = new System.Drawing.Size(150, 19);
		button246.Size = size;
		this._Button076.TabIndex = 272;
		this._Button076.Text = "Elemento 38";
		this._Button076.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button076.UseVisualStyleBackColor = true;
		this._Button076.Visible = false;
		this._Button039.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button039.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button247 = this._Button039;
		location = new System.Drawing.Point(132, 0);
		button247.Location = location;
		this._Button039.Name = "Button039";
		System.Windows.Forms.Button button248 = this._Button039;
		size = new System.Drawing.Size(150, 19);
		button248.Size = size;
		this._Button039.TabIndex = 19;
		this._Button039.Text = "Elemento 39";
		this._Button039.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button039.UseVisualStyleBackColor = true;
		this._Button039.Visible = false;
		this._Button077.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button077.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button249 = this._Button077;
		location = new System.Drawing.Point(132, 0);
		button249.Location = location;
		this._Button077.Name = "Button077";
		System.Windows.Forms.Button button250 = this._Button077;
		size = new System.Drawing.Size(150, 19);
		button250.Size = size;
		this._Button077.TabIndex = 271;
		this._Button077.Text = "Elemento 37";
		this._Button077.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button077.UseVisualStyleBackColor = true;
		this._Button077.Visible = false;
		this._Button038.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button038.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button251 = this._Button038;
		location = new System.Drawing.Point(132, 0);
		button251.Location = location;
		this._Button038.Name = "Button038";
		System.Windows.Forms.Button button252 = this._Button038;
		size = new System.Drawing.Size(150, 19);
		button252.Size = size;
		this._Button038.TabIndex = 18;
		this._Button038.Text = "Elemento 38";
		this._Button038.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button038.UseVisualStyleBackColor = true;
		this._Button038.Visible = false;
		this._Button078.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button078.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button253 = this._Button078;
		location = new System.Drawing.Point(132, 0);
		button253.Location = location;
		this._Button078.Name = "Button078";
		System.Windows.Forms.Button button254 = this._Button078;
		size = new System.Drawing.Size(150, 19);
		button254.Size = size;
		this._Button078.TabIndex = 270;
		this._Button078.Text = "Elemento 13";
		this._Button078.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button078.UseVisualStyleBackColor = true;
		this._Button078.Visible = false;
		this._Button037.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button037.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button255 = this._Button037;
		location = new System.Drawing.Point(132, 0);
		button255.Location = location;
		this._Button037.Name = "Button037";
		System.Windows.Forms.Button button256 = this._Button037;
		size = new System.Drawing.Size(150, 19);
		button256.Size = size;
		this._Button037.TabIndex = 17;
		this._Button037.Text = "Elemento 37";
		this._Button037.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button037.UseVisualStyleBackColor = true;
		this._Button037.Visible = false;
		this._Button079.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button079.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button257 = this._Button079;
		location = new System.Drawing.Point(132, 0);
		button257.Location = location;
		this._Button079.Name = "Button079";
		System.Windows.Forms.Button button258 = this._Button079;
		size = new System.Drawing.Size(150, 19);
		button258.Size = size;
		this._Button079.TabIndex = 269;
		this._Button079.Text = "Elemento 12";
		this._Button079.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button079.UseVisualStyleBackColor = true;
		this._Button079.Visible = false;
		this._Button013.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button013.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button259 = this._Button013;
		location = new System.Drawing.Point(132, 0);
		button259.Location = location;
		this._Button013.Name = "Button013";
		System.Windows.Forms.Button button260 = this._Button013;
		size = new System.Drawing.Size(150, 19);
		button260.Size = size;
		this._Button013.TabIndex = 16;
		this._Button013.Text = "Elemento 13";
		this._Button013.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button013.UseVisualStyleBackColor = true;
		this._Button013.Visible = false;
		this._Button080.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button080.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button261 = this._Button080;
		location = new System.Drawing.Point(132, 0);
		button261.Location = location;
		this._Button080.Name = "Button080";
		System.Windows.Forms.Button button262 = this._Button080;
		size = new System.Drawing.Size(150, 19);
		button262.Size = size;
		this._Button080.TabIndex = 268;
		this._Button080.Text = "Elemento 11";
		this._Button080.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button080.UseVisualStyleBackColor = true;
		this._Button080.Visible = false;
		this._Button012.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button012.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button263 = this._Button012;
		location = new System.Drawing.Point(132, 0);
		button263.Location = location;
		this._Button012.Name = "Button012";
		System.Windows.Forms.Button button264 = this._Button012;
		size = new System.Drawing.Size(150, 19);
		button264.Size = size;
		this._Button012.TabIndex = 15;
		this._Button012.Text = "Elemento 12";
		this._Button012.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button012.UseVisualStyleBackColor = true;
		this._Button012.Visible = false;
		this._Button081.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button081.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button265 = this._Button081;
		location = new System.Drawing.Point(132, 0);
		button265.Location = location;
		this._Button081.Name = "Button081";
		System.Windows.Forms.Button button266 = this._Button081;
		size = new System.Drawing.Size(150, 19);
		button266.Size = size;
		this._Button081.TabIndex = 267;
		this._Button081.Text = "Elemento 10";
		this._Button081.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button081.UseVisualStyleBackColor = true;
		this._Button081.Visible = false;
		this._Button011.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button011.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button267 = this._Button011;
		location = new System.Drawing.Point(132, 0);
		button267.Location = location;
		this._Button011.Name = "Button011";
		System.Windows.Forms.Button button268 = this._Button011;
		size = new System.Drawing.Size(150, 19);
		button268.Size = size;
		this._Button011.TabIndex = 14;
		this._Button011.Text = "Elemento 11";
		this._Button011.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button011.UseVisualStyleBackColor = true;
		this._Button011.Visible = false;
		this._Button082.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button082.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button269 = this._Button082;
		location = new System.Drawing.Point(132, 0);
		button269.Location = location;
		this._Button082.Name = "Button082";
		System.Windows.Forms.Button button270 = this._Button082;
		size = new System.Drawing.Size(150, 19);
		button270.Size = size;
		this._Button082.TabIndex = 266;
		this._Button082.Text = "Elemento 9";
		this._Button082.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button082.UseVisualStyleBackColor = true;
		this._Button082.Visible = false;
		this._Button010.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button010.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button271 = this._Button010;
		location = new System.Drawing.Point(132, 0);
		button271.Location = location;
		this._Button010.Name = "Button010";
		System.Windows.Forms.Button button272 = this._Button010;
		size = new System.Drawing.Size(150, 19);
		button272.Size = size;
		this._Button010.TabIndex = 13;
		this._Button010.Text = "Elemento 10";
		this._Button010.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button010.UseVisualStyleBackColor = true;
		this._Button010.Visible = false;
		this._Button083.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button083.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button273 = this._Button083;
		location = new System.Drawing.Point(132, 0);
		button273.Location = location;
		this._Button083.Name = "Button083";
		System.Windows.Forms.Button button274 = this._Button083;
		size = new System.Drawing.Size(150, 19);
		button274.Size = size;
		this._Button083.TabIndex = 265;
		this._Button083.Text = "Elemento 8";
		this._Button083.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button083.UseVisualStyleBackColor = true;
		this._Button083.Visible = false;
		this._Button009.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button009.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button275 = this._Button009;
		location = new System.Drawing.Point(132, 0);
		button275.Location = location;
		this._Button009.Name = "Button009";
		System.Windows.Forms.Button button276 = this._Button009;
		size = new System.Drawing.Size(150, 19);
		button276.Size = size;
		this._Button009.TabIndex = 12;
		this._Button009.Text = "Elemento 9";
		this._Button009.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button009.UseVisualStyleBackColor = true;
		this._Button009.Visible = false;
		this._Button084.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button084.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button277 = this._Button084;
		location = new System.Drawing.Point(132, 0);
		button277.Location = location;
		this._Button084.Name = "Button084";
		System.Windows.Forms.Button button278 = this._Button084;
		size = new System.Drawing.Size(150, 19);
		button278.Size = size;
		this._Button084.TabIndex = 264;
		this._Button084.Text = "Elemento 7";
		this._Button084.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button084.UseVisualStyleBackColor = true;
		this._Button084.Visible = false;
		this._Button008.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button008.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button279 = this._Button008;
		location = new System.Drawing.Point(132, 0);
		button279.Location = location;
		this._Button008.Name = "Button008";
		System.Windows.Forms.Button button280 = this._Button008;
		size = new System.Drawing.Size(150, 19);
		button280.Size = size;
		this._Button008.TabIndex = 11;
		this._Button008.Text = "Elemento 8";
		this._Button008.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button008.UseVisualStyleBackColor = true;
		this._Button008.Visible = false;
		this._Button085.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button085.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button281 = this._Button085;
		location = new System.Drawing.Point(132, 0);
		button281.Location = location;
		this._Button085.Name = "Button085";
		System.Windows.Forms.Button button282 = this._Button085;
		size = new System.Drawing.Size(150, 19);
		button282.Size = size;
		this._Button085.TabIndex = 263;
		this._Button085.Text = "Elemento 6";
		this._Button085.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button085.UseVisualStyleBackColor = true;
		this._Button085.Visible = false;
		this._Button007.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button007.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button283 = this._Button007;
		location = new System.Drawing.Point(132, 0);
		button283.Location = location;
		this._Button007.Name = "Button007";
		System.Windows.Forms.Button button284 = this._Button007;
		size = new System.Drawing.Size(150, 19);
		button284.Size = size;
		this._Button007.TabIndex = 10;
		this._Button007.Text = "Elemento 7";
		this._Button007.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button007.UseVisualStyleBackColor = true;
		this._Button007.Visible = false;
		this._Button086.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button086.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button285 = this._Button086;
		location = new System.Drawing.Point(132, 0);
		button285.Location = location;
		this._Button086.Name = "Button086";
		System.Windows.Forms.Button button286 = this._Button086;
		size = new System.Drawing.Size(150, 19);
		button286.Size = size;
		this._Button086.TabIndex = 262;
		this._Button086.Text = "Elemento 5";
		this._Button086.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button086.UseVisualStyleBackColor = true;
		this._Button086.Visible = false;
		this._Button006.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button006.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button287 = this._Button006;
		location = new System.Drawing.Point(132, 0);
		button287.Location = location;
		this._Button006.Name = "Button006";
		System.Windows.Forms.Button button288 = this._Button006;
		size = new System.Drawing.Size(150, 19);
		button288.Size = size;
		this._Button006.TabIndex = 9;
		this._Button006.Text = "Elemento 6";
		this._Button006.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button006.UseVisualStyleBackColor = true;
		this._Button006.Visible = false;
		this._Button087.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button087.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button289 = this._Button087;
		location = new System.Drawing.Point(132, 0);
		button289.Location = location;
		this._Button087.Name = "Button087";
		System.Windows.Forms.Button button290 = this._Button087;
		size = new System.Drawing.Size(150, 19);
		button290.Size = size;
		this._Button087.TabIndex = 260;
		this._Button087.Text = "Elemento 3";
		this._Button087.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button087.UseVisualStyleBackColor = true;
		this._Button087.Visible = false;
		this._Button005.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button005.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button291 = this._Button005;
		location = new System.Drawing.Point(132, 0);
		button291.Location = location;
		this._Button005.Name = "Button005";
		System.Windows.Forms.Button button292 = this._Button005;
		size = new System.Drawing.Size(150, 19);
		button292.Size = size;
		this._Button005.TabIndex = 8;
		this._Button005.Text = "Elemento 5";
		this._Button005.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button005.UseVisualStyleBackColor = true;
		this._Button005.Visible = false;
		this._Button088.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button088.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button293 = this._Button088;
		location = new System.Drawing.Point(132, 0);
		button293.Location = location;
		this._Button088.Name = "Button088";
		System.Windows.Forms.Button button294 = this._Button088;
		size = new System.Drawing.Size(150, 19);
		button294.Size = size;
		this._Button088.TabIndex = 261;
		this._Button088.Text = "Elemento 4";
		this._Button088.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button088.UseVisualStyleBackColor = true;
		this._Button088.Visible = false;
		this._Button003.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button003.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button295 = this._Button003;
		location = new System.Drawing.Point(132, 0);
		button295.Location = location;
		this._Button003.Name = "Button003";
		System.Windows.Forms.Button button296 = this._Button003;
		size = new System.Drawing.Size(150, 19);
		button296.Size = size;
		this._Button003.TabIndex = 7;
		this._Button003.Text = "Elemento 3";
		this._Button003.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button003.UseVisualStyleBackColor = true;
		this._Button003.Visible = false;
		this._Button004.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button004.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button297 = this._Button004;
		location = new System.Drawing.Point(132, 0);
		button297.Location = location;
		this._Button004.Name = "Button004";
		System.Windows.Forms.Button button298 = this._Button004;
		size = new System.Drawing.Size(150, 19);
		button298.Size = size;
		this._Button004.TabIndex = 7;
		this._Button004.Text = "Elemento 4";
		this._Button004.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button004.UseVisualStyleBackColor = true;
		this._Button004.Visible = false;
		this._Button001.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button001.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button001.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button299 = this._Button001;
		location = new System.Drawing.Point(2, -1);
		button299.Location = location;
		this._Button001.Name = "Button001";
		System.Windows.Forms.Button button300 = this._Button001;
		size = new System.Drawing.Size(150, 19);
		button300.Size = size;
		this._Button001.TabIndex = 5;
		this._Button001.Text = "Elemento 1";
		this._Button001.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button001.UseVisualStyleBackColor = true;
		this._Button001.Visible = false;
		this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(21, 36);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(177, 20);
		label2.Size = size;
		this.Label2.TabIndex = 294;
		this.Label2.Visible = false;
		this._CHHab.AutoSize = true;
		this._CHHab.BackColor = System.Drawing.Color.Transparent;
		this._CHHab.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHHab.Checked = true;
		this._CHHab.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHHab = this._CHHab;
		location = new System.Drawing.Point(822, 19);
		cHHab.Location = location;
		this._CHHab.Name = "CHHab";
		System.Windows.Forms.CheckBox cHHab2 = this._CHHab;
		size = new System.Drawing.Size(102, 17);
		cHHab2.Size = size;
		this._CHHab.TabIndex = 299;
		this._CHHab.Text = "solo habilitados";
		this._CHHab.UseVisualStyleBackColor = false;
		this.LSeccion.AutoSize = true;
		this.LSeccion.BackColor = System.Drawing.Color.Transparent;
		this.LSeccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LSeccion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lSeccion = this.LSeccion;
		location = new System.Drawing.Point(21, 512);
		lSeccion.Location = location;
		this.LSeccion.Name = "LSeccion";
		System.Windows.Forms.Label lSeccion2 = this.LSeccion;
		size = new System.Drawing.Size(49, 17);
		lSeccion2.Size = size;
		this.LSeccion.TabIndex = 300;
		this.LSeccion.Text = "Sección";
		this.LSeccion.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(827, 519);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(80, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 303;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(741, 519);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(80, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 302;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(948, 552);
		this.ClientSize = size;
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.LSeccion);
		this.Controls.Add(this._CHHab);
		this.Controls.Add(this.LCodigo);
		this.Controls.Add(this.LRegistros);
		this.Controls.Add(this._Panel1);
		this.Controls.Add(this.Label2);
		this.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_OrdenImpresion";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Orden de Impresión";
		this._Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OrdenImpresion_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		posicionx = new int[151];
		posiciony = new int[151];
		codigo = new string[151];
		nombre = new string[151];
		LeerExamenes(LCodigo.Text);
	}

	private void FormatoPantalla_FormClosed(object sender, FormClosedEventArgs e)
	{
		Dispose();
	}

	private void FormatoPantalla_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 27)
		{
			Hide();
		}
	}

	private void LeerExamenes(string seccion)
	{
		checked
		{
			try
			{
				OcultarElementos();
				string text = "";
				if (CHHab.Checked)
				{
					text = " AND habilitado= 1";
				}
				int num = 1;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE seccion= '" + LCodigo.Text + "'" + text + " ORDER BY prioridad", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							codigo[num] = oleDbDataReader["codigo"].ToString();
							nombre[num] = oleDbDataReader["nombre"].ToString();
							int num2 = num;
							int num3 = ((num2 > 25) ? ((num2 <= 50) ? 1 : ((num2 > 75) ? ((num2 > 100) ? ((num2 > 125) ? ((num2 <= 150) ? 5 : 0) : 4) : 3) : 2)) : 0);
							int num4 = num - num3 * 25;
							posicionx[num] = num3 + 1;
							posiciony[num] = num4;
							MostrarElemento(num, (byte)posicionx[num], (byte)posiciony[num], nombre[num]);
							num++;
						}
					}
				}
				numero = num - 1;
				LRegistros.Text = LSeccion.Text + "= " + numero;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void OcultarElementos()
	{
		Button001.Visible = false;
		Button002.Visible = false;
		Button003.Visible = false;
		Button004.Visible = false;
		Button005.Visible = false;
		Button006.Visible = false;
		Button007.Visible = false;
		Button008.Visible = false;
		Button009.Visible = false;
		Button010.Visible = false;
		Button011.Visible = false;
		Button012.Visible = false;
		Button013.Visible = false;
		Button014.Visible = false;
		Button015.Visible = false;
		Button016.Visible = false;
		Button017.Visible = false;
		Button018.Visible = false;
		Button019.Visible = false;
		Button020.Visible = false;
		Button021.Visible = false;
		Button022.Visible = false;
		Button023.Visible = false;
		Button024.Visible = false;
		Button025.Visible = false;
		Button026.Visible = false;
		Button027.Visible = false;
		Button028.Visible = false;
		Button029.Visible = false;
		Button030.Visible = false;
		Button031.Visible = false;
		Button032.Visible = false;
		Button033.Visible = false;
		Button034.Visible = false;
		Button035.Visible = false;
		Button036.Visible = false;
		Button037.Visible = false;
		Button038.Visible = false;
		Button039.Visible = false;
		Button040.Visible = false;
		Button041.Visible = false;
		Button042.Visible = false;
		Button043.Visible = false;
		Button044.Visible = false;
		Button045.Visible = false;
		Button046.Visible = false;
		Button047.Visible = false;
		Button048.Visible = false;
		Button049.Visible = false;
		Button050.Visible = false;
		Button051.Visible = false;
		Button052.Visible = false;
		Button053.Visible = false;
		Button054.Visible = false;
		Button055.Visible = false;
		Button056.Visible = false;
		Button057.Visible = false;
		Button058.Visible = false;
		Button059.Visible = false;
		Button060.Visible = false;
		Button061.Visible = false;
		Button062.Visible = false;
		Button063.Visible = false;
		Button064.Visible = false;
		Button065.Visible = false;
		Button066.Visible = false;
		Button067.Visible = false;
		Button068.Visible = false;
		Button069.Visible = false;
		Button070.Visible = false;
		Button071.Visible = false;
		Button072.Visible = false;
		Button073.Visible = false;
		Button074.Visible = false;
		Button075.Visible = false;
		Button076.Visible = false;
		Button077.Visible = false;
		Button078.Visible = false;
		Button079.Visible = false;
		Button080.Visible = false;
		Button081.Visible = false;
		Button082.Visible = false;
		Button083.Visible = false;
		Button084.Visible = false;
		Button085.Visible = false;
		Button086.Visible = false;
		Button087.Visible = false;
		Button088.Visible = false;
		Button089.Visible = false;
		Button090.Visible = false;
		Button091.Visible = false;
		Button092.Visible = false;
		Button093.Visible = false;
		Button094.Visible = false;
		Button095.Visible = false;
		Button096.Visible = false;
		Button097.Visible = false;
		Button098.Visible = false;
		Button099.Visible = false;
		Button100.Visible = false;
		Button101.Visible = false;
		Button102.Visible = false;
		Button103.Visible = false;
		Button104.Visible = false;
		Button105.Visible = false;
		Button106.Visible = false;
		Button107.Visible = false;
		Button108.Visible = false;
		Button109.Visible = false;
		Button110.Visible = false;
		Button111.Visible = false;
		Button112.Visible = false;
		Button113.Visible = false;
		Button114.Visible = false;
		Button115.Visible = false;
		Button116.Visible = false;
		Button117.Visible = false;
		Button118.Visible = false;
		Button119.Visible = false;
		Button120.Visible = false;
		Button121.Visible = false;
		Button122.Visible = false;
		Button123.Visible = false;
		Button124.Visible = false;
		Button125.Visible = false;
		Button126.Visible = false;
		Button127.Visible = false;
		Button128.Visible = false;
		Button129.Visible = false;
		Button130.Visible = false;
		Button131.Visible = false;
		Button131.Visible = false;
		Button132.Visible = false;
		Button134.Visible = false;
		Button135.Visible = false;
		Button136.Visible = false;
		Button137.Visible = false;
		Button138.Visible = false;
		Button139.Visible = false;
		Button140.Visible = false;
		Button141.Visible = false;
		Button142.Visible = false;
		Button143.Visible = false;
		Button144.Visible = false;
		Button145.Visible = false;
		Button146.Visible = false;
		Button147.Visible = false;
		Button148.Visible = false;
		Button149.Visible = false;
		Button150.Visible = false;
	}

	public void OcultarElemento(int item)
	{
		switch (item)
		{
		case 1:
			Button001.Visible = false;
			break;
		case 2:
			Button002.Visible = false;
			break;
		case 3:
			Button003.Visible = false;
			break;
		case 4:
			Button004.Visible = false;
			break;
		case 5:
			Button005.Visible = false;
			break;
		case 6:
			Button006.Visible = false;
			break;
		case 7:
			Button007.Visible = false;
			break;
		case 8:
			Button008.Visible = false;
			break;
		case 9:
			Button009.Visible = false;
			break;
		case 10:
			Button010.Visible = false;
			break;
		case 11:
			Button011.Visible = false;
			break;
		case 12:
			Button012.Visible = false;
			break;
		case 13:
			Button013.Visible = false;
			break;
		case 14:
			Button014.Visible = false;
			break;
		case 15:
			Button015.Visible = false;
			break;
		case 16:
			Button016.Visible = false;
			break;
		case 17:
			Button017.Visible = false;
			break;
		case 18:
			Button018.Visible = false;
			break;
		case 19:
			Button019.Visible = false;
			break;
		case 20:
			Button020.Visible = false;
			break;
		case 21:
			Button021.Visible = false;
			break;
		case 22:
			Button022.Visible = false;
			break;
		case 23:
			Button023.Visible = false;
			break;
		case 24:
			Button024.Visible = false;
			break;
		case 25:
			Button025.Visible = false;
			break;
		case 26:
			Button026.Visible = false;
			break;
		case 27:
			Button027.Visible = false;
			break;
		case 28:
			Button028.Visible = false;
			break;
		case 29:
			Button029.Visible = false;
			break;
		case 30:
			Button030.Visible = false;
			break;
		case 31:
			Button031.Visible = false;
			break;
		case 32:
			Button032.Visible = false;
			break;
		case 33:
			Button033.Visible = false;
			break;
		case 34:
			Button034.Visible = false;
			break;
		case 35:
			Button035.Visible = false;
			break;
		case 36:
			Button036.Visible = false;
			break;
		case 37:
			Button037.Visible = false;
			break;
		case 38:
			Button038.Visible = false;
			break;
		case 39:
			Button039.Visible = false;
			break;
		case 40:
			Button040.Visible = false;
			break;
		case 41:
			Button041.Visible = false;
			break;
		case 42:
			Button042.Visible = false;
			break;
		case 43:
			Button043.Visible = false;
			break;
		case 44:
			Button044.Visible = false;
			break;
		case 45:
			Button045.Visible = false;
			break;
		case 46:
			Button046.Visible = false;
			break;
		case 47:
			Button047.Visible = false;
			break;
		case 48:
			Button048.Visible = false;
			break;
		case 49:
			Button049.Visible = false;
			break;
		case 50:
			Button050.Visible = false;
			break;
		case 51:
			Button051.Visible = false;
			break;
		case 52:
			Button052.Visible = false;
			break;
		case 53:
			Button053.Visible = false;
			break;
		case 54:
			Button054.Visible = false;
			break;
		case 55:
			Button055.Visible = false;
			break;
		case 56:
			Button056.Visible = false;
			break;
		case 57:
			Button057.Visible = false;
			break;
		case 58:
			Button058.Visible = false;
			break;
		case 59:
			Button059.Visible = false;
			break;
		case 60:
			Button060.Visible = false;
			break;
		case 61:
			Button061.Visible = false;
			break;
		case 62:
			Button062.Visible = false;
			break;
		case 63:
			Button063.Visible = false;
			break;
		case 64:
			Button064.Visible = false;
			break;
		case 65:
			Button065.Visible = false;
			break;
		case 66:
			Button066.Visible = false;
			break;
		case 67:
			Button067.Visible = false;
			break;
		case 68:
			Button068.Visible = false;
			break;
		case 69:
			Button069.Visible = false;
			break;
		case 70:
			Button070.Visible = false;
			break;
		case 71:
			Button071.Visible = false;
			break;
		case 72:
			Button072.Visible = false;
			break;
		case 73:
			Button073.Visible = false;
			break;
		case 74:
			Button074.Visible = false;
			break;
		case 75:
			Button075.Visible = false;
			break;
		case 76:
			Button076.Visible = false;
			break;
		case 77:
			Button077.Visible = false;
			break;
		case 78:
			Button078.Visible = false;
			break;
		case 79:
			Button079.Visible = false;
			break;
		case 80:
			Button080.Visible = false;
			break;
		case 81:
			Button081.Visible = false;
			break;
		case 82:
			Button082.Visible = false;
			break;
		case 83:
			Button083.Visible = false;
			break;
		case 84:
			Button084.Visible = false;
			break;
		case 85:
			Button085.Visible = false;
			break;
		case 86:
			Button086.Visible = false;
			break;
		case 87:
			Button087.Visible = false;
			break;
		case 88:
			Button088.Visible = false;
			break;
		case 89:
			Button089.Visible = false;
			break;
		case 90:
			Button090.Visible = false;
			break;
		case 91:
			Button091.Visible = false;
			break;
		case 92:
			Button092.Visible = false;
			break;
		case 93:
			Button093.Visible = false;
			break;
		case 94:
			Button094.Visible = false;
			break;
		case 95:
			Button095.Visible = false;
			break;
		case 96:
			Button096.Visible = false;
			break;
		case 97:
			Button097.Visible = false;
			break;
		case 98:
			Button098.Visible = false;
			break;
		case 99:
			Button099.Visible = false;
			break;
		case 100:
			Button100.Visible = false;
			break;
		case 101:
			Button101.Visible = false;
			break;
		case 102:
			Button102.Visible = false;
			break;
		case 103:
			Button103.Visible = false;
			break;
		case 104:
			Button104.Visible = false;
			break;
		case 105:
			Button105.Visible = false;
			break;
		case 106:
			Button106.Visible = false;
			break;
		case 107:
			Button107.Visible = false;
			break;
		case 108:
			Button108.Visible = false;
			break;
		case 109:
			Button109.Visible = false;
			break;
		case 110:
			Button110.Visible = false;
			break;
		case 111:
			Button111.Visible = false;
			break;
		case 112:
			Button112.Visible = false;
			break;
		case 113:
			Button113.Visible = false;
			break;
		case 114:
			Button114.Visible = false;
			break;
		case 115:
			Button115.Visible = false;
			break;
		case 116:
			Button116.Visible = false;
			break;
		case 117:
			Button117.Visible = false;
			break;
		case 118:
			Button118.Visible = false;
			break;
		case 119:
			Button119.Visible = false;
			break;
		case 120:
			Button120.Visible = false;
			break;
		case 121:
			Button121.Visible = false;
			break;
		case 122:
			Button122.Visible = false;
			break;
		case 123:
			Button123.Visible = false;
			break;
		case 124:
			Button124.Visible = false;
			break;
		case 125:
			Button125.Visible = false;
			break;
		case 126:
			Button126.Visible = false;
			break;
		case 127:
			Button127.Visible = false;
			break;
		case 128:
			Button128.Visible = false;
			break;
		case 129:
			Button129.Visible = false;
			break;
		case 130:
			Button130.Visible = false;
			break;
		case 131:
			Button131.Visible = false;
			break;
		case 132:
			Button131.Visible = false;
			break;
		case 133:
			Button132.Visible = false;
			break;
		case 134:
			Button134.Visible = false;
			break;
		case 135:
			Button135.Visible = false;
			break;
		case 136:
			Button136.Visible = false;
			break;
		case 137:
			Button137.Visible = false;
			break;
		case 138:
			Button138.Visible = false;
			break;
		case 139:
			Button139.Visible = false;
			break;
		case 140:
			Button140.Visible = false;
			break;
		case 141:
			Button141.Visible = false;
			break;
		case 142:
			Button142.Visible = false;
			break;
		case 143:
			Button143.Visible = false;
			break;
		case 144:
			Button144.Visible = false;
			break;
		case 145:
			Button145.Visible = false;
			break;
		case 146:
			Button146.Visible = false;
			break;
		case 147:
			Button147.Visible = false;
			break;
		case 148:
			Button148.Visible = false;
			break;
		case 149:
			Button149.Visible = false;
			break;
		case 150:
			Button150.Visible = false;
			break;
		}
	}

	private void MostrarElemento(int item, byte corX, byte corY, string nombre)
	{
		checked
		{
			int num = (corX - 1) * 150;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			switch (item)
			{
			case 1:
			{
				Button001.Visible = true;
				Button button150 = Button001;
				Point location = new Point(num, num2);
				button150.Location = location;
				Button001.Text = nombre;
				Button001.BackColor = backColor;
				break;
			}
			case 2:
			{
				Button002.Visible = true;
				Button button149 = Button002;
				Point location = new Point(num, num2);
				button149.Location = location;
				Button002.Text = nombre;
				Button002.BackColor = backColor;
				break;
			}
			case 3:
			{
				Button003.Visible = true;
				Button button148 = Button003;
				Point location = new Point(num, num2);
				button148.Location = location;
				Button003.Text = nombre;
				Button003.BackColor = backColor;
				break;
			}
			case 4:
			{
				Button004.Visible = true;
				Button button147 = Button004;
				Point location = new Point(num, num2);
				button147.Location = location;
				Button004.Text = nombre;
				Button004.BackColor = backColor;
				break;
			}
			case 5:
			{
				Button005.Visible = true;
				Button button146 = Button005;
				Point location = new Point(num, num2);
				button146.Location = location;
				Button005.Text = nombre;
				Button005.BackColor = backColor;
				break;
			}
			case 6:
			{
				Button006.Visible = true;
				Button button145 = Button006;
				Point location = new Point(num, num2);
				button145.Location = location;
				Button006.Text = nombre;
				Button006.BackColor = backColor;
				break;
			}
			case 7:
			{
				Button007.Visible = true;
				Button button144 = Button007;
				Point location = new Point(num, num2);
				button144.Location = location;
				Button007.Text = nombre;
				Button007.BackColor = backColor;
				break;
			}
			case 8:
			{
				Button008.Visible = true;
				Button button143 = Button008;
				Point location = new Point(num, num2);
				button143.Location = location;
				Button008.Text = nombre;
				Button008.BackColor = backColor;
				break;
			}
			case 9:
			{
				Button009.Visible = true;
				Button button142 = Button009;
				Point location = new Point(num, num2);
				button142.Location = location;
				Button009.Text = nombre;
				Button009.BackColor = backColor;
				break;
			}
			case 10:
			{
				Button010.Visible = true;
				Button button141 = Button010;
				Point location = new Point(num, num2);
				button141.Location = location;
				Button010.Text = nombre;
				Button010.BackColor = backColor;
				break;
			}
			case 11:
			{
				Button011.Visible = true;
				Button button140 = Button011;
				Point location = new Point(num, num2);
				button140.Location = location;
				Button011.Text = nombre;
				Button011.BackColor = backColor;
				break;
			}
			case 12:
			{
				Button012.Visible = true;
				Button button139 = Button012;
				Point location = new Point(num, num2);
				button139.Location = location;
				Button012.Text = nombre;
				Button012.BackColor = backColor;
				break;
			}
			case 13:
			{
				Button013.Visible = true;
				Button button138 = Button013;
				Point location = new Point(num, num2);
				button138.Location = location;
				Button013.Text = nombre;
				Button013.BackColor = backColor;
				break;
			}
			case 14:
			{
				Button014.Visible = true;
				Button button137 = Button014;
				Point location = new Point(num, num2);
				button137.Location = location;
				Button014.Text = nombre;
				Button014.BackColor = backColor;
				break;
			}
			case 15:
			{
				Button015.Visible = true;
				Button button136 = Button015;
				Point location = new Point(num, num2);
				button136.Location = location;
				Button015.Text = nombre;
				Button015.BackColor = backColor;
				break;
			}
			case 16:
			{
				Button016.Visible = true;
				Button button135 = Button016;
				Point location = new Point(num, num2);
				button135.Location = location;
				Button016.Text = nombre;
				Button016.BackColor = backColor;
				break;
			}
			case 17:
			{
				Button017.Visible = true;
				Button button134 = Button017;
				Point location = new Point(num, num2);
				button134.Location = location;
				Button017.Text = nombre;
				Button017.BackColor = backColor;
				break;
			}
			case 18:
			{
				Button018.Visible = true;
				Button button133 = Button018;
				Point location = new Point(num, num2);
				button133.Location = location;
				Button018.Text = nombre;
				Button018.BackColor = backColor;
				break;
			}
			case 19:
			{
				Button019.Visible = true;
				Button button132 = Button019;
				Point location = new Point(num, num2);
				button132.Location = location;
				Button019.Text = nombre;
				Button019.BackColor = backColor;
				break;
			}
			case 20:
			{
				Button020.Visible = true;
				Button button131 = Button020;
				Point location = new Point(num, num2);
				button131.Location = location;
				Button020.Text = nombre;
				Button020.BackColor = backColor;
				break;
			}
			case 21:
			{
				Button021.Visible = true;
				Button button130 = Button021;
				Point location = new Point(num, num2);
				button130.Location = location;
				Button021.Text = nombre;
				Button021.BackColor = backColor;
				break;
			}
			case 22:
			{
				Button022.Visible = true;
				Button button129 = Button022;
				Point location = new Point(num, num2);
				button129.Location = location;
				Button022.Text = nombre;
				Button022.BackColor = backColor;
				break;
			}
			case 23:
			{
				Button023.Visible = true;
				Button button128 = Button023;
				Point location = new Point(num, num2);
				button128.Location = location;
				Button023.Text = nombre;
				Button023.BackColor = backColor;
				break;
			}
			case 24:
			{
				Button024.Visible = true;
				Button button127 = Button024;
				Point location = new Point(num, num2);
				button127.Location = location;
				Button024.Text = nombre;
				Button024.BackColor = backColor;
				break;
			}
			case 25:
			{
				Button025.Visible = true;
				Button button126 = Button025;
				Point location = new Point(num, num2);
				button126.Location = location;
				Button025.Text = nombre;
				Button025.BackColor = backColor;
				break;
			}
			case 26:
			{
				Button026.Visible = true;
				Button button125 = Button026;
				Point location = new Point(num, num2);
				button125.Location = location;
				Button026.Text = nombre;
				Button026.BackColor = backColor;
				break;
			}
			case 27:
			{
				Button027.Visible = true;
				Button button124 = Button027;
				Point location = new Point(num, num2);
				button124.Location = location;
				Button027.Text = nombre;
				Button027.BackColor = backColor;
				break;
			}
			case 28:
			{
				Button028.Visible = true;
				Button button123 = Button028;
				Point location = new Point(num, num2);
				button123.Location = location;
				Button028.Text = nombre;
				Button028.BackColor = backColor;
				break;
			}
			case 29:
			{
				Button029.Visible = true;
				Button button122 = Button029;
				Point location = new Point(num, num2);
				button122.Location = location;
				Button029.Text = nombre;
				Button029.BackColor = backColor;
				break;
			}
			case 30:
			{
				Button030.Visible = true;
				Button button121 = Button030;
				Point location = new Point(num, num2);
				button121.Location = location;
				Button030.Text = nombre;
				Button030.BackColor = backColor;
				break;
			}
			case 31:
			{
				Button031.Visible = true;
				Button button120 = Button031;
				Point location = new Point(num, num2);
				button120.Location = location;
				Button031.Text = nombre;
				Button031.BackColor = backColor;
				break;
			}
			case 32:
			{
				Button032.Visible = true;
				Button button119 = Button032;
				Point location = new Point(num, num2);
				button119.Location = location;
				Button032.Text = nombre;
				Button032.BackColor = backColor;
				break;
			}
			case 33:
			{
				Button033.Visible = true;
				Button button118 = Button033;
				Point location = new Point(num, num2);
				button118.Location = location;
				Button033.Text = nombre;
				Button033.BackColor = backColor;
				break;
			}
			case 34:
			{
				Button034.Visible = true;
				Button button117 = Button034;
				Point location = new Point(num, num2);
				button117.Location = location;
				Button034.Text = nombre;
				Button034.BackColor = backColor;
				break;
			}
			case 35:
			{
				Button035.Visible = true;
				Button button116 = Button035;
				Point location = new Point(num, num2);
				button116.Location = location;
				Button035.Text = nombre;
				Button035.BackColor = backColor;
				break;
			}
			case 36:
			{
				Button036.Visible = true;
				Button button115 = Button036;
				Point location = new Point(num, num2);
				button115.Location = location;
				Button036.Text = nombre;
				Button036.BackColor = backColor;
				break;
			}
			case 37:
			{
				Button037.Visible = true;
				Button button114 = Button037;
				Point location = new Point(num, num2);
				button114.Location = location;
				Button037.Text = nombre;
				Button037.BackColor = backColor;
				break;
			}
			case 38:
			{
				Button038.Visible = true;
				Button button113 = Button038;
				Point location = new Point(num, num2);
				button113.Location = location;
				Button038.Text = nombre;
				Button038.BackColor = backColor;
				break;
			}
			case 39:
			{
				Button039.Visible = true;
				Button button112 = Button039;
				Point location = new Point(num, num2);
				button112.Location = location;
				Button039.Text = nombre;
				Button039.BackColor = backColor;
				break;
			}
			case 40:
			{
				Button040.Visible = true;
				Button button111 = Button040;
				Point location = new Point(num, num2);
				button111.Location = location;
				Button040.Text = nombre;
				Button040.BackColor = backColor;
				break;
			}
			case 41:
			{
				Button041.Visible = true;
				Button button110 = Button041;
				Point location = new Point(num, num2);
				button110.Location = location;
				Button041.Text = nombre;
				Button041.BackColor = backColor;
				break;
			}
			case 42:
			{
				Button042.Visible = true;
				Button button109 = Button042;
				Point location = new Point(num, num2);
				button109.Location = location;
				Button042.Text = nombre;
				Button042.BackColor = backColor;
				break;
			}
			case 43:
			{
				Button043.Visible = true;
				Button button108 = Button043;
				Point location = new Point(num, num2);
				button108.Location = location;
				Button043.Text = nombre;
				Button043.BackColor = backColor;
				break;
			}
			case 44:
			{
				Button044.Visible = true;
				Button button107 = Button044;
				Point location = new Point(num, num2);
				button107.Location = location;
				Button044.Text = nombre;
				Button044.BackColor = backColor;
				break;
			}
			case 45:
			{
				Button045.Visible = true;
				Button button106 = Button045;
				Point location = new Point(num, num2);
				button106.Location = location;
				Button045.Text = nombre;
				Button045.BackColor = backColor;
				break;
			}
			case 46:
			{
				Button046.Visible = true;
				Button button105 = Button046;
				Point location = new Point(num, num2);
				button105.Location = location;
				Button046.Text = nombre;
				Button046.BackColor = backColor;
				break;
			}
			case 47:
			{
				Button047.Visible = true;
				Button button104 = Button047;
				Point location = new Point(num, num2);
				button104.Location = location;
				Button047.Text = nombre;
				Button047.BackColor = backColor;
				break;
			}
			case 48:
			{
				Button048.Visible = true;
				Button button103 = Button048;
				Point location = new Point(num, num2);
				button103.Location = location;
				Button048.Text = nombre;
				Button048.BackColor = backColor;
				break;
			}
			case 49:
			{
				Button049.Visible = true;
				Button button102 = Button049;
				Point location = new Point(num, num2);
				button102.Location = location;
				Button049.Text = nombre;
				Button049.BackColor = backColor;
				break;
			}
			case 50:
			{
				Button050.Visible = true;
				Button button101 = Button050;
				Point location = new Point(num, num2);
				button101.Location = location;
				Button050.Text = nombre;
				Button050.BackColor = backColor;
				break;
			}
			case 51:
			{
				Button051.Visible = true;
				Button button100 = Button051;
				Point location = new Point(num, num2);
				button100.Location = location;
				Button051.Text = nombre;
				Button051.BackColor = backColor;
				break;
			}
			case 52:
			{
				Button052.Visible = true;
				Button button99 = Button052;
				Point location = new Point(num, num2);
				button99.Location = location;
				Button052.Text = nombre;
				Button052.BackColor = backColor;
				break;
			}
			case 53:
			{
				Button053.Visible = true;
				Button button98 = Button053;
				Point location = new Point(num, num2);
				button98.Location = location;
				Button053.Text = nombre;
				Button053.BackColor = backColor;
				break;
			}
			case 54:
			{
				Button054.Visible = true;
				Button button97 = Button054;
				Point location = new Point(num, num2);
				button97.Location = location;
				Button054.Text = nombre;
				Button054.BackColor = backColor;
				break;
			}
			case 55:
			{
				Button055.Visible = true;
				Button button96 = Button055;
				Point location = new Point(num, num2);
				button96.Location = location;
				Button055.Text = nombre;
				Button055.BackColor = backColor;
				break;
			}
			case 56:
			{
				Button056.Visible = true;
				Button button95 = Button056;
				Point location = new Point(num, num2);
				button95.Location = location;
				Button056.Text = nombre;
				Button056.BackColor = backColor;
				break;
			}
			case 57:
			{
				Button057.Visible = true;
				Button button94 = Button057;
				Point location = new Point(num, num2);
				button94.Location = location;
				Button057.Text = nombre;
				Button057.BackColor = backColor;
				break;
			}
			case 58:
			{
				Button058.Visible = true;
				Button button93 = Button058;
				Point location = new Point(num, num2);
				button93.Location = location;
				Button058.Text = nombre;
				Button058.BackColor = backColor;
				break;
			}
			case 59:
			{
				Button059.Visible = true;
				Button button92 = Button059;
				Point location = new Point(num, num2);
				button92.Location = location;
				Button059.Text = nombre;
				Button059.BackColor = backColor;
				break;
			}
			case 60:
			{
				Button060.Visible = true;
				Button button91 = Button060;
				Point location = new Point(num, num2);
				button91.Location = location;
				Button060.Text = nombre;
				Button060.BackColor = backColor;
				break;
			}
			case 61:
			{
				Button061.Visible = true;
				Button button90 = Button061;
				Point location = new Point(num, num2);
				button90.Location = location;
				Button061.Text = nombre;
				Button061.BackColor = backColor;
				break;
			}
			case 62:
			{
				Button062.Visible = true;
				Button button89 = Button062;
				Point location = new Point(num, num2);
				button89.Location = location;
				Button062.Text = nombre;
				Button062.BackColor = backColor;
				break;
			}
			case 63:
			{
				Button063.Visible = true;
				Button button88 = Button063;
				Point location = new Point(num, num2);
				button88.Location = location;
				Button063.Text = nombre;
				Button063.BackColor = backColor;
				break;
			}
			case 64:
			{
				Button064.Visible = true;
				Button button87 = Button064;
				Point location = new Point(num, num2);
				button87.Location = location;
				Button064.Text = nombre;
				Button064.BackColor = backColor;
				break;
			}
			case 65:
			{
				Button065.Visible = true;
				Button button86 = Button065;
				Point location = new Point(num, num2);
				button86.Location = location;
				Button065.Text = nombre;
				Button065.BackColor = backColor;
				break;
			}
			case 66:
			{
				Button066.Visible = true;
				Button button85 = Button066;
				Point location = new Point(num, num2);
				button85.Location = location;
				Button066.Text = nombre;
				Button066.BackColor = backColor;
				break;
			}
			case 67:
			{
				Button067.Visible = true;
				Button button84 = Button067;
				Point location = new Point(num, num2);
				button84.Location = location;
				Button067.Text = nombre;
				Button067.BackColor = backColor;
				break;
			}
			case 68:
			{
				Button068.Visible = true;
				Button button83 = Button068;
				Point location = new Point(num, num2);
				button83.Location = location;
				Button068.Text = nombre;
				Button068.BackColor = backColor;
				break;
			}
			case 69:
			{
				Button069.Visible = true;
				Button button82 = Button069;
				Point location = new Point(num, num2);
				button82.Location = location;
				Button069.Text = nombre;
				Button069.BackColor = backColor;
				break;
			}
			case 70:
			{
				Button070.Visible = true;
				Button button81 = Button070;
				Point location = new Point(num, num2);
				button81.Location = location;
				Button070.Text = nombre;
				Button070.BackColor = backColor;
				break;
			}
			case 71:
			{
				Button071.Visible = true;
				Button button80 = Button071;
				Point location = new Point(num, num2);
				button80.Location = location;
				Button071.Text = nombre;
				Button071.BackColor = backColor;
				break;
			}
			case 72:
			{
				Button072.Visible = true;
				Button button79 = Button072;
				Point location = new Point(num, num2);
				button79.Location = location;
				Button072.Text = nombre;
				Button072.BackColor = backColor;
				break;
			}
			case 73:
			{
				Button073.Visible = true;
				Button button78 = Button073;
				Point location = new Point(num, num2);
				button78.Location = location;
				Button073.Text = nombre;
				Button073.BackColor = backColor;
				break;
			}
			case 74:
			{
				Button074.Visible = true;
				Button button77 = Button074;
				Point location = new Point(num, num2);
				button77.Location = location;
				Button074.Text = nombre;
				Button074.BackColor = backColor;
				break;
			}
			case 75:
			{
				Button075.Visible = true;
				Button button76 = Button075;
				Point location = new Point(num, num2);
				button76.Location = location;
				Button075.Text = nombre;
				Button075.BackColor = backColor;
				break;
			}
			case 76:
			{
				Button076.Visible = true;
				Button button75 = Button076;
				Point location = new Point(num, num2);
				button75.Location = location;
				Button076.Text = nombre;
				Button076.BackColor = backColor;
				break;
			}
			case 77:
			{
				Button077.Visible = true;
				Button button74 = Button077;
				Point location = new Point(num, num2);
				button74.Location = location;
				Button077.Text = nombre;
				Button077.BackColor = backColor;
				break;
			}
			case 78:
			{
				Button078.Visible = true;
				Button button73 = Button078;
				Point location = new Point(num, num2);
				button73.Location = location;
				Button078.Text = nombre;
				Button078.BackColor = backColor;
				break;
			}
			case 79:
			{
				Button079.Visible = true;
				Button button72 = Button079;
				Point location = new Point(num, num2);
				button72.Location = location;
				Button079.Text = nombre;
				Button079.BackColor = backColor;
				break;
			}
			case 80:
			{
				Button080.Visible = true;
				Button button71 = Button080;
				Point location = new Point(num, num2);
				button71.Location = location;
				Button080.Text = nombre;
				Button080.BackColor = backColor;
				break;
			}
			case 81:
			{
				Button081.Visible = true;
				Button button70 = Button081;
				Point location = new Point(num, num2);
				button70.Location = location;
				Button081.Text = nombre;
				Button081.BackColor = backColor;
				break;
			}
			case 82:
			{
				Button082.Visible = true;
				Button button69 = Button082;
				Point location = new Point(num, num2);
				button69.Location = location;
				Button082.Text = nombre;
				Button082.BackColor = backColor;
				break;
			}
			case 83:
			{
				Button083.Visible = true;
				Button button68 = Button083;
				Point location = new Point(num, num2);
				button68.Location = location;
				Button083.Text = nombre;
				Button083.BackColor = backColor;
				break;
			}
			case 84:
			{
				Button084.Visible = true;
				Button button67 = Button084;
				Point location = new Point(num, num2);
				button67.Location = location;
				Button084.Text = nombre;
				Button084.BackColor = backColor;
				break;
			}
			case 85:
			{
				Button085.Visible = true;
				Button button66 = Button085;
				Point location = new Point(num, num2);
				button66.Location = location;
				Button085.Text = nombre;
				Button085.BackColor = backColor;
				break;
			}
			case 86:
			{
				Button086.Visible = true;
				Button button65 = Button086;
				Point location = new Point(num, num2);
				button65.Location = location;
				Button086.Text = nombre;
				Button086.BackColor = backColor;
				break;
			}
			case 87:
			{
				Button087.Visible = true;
				Button button64 = Button087;
				Point location = new Point(num, num2);
				button64.Location = location;
				Button087.Text = nombre;
				Button087.BackColor = backColor;
				break;
			}
			case 88:
			{
				Button088.Visible = true;
				Button button63 = Button088;
				Point location = new Point(num, num2);
				button63.Location = location;
				Button088.Text = nombre;
				Button088.BackColor = backColor;
				break;
			}
			case 89:
			{
				Button089.Visible = true;
				Button button62 = Button089;
				Point location = new Point(num, num2);
				button62.Location = location;
				Button089.Text = nombre;
				Button089.BackColor = backColor;
				break;
			}
			case 90:
			{
				Button090.Visible = true;
				Button button61 = Button090;
				Point location = new Point(num, num2);
				button61.Location = location;
				Button090.Text = nombre;
				Button090.BackColor = backColor;
				break;
			}
			case 91:
			{
				Button091.Visible = true;
				Button button60 = Button091;
				Point location = new Point(num, num2);
				button60.Location = location;
				Button091.Text = nombre;
				Button091.BackColor = backColor;
				break;
			}
			case 92:
			{
				Button092.Visible = true;
				Button button59 = Button092;
				Point location = new Point(num, num2);
				button59.Location = location;
				Button092.Text = nombre;
				Button092.BackColor = backColor;
				break;
			}
			case 93:
			{
				Button093.Visible = true;
				Button button58 = Button093;
				Point location = new Point(num, num2);
				button58.Location = location;
				Button093.Text = nombre;
				Button093.BackColor = backColor;
				break;
			}
			case 94:
			{
				Button094.Visible = true;
				Button button57 = Button094;
				Point location = new Point(num, num2);
				button57.Location = location;
				Button094.Text = nombre;
				Button094.BackColor = backColor;
				break;
			}
			case 95:
			{
				Button095.Visible = true;
				Button button56 = Button095;
				Point location = new Point(num, num2);
				button56.Location = location;
				Button095.Text = nombre;
				Button095.BackColor = backColor;
				break;
			}
			case 96:
			{
				Button096.Visible = true;
				Button button55 = Button096;
				Point location = new Point(num, num2);
				button55.Location = location;
				Button096.Text = nombre;
				Button096.BackColor = backColor;
				break;
			}
			case 97:
			{
				Button097.Visible = true;
				Button button54 = Button097;
				Point location = new Point(num, num2);
				button54.Location = location;
				Button097.Text = nombre;
				Button097.BackColor = backColor;
				break;
			}
			case 98:
			{
				Button098.Visible = true;
				Button button53 = Button098;
				Point location = new Point(num, num2);
				button53.Location = location;
				Button098.Text = nombre;
				Button098.BackColor = backColor;
				break;
			}
			case 99:
			{
				Button099.Visible = true;
				Button button52 = Button099;
				Point location = new Point(num, num2);
				button52.Location = location;
				Button099.Text = nombre;
				Button099.BackColor = backColor;
				break;
			}
			case 100:
			{
				Button100.Visible = true;
				Button button51 = Button100;
				Point location = new Point(num, num2);
				button51.Location = location;
				Button100.Text = nombre;
				Button100.BackColor = backColor;
				break;
			}
			case 101:
			{
				Button101.Visible = true;
				Button button50 = Button101;
				Point location = new Point(num, num2);
				button50.Location = location;
				Button101.Text = nombre;
				Button101.BackColor = backColor;
				break;
			}
			case 102:
			{
				Button102.Visible = true;
				Button button49 = Button102;
				Point location = new Point(num, num2);
				button49.Location = location;
				Button102.Text = nombre;
				Button102.BackColor = backColor;
				break;
			}
			case 103:
			{
				Button103.Visible = true;
				Button button48 = Button103;
				Point location = new Point(num, num2);
				button48.Location = location;
				Button103.Text = nombre;
				Button103.BackColor = backColor;
				break;
			}
			case 104:
			{
				Button104.Visible = true;
				Button button47 = Button104;
				Point location = new Point(num, num2);
				button47.Location = location;
				Button104.Text = nombre;
				Button104.BackColor = backColor;
				break;
			}
			case 105:
			{
				Button105.Visible = true;
				Button button46 = Button105;
				Point location = new Point(num, num2);
				button46.Location = location;
				Button105.Text = nombre;
				Button105.BackColor = backColor;
				break;
			}
			case 106:
			{
				Button106.Visible = true;
				Button button45 = Button106;
				Point location = new Point(num, num2);
				button45.Location = location;
				Button106.Text = nombre;
				Button106.BackColor = backColor;
				break;
			}
			case 107:
			{
				Button107.Visible = true;
				Button button44 = Button107;
				Point location = new Point(num, num2);
				button44.Location = location;
				Button107.Text = nombre;
				Button107.BackColor = backColor;
				break;
			}
			case 108:
			{
				Button108.Visible = true;
				Button button43 = Button108;
				Point location = new Point(num, num2);
				button43.Location = location;
				Button108.Text = nombre;
				Button108.BackColor = backColor;
				break;
			}
			case 109:
			{
				Button109.Visible = true;
				Button button42 = Button109;
				Point location = new Point(num, num2);
				button42.Location = location;
				Button109.Text = nombre;
				Button109.BackColor = backColor;
				break;
			}
			case 110:
			{
				Button110.Visible = true;
				Button button41 = Button110;
				Point location = new Point(num, num2);
				button41.Location = location;
				Button110.Text = nombre;
				Button110.BackColor = backColor;
				break;
			}
			case 111:
			{
				Button111.Visible = true;
				Button button40 = Button111;
				Point location = new Point(num, num2);
				button40.Location = location;
				Button111.Text = nombre;
				Button111.BackColor = backColor;
				break;
			}
			case 112:
			{
				Button112.Visible = true;
				Button button39 = Button112;
				Point location = new Point(num, num2);
				button39.Location = location;
				Button112.Text = nombre;
				Button112.BackColor = backColor;
				break;
			}
			case 113:
			{
				Button113.Visible = true;
				Button button38 = Button113;
				Point location = new Point(num, num2);
				button38.Location = location;
				Button113.Text = nombre;
				Button113.BackColor = backColor;
				break;
			}
			case 114:
			{
				Button114.Visible = true;
				Button button37 = Button114;
				Point location = new Point(num, num2);
				button37.Location = location;
				Button114.Text = nombre;
				Button114.BackColor = backColor;
				break;
			}
			case 115:
			{
				Button115.Visible = true;
				Button button36 = Button115;
				Point location = new Point(num, num2);
				button36.Location = location;
				Button115.Text = nombre;
				Button115.BackColor = backColor;
				break;
			}
			case 116:
			{
				Button116.Visible = true;
				Button button35 = Button116;
				Point location = new Point(num, num2);
				button35.Location = location;
				Button116.Text = nombre;
				Button116.BackColor = backColor;
				break;
			}
			case 117:
			{
				Button117.Visible = true;
				Button button34 = Button117;
				Point location = new Point(num, num2);
				button34.Location = location;
				Button117.Text = nombre;
				Button117.BackColor = backColor;
				break;
			}
			case 118:
			{
				Button118.Visible = true;
				Button button33 = Button118;
				Point location = new Point(num, num2);
				button33.Location = location;
				Button118.Text = nombre;
				Button118.BackColor = backColor;
				break;
			}
			case 119:
			{
				Button119.Visible = true;
				Button button32 = Button119;
				Point location = new Point(num, num2);
				button32.Location = location;
				Button119.Text = nombre;
				Button119.BackColor = backColor;
				break;
			}
			case 120:
			{
				Button120.Visible = true;
				Button button31 = Button120;
				Point location = new Point(num, num2);
				button31.Location = location;
				Button120.Text = nombre;
				Button120.BackColor = backColor;
				break;
			}
			case 121:
			{
				Button121.Visible = true;
				Button button30 = Button121;
				Point location = new Point(num, num2);
				button30.Location = location;
				Button121.Text = nombre;
				Button121.BackColor = backColor;
				break;
			}
			case 122:
			{
				Button122.Visible = true;
				Button button29 = Button122;
				Point location = new Point(num, num2);
				button29.Location = location;
				Button122.Text = nombre;
				Button122.BackColor = backColor;
				break;
			}
			case 123:
			{
				Button123.Visible = true;
				Button button28 = Button123;
				Point location = new Point(num, num2);
				button28.Location = location;
				Button123.Text = nombre;
				Button123.BackColor = backColor;
				break;
			}
			case 124:
			{
				Button124.Visible = true;
				Button button27 = Button124;
				Point location = new Point(num, num2);
				button27.Location = location;
				Button124.Text = nombre;
				Button124.BackColor = backColor;
				break;
			}
			case 125:
			{
				Button125.Visible = true;
				Button button26 = Button125;
				Point location = new Point(num, num2);
				button26.Location = location;
				Button125.Text = nombre;
				Button125.BackColor = backColor;
				break;
			}
			case 126:
			{
				Button126.Visible = true;
				Button button25 = Button126;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button126.Text = nombre;
				Button126.BackColor = backColor;
				break;
			}
			case 127:
			{
				Button127.Visible = true;
				Button button24 = Button127;
				Point location = new Point(num, num2);
				button24.Location = location;
				Button127.Text = nombre;
				Button127.BackColor = backColor;
				break;
			}
			case 128:
			{
				Button128.Visible = true;
				Button button23 = Button128;
				Point location = new Point(num, num2);
				button23.Location = location;
				Button128.Text = nombre;
				Button128.BackColor = backColor;
				break;
			}
			case 129:
			{
				Button129.Visible = true;
				Button button22 = Button129;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button129.Text = nombre;
				Button129.BackColor = backColor;
				break;
			}
			case 130:
			{
				Button130.Visible = true;
				Button button21 = Button130;
				Point location = new Point(num, num2);
				button21.Location = location;
				Button130.Text = nombre;
				Button130.BackColor = backColor;
				break;
			}
			case 131:
			{
				Button131.Visible = true;
				Button button20 = Button131;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button131.Text = nombre;
				Button131.BackColor = backColor;
				break;
			}
			case 132:
			{
				Button131.Visible = true;
				Button button19 = Button131;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button131.Text = nombre;
				Button131.BackColor = backColor;
				break;
			}
			case 133:
			{
				Button132.Visible = true;
				Button button18 = Button132;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button132.Text = nombre;
				Button132.BackColor = backColor;
				break;
			}
			case 134:
			{
				Button134.Visible = true;
				Button button17 = Button134;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button134.Text = nombre;
				Button134.BackColor = backColor;
				break;
			}
			case 135:
			{
				Button135.Visible = true;
				Button button16 = Button135;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button135.Text = nombre;
				Button135.BackColor = backColor;
				break;
			}
			case 136:
			{
				Button136.Visible = true;
				Button button15 = Button136;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button136.Text = nombre;
				Button136.BackColor = backColor;
				break;
			}
			case 137:
			{
				Button137.Visible = true;
				Button button14 = Button137;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button137.Text = nombre;
				Button137.BackColor = backColor;
				break;
			}
			case 138:
			{
				Button138.Visible = true;
				Button button13 = Button138;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button138.Text = nombre;
				Button138.BackColor = backColor;
				break;
			}
			case 139:
			{
				Button139.Visible = true;
				Button button12 = Button139;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button139.Text = nombre;
				Button139.BackColor = backColor;
				break;
			}
			case 140:
			{
				Button140.Visible = true;
				Button button11 = Button140;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button140.Text = nombre;
				Button140.BackColor = backColor;
				break;
			}
			case 141:
			{
				Button141.Visible = true;
				Button button10 = Button141;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button141.Text = nombre;
				Button141.BackColor = backColor;
				break;
			}
			case 142:
			{
				Button142.Visible = true;
				Button button9 = Button142;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button142.Text = nombre;
				Button142.BackColor = backColor;
				break;
			}
			case 143:
			{
				Button143.Visible = true;
				Button button8 = Button143;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button143.Text = nombre;
				Button143.BackColor = backColor;
				break;
			}
			case 144:
			{
				Button144.Visible = true;
				Button button7 = Button144;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button144.Text = nombre;
				Button144.BackColor = backColor;
				break;
			}
			case 145:
			{
				Button145.Visible = true;
				Button button6 = Button145;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button145.Text = nombre;
				Button145.BackColor = backColor;
				break;
			}
			case 146:
			{
				Button146.Visible = true;
				Button button5 = Button146;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button146.Text = nombre;
				Button146.BackColor = backColor;
				break;
			}
			case 147:
			{
				Button147.Visible = true;
				Button button4 = Button147;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button147.Text = nombre;
				Button147.BackColor = backColor;
				break;
			}
			case 148:
			{
				Button148.Visible = true;
				Button button3 = Button148;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button148.Text = nombre;
				Button148.BackColor = backColor;
				break;
			}
			case 149:
			{
				Button149.Visible = true;
				Button button2 = Button149;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button149.Text = nombre;
				Button149.BackColor = backColor;
				break;
			}
			case 150:
			{
				Button150.Visible = true;
				Button button = Button150;
				Point location = new Point(num, num2);
				button.Location = location;
				Button150.Text = nombre;
				Button150.BackColor = backColor;
				break;
			}
			}
		}
	}

	private void Panel1_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void Panel1_DragOver(object sender, DragEventArgs e)
	{
		checked
		{
			int num = (int)Math.Round(Conversion.Int((double)(e.Y - 65 - Location.Y) / 19.0));
			int num2 = (int)Math.Round(Conversion.Int((double)(e.X - 35 - Location.X) / 150.0));
			if (num > 24)
			{
				num = 24;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 > 5)
			{
				num2 = 5;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			string str = e.Data.GetData(DataFormats.Text).ToString();
			elemento = Conversions.ToInteger(Strings.Right(str, 3));
			posiciony[elemento] = num + 1;
			posicionx[elemento] = num2 + 1;
			MostrarElemento(elemento, (byte)posicionx[elemento], (byte)posiciony[elemento], nombre[elemento]);
		}
	}

	private void Buttons_MouseDown(object sender, MouseEventArgs e)
	{
		elemento = Conversions.ToInteger(Strings.Right(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString(), 3));
		if (e.Button == MouseButtons.Left)
		{
			object[] array = new object[2];
			array[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "Name", new object[0], null, null, null));
			array[1] = DragDropEffects.Move;
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, false };
			NewLateBinding.LateCall(sender, null, "DoDragDrop", array2, null, null, array3, IgnoreReturn: true);
			if (array3[0])
			{
				NewLateBinding.LateSetComplex(sender, null, "Name", new object[1] { RuntimeHelpers.GetObjectValue(array2[0]) }, null, null, OptimisticSet: true, RValueBase: false);
			}
		}
		if (e.Button == MouseButtons.Right)
		{
			MessageBox.Show(Conversions.ToString(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null)), "...", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		string[] array = new string[151];
		int num = numero;
		int num2 = 1;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int num5 = posiciony[num2] + 25 * posicionx[num2];
				if (Versioned.IsNumeric(LCodigo.Text))
				{
					num5 += Conversions.ToInteger(LCodigo.Text) * 1000;
				}
				array[num2] = "UPDATE examenesdefL SET prioridad= " + Conversions.ToString(num5) + " WHERE codigo= '" + codigo[num2] + "'";
				num2++;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			int num6 = numero;
			int num7 = 1;
			while (true)
			{
				int num8 = num7;
				int num4 = num6;
				if (num8 > num4)
				{
					break;
				}
				OleDbCommand oleDbCommand = new OleDbCommand(array[num7], oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num7++;
			}
			oleDbConnection.Close();
			Hide();
		}
	}

	private void CHHab_CheckedChanged(object sender, EventArgs e)
	{
		LeerExamenes(LCodigo.Text);
	}
}
