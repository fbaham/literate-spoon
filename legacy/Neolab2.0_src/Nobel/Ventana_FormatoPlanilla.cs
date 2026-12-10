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
public class Ventana_FormatoPlanilla : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("txbY")]
	private TextBox _txbY;

	[AccessedThroughProperty("txbX")]
	private TextBox _txbX;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("LCodigo")]
	private Label _LCodigo;

	[AccessedThroughProperty("LExamen")]
	private Label _LExamen;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Button050")]
	private Button _Button050;

	[AccessedThroughProperty("Button036")]
	private Button _Button036;

	[AccessedThroughProperty("Button035")]
	private Button _Button035;

	[AccessedThroughProperty("Button034")]
	private Button _Button034;

	[AccessedThroughProperty("Button033")]
	private Button _Button033;

	[AccessedThroughProperty("Button032")]
	private Button _Button032;

	[AccessedThroughProperty("Button031")]
	private Button _Button031;

	[AccessedThroughProperty("Button030")]
	private Button _Button030;

	[AccessedThroughProperty("Button029")]
	private Button _Button029;

	[AccessedThroughProperty("Button028")]
	private Button _Button028;

	[AccessedThroughProperty("Button027")]
	private Button _Button027;

	[AccessedThroughProperty("Button026")]
	private Button _Button026;

	[AccessedThroughProperty("Button025")]
	private Button _Button025;

	[AccessedThroughProperty("Button024")]
	private Button _Button024;

	[AccessedThroughProperty("Button023")]
	private Button _Button023;

	[AccessedThroughProperty("Button022")]
	private Button _Button022;

	[AccessedThroughProperty("Button021")]
	private Button _Button021;

	[AccessedThroughProperty("Button020")]
	private Button _Button020;

	[AccessedThroughProperty("Button019")]
	private Button _Button019;

	[AccessedThroughProperty("Button018")]
	private Button _Button018;

	[AccessedThroughProperty("Button017")]
	private Button _Button017;

	[AccessedThroughProperty("Button016")]
	private Button _Button016;

	[AccessedThroughProperty("Button015")]
	private Button _Button015;

	[AccessedThroughProperty("Button014")]
	private Button _Button014;

	[AccessedThroughProperty("Button043")]
	private Button _Button043;

	[AccessedThroughProperty("Button042")]
	private Button _Button042;

	[AccessedThroughProperty("Button041")]
	private Button _Button041;

	[AccessedThroughProperty("Button040")]
	private Button _Button040;

	[AccessedThroughProperty("Button049")]
	private Button _Button049;

	[AccessedThroughProperty("Button048")]
	private Button _Button048;

	[AccessedThroughProperty("Button047")]
	private Button _Button047;

	[AccessedThroughProperty("Button046")]
	private Button _Button046;

	[AccessedThroughProperty("Button045")]
	private Button _Button045;

	[AccessedThroughProperty("Button044")]
	private Button _Button044;

	[AccessedThroughProperty("Button039")]
	private Button _Button039;

	[AccessedThroughProperty("Button038")]
	private Button _Button038;

	[AccessedThroughProperty("Button037")]
	private Button _Button037;

	[AccessedThroughProperty("Button013")]
	private Button _Button013;

	[AccessedThroughProperty("Button012")]
	private Button _Button012;

	[AccessedThroughProperty("Button011")]
	private Button _Button011;

	[AccessedThroughProperty("Button010")]
	private Button _Button010;

	[AccessedThroughProperty("Button009")]
	private Button _Button009;

	[AccessedThroughProperty("Button008")]
	private Button _Button008;

	[AccessedThroughProperty("Button007")]
	private Button _Button007;

	[AccessedThroughProperty("Button006")]
	private Button _Button006;

	[AccessedThroughProperty("Button005")]
	private Button _Button005;

	[AccessedThroughProperty("Button003")]
	private Button _Button003;

	[AccessedThroughProperty("Button004")]
	private Button _Button004;

	[AccessedThroughProperty("Button002")]
	private Button _Button002;

	[AccessedThroughProperty("Button001")]
	private Button _Button001;

	[AccessedThroughProperty("LPropiedades")]
	private Label _LPropiedades;

	[AccessedThroughProperty("PEncR")]
	private Panel _PEncR;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("CBUbicacionC")]
	private ComboBox _CBUbicacionC;

	[AccessedThroughProperty("CHVisibleC")]
	private CheckBox _CHVisibleC;

	[AccessedThroughProperty("CBAnchoCV")]
	private ComboBox _CBAnchoCV;

	[AccessedThroughProperty("CBAltoCV")]
	private ComboBox _CBAltoCV;

	[AccessedThroughProperty("Label48")]
	private Label _Label48;

	[AccessedThroughProperty("CBEfectoC")]
	private ComboBox _CBEfectoC;

	[AccessedThroughProperty("Label49")]
	private Label _Label49;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBYR")]
	private TextBox _TBYR;

	[AccessedThroughProperty("CHVisibleR")]
	private CheckBox _CHVisibleR;

	[AccessedThroughProperty("TBParametroR")]
	private TextBox _TBParametroR;

	[AccessedThroughProperty("TBXR")]
	private TextBox _TBXR;

	[AccessedThroughProperty("CBTipoR")]
	private ComboBox _CBTipoR;

	[AccessedThroughProperty("CBTamanoR")]
	private ComboBox _CBTamanoR;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("CBFuenteR")]
	private ComboBox _CBFuenteR;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("PEncL")]
	private Panel _PEncL;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBYL")]
	private TextBox _TBYL;

	[AccessedThroughProperty("CHVisibleL")]
	private CheckBox _CHVisibleL;

	[AccessedThroughProperty("TBContenidoL")]
	private TextBox _TBContenidoL;

	[AccessedThroughProperty("TBXL")]
	private TextBox _TBXL;

	[AccessedThroughProperty("CBTipoL")]
	private ComboBox _CBTipoL;

	[AccessedThroughProperty("CBTamanoL")]
	private ComboBox _CBTamanoL;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("CBFuenteL")]
	private ComboBox _CBFuenteL;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBSiglaR")]
	private TextBox _TBSiglaR;

	[AccessedThroughProperty("CHResC")]
	private CheckBox _CHResC;

	[AccessedThroughProperty("BEfecto")]
	private Button _BEfecto;

	[AccessedThroughProperty("BFuente")]
	private Button _BFuente;

	[AccessedThroughProperty("CHNoVisibles")]
	private CheckBox _CHNoVisibles;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("BIgualar")]
	private Button _BIgualar;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("CBUbicacionL")]
	private ComboBox _CBUbicacionL;

	[AccessedThroughProperty("CBAnchoL")]
	private ComboBox _CBAnchoL;

	[AccessedThroughProperty("CBAltoL")]
	private ComboBox _CBAltoL;

	[AccessedThroughProperty("CBEfectoL")]
	private ComboBox _CBEfectoL;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("TBSiglaL")]
	private TextBox _TBSiglaL;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("Label54")]
	private Label _Label54;

	[AccessedThroughProperty("Label55")]
	private Label _Label55;

	[AccessedThroughProperty("Label56")]
	private Label _Label56;

	[AccessedThroughProperty("Label57")]
	private Label _Label57;

	[AccessedThroughProperty("Label58")]
	private Label _Label58;

	[AccessedThroughProperty("Label59")]
	private Label _Label59;

	[AccessedThroughProperty("BReubicar")]
	private Button _BReubicar;

	[AccessedThroughProperty("CHIniR")]
	private CheckBox _CHIniR;

	[AccessedThroughProperty("CHIniL")]
	private CheckBox _CHIniL;

	[AccessedThroughProperty("CBAnchoCH")]
	private ComboBox _CBAnchoCH;

	[AccessedThroughProperty("Label63")]
	private Label _Label63;

	[AccessedThroughProperty("Label62")]
	private Label _Label62;

	[AccessedThroughProperty("Label61")]
	private Label _Label61;

	[AccessedThroughProperty("Label60")]
	private Label _Label60;

	[AccessedThroughProperty("CBAltoCH")]
	private ComboBox _CBAltoCH;

	private const int pasoXB = 45;

	private const int pasoYB = 19;

	private const int ajusteXB = 30;

	private const int ajusteYB = 115;

	private string servidorlab;

	private int elemento;

	private int numero;

	private string[] tipoelemento;

	private byte[] ingresox;

	private byte[] ingresoy;

	private byte[] zvisible;

	private string[] zparam;

	private string[] zconten;

	private string[] ztipo;

	private string[] zfuente;

	private byte[] ztam;

	private byte[] zefecto;

	private byte[] zpos;

	private byte[] zancho;

	private byte[] zanchoh;

	private byte[] zanchov;

	private byte[] zalto;

	private byte[] zaltoh;

	private byte[] zaltov;

	private byte[] zres;

	private byte[] zini;

	private int[] elementos;

	private Color colorelemento;

	internal virtual TextBox txbY
	{
		[DebuggerNonUserCode]
		get
		{
			return _txbY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txbY = value;
		}
	}

	internal virtual TextBox txbX
	{
		[DebuggerNonUserCode]
		get
		{
			return _txbX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txbX = value;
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

	internal virtual Label LExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExamen = value;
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
				_Panel1.DragEnter -= Panel1_DragEnter;
				_Panel1.DragOver -= Panel1_DragOver;
			}
			_Panel1 = value;
			if (_Panel1 != null)
			{
				_Panel1.DragEnter += Panel1_DragEnter;
				_Panel1.DragOver += Panel1_DragOver;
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

	internal virtual Label LPropiedades
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedades;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedades = value;
		}
	}

	internal virtual Panel PEncR
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEncR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEncR = value;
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

	internal virtual ComboBox CBUbicacionC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBUbicacionC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBUbicacionC != null)
			{
				_CBUbicacionC.SelectedIndexChanged -= CBubicacionC_SelectedIndexChanged;
			}
			_CBUbicacionC = value;
			if (_CBUbicacionC != null)
			{
				_CBUbicacionC.SelectedIndexChanged += CBubicacionC_SelectedIndexChanged;
			}
		}
	}

	internal virtual CheckBox CHVisibleC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleC != null)
			{
				_CHVisibleC.CheckedChanged -= CHVisibleR_CheckedChanged;
			}
			_CHVisibleC = value;
			if (_CHVisibleC != null)
			{
				_CHVisibleC.CheckedChanged += CHVisibleR_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBAnchoCV
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAnchoCV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAnchoCV != null)
			{
				_CBAnchoCV.SelectedIndexChanged -= CBAnchoCV_SelectedIndexChanged;
			}
			_CBAnchoCV = value;
			if (_CBAnchoCV != null)
			{
				_CBAnchoCV.SelectedIndexChanged += CBAnchoCV_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBAltoCV
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAltoCV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAltoCV != null)
			{
				_CBAltoCV.SelectedIndexChanged -= CBAltoCV_SelectedIndexChanged;
			}
			_CBAltoCV = value;
			if (_CBAltoCV != null)
			{
				_CBAltoCV.SelectedIndexChanged += CBAltoCV_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label48 = value;
		}
	}

	internal virtual ComboBox CBEfectoC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEfectoC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEfectoC != null)
			{
				_CBEfectoC.SelectedIndexChanged -= CBEfectoC_SelectedIndexChanged;
			}
			_CBEfectoC = value;
			if (_CBEfectoC != null)
			{
				_CBEfectoC.SelectedIndexChanged += CBEfectoC_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label49 = value;
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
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

	internal virtual TextBox TBYR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYR = value;
		}
	}

	internal virtual CheckBox CHVisibleR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleR != null)
			{
				_CHVisibleR.CheckedChanged -= CHVisibleR_CheckedChanged;
			}
			_CHVisibleR = value;
			if (_CHVisibleR != null)
			{
				_CHVisibleR.CheckedChanged += CHVisibleR_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBParametroR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBParametroR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBParametroR = value;
		}
	}

	internal virtual TextBox TBXR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXR = value;
		}
	}

	internal virtual ComboBox CBTipoR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoR != null)
			{
				_CBTipoR.SelectedIndexChanged -= CBTipoR_SelectedIndexChanged;
			}
			_CBTipoR = value;
			if (_CBTipoR != null)
			{
				_CBTipoR.SelectedIndexChanged += CBTipoR_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBTamanoR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoR != null)
			{
				_CBTamanoR.SelectedIndexChanged -= CBTamanoR_SelectedIndexChanged;
			}
			_CBTamanoR = value;
			if (_CBTamanoR != null)
			{
				_CBTamanoR.SelectedIndexChanged += CBTamanoR_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label45 = value;
		}
	}

	internal virtual Label Label46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label46 = value;
		}
	}

	internal virtual ComboBox CBFuenteR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteR != null)
			{
				_CBFuenteR.SelectedIndexChanged -= CBFuenteR_SelectedIndexChanged;
			}
			_CBFuenteR = value;
			if (_CBFuenteR != null)
			{
				_CBFuenteR.SelectedIndexChanged += CBFuenteR_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label47 = value;
		}
	}

	internal virtual Panel PEncL
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEncL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEncL = value;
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

	internal virtual TextBox TBYL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYL = value;
		}
	}

	internal virtual CheckBox CHVisibleL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleL != null)
			{
				_CHVisibleL.CheckedChanged -= CHVisibleL_CheckedChanged;
			}
			_CHVisibleL = value;
			if (_CHVisibleL != null)
			{
				_CHVisibleL.CheckedChanged += CHVisibleL_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBContenidoL = value;
		}
	}

	internal virtual TextBox TBXL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXL = value;
		}
	}

	internal virtual ComboBox CBTipoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoL != null)
			{
				_CBTipoL.SelectedIndexChanged -= CBTipoL_SelectedIndexChanged;
			}
			_CBTipoL = value;
			if (_CBTipoL != null)
			{
				_CBTipoL.SelectedIndexChanged += CBTipoL_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBTamanoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoL != null)
			{
				_CBTamanoL.SelectedIndexChanged -= CBTamanoL_SelectedIndexChanged;
			}
			_CBTamanoL = value;
			if (_CBTamanoL != null)
			{
				_CBTamanoL.SelectedIndexChanged += CBTamanoL_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label37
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

	internal virtual Label Label38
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

	internal virtual ComboBox CBFuenteL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteL != null)
			{
				_CBFuenteL.SelectedIndexChanged -= CBFuenteL_SelectedIndexChanged;
			}
			_CBFuenteL = value;
			if (_CBFuenteL != null)
			{
				_CBFuenteL.SelectedIndexChanged += CBFuenteL_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label39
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

	internal virtual TextBox TBSiglaR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSiglaR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSiglaR = value;
		}
	}

	internal virtual CheckBox CHResC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHResC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHResC != null)
			{
				_CHResC.CheckedChanged -= CHResC_CheckedChanged;
			}
			_CHResC = value;
			if (_CHResC != null)
			{
				_CHResC.CheckedChanged += CHResC_CheckedChanged;
			}
		}
	}

	internal virtual Button BEfecto
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEfecto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEfecto != null)
			{
				_BEfecto.Click -= BEfecto_Click;
			}
			_BEfecto = value;
			if (_BEfecto != null)
			{
				_BEfecto.Click += BEfecto_Click;
			}
		}
	}

	internal virtual Button BFuente
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFuente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFuente != null)
			{
				_BFuente.Click -= BFuente_Click;
			}
			_BFuente = value;
			if (_BFuente != null)
			{
				_BFuente.Click += BFuente_Click;
			}
		}
	}

	internal virtual CheckBox CHNoVisibles
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisibles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisibles != null)
			{
				_CHNoVisibles.CheckedChanged -= CHNoVisibles_CheckedChanged;
			}
			_CHNoVisibles = value;
			if (_CHNoVisibles != null)
			{
				_CHNoVisibles.CheckedChanged += CHNoVisibles_CheckedChanged;
			}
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

	internal virtual Label Label26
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

	internal virtual Label Label27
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

	internal virtual Label Label28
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

	internal virtual Label Label29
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

	internal virtual Label Label30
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

	internal virtual Label Label31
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

	internal virtual Label Label32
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

	internal virtual Button BIgualar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIgualar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIgualar != null)
			{
				_BIgualar.Click -= BIgualar_Click;
			}
			_BIgualar = value;
			if (_BIgualar != null)
			{
				_BIgualar.Click += BIgualar_Click;
			}
		}
	}

	internal virtual Label Label33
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

	internal virtual Label Label34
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

	internal virtual Label Label35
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

	internal virtual ComboBox CBUbicacionL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBUbicacionL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBUbicacionL = value;
		}
	}

	internal virtual ComboBox CBAnchoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAnchoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAnchoL != null)
			{
				_CBAnchoL.SelectedIndexChanged -= CBAnchoD_SelectedIndexChanged;
			}
			_CBAnchoL = value;
			if (_CBAnchoL != null)
			{
				_CBAnchoL.SelectedIndexChanged += CBAnchoD_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBAltoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAltoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAltoL != null)
			{
				_CBAltoL.SelectedIndexChanged -= CBAltoL_SelectedIndexChanged;
			}
			_CBAltoL = value;
			if (_CBAltoL != null)
			{
				_CBAltoL.SelectedIndexChanged += CBAltoL_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBEfectoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEfectoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEfectoL != null)
			{
				_CBEfectoL.SelectedIndexChanged -= CBEfectoD_SelectedIndexChanged;
			}
			_CBEfectoL = value;
			if (_CBEfectoL != null)
			{
				_CBEfectoL.SelectedIndexChanged += CBEfectoD_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label36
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

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual TextBox TBSiglaL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSiglaL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSiglaL = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
		}
	}

	internal virtual Label Label50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label50 = value;
		}
	}

	internal virtual Label Label51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label51 = value;
		}
	}

	internal virtual Label Label52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label52 = value;
		}
	}

	internal virtual Label Label53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label53 = value;
		}
	}

	internal virtual Label Label54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label54 = value;
		}
	}

	internal virtual Label Label55
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label55 = value;
		}
	}

	internal virtual Label Label56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label56 = value;
		}
	}

	internal virtual Label Label57
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label57 = value;
		}
	}

	internal virtual Label Label58
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label58 = value;
		}
	}

	internal virtual Label Label59
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label59 = value;
		}
	}

	internal virtual Button BReubicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BReubicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BReubicar != null)
			{
				_BReubicar.Click -= BReubicar_Click;
			}
			_BReubicar = value;
			if (_BReubicar != null)
			{
				_BReubicar.Click += BReubicar_Click;
			}
		}
	}

	internal virtual CheckBox CHIniR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHIniR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHIniR != null)
			{
				_CHIniR.CheckedChanged -= CHIniR_CheckedChanged;
			}
			_CHIniR = value;
			if (_CHIniR != null)
			{
				_CHIniR.CheckedChanged += CHIniR_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHIniL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHIniL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHIniL != null)
			{
				_CHIniL.CheckedChanged -= CHIniL_CheckedChanged;
			}
			_CHIniL = value;
			if (_CHIniL != null)
			{
				_CHIniL.CheckedChanged += CHIniL_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBAnchoCH
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAnchoCH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAnchoCH != null)
			{
				_CBAnchoCH.SelectedIndexChanged -= CBAnchoCH_SelectedIndexChanged;
			}
			_CBAnchoCH = value;
			if (_CBAnchoCH != null)
			{
				_CBAnchoCH.SelectedIndexChanged += CBAnchoCH_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label63
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label63;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label63 = value;
		}
	}

	internal virtual Label Label62
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label62 = value;
		}
	}

	internal virtual Label Label61
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label61 = value;
		}
	}

	internal virtual Label Label60
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label60 = value;
		}
	}

	internal virtual ComboBox CBAltoCH
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAltoCH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAltoCH != null)
			{
				_CBAltoCH.SelectedIndexChanged -= CBAltoCH_SelectedIndexChanged;
			}
			_CBAltoCH = value;
			if (_CBAltoCH != null)
			{
				_CBAltoCH.SelectedIndexChanged += CBAltoCH_SelectedIndexChanged;
			}
		}
	}

	public Ventana_FormatoPlanilla()
	{
		Load += FormatoPantalla_Load;
		Activated += Ventana_FormatoPantalla_Activated;
		FormClosed += FormatoPantalla_FormClosed;
		KeyUp += FormatoPantalla_KeyUp;
		__ENCList.Add(new WeakReference(this));
		colorelemento = Color.MintCream;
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
		this.txbY = new System.Windows.Forms.TextBox();
		this.txbX = new System.Windows.Forms.TextBox();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.LCodigo = new System.Windows.Forms.Label();
		this.LExamen = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._Panel1.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Panel1.DragOver += new System.Windows.Forms.DragEventHandler(this.Panel1_DragOver);
		this._Button002 = new System.Windows.Forms.Button();
		this._Button002.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button036 = new System.Windows.Forms.Button();
		this._Button036.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button035 = new System.Windows.Forms.Button();
		this._Button035.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button034 = new System.Windows.Forms.Button();
		this._Button034.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button033 = new System.Windows.Forms.Button();
		this._Button033.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button032 = new System.Windows.Forms.Button();
		this._Button032.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button050 = new System.Windows.Forms.Button();
		this._Button050.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button031 = new System.Windows.Forms.Button();
		this._Button031.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button001 = new System.Windows.Forms.Button();
		this._Button001.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button008 = new System.Windows.Forms.Button();
		this._Button008.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button030 = new System.Windows.Forms.Button();
		this._Button030.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button007 = new System.Windows.Forms.Button();
		this._Button007.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button009 = new System.Windows.Forms.Button();
		this._Button009.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button029 = new System.Windows.Forms.Button();
		this._Button029.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button006 = new System.Windows.Forms.Button();
		this._Button006.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button010 = new System.Windows.Forms.Button();
		this._Button010.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button028 = new System.Windows.Forms.Button();
		this._Button028.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button005 = new System.Windows.Forms.Button();
		this._Button005.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button011 = new System.Windows.Forms.Button();
		this._Button011.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button027 = new System.Windows.Forms.Button();
		this._Button027.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button003 = new System.Windows.Forms.Button();
		this._Button003.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button012 = new System.Windows.Forms.Button();
		this._Button012.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button026 = new System.Windows.Forms.Button();
		this._Button026.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button004 = new System.Windows.Forms.Button();
		this._Button004.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button013 = new System.Windows.Forms.Button();
		this._Button013.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button025 = new System.Windows.Forms.Button();
		this._Button025.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button037 = new System.Windows.Forms.Button();
		this._Button037.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button038 = new System.Windows.Forms.Button();
		this._Button038.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button024 = new System.Windows.Forms.Button();
		this._Button024.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button039 = new System.Windows.Forms.Button();
		this._Button039.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button044 = new System.Windows.Forms.Button();
		this._Button044.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button023 = new System.Windows.Forms.Button();
		this._Button023.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button045 = new System.Windows.Forms.Button();
		this._Button045.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button046 = new System.Windows.Forms.Button();
		this._Button046.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button022 = new System.Windows.Forms.Button();
		this._Button022.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button047 = new System.Windows.Forms.Button();
		this._Button047.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button048 = new System.Windows.Forms.Button();
		this._Button048.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button021 = new System.Windows.Forms.Button();
		this._Button021.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button049 = new System.Windows.Forms.Button();
		this._Button049.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button040 = new System.Windows.Forms.Button();
		this._Button040.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button020 = new System.Windows.Forms.Button();
		this._Button020.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button041 = new System.Windows.Forms.Button();
		this._Button041.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button042 = new System.Windows.Forms.Button();
		this._Button042.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button019 = new System.Windows.Forms.Button();
		this._Button019.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button043 = new System.Windows.Forms.Button();
		this._Button043.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button014 = new System.Windows.Forms.Button();
		this._Button014.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button018 = new System.Windows.Forms.Button();
		this._Button018.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button015 = new System.Windows.Forms.Button();
		this._Button015.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button016 = new System.Windows.Forms.Button();
		this._Button016.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button017 = new System.Windows.Forms.Button();
		this._Button017.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.LPropiedades = new System.Windows.Forms.Label();
		this.PEncR = new System.Windows.Forms.Panel();
		this._CBAltoCH = new System.Windows.Forms.ComboBox();
		this._CBAltoCH.SelectedIndexChanged += new System.EventHandler(this.CBAltoCH_SelectedIndexChanged);
		this._CBAnchoCH = new System.Windows.Forms.ComboBox();
		this._CBAnchoCH.SelectedIndexChanged += new System.EventHandler(this.CBAnchoCH_SelectedIndexChanged);
		this.Label63 = new System.Windows.Forms.Label();
		this.Label62 = new System.Windows.Forms.Label();
		this.Label61 = new System.Windows.Forms.Label();
		this.Label60 = new System.Windows.Forms.Label();
		this._CHIniR = new System.Windows.Forms.CheckBox();
		this._CHIniR.CheckedChanged += new System.EventHandler(this.CHIniR_CheckedChanged);
		this._BEfecto = new System.Windows.Forms.Button();
		this._BEfecto.Click += new System.EventHandler(this.BEfecto_Click);
		this._BFuente = new System.Windows.Forms.Button();
		this._BFuente.Click += new System.EventHandler(this.BFuente_Click);
		this.Label4 = new System.Windows.Forms.Label();
		this.TBSiglaR = new System.Windows.Forms.TextBox();
		this._CHResC = new System.Windows.Forms.CheckBox();
		this._CHResC.CheckedChanged += new System.EventHandler(this.CHResC_CheckedChanged);
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this._CBUbicacionC = new System.Windows.Forms.ComboBox();
		this._CBUbicacionC.SelectedIndexChanged += new System.EventHandler(this.CBubicacionC_SelectedIndexChanged);
		this._CHVisibleC = new System.Windows.Forms.CheckBox();
		this._CHVisibleC.CheckedChanged += new System.EventHandler(this.CHVisibleR_CheckedChanged);
		this._CBAnchoCV = new System.Windows.Forms.ComboBox();
		this._CBAnchoCV.SelectedIndexChanged += new System.EventHandler(this.CBAnchoCV_SelectedIndexChanged);
		this._CBAltoCV = new System.Windows.Forms.ComboBox();
		this._CBAltoCV.SelectedIndexChanged += new System.EventHandler(this.CBAltoCV_SelectedIndexChanged);
		this.Label48 = new System.Windows.Forms.Label();
		this._CBEfectoC = new System.Windows.Forms.ComboBox();
		this._CBEfectoC.SelectedIndexChanged += new System.EventHandler(this.CBEfectoC_SelectedIndexChanged);
		this.Label49 = new System.Windows.Forms.Label();
		this.Label41 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBYR = new System.Windows.Forms.TextBox();
		this._CHVisibleR = new System.Windows.Forms.CheckBox();
		this._CHVisibleR.CheckedChanged += new System.EventHandler(this.CHVisibleR_CheckedChanged);
		this.TBParametroR = new System.Windows.Forms.TextBox();
		this.TBXR = new System.Windows.Forms.TextBox();
		this._CBTipoR = new System.Windows.Forms.ComboBox();
		this._CBTipoR.SelectedIndexChanged += new System.EventHandler(this.CBTipoR_SelectedIndexChanged);
		this._CBTamanoR = new System.Windows.Forms.ComboBox();
		this._CBTamanoR.SelectedIndexChanged += new System.EventHandler(this.CBTamanoR_SelectedIndexChanged);
		this.Label45 = new System.Windows.Forms.Label();
		this.Label46 = new System.Windows.Forms.Label();
		this._CBFuenteR = new System.Windows.Forms.ComboBox();
		this._CBFuenteR.SelectedIndexChanged += new System.EventHandler(this.CBFuenteR_SelectedIndexChanged);
		this.Label47 = new System.Windows.Forms.Label();
		this.PEncL = new System.Windows.Forms.Panel();
		this._CHIniL = new System.Windows.Forms.CheckBox();
		this._CHIniL.CheckedChanged += new System.EventHandler(this.CHIniL_CheckedChanged);
		this.Label40 = new System.Windows.Forms.Label();
		this.TBSiglaL = new System.Windows.Forms.TextBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.CBUbicacionL = new System.Windows.Forms.ComboBox();
		this._CBAnchoL = new System.Windows.Forms.ComboBox();
		this._CBAnchoL.SelectedIndexChanged += new System.EventHandler(this.CBAnchoD_SelectedIndexChanged);
		this._CBAltoL = new System.Windows.Forms.ComboBox();
		this._CBAltoL.SelectedIndexChanged += new System.EventHandler(this.CBAltoL_SelectedIndexChanged);
		this._CBEfectoL = new System.Windows.Forms.ComboBox();
		this._CBEfectoL.SelectedIndexChanged += new System.EventHandler(this.CBEfectoD_SelectedIndexChanged);
		this.Label36 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBYL = new System.Windows.Forms.TextBox();
		this._CHVisibleL = new System.Windows.Forms.CheckBox();
		this._CHVisibleL.CheckedChanged += new System.EventHandler(this.CHVisibleL_CheckedChanged);
		this.TBContenidoL = new System.Windows.Forms.TextBox();
		this.TBXL = new System.Windows.Forms.TextBox();
		this._CBTipoL = new System.Windows.Forms.ComboBox();
		this._CBTipoL.SelectedIndexChanged += new System.EventHandler(this.CBTipoL_SelectedIndexChanged);
		this._CBTamanoL = new System.Windows.Forms.ComboBox();
		this._CBTamanoL.SelectedIndexChanged += new System.EventHandler(this.CBTamanoL_SelectedIndexChanged);
		this.Label37 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this._CBFuenteL = new System.Windows.Forms.ComboBox();
		this._CBFuenteL.SelectedIndexChanged += new System.EventHandler(this.CBFuenteL_SelectedIndexChanged);
		this.Label39 = new System.Windows.Forms.Label();
		this._CHNoVisibles = new System.Windows.Forms.CheckBox();
		this._CHNoVisibles.CheckedChanged += new System.EventHandler(this.CHNoVisibles_CheckedChanged);
		this.Label6 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this._BIgualar = new System.Windows.Forms.Button();
		this._BIgualar.Click += new System.EventHandler(this.BIgualar_Click);
		this.Label42 = new System.Windows.Forms.Label();
		this.Label43 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this.Label50 = new System.Windows.Forms.Label();
		this.Label51 = new System.Windows.Forms.Label();
		this.Label52 = new System.Windows.Forms.Label();
		this.Label53 = new System.Windows.Forms.Label();
		this.Label54 = new System.Windows.Forms.Label();
		this.Label55 = new System.Windows.Forms.Label();
		this.Label56 = new System.Windows.Forms.Label();
		this.Label57 = new System.Windows.Forms.Label();
		this.Label58 = new System.Windows.Forms.Label();
		this.Label59 = new System.Windows.Forms.Label();
		this._BReubicar = new System.Windows.Forms.Button();
		this._BReubicar.Click += new System.EventHandler(this.BReubicar_Click);
		this._Panel1.SuspendLayout();
		this.PEncR.SuspendLayout();
		this.PEncL.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txbY;
		System.Drawing.Point location = new System.Drawing.Point(838, 9);
		textBox.Location = location;
		this.txbY.Name = "txbY";
		System.Windows.Forms.TextBox textBox2 = this.txbY;
		System.Drawing.Size size = new System.Drawing.Size(52, 21);
		textBox2.Size = size;
		this.txbY.TabIndex = 252;
		this.txbY.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txbX;
		location = new System.Drawing.Point(780, 9);
		textBox3.Location = location;
		this.txbX.Name = "txbX";
		System.Windows.Forms.TextBox textBox4 = this.txbX;
		size = new System.Drawing.Size(52, 21);
		textBox4.Size = size;
		this.txbX.TabIndex = 251;
		this.txbX.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(838, 652);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(69, 22);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 250;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(763, 652);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(69, 22);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 249;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this.LCodigo.AutoSize = true;
		System.Windows.Forms.Label lCodigo = this.LCodigo;
		location = new System.Drawing.Point(471, 9);
		lCodigo.Location = location;
		this.LCodigo.Name = "LCodigo";
		System.Windows.Forms.Label lCodigo2 = this.LCodigo;
		size = new System.Drawing.Size(13, 13);
		lCodigo2.Size = size;
		this.LCodigo.TabIndex = 248;
		this.LCodigo.Text = "?";
		this.LCodigo.Visible = false;
		this.LExamen.AutoSize = true;
		this.LExamen.BackColor = System.Drawing.Color.Transparent;
		this.LExamen.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lExamen = this.LExamen;
		location = new System.Drawing.Point(25, 16);
		lExamen.Location = location;
		this.LExamen.Name = "LExamen";
		System.Windows.Forms.Label lExamen2 = this.LExamen;
		size = new System.Drawing.Size(67, 16);
		lExamen2.Size = size;
		this.LExamen.TabIndex = 247;
		this.LExamen.Text = "Examen";
		this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(27, 67);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(902, 20);
		label2.Size = size;
		this.Label2.TabIndex = 246;
		this.Label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label3 = this.Label19;
		location = new System.Drawing.Point(9, 124);
		label3.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label4 = this.Label19;
		size = new System.Drawing.Size(19, 20);
		label4.Size = size;
		this.Label19.TabIndex = 211;
		this.Label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label5 = this.Label15;
		location = new System.Drawing.Point(9, 67);
		label5.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label6 = this.Label15;
		size = new System.Drawing.Size(19, 20);
		label6.Size = size;
		this.Label15.TabIndex = 209;
		this.Label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label7 = this.Label18;
		location = new System.Drawing.Point(9, 105);
		label7.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label8 = this.Label18;
		size = new System.Drawing.Size(19, 20);
		label8.Size = size;
		this.Label18.TabIndex = 210;
		this.Label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label9 = this.Label17;
		location = new System.Drawing.Point(9, 86);
		label9.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label10 = this.Label17;
		size = new System.Drawing.Size(19, 20);
		label10.Size = size;
		this.Label17.TabIndex = 208;
		this.Label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label11 = this.Label16;
		location = new System.Drawing.Point(9, 67);
		label11.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label12 = this.Label16;
		size = new System.Drawing.Size(19, 20);
		label12.Size = size;
		this.Label16.TabIndex = 207;
		this.Label16.Visible = false;
		this._Panel1.AllowDrop = true;
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._Button002);
		this._Panel1.Controls.Add(this._Button036);
		this._Panel1.Controls.Add(this._Button035);
		this._Panel1.Controls.Add(this._Button034);
		this._Panel1.Controls.Add(this._Button033);
		this._Panel1.Controls.Add(this._Button032);
		this._Panel1.Controls.Add(this._Button050);
		this._Panel1.Controls.Add(this._Button031);
		this._Panel1.Controls.Add(this._Button001);
		this._Panel1.Controls.Add(this._Button008);
		this._Panel1.Controls.Add(this._Button030);
		this._Panel1.Controls.Add(this._Button007);
		this._Panel1.Controls.Add(this._Button009);
		this._Panel1.Controls.Add(this._Button029);
		this._Panel1.Controls.Add(this._Button006);
		this._Panel1.Controls.Add(this._Button010);
		this._Panel1.Controls.Add(this._Button028);
		this._Panel1.Controls.Add(this._Button005);
		this._Panel1.Controls.Add(this._Button011);
		this._Panel1.Controls.Add(this._Button027);
		this._Panel1.Controls.Add(this._Button003);
		this._Panel1.Controls.Add(this._Button012);
		this._Panel1.Controls.Add(this._Button026);
		this._Panel1.Controls.Add(this._Button004);
		this._Panel1.Controls.Add(this._Button013);
		this._Panel1.Controls.Add(this._Button025);
		this._Panel1.Controls.Add(this._Button037);
		this._Panel1.Controls.Add(this._Button038);
		this._Panel1.Controls.Add(this._Button024);
		this._Panel1.Controls.Add(this._Button039);
		this._Panel1.Controls.Add(this._Button044);
		this._Panel1.Controls.Add(this._Button023);
		this._Panel1.Controls.Add(this._Button045);
		this._Panel1.Controls.Add(this._Button046);
		this._Panel1.Controls.Add(this._Button022);
		this._Panel1.Controls.Add(this._Button047);
		this._Panel1.Controls.Add(this._Button048);
		this._Panel1.Controls.Add(this._Button021);
		this._Panel1.Controls.Add(this._Button049);
		this._Panel1.Controls.Add(this._Button040);
		this._Panel1.Controls.Add(this._Button020);
		this._Panel1.Controls.Add(this._Button041);
		this._Panel1.Controls.Add(this._Button042);
		this._Panel1.Controls.Add(this._Button019);
		this._Panel1.Controls.Add(this._Button043);
		this._Panel1.Controls.Add(this._Button014);
		this._Panel1.Controls.Add(this._Button018);
		this._Panel1.Controls.Add(this._Button015);
		this._Panel1.Controls.Add(this._Button016);
		this._Panel1.Controls.Add(this._Button017);
		System.Windows.Forms.Panel panel = this._Panel1;
		location = new System.Drawing.Point(27, 86);
		panel.Location = location;
		this._Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this._Panel1;
		size = new System.Drawing.Size(902, 305);
		panel2.Size = size;
		this._Panel1.TabIndex = 206;
		this._Button002.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button002.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button002.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button002;
		location = new System.Drawing.Point(399, -133);
		button.Location = location;
		this._Button002.Name = "Button002";
		System.Windows.Forms.Button button2 = this._Button002;
		size = new System.Drawing.Size(45, 19);
		button2.Size = size;
		this._Button002.TabIndex = 6;
		this._Button002.Text = "Elemento 2";
		this._Button002.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button002.UseVisualStyleBackColor = true;
		this._Button002.Visible = false;
		this._Button036.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button036.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this._Button036;
		location = new System.Drawing.Point(0, 0);
		button3.Location = location;
		this._Button036.Name = "Button036";
		System.Windows.Forms.Button button4 = this._Button036;
		size = new System.Drawing.Size(45, 19);
		button4.Size = size;
		this._Button036.TabIndex = 52;
		this._Button036.Text = "Elemento 36";
		this._Button036.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button036.UseVisualStyleBackColor = true;
		this._Button036.Visible = false;
		this._Button035.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button035.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this._Button035;
		location = new System.Drawing.Point(0, 0);
		button5.Location = location;
		this._Button035.Name = "Button035";
		System.Windows.Forms.Button button6 = this._Button035;
		size = new System.Drawing.Size(45, 19);
		button6.Size = size;
		this._Button035.TabIndex = 51;
		this._Button035.Text = "Elemento 35";
		this._Button035.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button035.UseVisualStyleBackColor = true;
		this._Button035.Visible = false;
		this._Button034.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button034.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this._Button034;
		location = new System.Drawing.Point(0, 0);
		button7.Location = location;
		this._Button034.Name = "Button034";
		System.Windows.Forms.Button button8 = this._Button034;
		size = new System.Drawing.Size(45, 19);
		button8.Size = size;
		this._Button034.TabIndex = 50;
		this._Button034.Text = "Elemento 34";
		this._Button034.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button034.UseVisualStyleBackColor = true;
		this._Button034.Visible = false;
		this._Button033.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button033.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this._Button033;
		location = new System.Drawing.Point(0, -1);
		button9.Location = location;
		this._Button033.Name = "Button033";
		System.Windows.Forms.Button button10 = this._Button033;
		size = new System.Drawing.Size(45, 19);
		button10.Size = size;
		this._Button033.TabIndex = 49;
		this._Button033.Text = "Elemento 33";
		this._Button033.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button033.UseVisualStyleBackColor = true;
		this._Button033.Visible = false;
		this._Button032.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button032.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this._Button032;
		location = new System.Drawing.Point(0, 0);
		button11.Location = location;
		this._Button032.Name = "Button032";
		System.Windows.Forms.Button button12 = this._Button032;
		size = new System.Drawing.Size(45, 19);
		button12.Size = size;
		this._Button032.TabIndex = 48;
		this._Button032.Text = "Elemento 32";
		this._Button032.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button032.UseVisualStyleBackColor = true;
		this._Button032.Visible = false;
		this._Button050.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button050.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this._Button050;
		location = new System.Drawing.Point(0, 0);
		button13.Location = location;
		this._Button050.Name = "Button050";
		System.Windows.Forms.Button button14 = this._Button050;
		size = new System.Drawing.Size(45, 19);
		button14.Size = size;
		this._Button050.TabIndex = 53;
		this._Button050.Text = "Ele.50";
		this._Button050.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button050.UseVisualStyleBackColor = true;
		this._Button050.Visible = false;
		this._Button031.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button031.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this._Button031;
		location = new System.Drawing.Point(0, 0);
		button15.Location = location;
		this._Button031.Name = "Button031";
		System.Windows.Forms.Button button16 = this._Button031;
		size = new System.Drawing.Size(45, 19);
		button16.Size = size;
		this._Button031.TabIndex = 47;
		this._Button031.Text = "Elemento 31";
		this._Button031.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button031.UseVisualStyleBackColor = true;
		this._Button031.Visible = false;
		this._Button001.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button001.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button001.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this._Button001;
		location = new System.Drawing.Point(338, -114);
		button17.Location = location;
		this._Button001.Name = "Button001";
		System.Windows.Forms.Button button18 = this._Button001;
		size = new System.Drawing.Size(45, 19);
		button18.Size = size;
		this._Button001.TabIndex = 5;
		this._Button001.Text = "Elemento 1";
		this._Button001.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button001.UseVisualStyleBackColor = true;
		this._Button001.Visible = false;
		this._Button008.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button008.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this._Button008;
		location = new System.Drawing.Point(0, 0);
		button19.Location = location;
		this._Button008.Name = "Button008";
		System.Windows.Forms.Button button20 = this._Button008;
		size = new System.Drawing.Size(45, 19);
		button20.Size = size;
		this._Button008.TabIndex = 11;
		this._Button008.Text = "Elemento 8";
		this._Button008.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button008.UseVisualStyleBackColor = true;
		this._Button008.Visible = false;
		this._Button030.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button030.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this._Button030;
		location = new System.Drawing.Point(0, 0);
		button21.Location = location;
		this._Button030.Name = "Button030";
		System.Windows.Forms.Button button22 = this._Button030;
		size = new System.Drawing.Size(45, 19);
		button22.Size = size;
		this._Button030.TabIndex = 46;
		this._Button030.Text = "Elemento 30";
		this._Button030.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button030.UseVisualStyleBackColor = true;
		this._Button030.Visible = false;
		this._Button007.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button007.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this._Button007;
		location = new System.Drawing.Point(0, 0);
		button23.Location = location;
		this._Button007.Name = "Button007";
		System.Windows.Forms.Button button24 = this._Button007;
		size = new System.Drawing.Size(45, 19);
		button24.Size = size;
		this._Button007.TabIndex = 10;
		this._Button007.Text = "Elemento 7";
		this._Button007.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button007.UseVisualStyleBackColor = true;
		this._Button007.Visible = false;
		this._Button009.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button009.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this._Button009;
		location = new System.Drawing.Point(0, 0);
		button25.Location = location;
		this._Button009.Name = "Button009";
		System.Windows.Forms.Button button26 = this._Button009;
		size = new System.Drawing.Size(45, 19);
		button26.Size = size;
		this._Button009.TabIndex = 12;
		this._Button009.Text = "Elemento 9";
		this._Button009.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button009.UseVisualStyleBackColor = true;
		this._Button009.Visible = false;
		this._Button029.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button029.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this._Button029;
		location = new System.Drawing.Point(0, 0);
		button27.Location = location;
		this._Button029.Name = "Button029";
		System.Windows.Forms.Button button28 = this._Button029;
		size = new System.Drawing.Size(45, 19);
		button28.Size = size;
		this._Button029.TabIndex = 45;
		this._Button029.Text = "Elemento 29";
		this._Button029.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button029.UseVisualStyleBackColor = true;
		this._Button029.Visible = false;
		this._Button006.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button006.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this._Button006;
		location = new System.Drawing.Point(0, 0);
		button29.Location = location;
		this._Button006.Name = "Button006";
		System.Windows.Forms.Button button30 = this._Button006;
		size = new System.Drawing.Size(45, 19);
		button30.Size = size;
		this._Button006.TabIndex = 9;
		this._Button006.Text = "Elemento 6";
		this._Button006.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button006.UseVisualStyleBackColor = true;
		this._Button006.Visible = false;
		this._Button010.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button010.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this._Button010;
		location = new System.Drawing.Point(0, 0);
		button31.Location = location;
		this._Button010.Name = "Button010";
		System.Windows.Forms.Button button32 = this._Button010;
		size = new System.Drawing.Size(45, 19);
		button32.Size = size;
		this._Button010.TabIndex = 13;
		this._Button010.Text = "Elemento 10";
		this._Button010.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button010.UseVisualStyleBackColor = true;
		this._Button010.Visible = false;
		this._Button028.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button028.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this._Button028;
		location = new System.Drawing.Point(0, 0);
		button33.Location = location;
		this._Button028.Name = "Button028";
		System.Windows.Forms.Button button34 = this._Button028;
		size = new System.Drawing.Size(45, 19);
		button34.Size = size;
		this._Button028.TabIndex = 44;
		this._Button028.Text = "Elemento 28";
		this._Button028.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button028.UseVisualStyleBackColor = true;
		this._Button028.Visible = false;
		this._Button005.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button005.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this._Button005;
		location = new System.Drawing.Point(0, 0);
		button35.Location = location;
		this._Button005.Name = "Button005";
		System.Windows.Forms.Button button36 = this._Button005;
		size = new System.Drawing.Size(45, 19);
		button36.Size = size;
		this._Button005.TabIndex = 8;
		this._Button005.Text = "Elemento 5";
		this._Button005.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button005.UseVisualStyleBackColor = true;
		this._Button005.Visible = false;
		this._Button011.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button011.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this._Button011;
		location = new System.Drawing.Point(0, 0);
		button37.Location = location;
		this._Button011.Name = "Button011";
		System.Windows.Forms.Button button38 = this._Button011;
		size = new System.Drawing.Size(45, 19);
		button38.Size = size;
		this._Button011.TabIndex = 14;
		this._Button011.Text = "Elemento 11";
		this._Button011.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button011.UseVisualStyleBackColor = true;
		this._Button011.Visible = false;
		this._Button027.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button027.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this._Button027;
		location = new System.Drawing.Point(0, 0);
		button39.Location = location;
		this._Button027.Name = "Button027";
		System.Windows.Forms.Button button40 = this._Button027;
		size = new System.Drawing.Size(45, 19);
		button40.Size = size;
		this._Button027.TabIndex = 43;
		this._Button027.Text = "Elemento 27";
		this._Button027.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button027.UseVisualStyleBackColor = true;
		this._Button027.Visible = false;
		this._Button003.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button003.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this._Button003;
		location = new System.Drawing.Point(0, 0);
		button41.Location = location;
		this._Button003.Name = "Button003";
		System.Windows.Forms.Button button42 = this._Button003;
		size = new System.Drawing.Size(45, 19);
		button42.Size = size;
		this._Button003.TabIndex = 7;
		this._Button003.Text = "Elemento 3";
		this._Button003.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button003.UseVisualStyleBackColor = true;
		this._Button003.Visible = false;
		this._Button012.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button012.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this._Button012;
		location = new System.Drawing.Point(0, 0);
		button43.Location = location;
		this._Button012.Name = "Button012";
		System.Windows.Forms.Button button44 = this._Button012;
		size = new System.Drawing.Size(45, 19);
		button44.Size = size;
		this._Button012.TabIndex = 15;
		this._Button012.Text = "Elemento 12";
		this._Button012.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button012.UseVisualStyleBackColor = true;
		this._Button012.Visible = false;
		this._Button026.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button026.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button45 = this._Button026;
		location = new System.Drawing.Point(0, 0);
		button45.Location = location;
		this._Button026.Name = "Button026";
		System.Windows.Forms.Button button46 = this._Button026;
		size = new System.Drawing.Size(45, 19);
		button46.Size = size;
		this._Button026.TabIndex = 42;
		this._Button026.Text = "Elemento 26";
		this._Button026.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button026.UseVisualStyleBackColor = true;
		this._Button026.Visible = false;
		this._Button004.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button004.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this._Button004;
		location = new System.Drawing.Point(0, 0);
		button47.Location = location;
		this._Button004.Name = "Button004";
		System.Windows.Forms.Button button48 = this._Button004;
		size = new System.Drawing.Size(45, 19);
		button48.Size = size;
		this._Button004.TabIndex = 7;
		this._Button004.Text = "Elemento 4";
		this._Button004.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button004.UseVisualStyleBackColor = true;
		this._Button004.Visible = false;
		this._Button013.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button013.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this._Button013;
		location = new System.Drawing.Point(0, 0);
		button49.Location = location;
		this._Button013.Name = "Button013";
		System.Windows.Forms.Button button50 = this._Button013;
		size = new System.Drawing.Size(45, 19);
		button50.Size = size;
		this._Button013.TabIndex = 16;
		this._Button013.Text = "Elemento 13";
		this._Button013.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button013.UseVisualStyleBackColor = true;
		this._Button013.Visible = false;
		this._Button025.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button025.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this._Button025;
		location = new System.Drawing.Point(0, 0);
		button51.Location = location;
		this._Button025.Name = "Button025";
		System.Windows.Forms.Button button52 = this._Button025;
		size = new System.Drawing.Size(45, 19);
		button52.Size = size;
		this._Button025.TabIndex = 41;
		this._Button025.Text = "Elemento 25\r\n";
		this._Button025.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button025.UseVisualStyleBackColor = true;
		this._Button025.Visible = false;
		this._Button037.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button037.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button53 = this._Button037;
		location = new System.Drawing.Point(0, 0);
		button53.Location = location;
		this._Button037.Name = "Button037";
		System.Windows.Forms.Button button54 = this._Button037;
		size = new System.Drawing.Size(45, 19);
		button54.Size = size;
		this._Button037.TabIndex = 17;
		this._Button037.Text = "Elemento 37";
		this._Button037.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button037.UseVisualStyleBackColor = true;
		this._Button037.Visible = false;
		this._Button038.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button038.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this._Button038;
		location = new System.Drawing.Point(0, 0);
		button55.Location = location;
		this._Button038.Name = "Button038";
		System.Windows.Forms.Button button56 = this._Button038;
		size = new System.Drawing.Size(45, 19);
		button56.Size = size;
		this._Button038.TabIndex = 18;
		this._Button038.Text = "Elemento 38";
		this._Button038.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button038.UseVisualStyleBackColor = true;
		this._Button038.Visible = false;
		this._Button024.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button024.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button57 = this._Button024;
		location = new System.Drawing.Point(0, 0);
		button57.Location = location;
		this._Button024.Name = "Button024";
		System.Windows.Forms.Button button58 = this._Button024;
		size = new System.Drawing.Size(45, 19);
		button58.Size = size;
		this._Button024.TabIndex = 40;
		this._Button024.Text = "Elemento 24";
		this._Button024.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button024.UseVisualStyleBackColor = true;
		this._Button024.Visible = false;
		this._Button039.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button039.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button59 = this._Button039;
		location = new System.Drawing.Point(0, 0);
		button59.Location = location;
		this._Button039.Name = "Button039";
		System.Windows.Forms.Button button60 = this._Button039;
		size = new System.Drawing.Size(45, 19);
		button60.Size = size;
		this._Button039.TabIndex = 19;
		this._Button039.Text = "Elemento 39";
		this._Button039.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button039.UseVisualStyleBackColor = true;
		this._Button039.Visible = false;
		this._Button044.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button044.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this._Button044;
		location = new System.Drawing.Point(0, 0);
		button61.Location = location;
		this._Button044.Name = "Button044";
		System.Windows.Forms.Button button62 = this._Button044;
		size = new System.Drawing.Size(45, 19);
		button62.Size = size;
		this._Button044.TabIndex = 20;
		this._Button044.Text = "Elemento 44";
		this._Button044.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button044.UseVisualStyleBackColor = true;
		this._Button044.Visible = false;
		this._Button023.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button023.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button63 = this._Button023;
		location = new System.Drawing.Point(0, 0);
		button63.Location = location;
		this._Button023.Name = "Button023";
		System.Windows.Forms.Button button64 = this._Button023;
		size = new System.Drawing.Size(45, 19);
		button64.Size = size;
		this._Button023.TabIndex = 39;
		this._Button023.Text = "Elemento 23";
		this._Button023.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button023.UseVisualStyleBackColor = true;
		this._Button023.Visible = false;
		this._Button045.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button045.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button65 = this._Button045;
		location = new System.Drawing.Point(0, 0);
		button65.Location = location;
		this._Button045.Name = "Button045";
		System.Windows.Forms.Button button66 = this._Button045;
		size = new System.Drawing.Size(45, 19);
		button66.Size = size;
		this._Button045.TabIndex = 21;
		this._Button045.Text = "Elemento 45";
		this._Button045.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button045.UseVisualStyleBackColor = true;
		this._Button045.Visible = false;
		this._Button046.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button046.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button67 = this._Button046;
		location = new System.Drawing.Point(0, 0);
		button67.Location = location;
		this._Button046.Name = "Button046";
		System.Windows.Forms.Button button68 = this._Button046;
		size = new System.Drawing.Size(45, 19);
		button68.Size = size;
		this._Button046.TabIndex = 22;
		this._Button046.Text = "Elemento 46";
		this._Button046.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button046.UseVisualStyleBackColor = true;
		this._Button046.Visible = false;
		this._Button022.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button022.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button69 = this._Button022;
		location = new System.Drawing.Point(0, 0);
		button69.Location = location;
		this._Button022.Name = "Button022";
		System.Windows.Forms.Button button70 = this._Button022;
		size = new System.Drawing.Size(45, 19);
		button70.Size = size;
		this._Button022.TabIndex = 38;
		this._Button022.Text = "Elemento 22";
		this._Button022.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button022.UseVisualStyleBackColor = true;
		this._Button022.Visible = false;
		this._Button047.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button047.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button71 = this._Button047;
		location = new System.Drawing.Point(0, 0);
		button71.Location = location;
		this._Button047.Name = "Button047";
		System.Windows.Forms.Button button72 = this._Button047;
		size = new System.Drawing.Size(45, 19);
		button72.Size = size;
		this._Button047.TabIndex = 23;
		this._Button047.Text = "Elemento 47";
		this._Button047.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button047.UseVisualStyleBackColor = true;
		this._Button047.Visible = false;
		this._Button048.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button048.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button73 = this._Button048;
		location = new System.Drawing.Point(0, 0);
		button73.Location = location;
		this._Button048.Name = "Button048";
		System.Windows.Forms.Button button74 = this._Button048;
		size = new System.Drawing.Size(45, 19);
		button74.Size = size;
		this._Button048.TabIndex = 24;
		this._Button048.Text = "Elemento 48";
		this._Button048.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button048.UseVisualStyleBackColor = true;
		this._Button048.Visible = false;
		this._Button021.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button021.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button75 = this._Button021;
		location = new System.Drawing.Point(0, 0);
		button75.Location = location;
		this._Button021.Name = "Button021";
		System.Windows.Forms.Button button76 = this._Button021;
		size = new System.Drawing.Size(45, 19);
		button76.Size = size;
		this._Button021.TabIndex = 37;
		this._Button021.Text = "Elemento 21";
		this._Button021.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button021.UseVisualStyleBackColor = true;
		this._Button021.Visible = false;
		this._Button049.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button049.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button77 = this._Button049;
		location = new System.Drawing.Point(0, 0);
		button77.Location = location;
		this._Button049.Name = "Button049";
		System.Windows.Forms.Button button78 = this._Button049;
		size = new System.Drawing.Size(45, 19);
		button78.Size = size;
		this._Button049.TabIndex = 25;
		this._Button049.Text = "Ele.49";
		this._Button049.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button049.UseVisualStyleBackColor = true;
		this._Button049.Visible = false;
		this._Button040.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button040.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button79 = this._Button040;
		location = new System.Drawing.Point(0, 0);
		button79.Location = location;
		this._Button040.Name = "Button040";
		System.Windows.Forms.Button button80 = this._Button040;
		size = new System.Drawing.Size(45, 19);
		button80.Size = size;
		this._Button040.TabIndex = 26;
		this._Button040.Text = "Elemento 40";
		this._Button040.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button040.UseVisualStyleBackColor = true;
		this._Button040.Visible = false;
		this._Button020.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button020.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button81 = this._Button020;
		location = new System.Drawing.Point(0, 0);
		button81.Location = location;
		this._Button020.Name = "Button020";
		System.Windows.Forms.Button button82 = this._Button020;
		size = new System.Drawing.Size(45, 19);
		button82.Size = size;
		this._Button020.TabIndex = 36;
		this._Button020.Text = "Elemento 20";
		this._Button020.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button020.UseVisualStyleBackColor = true;
		this._Button020.Visible = false;
		this._Button041.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button041.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button83 = this._Button041;
		location = new System.Drawing.Point(0, 0);
		button83.Location = location;
		this._Button041.Name = "Button041";
		System.Windows.Forms.Button button84 = this._Button041;
		size = new System.Drawing.Size(45, 19);
		button84.Size = size;
		this._Button041.TabIndex = 27;
		this._Button041.Text = "Elemento 41";
		this._Button041.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button041.UseVisualStyleBackColor = true;
		this._Button041.Visible = false;
		this._Button042.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button042.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button85 = this._Button042;
		location = new System.Drawing.Point(0, 0);
		button85.Location = location;
		this._Button042.Name = "Button042";
		System.Windows.Forms.Button button86 = this._Button042;
		size = new System.Drawing.Size(45, 19);
		button86.Size = size;
		this._Button042.TabIndex = 28;
		this._Button042.Text = "Elemento 42";
		this._Button042.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button042.UseVisualStyleBackColor = true;
		this._Button042.Visible = false;
		this._Button019.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button019.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button87 = this._Button019;
		location = new System.Drawing.Point(0, 0);
		button87.Location = location;
		this._Button019.Name = "Button019";
		System.Windows.Forms.Button button88 = this._Button019;
		size = new System.Drawing.Size(45, 19);
		button88.Size = size;
		this._Button019.TabIndex = 35;
		this._Button019.Text = "Elemento 19";
		this._Button019.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button019.UseVisualStyleBackColor = true;
		this._Button019.Visible = false;
		this._Button043.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button043.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button89 = this._Button043;
		location = new System.Drawing.Point(0, 0);
		button89.Location = location;
		this._Button043.Name = "Button043";
		System.Windows.Forms.Button button90 = this._Button043;
		size = new System.Drawing.Size(45, 19);
		button90.Size = size;
		this._Button043.TabIndex = 29;
		this._Button043.Text = "Elemento 43";
		this._Button043.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button043.UseVisualStyleBackColor = true;
		this._Button043.Visible = false;
		this._Button014.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button014.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button91 = this._Button014;
		location = new System.Drawing.Point(0, 0);
		button91.Location = location;
		this._Button014.Name = "Button014";
		System.Windows.Forms.Button button92 = this._Button014;
		size = new System.Drawing.Size(45, 19);
		button92.Size = size;
		this._Button014.TabIndex = 30;
		this._Button014.Text = "Elemento 14";
		this._Button014.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button014.UseVisualStyleBackColor = true;
		this._Button014.Visible = false;
		this._Button018.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button018.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button93 = this._Button018;
		location = new System.Drawing.Point(0, 0);
		button93.Location = location;
		this._Button018.Name = "Button018";
		System.Windows.Forms.Button button94 = this._Button018;
		size = new System.Drawing.Size(45, 19);
		button94.Size = size;
		this._Button018.TabIndex = 34;
		this._Button018.Text = "Elemento 18";
		this._Button018.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button018.UseVisualStyleBackColor = true;
		this._Button018.Visible = false;
		this._Button015.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button015.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button95 = this._Button015;
		location = new System.Drawing.Point(0, 0);
		button95.Location = location;
		this._Button015.Name = "Button015";
		System.Windows.Forms.Button button96 = this._Button015;
		size = new System.Drawing.Size(45, 19);
		button96.Size = size;
		this._Button015.TabIndex = 31;
		this._Button015.Text = "Elemento 15";
		this._Button015.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button015.UseVisualStyleBackColor = true;
		this._Button015.Visible = false;
		this._Button016.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button016.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button97 = this._Button016;
		location = new System.Drawing.Point(0, 0);
		button97.Location = location;
		this._Button016.Name = "Button016";
		System.Windows.Forms.Button button98 = this._Button016;
		size = new System.Drawing.Size(45, 19);
		button98.Size = size;
		this._Button016.TabIndex = 32;
		this._Button016.Text = "Elemento 16";
		this._Button016.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button016.UseVisualStyleBackColor = true;
		this._Button016.Visible = false;
		this._Button017.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button017.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button99 = this._Button017;
		location = new System.Drawing.Point(0, 0);
		button99.Location = location;
		this._Button017.Name = "Button017";
		System.Windows.Forms.Button button100 = this._Button017;
		size = new System.Drawing.Size(45, 19);
		button100.Size = size;
		this._Button017.TabIndex = 33;
		this._Button017.Text = "Elemento 17";
		this._Button017.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button017.UseVisualStyleBackColor = true;
		this._Button017.Visible = false;
		this.LPropiedades.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedades.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedades = this.LPropiedades;
		location = new System.Drawing.Point(361, 409);
		lPropiedades.Location = location;
		this.LPropiedades.Name = "LPropiedades";
		System.Windows.Forms.Label lPropiedades2 = this.LPropiedades;
		size = new System.Drawing.Size(353, 22);
		lPropiedades2.Size = size;
		this.LPropiedades.TabIndex = 254;
		this.LPropiedades.Text = "Propiedades";
		this.LPropiedades.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PEncR.BackColor = System.Drawing.Color.Transparent;
		this.PEncR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncR.Controls.Add(this._CBAltoCH);
		this.PEncR.Controls.Add(this._CBAnchoCH);
		this.PEncR.Controls.Add(this.Label63);
		this.PEncR.Controls.Add(this.Label62);
		this.PEncR.Controls.Add(this.Label61);
		this.PEncR.Controls.Add(this.Label60);
		this.PEncR.Controls.Add(this._CHIniR);
		this.PEncR.Controls.Add(this._BEfecto);
		this.PEncR.Controls.Add(this._BFuente);
		this.PEncR.Controls.Add(this.Label4);
		this.PEncR.Controls.Add(this.TBSiglaR);
		this.PEncR.Controls.Add(this._CHResC);
		this.PEncR.Controls.Add(this.Label3);
		this.PEncR.Controls.Add(this.Label1);
		this.PEncR.Controls.Add(this.Label5);
		this.PEncR.Controls.Add(this._CBUbicacionC);
		this.PEncR.Controls.Add(this._CHVisibleC);
		this.PEncR.Controls.Add(this._CBAnchoCV);
		this.PEncR.Controls.Add(this._CBAltoCV);
		this.PEncR.Controls.Add(this.Label48);
		this.PEncR.Controls.Add(this._CBEfectoC);
		this.PEncR.Controls.Add(this.Label49);
		this.PEncR.Controls.Add(this.Label41);
		this.PEncR.Controls.Add(this.Label7);
		this.PEncR.Controls.Add(this.TBYR);
		this.PEncR.Controls.Add(this._CHVisibleR);
		this.PEncR.Controls.Add(this.TBParametroR);
		this.PEncR.Controls.Add(this.TBXR);
		this.PEncR.Controls.Add(this._CBTipoR);
		this.PEncR.Controls.Add(this._CBTamanoR);
		this.PEncR.Controls.Add(this.Label45);
		this.PEncR.Controls.Add(this.Label46);
		this.PEncR.Controls.Add(this._CBFuenteR);
		this.PEncR.Controls.Add(this.Label47);
		System.Windows.Forms.Panel pEncR = this.PEncR;
		location = new System.Drawing.Point(361, 430);
		pEncR.Location = location;
		this.PEncR.Name = "PEncR";
		System.Windows.Forms.Panel pEncR2 = this.PEncR;
		size = new System.Drawing.Size(353, 198);
		pEncR2.Size = size;
		this.PEncR.TabIndex = 256;
		this._CBAltoCH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAltoCH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBAltoCH.FormattingEnabled = true;
		this._CBAltoCH.Items.AddRange(new object[40]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31", "32", "33", "34", "35", "36", "37", "38", "39", "40"
		});
		System.Windows.Forms.ComboBox cBAltoCH = this._CBAltoCH;
		location = new System.Drawing.Point(285, 149);
		cBAltoCH.Location = location;
		this._CBAltoCH.Name = "CBAltoCH";
		System.Windows.Forms.ComboBox cBAltoCH2 = this._CBAltoCH;
		size = new System.Drawing.Size(52, 21);
		cBAltoCH2.Size = size;
		this._CBAltoCH.TabIndex = 139;
		this._CBAnchoCH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAnchoCH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBAnchoCH.FormattingEnabled = true;
		this._CBAnchoCH.Items.AddRange(new object[40]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31", "32", "33", "34", "35", "36", "37", "38", "39", "40"
		});
		System.Windows.Forms.ComboBox cBAnchoCH = this._CBAnchoCH;
		location = new System.Drawing.Point(135, 149);
		cBAnchoCH.Location = location;
		this._CBAnchoCH.Name = "CBAnchoCH";
		System.Windows.Forms.ComboBox cBAnchoCH2 = this._CBAnchoCH;
		size = new System.Drawing.Size(52, 21);
		cBAnchoCH2.Size = size;
		this._CBAnchoCH.TabIndex = 138;
		this.Label63.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label63;
		location = new System.Drawing.Point(290, 133);
		label13.Location = location;
		this.Label63.Name = "Label63";
		System.Windows.Forms.Label label14 = this.Label63;
		size = new System.Drawing.Size(40, 13);
		label14.Size = size;
		this.Label63.TabIndex = 137;
		this.Label63.Text = "Horiz.";
		this.Label62.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label62;
		location = new System.Drawing.Point(139, 133);
		label15.Location = location;
		this.Label62.Name = "Label62";
		System.Windows.Forms.Label label16 = this.Label62;
		size = new System.Drawing.Size(40, 13);
		label16.Size = size;
		this.Label62.TabIndex = 136;
		this.Label62.Text = "Horiz.";
		this.Label61.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label61;
		location = new System.Drawing.Point(242, 133);
		label17.Location = location;
		this.Label61.Name = "Label61";
		System.Windows.Forms.Label label18 = this.Label61;
		size = new System.Drawing.Size(34, 13);
		label18.Size = size;
		this.Label61.TabIndex = 135;
		this.Label61.Text = "Vert.";
		this.Label60.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label60;
		location = new System.Drawing.Point(86, 133);
		label19.Location = location;
		this.Label60.Name = "Label60";
		System.Windows.Forms.Label label20 = this.Label60;
		size = new System.Drawing.Size(34, 13);
		label20.Size = size;
		this.Label60.TabIndex = 134;
		this.Label60.Text = "Vert.";
		this._CHIniR.AutoSize = true;
		System.Windows.Forms.CheckBox cHIniR = this._CHIniR;
		location = new System.Drawing.Point(79, 81);
		cHIniR.Location = location;
		this._CHIniR.Name = "CHIniR";
		System.Windows.Forms.CheckBox cHIniR2 = this._CHIniR;
		size = new System.Drawing.Size(149, 17);
		cHIniR2.Size = size;
		this._CHIniR.TabIndex = 133;
		this._CHIniR.Text = "ubicar en nueva línea";
		this._CHIniR.UseVisualStyleBackColor = true;
		this._BEfecto.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEfecto = this._BEfecto;
		location = new System.Drawing.Point(56, 108);
		bEfecto.Location = location;
		this._BEfecto.Name = "BEfecto";
		System.Windows.Forms.Button bEfecto2 = this._BEfecto;
		size = new System.Drawing.Size(17, 23);
		bEfecto2.Size = size;
		this._BEfecto.TabIndex = 132;
		this._BEfecto.Text = "!";
		this._BEfecto.UseVisualStyleBackColor = true;
		this._BEfecto.Visible = false;
		this._BFuente.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFuente = this._BFuente;
		location = new System.Drawing.Point(56, 56);
		bFuente.Location = location;
		this._BFuente.Name = "BFuente";
		System.Windows.Forms.Button bFuente2 = this._BFuente;
		size = new System.Drawing.Size(17, 23);
		bFuente2.Size = size;
		this._BFuente.TabIndex = 131;
		this._BFuente.Text = "!";
		this._BFuente.UseVisualStyleBackColor = true;
		this._BFuente.Visible = false;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(227, 34);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(35, 13);
		label22.Size = size;
		this.Label4.TabIndex = 109;
		this.Label4.Text = "Sigla";
		this.TBSiglaR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSiglaR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSiglaR = this.TBSiglaR;
		location = new System.Drawing.Point(268, 32);
		tBSiglaR.Location = location;
		this.TBSiglaR.MaxLength = 50;
		this.TBSiglaR.Name = "TBSiglaR";
		this.TBSiglaR.ReadOnly = true;
		System.Windows.Forms.TextBox tBSiglaR2 = this.TBSiglaR;
		size = new System.Drawing.Size(55, 21);
		tBSiglaR2.Size = size;
		this.TBSiglaR.TabIndex = 108;
		this._CHResC.AutoSize = true;
		System.Windows.Forms.CheckBox cHResC = this._CHResC;
		location = new System.Drawing.Point(80, 175);
		cHResC.Location = location;
		this._CHResC.Name = "CHResC";
		System.Windows.Forms.CheckBox cHResC2 = this._CHResC;
		size = new System.Drawing.Size(128, 17);
		cHResC2.Size = size;
		this._CHResC.TabIndex = 107;
		this._CHResC.Text = "mostrar resultado";
		this._CHResC.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label3;
		location = new System.Drawing.Point(197, 153);
		label23.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label24 = this.Label3;
		size = new System.Drawing.Size(29, 13);
		label24.Size = size;
		this.Label3.TabIndex = 106;
		this.Label3.Text = "Alto";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label1;
		location = new System.Drawing.Point(9, 153);
		label25.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label26 = this.Label1;
		size = new System.Drawing.Size(42, 13);
		label26.Size = size;
		this.Label1.TabIndex = 105;
		this.Label1.Text = "Ancho";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label5;
		location = new System.Drawing.Point(197, 112);
		label27.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label28 = this.Label5;
		size = new System.Drawing.Size(31, 13);
		label28.Size = size;
		this.Label5.TabIndex = 104;
		this.Label5.Text = "Pos.";
		this.Label5.Visible = false;
		this._CBUbicacionC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBUbicacionC.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBUbicacionC.FormattingEnabled = true;
		this._CBUbicacionC.Items.AddRange(new object[2] { "Abajo", "Al lado" });
		System.Windows.Forms.ComboBox cBUbicacionC = this._CBUbicacionC;
		location = new System.Drawing.Point(230, 108);
		cBUbicacionC.Location = location;
		this._CBUbicacionC.Name = "CBUbicacionC";
		System.Windows.Forms.ComboBox cBUbicacionC2 = this._CBUbicacionC;
		size = new System.Drawing.Size(94, 21);
		cBUbicacionC2.Size = size;
		this._CBUbicacionC.TabIndex = 103;
		this._CBUbicacionC.Visible = false;
		this._CHVisibleC.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleC = this._CHVisibleC;
		location = new System.Drawing.Point(268, 175);
		cHVisibleC.Location = location;
		this._CHVisibleC.Name = "CHVisibleC";
		System.Windows.Forms.CheckBox cHVisibleC2 = this._CHVisibleC;
		size = new System.Drawing.Size(62, 17);
		cHVisibleC2.Size = size;
		this._CHVisibleC.TabIndex = 100;
		this._CHVisibleC.Text = "visible";
		this._CHVisibleC.UseVisualStyleBackColor = true;
		this._CBAnchoCV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAnchoCV.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBAnchoCV.FormattingEnabled = true;
		this._CBAnchoCV.Items.AddRange(new object[40]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31", "32", "33", "34", "35", "36", "37", "38", "39", "40"
		});
		System.Windows.Forms.ComboBox cBAnchoCV = this._CBAnchoCV;
		location = new System.Drawing.Point(80, 149);
		cBAnchoCV.Location = location;
		this._CBAnchoCV.Name = "CBAnchoCV";
		System.Windows.Forms.ComboBox cBAnchoCV2 = this._CBAnchoCV;
		size = new System.Drawing.Size(52, 21);
		cBAnchoCV2.Size = size;
		this._CBAnchoCV.TabIndex = 98;
		this._CBAltoCV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAltoCV.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBAltoCV.FormattingEnabled = true;
		this._CBAltoCV.Items.AddRange(new object[40]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31", "32", "33", "34", "35", "36", "37", "38", "39", "40"
		});
		System.Windows.Forms.ComboBox cBAltoCV = this._CBAltoCV;
		location = new System.Drawing.Point(230, 149);
		cBAltoCV.Location = location;
		this._CBAltoCV.Name = "CBAltoCV";
		System.Windows.Forms.ComboBox cBAltoCV2 = this._CBAltoCV;
		size = new System.Drawing.Size(52, 21);
		cBAltoCV2.Size = size;
		this._CBAltoCV.TabIndex = 97;
		this.Label48.AutoSize = true;
		this.Label48.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label48;
		location = new System.Drawing.Point(9, 93);
		label29.Location = location;
		this.Label48.Name = "Label48";
		System.Windows.Forms.Label label30 = this.Label48;
		size = new System.Drawing.Size(70, 13);
		label30.Size = size;
		this.Label48.TabIndex = 96;
		this.Label48.Text = "Contenido:";
		this._CBEfectoC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEfectoC.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEfectoC.FormattingEnabled = true;
		this._CBEfectoC.Items.AddRange(new object[4] { "", "línea", "líneas", "enmarcado" });
		System.Windows.Forms.ComboBox cBEfectoC = this._CBEfectoC;
		location = new System.Drawing.Point(80, 109);
		cBEfectoC.Location = location;
		this._CBEfectoC.Name = "CBEfectoC";
		System.Windows.Forms.ComboBox cBEfectoC2 = this._CBEfectoC;
		size = new System.Drawing.Size(94, 21);
		cBEfectoC2.Size = size;
		this._CBEfectoC.TabIndex = 95;
		this.Label49.AutoSize = true;
		this.Label49.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label49;
		location = new System.Drawing.Point(9, 112);
		label31.Location = location;
		this.Label49.Name = "Label49";
		System.Windows.Forms.Label label32 = this.Label49;
		size = new System.Drawing.Size(42, 13);
		label32.Size = size;
		this.Label49.TabIndex = 94;
		this.Label49.Text = "Efecto";
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label41;
		location = new System.Drawing.Point(121, 10);
		label33.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label34 = this.Label41;
		size = new System.Drawing.Size(14, 13);
		label34.Size = size;
		this.Label41.TabIndex = 89;
		this.Label41.Text = "Y";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label7;
		location = new System.Drawing.Point(76, 10);
		label35.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label36 = this.Label7;
		size = new System.Drawing.Size(15, 13);
		label36.Size = size;
		this.Label7.TabIndex = 88;
		this.Label7.Text = "X";
		this.TBYR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYR = this.TBYR;
		location = new System.Drawing.Point(136, 7);
		tBYR.Location = location;
		this.TBYR.MaxLength = 2;
		this.TBYR.Name = "TBYR";
		this.TBYR.ReadOnly = true;
		System.Windows.Forms.TextBox tBYR2 = this.TBYR;
		size = new System.Drawing.Size(25, 21);
		tBYR2.Size = size;
		this.TBYR.TabIndex = 87;
		this.TBYR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleR.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleR = this._CHVisibleR;
		location = new System.Drawing.Point(268, 81);
		cHVisibleR.Location = location;
		this._CHVisibleR.Name = "CHVisibleR";
		System.Windows.Forms.CheckBox cHVisibleR2 = this._CHVisibleR;
		size = new System.Drawing.Size(62, 17);
		cHVisibleR2.Size = size;
		this._CHVisibleR.TabIndex = 86;
		this._CHVisibleR.Text = "visible";
		this._CHVisibleR.UseVisualStyleBackColor = true;
		this.TBParametroR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBParametroR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBParametroR = this.TBParametroR;
		location = new System.Drawing.Point(79, 32);
		tBParametroR.Location = location;
		this.TBParametroR.MaxLength = 50;
		this.TBParametroR.Name = "TBParametroR";
		this.TBParametroR.ReadOnly = true;
		System.Windows.Forms.TextBox tBParametroR2 = this.TBParametroR;
		size = new System.Drawing.Size(142, 21);
		tBParametroR2.Size = size;
		this.TBParametroR.TabIndex = 84;
		this.TBXR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXR = this.TBXR;
		location = new System.Drawing.Point(92, 7);
		tBXR.Location = location;
		this.TBXR.MaxLength = 2;
		this.TBXR.Name = "TBXR";
		this.TBXR.ReadOnly = true;
		System.Windows.Forms.TextBox tBXR2 = this.TBXR;
		size = new System.Drawing.Size(25, 21);
		tBXR2.Size = size;
		this.TBXR.TabIndex = 83;
		this.TBXR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoR.FormattingEnabled = true;
		this._CBTipoR.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoR = this._CBTipoR;
		location = new System.Drawing.Point(179, 57);
		cBTipoR.Location = location;
		this._CBTipoR.Name = "CBTipoR";
		System.Windows.Forms.ComboBox cBTipoR2 = this._CBTipoR;
		size = new System.Drawing.Size(85, 21);
		cBTipoR2.Size = size;
		this._CBTipoR.TabIndex = 82;
		this._CBTamanoR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoR.FormattingEnabled = true;
		this._CBTamanoR.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoR = this._CBTamanoR;
		location = new System.Drawing.Point(271, 57);
		cBTamanoR.Location = location;
		this._CBTamanoR.Name = "CBTamanoR";
		System.Windows.Forms.ComboBox cBTamanoR2 = this._CBTamanoR;
		size = new System.Drawing.Size(52, 21);
		cBTamanoR2.Size = size;
		this._CBTamanoR.TabIndex = 73;
		this.Label45.AutoSize = true;
		this.Label45.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label45;
		location = new System.Drawing.Point(8, 35);
		label37.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label38 = this.Label45;
		size = new System.Drawing.Size(67, 13);
		label38.Size = size;
		this.Label45.TabIndex = 72;
		this.Label45.Text = "Parámetro";
		this.Label46.AutoSize = true;
		this.Label46.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label46;
		location = new System.Drawing.Point(8, 10);
		label39.Location = location;
		this.Label46.Name = "Label46";
		System.Windows.Forms.Label label40 = this.Label46;
		size = new System.Drawing.Size(53, 13);
		label40.Size = size;
		this.Label46.TabIndex = 71;
		this.Label46.Text = "Posición";
		this._CBFuenteR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteR.FormattingEnabled = true;
		this._CBFuenteR.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteR = this._CBFuenteR;
		location = new System.Drawing.Point(79, 57);
		cBFuenteR.Location = location;
		this._CBFuenteR.Name = "CBFuenteR";
		System.Windows.Forms.ComboBox cBFuenteR2 = this._CBFuenteR;
		size = new System.Drawing.Size(94, 21);
		cBFuenteR2.Size = size;
		this._CBFuenteR.TabIndex = 5;
		this.Label47.AutoSize = true;
		this.Label47.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label47;
		location = new System.Drawing.Point(8, 60);
		label41.Location = location;
		this.Label47.Name = "Label47";
		System.Windows.Forms.Label label42 = this.Label47;
		size = new System.Drawing.Size(45, 13);
		label42.Size = size;
		this.Label47.TabIndex = 4;
		this.Label47.Text = "Fuente";
		this.PEncL.BackColor = System.Drawing.Color.Transparent;
		this.PEncL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncL.Controls.Add(this._CHIniL);
		this.PEncL.Controls.Add(this.Label40);
		this.PEncL.Controls.Add(this.TBSiglaL);
		this.PEncL.Controls.Add(this.Label33);
		this.PEncL.Controls.Add(this.Label34);
		this.PEncL.Controls.Add(this.Label35);
		this.PEncL.Controls.Add(this.CBUbicacionL);
		this.PEncL.Controls.Add(this._CBAnchoL);
		this.PEncL.Controls.Add(this._CBAltoL);
		this.PEncL.Controls.Add(this._CBEfectoL);
		this.PEncL.Controls.Add(this.Label36);
		this.PEncL.Controls.Add(this.Label8);
		this.PEncL.Controls.Add(this.Label9);
		this.PEncL.Controls.Add(this.TBYL);
		this.PEncL.Controls.Add(this._CHVisibleL);
		this.PEncL.Controls.Add(this.TBContenidoL);
		this.PEncL.Controls.Add(this.TBXL);
		this.PEncL.Controls.Add(this._CBTipoL);
		this.PEncL.Controls.Add(this._CBTamanoL);
		this.PEncL.Controls.Add(this.Label37);
		this.PEncL.Controls.Add(this.Label38);
		this.PEncL.Controls.Add(this._CBFuenteL);
		this.PEncL.Controls.Add(this.Label39);
		System.Windows.Forms.Panel pEncL = this.PEncL;
		location = new System.Drawing.Point(16, 430);
		pEncL.Location = location;
		this.PEncL.Name = "PEncL";
		System.Windows.Forms.Panel pEncL2 = this.PEncL;
		size = new System.Drawing.Size(339, 173);
		pEncL2.Size = size;
		this.PEncL.TabIndex = 257;
		this.PEncL.Visible = false;
		this._CHIniL.AutoSize = true;
		System.Windows.Forms.CheckBox cHIniL = this._CHIniL;
		location = new System.Drawing.Point(80, 152);
		cHIniL.Location = location;
		this._CHIniL.Name = "CHIniL";
		System.Windows.Forms.CheckBox cHIniL2 = this._CHIniL;
		size = new System.Drawing.Size(149, 17);
		cHIniL2.Size = size;
		this._CHIniL.TabIndex = 143;
		this._CHIniL.Text = "ubicar en nueva línea";
		this._CHIniL.UseVisualStyleBackColor = true;
		this.Label40.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label40;
		location = new System.Drawing.Point(227, 34);
		label43.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label44 = this.Label40;
		size = new System.Drawing.Size(35, 13);
		label44.Size = size;
		this.Label40.TabIndex = 142;
		this.Label40.Text = "Sigla";
		this.TBSiglaL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSiglaL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSiglaL = this.TBSiglaL;
		location = new System.Drawing.Point(268, 32);
		tBSiglaL.Location = location;
		this.TBSiglaL.MaxLength = 50;
		this.TBSiglaL.Name = "TBSiglaL";
		this.TBSiglaL.ReadOnly = true;
		System.Windows.Forms.TextBox tBSiglaL2 = this.TBSiglaL;
		size = new System.Drawing.Size(55, 21);
		tBSiglaL2.Size = size;
		this.TBSiglaL.TabIndex = 141;
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label33;
		location = new System.Drawing.Point(193, 129);
		label45.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label46 = this.Label33;
		size = new System.Drawing.Size(29, 13);
		label46.Size = size;
		this.Label33.TabIndex = 140;
		this.Label33.Text = "Alto";
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label34;
		location = new System.Drawing.Point(9, 129);
		label47.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label48 = this.Label34;
		size = new System.Drawing.Size(42, 13);
		label48.Size = size;
		this.Label34.TabIndex = 139;
		this.Label34.Text = "Ancho";
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label35;
		location = new System.Drawing.Point(193, 105);
		label49.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label50 = this.Label35;
		size = new System.Drawing.Size(31, 13);
		label50.Size = size;
		this.Label35.TabIndex = 138;
		this.Label35.Text = "Pos.";
		this.Label35.Visible = false;
		this.CBUbicacionL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBUbicacionL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBUbicacionL.FormattingEnabled = true;
		this.CBUbicacionL.Items.AddRange(new object[2] { "Abajo", "Al lado" });
		System.Windows.Forms.ComboBox cBUbicacionL = this.CBUbicacionL;
		location = new System.Drawing.Point(230, 101);
		cBUbicacionL.Location = location;
		this.CBUbicacionL.Name = "CBUbicacionL";
		System.Windows.Forms.ComboBox cBUbicacionL2 = this.CBUbicacionL;
		size = new System.Drawing.Size(94, 21);
		cBUbicacionL2.Size = size;
		this.CBUbicacionL.TabIndex = 137;
		this.CBUbicacionL.Visible = false;
		this._CBAnchoL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAnchoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBAnchoL.FormattingEnabled = true;
		this._CBAnchoL.Items.AddRange(new object[41]
		{
			"1", "1.5", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
			"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
			"40"
		});
		System.Windows.Forms.ComboBox cBAnchoL = this._CBAnchoL;
		location = new System.Drawing.Point(80, 126);
		cBAnchoL.Location = location;
		this._CBAnchoL.Name = "CBAnchoL";
		System.Windows.Forms.ComboBox cBAnchoL2 = this._CBAnchoL;
		size = new System.Drawing.Size(52, 21);
		cBAnchoL2.Size = size;
		this._CBAnchoL.TabIndex = 136;
		this._CBAltoL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAltoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBAltoL.FormattingEnabled = true;
		this._CBAltoL.Items.AddRange(new object[40]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31", "32", "33", "34", "35", "36", "37", "38", "39", "40"
		});
		System.Windows.Forms.ComboBox cBAltoL = this._CBAltoL;
		location = new System.Drawing.Point(230, 125);
		cBAltoL.Location = location;
		this._CBAltoL.Name = "CBAltoL";
		System.Windows.Forms.ComboBox cBAltoL2 = this._CBAltoL;
		size = new System.Drawing.Size(52, 21);
		cBAltoL2.Size = size;
		this._CBAltoL.TabIndex = 135;
		this._CBEfectoL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEfectoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEfectoL.FormattingEnabled = true;
		this._CBEfectoL.Items.AddRange(new object[4] { "", "línea", "líneas", "enmarcado" });
		System.Windows.Forms.ComboBox cBEfectoL = this._CBEfectoL;
		location = new System.Drawing.Point(80, 102);
		cBEfectoL.Location = location;
		this._CBEfectoL.Name = "CBEfectoL";
		System.Windows.Forms.ComboBox cBEfectoL2 = this._CBEfectoL;
		size = new System.Drawing.Size(94, 21);
		cBEfectoL2.Size = size;
		this._CBEfectoL.TabIndex = 134;
		this.Label36.AutoSize = true;
		this.Label36.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label36;
		location = new System.Drawing.Point(9, 105);
		label51.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label52 = this.Label36;
		size = new System.Drawing.Size(42, 13);
		label52.Size = size;
		this.Label36.TabIndex = 133;
		this.Label36.Text = "Efecto";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label8;
		location = new System.Drawing.Point(121, 10);
		label53.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label54 = this.Label8;
		size = new System.Drawing.Size(14, 13);
		label54.Size = size;
		this.Label8.TabIndex = 89;
		this.Label8.Text = "Y";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label9;
		location = new System.Drawing.Point(76, 10);
		label55.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label56 = this.Label9;
		size = new System.Drawing.Size(15, 13);
		label56.Size = size;
		this.Label9.TabIndex = 88;
		this.Label9.Text = "X";
		this.TBYL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYL = this.TBYL;
		location = new System.Drawing.Point(136, 7);
		tBYL.Location = location;
		this.TBYL.MaxLength = 2;
		this.TBYL.Name = "TBYL";
		this.TBYL.ReadOnly = true;
		System.Windows.Forms.TextBox tBYL2 = this.TBYL;
		size = new System.Drawing.Size(25, 21);
		tBYL2.Size = size;
		this.TBYL.TabIndex = 87;
		this.TBYL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleL.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleL = this._CHVisibleL;
		location = new System.Drawing.Point(268, 152);
		cHVisibleL.Location = location;
		this._CHVisibleL.Name = "CHVisibleL";
		System.Windows.Forms.CheckBox cHVisibleL2 = this._CHVisibleL;
		size = new System.Drawing.Size(62, 17);
		cHVisibleL2.Size = size;
		this._CHVisibleL.TabIndex = 86;
		this._CHVisibleL.Text = "visible";
		this._CHVisibleL.UseVisualStyleBackColor = true;
		this.TBContenidoL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBContenidoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoL = this.TBContenidoL;
		location = new System.Drawing.Point(79, 32);
		tBContenidoL.Location = location;
		this.TBContenidoL.MaxLength = 50;
		this.TBContenidoL.Name = "TBContenidoL";
		this.TBContenidoL.ReadOnly = true;
		System.Windows.Forms.TextBox tBContenidoL2 = this.TBContenidoL;
		size = new System.Drawing.Size(144, 21);
		tBContenidoL2.Size = size;
		this.TBContenidoL.TabIndex = 84;
		this.TBXL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXL = this.TBXL;
		location = new System.Drawing.Point(92, 7);
		tBXL.Location = location;
		this.TBXL.MaxLength = 2;
		this.TBXL.Name = "TBXL";
		this.TBXL.ReadOnly = true;
		System.Windows.Forms.TextBox tBXL2 = this.TBXL;
		size = new System.Drawing.Size(25, 21);
		tBXL2.Size = size;
		this.TBXL.TabIndex = 83;
		this.TBXL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoL.FormattingEnabled = true;
		this._CBTipoL.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoL = this._CBTipoL;
		location = new System.Drawing.Point(179, 57);
		cBTipoL.Location = location;
		this._CBTipoL.Name = "CBTipoL";
		System.Windows.Forms.ComboBox cBTipoL2 = this._CBTipoL;
		size = new System.Drawing.Size(85, 21);
		cBTipoL2.Size = size;
		this._CBTipoL.TabIndex = 82;
		this._CBTamanoL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoL.FormattingEnabled = true;
		this._CBTamanoL.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoL = this._CBTamanoL;
		location = new System.Drawing.Point(271, 57);
		cBTamanoL.Location = location;
		this._CBTamanoL.Name = "CBTamanoL";
		System.Windows.Forms.ComboBox cBTamanoL2 = this._CBTamanoL;
		size = new System.Drawing.Size(52, 21);
		cBTamanoL2.Size = size;
		this._CBTamanoL.TabIndex = 73;
		this.Label37.AutoSize = true;
		this.Label37.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label37;
		location = new System.Drawing.Point(8, 35);
		label57.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label58 = this.Label37;
		size = new System.Drawing.Size(65, 13);
		label58.Size = size;
		this.Label37.TabIndex = 72;
		this.Label37.Text = "Contenido";
		this.Label38.AutoSize = true;
		this.Label38.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label38;
		location = new System.Drawing.Point(8, 10);
		label59.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label60 = this.Label38;
		size = new System.Drawing.Size(53, 13);
		label60.Size = size;
		this.Label38.TabIndex = 71;
		this.Label38.Text = "Posición";
		this._CBFuenteL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteL.FormattingEnabled = true;
		this._CBFuenteL.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteL = this._CBFuenteL;
		location = new System.Drawing.Point(79, 57);
		cBFuenteL.Location = location;
		this._CBFuenteL.Name = "CBFuenteL";
		System.Windows.Forms.ComboBox cBFuenteL2 = this._CBFuenteL;
		size = new System.Drawing.Size(94, 21);
		cBFuenteL2.Size = size;
		this._CBFuenteL.TabIndex = 5;
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label39;
		location = new System.Drawing.Point(8, 60);
		label61.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label62 = this.Label39;
		size = new System.Drawing.Size(45, 13);
		label62.Size = size;
		this.Label39.TabIndex = 4;
		this.Label39.Text = "Fuente";
		this._CHNoVisibles.AutoSize = true;
		this._CHNoVisibles.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHNoVisibles = this._CHNoVisibles;
		location = new System.Drawing.Point(27, 611);
		cHNoVisibles.Location = location;
		this._CHNoVisibles.Name = "CHNoVisibles";
		System.Windows.Forms.CheckBox cHNoVisibles2 = this._CHNoVisibles;
		size = new System.Drawing.Size(86, 17);
		cHNoVisibles2.Size = size;
		this._CHNoVisibles.TabIndex = 258;
		this._CHNoVisibles.Text = "no visibles";
		this._CHNoVisibles.UseVisualStyleBackColor = false;
		this.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label63 = this.Label6;
		location = new System.Drawing.Point(27, 67);
		label63.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label64 = this.Label6;
		size = new System.Drawing.Size(46, 20);
		label64.Size = size;
		this.Label6.TabIndex = 259;
		this.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label65 = this.Label10;
		location = new System.Drawing.Point(72, 67);
		label65.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label66 = this.Label10;
		size = new System.Drawing.Size(46, 20);
		label66.Size = size;
		this.Label10.TabIndex = 260;
		this.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label67 = this.Label11;
		location = new System.Drawing.Point(117, 67);
		label67.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label68 = this.Label11;
		size = new System.Drawing.Size(46, 20);
		label68.Size = size;
		this.Label11.TabIndex = 261;
		this.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label69 = this.Label12;
		location = new System.Drawing.Point(162, 67);
		label69.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label70 = this.Label12;
		size = new System.Drawing.Size(46, 20);
		label70.Size = size;
		this.Label12.TabIndex = 262;
		this.Label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label71 = this.Label13;
		location = new System.Drawing.Point(207, 67);
		label71.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label72 = this.Label13;
		size = new System.Drawing.Size(46, 20);
		label72.Size = size;
		this.Label13.TabIndex = 263;
		this.Label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label73 = this.Label14;
		location = new System.Drawing.Point(252, 67);
		label73.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label74 = this.Label14;
		size = new System.Drawing.Size(46, 20);
		label74.Size = size;
		this.Label14.TabIndex = 264;
		this.Label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label75 = this.Label20;
		location = new System.Drawing.Point(522, 67);
		label75.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label76 = this.Label20;
		size = new System.Drawing.Size(46, 20);
		label76.Size = size;
		this.Label20.TabIndex = 270;
		this.Label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label77 = this.Label21;
		location = new System.Drawing.Point(477, 67);
		label77.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label78 = this.Label21;
		size = new System.Drawing.Size(46, 20);
		label78.Size = size;
		this.Label21.TabIndex = 269;
		this.Label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label79 = this.Label22;
		location = new System.Drawing.Point(432, 67);
		label79.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label80 = this.Label22;
		size = new System.Drawing.Size(46, 20);
		label80.Size = size;
		this.Label22.TabIndex = 268;
		this.Label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label81 = this.Label23;
		location = new System.Drawing.Point(387, 67);
		label81.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label82 = this.Label23;
		size = new System.Drawing.Size(46, 20);
		label82.Size = size;
		this.Label23.TabIndex = 267;
		this.Label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label83 = this.Label24;
		location = new System.Drawing.Point(342, 67);
		label83.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label84 = this.Label24;
		size = new System.Drawing.Size(46, 20);
		label84.Size = size;
		this.Label24.TabIndex = 266;
		this.Label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label85 = this.Label25;
		location = new System.Drawing.Point(297, 67);
		label85.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label86 = this.Label25;
		size = new System.Drawing.Size(46, 20);
		label86.Size = size;
		this.Label25.TabIndex = 265;
		this.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label87 = this.Label26;
		location = new System.Drawing.Point(702, 67);
		label87.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label88 = this.Label26;
		size = new System.Drawing.Size(46, 20);
		label88.Size = size;
		this.Label26.TabIndex = 274;
		this.Label27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label89 = this.Label27;
		location = new System.Drawing.Point(657, 67);
		label89.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label90 = this.Label27;
		size = new System.Drawing.Size(46, 20);
		label90.Size = size;
		this.Label27.TabIndex = 273;
		this.Label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label91 = this.Label28;
		location = new System.Drawing.Point(612, 67);
		label91.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label92 = this.Label28;
		size = new System.Drawing.Size(46, 20);
		label92.Size = size;
		this.Label28.TabIndex = 272;
		this.Label29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label93 = this.Label29;
		location = new System.Drawing.Point(567, 67);
		label93.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label94 = this.Label29;
		size = new System.Drawing.Size(46, 20);
		label94.Size = size;
		this.Label29.TabIndex = 271;
		this.Label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label95 = this.Label30;
		location = new System.Drawing.Point(747, 67);
		label95.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label96 = this.Label30;
		size = new System.Drawing.Size(46, 20);
		label96.Size = size;
		this.Label30.TabIndex = 275;
		this.Label31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label97 = this.Label31;
		location = new System.Drawing.Point(792, 67);
		label97.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label98 = this.Label31;
		size = new System.Drawing.Size(46, 20);
		label98.Size = size;
		this.Label31.TabIndex = 276;
		this.Label32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label99 = this.Label32;
		location = new System.Drawing.Point(837, 67);
		label99.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label100 = this.Label32;
		size = new System.Drawing.Size(46, 20);
		label100.Size = size;
		this.Label32.TabIndex = 277;
		System.Windows.Forms.Button bIgualar = this._BIgualar;
		location = new System.Drawing.Point(594, 652);
		bIgualar.Location = location;
		this._BIgualar.Name = "BIgualar";
		System.Windows.Forms.Button bIgualar2 = this._BIgualar;
		size = new System.Drawing.Size(120, 22);
		bIgualar2.Size = size;
		this._BIgualar.TabIndex = 278;
		this._BIgualar.Text = "Igualar y Aceptar";
		this._BIgualar.UseVisualStyleBackColor = true;
		this.Label42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label101 = this.Label42;
		location = new System.Drawing.Point(9, 143);
		label101.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label102 = this.Label42;
		size = new System.Drawing.Size(19, 20);
		label102.Size = size;
		this.Label42.TabIndex = 279;
		this.Label43.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label103 = this.Label43;
		location = new System.Drawing.Point(9, 162);
		label103.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label104 = this.Label43;
		size = new System.Drawing.Size(19, 20);
		label104.Size = size;
		this.Label43.TabIndex = 280;
		this.Label44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label105 = this.Label44;
		location = new System.Drawing.Point(9, 181);
		label105.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label106 = this.Label44;
		size = new System.Drawing.Size(19, 20);
		label106.Size = size;
		this.Label44.TabIndex = 281;
		this.Label50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label107 = this.Label50;
		location = new System.Drawing.Point(9, 200);
		label107.Location = location;
		this.Label50.Name = "Label50";
		System.Windows.Forms.Label label108 = this.Label50;
		size = new System.Drawing.Size(19, 20);
		label108.Size = size;
		this.Label50.TabIndex = 282;
		this.Label51.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label109 = this.Label51;
		location = new System.Drawing.Point(9, 219);
		label109.Location = location;
		this.Label51.Name = "Label51";
		System.Windows.Forms.Label label110 = this.Label51;
		size = new System.Drawing.Size(19, 20);
		label110.Size = size;
		this.Label51.TabIndex = 283;
		this.Label52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label111 = this.Label52;
		location = new System.Drawing.Point(9, 238);
		label111.Location = location;
		this.Label52.Name = "Label52";
		System.Windows.Forms.Label label112 = this.Label52;
		size = new System.Drawing.Size(19, 20);
		label112.Size = size;
		this.Label52.TabIndex = 284;
		this.Label53.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label113 = this.Label53;
		location = new System.Drawing.Point(9, 257);
		label113.Location = location;
		this.Label53.Name = "Label53";
		System.Windows.Forms.Label label114 = this.Label53;
		size = new System.Drawing.Size(19, 20);
		label114.Size = size;
		this.Label53.TabIndex = 285;
		this.Label54.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label115 = this.Label54;
		location = new System.Drawing.Point(9, 276);
		label115.Location = location;
		this.Label54.Name = "Label54";
		System.Windows.Forms.Label label116 = this.Label54;
		size = new System.Drawing.Size(19, 20);
		label116.Size = size;
		this.Label54.TabIndex = 286;
		this.Label55.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label117 = this.Label55;
		location = new System.Drawing.Point(9, 295);
		label117.Location = location;
		this.Label55.Name = "Label55";
		System.Windows.Forms.Label label118 = this.Label55;
		size = new System.Drawing.Size(19, 20);
		label118.Size = size;
		this.Label55.TabIndex = 287;
		this.Label56.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label119 = this.Label56;
		location = new System.Drawing.Point(9, 314);
		label119.Location = location;
		this.Label56.Name = "Label56";
		System.Windows.Forms.Label label120 = this.Label56;
		size = new System.Drawing.Size(19, 20);
		label120.Size = size;
		this.Label56.TabIndex = 288;
		this.Label57.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label121 = this.Label57;
		location = new System.Drawing.Point(9, 333);
		label121.Location = location;
		this.Label57.Name = "Label57";
		System.Windows.Forms.Label label122 = this.Label57;
		size = new System.Drawing.Size(19, 20);
		label122.Size = size;
		this.Label57.TabIndex = 289;
		this.Label58.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label123 = this.Label58;
		location = new System.Drawing.Point(9, 352);
		label123.Location = location;
		this.Label58.Name = "Label58";
		System.Windows.Forms.Label label124 = this.Label58;
		size = new System.Drawing.Size(19, 20);
		label124.Size = size;
		this.Label58.TabIndex = 290;
		this.Label59.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label125 = this.Label59;
		location = new System.Drawing.Point(9, 371);
		label125.Location = location;
		this.Label59.Name = "Label59";
		System.Windows.Forms.Label label126 = this.Label59;
		size = new System.Drawing.Size(19, 20);
		label126.Size = size;
		this.Label59.TabIndex = 291;
		System.Windows.Forms.Button bReubicar = this._BReubicar;
		location = new System.Drawing.Point(361, 652);
		bReubicar.Location = location;
		this._BReubicar.Name = "BReubicar";
		System.Windows.Forms.Button bReubicar2 = this._BReubicar;
		size = new System.Drawing.Size(69, 22);
		bReubicar2.Size = size;
		this._BReubicar.TabIndex = 292;
		this._BReubicar.Text = "ReUbicar";
		this._BReubicar.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(939, 686);
		this.ClientSize = size;
		this.Controls.Add(this._BReubicar);
		this.Controls.Add(this.Label59);
		this.Controls.Add(this.Label58);
		this.Controls.Add(this.Label57);
		this.Controls.Add(this.Label56);
		this.Controls.Add(this.Label55);
		this.Controls.Add(this.Label54);
		this.Controls.Add(this.Label53);
		this.Controls.Add(this.Label52);
		this.Controls.Add(this.Label51);
		this.Controls.Add(this.Label50);
		this.Controls.Add(this.Label44);
		this.Controls.Add(this.Label43);
		this.Controls.Add(this.Label42);
		this.Controls.Add(this._BIgualar);
		this.Controls.Add(this._Panel1);
		this.Controls.Add(this.Label32);
		this.Controls.Add(this.Label31);
		this.Controls.Add(this.Label30);
		this.Controls.Add(this.Label26);
		this.Controls.Add(this.Label27);
		this.Controls.Add(this.Label28);
		this.Controls.Add(this.Label29);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.Label21);
		this.Controls.Add(this.Label22);
		this.Controls.Add(this.Label23);
		this.Controls.Add(this.Label24);
		this.Controls.Add(this.Label25);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this._CHNoVisibles);
		this.Controls.Add(this.PEncL);
		this.Controls.Add(this.PEncR);
		this.Controls.Add(this.LPropiedades);
		this.Controls.Add(this.txbY);
		this.Controls.Add(this.txbX);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.LCodigo);
		this.Controls.Add(this.LExamen);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label19);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.Label16);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_FormatoPlanilla";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "[Formato Planilla de Trabajo]";
		this._Panel1.ResumeLayout(false);
		this.PEncR.ResumeLayout(false);
		this.PEncR.PerformLayout();
		this.PEncL.ResumeLayout(false);
		this.PEncL.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void FormatoPantalla_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
	}

	private void Ventana_FormatoPantalla_Activated(object sender, EventArgs e)
	{
		LeerExamenes(LCodigo.Text);
		CHNoVisibles.Checked = false;
	}

	private void FormatoPantalla_FormClosed(object sender, FormClosedEventArgs e)
	{
		Hide();
	}

	private void FormatoPantalla_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 27)
		{
			Hide();
		}
	}

	private void LeerExamenes(string codigo)
	{
		OcultarElementos();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + codigo + "' ORDER BY ingresox", oleDbConnection);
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
				int num = 1;
				while (oleDbDataReader.Read())
				{
					elemento = Conversions.ToInteger(oleDbDataReader["elemento"]);
					string text = oleDbDataReader["tipo"].ToString();
					string left = oleDbDataReader["texto1"].ToString();
					if (!((Operators.CompareString(text, "Prestación", TextCompare: false) == 0) | (Operators.CompareString(text, "Característica", TextCompare: false) == 0) | (Operators.CompareString(text, "Antibiótico", TextCompare: false) == 0) | ((Operators.CompareString(text, "Literal", TextCompare: false) == 0) & ((Operators.CompareString(left, "Título", TextCompare: false) == 0) | (Operators.CompareString(left, "SubTítulo", TextCompare: false) == 0)))))
					{
						continue;
					}
					elementos = (int[])Utils.CopyArray(elementos, new int[num + 1]);
					tipoelemento = (string[])Utils.CopyArray(tipoelemento, new string[num + 1]);
					ingresox = (byte[])Utils.CopyArray(ingresox, new byte[num + 1]);
					ingresoy = (byte[])Utils.CopyArray(ingresoy, new byte[num + 1]);
					zvisible = (byte[])Utils.CopyArray(zvisible, new byte[num + 1]);
					zparam = (string[])Utils.CopyArray(zparam, new string[num + 1]);
					zconten = (string[])Utils.CopyArray(zconten, new string[num + 1]);
					ztipo = (string[])Utils.CopyArray(ztipo, new string[num + 1]);
					zfuente = (string[])Utils.CopyArray(zfuente, new string[num + 1]);
					ztam = (byte[])Utils.CopyArray(ztam, new byte[num + 1]);
					zefecto = (byte[])Utils.CopyArray(zefecto, new byte[num + 1]);
					zpos = (byte[])Utils.CopyArray(zpos, new byte[num + 1]);
					zancho = (byte[])Utils.CopyArray(zancho, new byte[num + 1]);
					zanchoh = (byte[])Utils.CopyArray(zanchoh, new byte[num + 1]);
					zanchov = (byte[])Utils.CopyArray(zanchov, new byte[num + 1]);
					zalto = (byte[])Utils.CopyArray(zalto, new byte[num + 1]);
					zaltoh = (byte[])Utils.CopyArray(zaltoh, new byte[num + 1]);
					zaltov = (byte[])Utils.CopyArray(zaltov, new byte[num + 1]);
					zres = (byte[])Utils.CopyArray(zres, new byte[num + 1]);
					zini = (byte[])Utils.CopyArray(zini, new byte[num + 1]);
					elementos[num] = elemento;
					tipoelemento[num] = Strings.Mid(text, 1, 1);
					string str = Conversions.ToInteger(oleDbDataReader["ingresox"]).ToString("0000");
					ingresox[num] = (byte)Conversions.ToInteger(Strings.Mid(str, 3, 2));
					ingresoy[num] = (byte)Conversions.ToInteger(Strings.Mid(str, 1, 2));
					string str2 = oleDbDataReader["texto5"].ToString();
					ztipo[num] = Strings.Mid(str2, 1, 10).Trim();
					zfuente[num] = Strings.Mid(str2, 11, 10).Trim();
					if (Operators.CompareString(Strings.Mid(str2, 21, 2), "", TextCompare: false) == 0)
					{
						ztam[num] = 10;
					}
					else
					{
						ztam[num] = Conversions.ToByte(Strings.Mid(str2, 21, 2));
					}
					if (Operators.CompareString(tipoelemento[num], "L", TextCompare: false) == 0)
					{
						zparam[num] = oleDbDataReader["texto2"].ToString();
						zconten[num] = SiglaDe("L", oleDbDataReader["texto2"].ToString(), oleDbDataReader["texto1"].ToString());
						if (Operators.CompareString(Strings.Mid(str2, 23, 1), "", TextCompare: false) == 0)
						{
							zefecto[num] = 0;
						}
						else
						{
							zefecto[num] = Conversions.ToByte(Strings.Mid(str2, 23, 1));
						}
						if (Operators.CompareString(Strings.Mid(str2, 25, 2), "", TextCompare: false) == 0)
						{
							zancho[num] = 1;
						}
						else
						{
							zancho[num] = Conversions.ToByte(Strings.Mid(str2, 25, 2));
						}
						if (Operators.CompareString(Strings.Mid(str2, 27, 2), "", TextCompare: false) == 0)
						{
							zalto[num] = 1;
						}
						else
						{
							zalto[num] = Conversions.ToByte(Strings.Mid(str2, 27, 2));
						}
					}
					else
					{
						zparam[num] = CompactoDe(tipoelemento[num], oleDbDataReader["texto1"].ToString());
						zconten[num] = SiglaDe(tipoelemento[num], oleDbDataReader["texto1"].ToString());
						if (Operators.CompareString(Strings.Mid(str2, 23, 1), "", TextCompare: false) == 0)
						{
							zefecto[num] = 0;
						}
						else
						{
							zefecto[num] = Conversions.ToByte(Strings.Mid(str2, 23, 1));
						}
						if (Operators.CompareString(Strings.Mid(str2, 25, 2), "", TextCompare: false) == 0)
						{
							zanchoh[num] = 1;
						}
						else
						{
							zanchoh[num] = Conversions.ToByte(Strings.Mid(str2, 25, 2));
						}
						if (Operators.CompareString(Strings.Mid(str2, 27, 2), "", TextCompare: false) == 0)
						{
							zaltoh[num] = 1;
						}
						else
						{
							zaltoh[num] = Conversions.ToByte(Strings.Mid(str2, 27, 2));
						}
						if (Operators.CompareString(Strings.Mid(str2, 29, 1), "", TextCompare: false) == 0)
						{
							zres[num] = 0;
						}
						else
						{
							zres[num] = Conversions.ToByte(Strings.Mid(str2, 29, 1));
						}
						if (Operators.CompareString(Strings.Mid(str2, 30, 1), "", TextCompare: false) == 0)
						{
							zini[num] = 0;
						}
						else
						{
							zini[num] = Conversions.ToByte(Strings.Mid(str2, 30, 1));
						}
						if (Operators.CompareString(Strings.Mid(str2, 31, 2), "", TextCompare: false) == 0)
						{
							zanchov[num] = zanchoh[num];
						}
						else
						{
							zanchov[num] = Conversions.ToByte(Strings.Mid(str2, 31, 2));
						}
						if (Operators.CompareString(Strings.Mid(str2, 33, 2), "", TextCompare: false) == 0)
						{
							zaltov[num] = zanchoh[num];
						}
						else
						{
							zaltov[num] = Conversions.ToByte(Strings.Mid(str2, 33, 2));
						}
					}
					zvisible[num] = (byte)Conversions.ToInteger(oleDbDataReader["numero2"]);
					if (zvisible[num] == byte.MaxValue)
					{
						zvisible[num] = 3;
					}
					if (zvisible[num] > 0)
					{
						MostrarElemento(num, ingresox[num], ingresoy[num], zconten[num]);
					}
					num++;
				}
				numero = num - 1;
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
		}
	}

	private void MostrarElemento(int item, byte corX, byte corY, string nombre)
	{
		checked
		{
			int num = (corX - 1) * 45;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			switch (item)
			{
			case 1:
			{
				Button001.Visible = true;
				Button button36 = Button001;
				Point location = new Point(num, num2);
				button36.Location = location;
				Button001.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button001.Text = nombre;
				}
				break;
			}
			case 2:
			{
				Button002.Visible = true;
				Button button4 = Button002;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button002.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button002.Text = nombre;
				}
				break;
			}
			case 3:
			{
				Button003.Visible = true;
				Button button20 = Button003;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button003.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button003.Text = nombre;
				}
				break;
			}
			case 4:
			{
				Button004.Visible = true;
				Button button44 = Button004;
				Point location = new Point(num, num2);
				button44.Location = location;
				Button004.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button004.Text = nombre;
				}
				break;
			}
			case 5:
			{
				Button005.Visible = true;
				Button button28 = Button005;
				Point location = new Point(num, num2);
				button28.Location = location;
				Button005.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button005.Text = nombre;
				}
				break;
			}
			case 6:
			{
				Button006.Visible = true;
				Button button12 = Button006;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button006.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button006.Text = nombre;
				}
				break;
			}
			case 7:
			{
				Button007.Visible = true;
				Button button48 = Button007;
				Point location = new Point(num, num2);
				button48.Location = location;
				Button007.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button007.Text = nombre;
				}
				break;
			}
			case 8:
			{
				Button008.Visible = true;
				Button button40 = Button008;
				Point location = new Point(num, num2);
				button40.Location = location;
				Button008.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button008.Text = nombre;
				}
				break;
			}
			case 9:
			{
				Button009.Visible = true;
				Button button32 = Button009;
				Point location = new Point(num, num2);
				button32.Location = location;
				Button009.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button009.Text = nombre;
				}
				break;
			}
			case 10:
			{
				Button010.Visible = true;
				Button button24 = Button010;
				Point location = new Point(num, num2);
				button24.Location = location;
				Button010.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button010.Text = nombre;
				}
				break;
			}
			case 11:
			{
				Button011.Visible = true;
				Button button16 = Button011;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button011.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button011.Text = nombre;
				}
				break;
			}
			case 12:
			{
				Button012.Visible = true;
				Button button8 = Button012;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button012.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button012.Text = nombre;
				}
				break;
			}
			case 13:
			{
				Button013.Visible = true;
				Button button50 = Button013;
				Point location = new Point(num, num2);
				button50.Location = location;
				Button013.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button013.Text = nombre;
				}
				break;
			}
			case 14:
			{
				Button014.Visible = true;
				Button button46 = Button014;
				Point location = new Point(num, num2);
				button46.Location = location;
				Button014.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button014.Text = nombre;
				}
				break;
			}
			case 15:
			{
				Button015.Visible = true;
				Button button42 = Button015;
				Point location = new Point(num, num2);
				button42.Location = location;
				Button015.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button015.Text = nombre;
				}
				break;
			}
			case 16:
			{
				Button016.Visible = true;
				Button button38 = Button016;
				Point location = new Point(num, num2);
				button38.Location = location;
				Button016.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button016.Text = nombre;
				}
				break;
			}
			case 17:
			{
				Button017.Visible = true;
				Button button34 = Button017;
				Point location = new Point(num, num2);
				button34.Location = location;
				Button017.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button017.Text = nombre;
				}
				break;
			}
			case 18:
			{
				Button018.Visible = true;
				Button button30 = Button018;
				Point location = new Point(num, num2);
				button30.Location = location;
				Button018.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button018.Text = nombre;
				}
				break;
			}
			case 19:
			{
				Button019.Visible = true;
				Button button26 = Button019;
				Point location = new Point(num, num2);
				button26.Location = location;
				Button019.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button019.Text = nombre;
				}
				break;
			}
			case 20:
			{
				Button020.Visible = true;
				Button button22 = Button020;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button020.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button020.Text = nombre;
				}
				break;
			}
			case 21:
			{
				Button021.Visible = true;
				Button button18 = Button021;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button021.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button021.Text = nombre;
				}
				break;
			}
			case 22:
			{
				Button022.Visible = true;
				Button button14 = Button022;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button022.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button022.Text = nombre;
				}
				break;
			}
			case 23:
			{
				Button023.Visible = true;
				Button button10 = Button023;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button023.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button023.Text = nombre;
				}
				break;
			}
			case 24:
			{
				Button024.Visible = true;
				Button button6 = Button024;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button024.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button024.Text = nombre;
				}
				break;
			}
			case 25:
			{
				Button025.Visible = true;
				Button button2 = Button025;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button025.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button025.Text = nombre;
				}
				break;
			}
			case 26:
			{
				Button026.Visible = true;
				Button button49 = Button026;
				Point location = new Point(num, num2);
				button49.Location = location;
				Button026.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button026.Text = nombre;
				}
				break;
			}
			case 27:
			{
				Button027.Visible = true;
				Button button47 = Button027;
				Point location = new Point(num, num2);
				button47.Location = location;
				Button027.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button027.Text = nombre;
				}
				break;
			}
			case 28:
			{
				Button028.Visible = true;
				Button button45 = Button028;
				Point location = new Point(num, num2);
				button45.Location = location;
				Button028.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button028.Text = nombre;
				}
				break;
			}
			case 29:
			{
				Button029.Visible = true;
				Button button43 = Button029;
				Point location = new Point(num, num2);
				button43.Location = location;
				Button029.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button029.Text = nombre;
				}
				break;
			}
			case 30:
			{
				Button030.Visible = true;
				Button button41 = Button030;
				Point location = new Point(num, num2);
				button41.Location = location;
				Button030.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button030.Text = nombre;
				}
				break;
			}
			case 31:
			{
				Button031.Visible = true;
				Button button39 = Button031;
				Point location = new Point(num, num2);
				button39.Location = location;
				Button031.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button031.Text = nombre;
				}
				break;
			}
			case 32:
			{
				Button032.Visible = true;
				Button button37 = Button032;
				Point location = new Point(num, num2);
				button37.Location = location;
				Button032.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button032.Text = nombre;
				}
				break;
			}
			case 33:
			{
				Button033.Visible = true;
				Button button35 = Button033;
				Point location = new Point(num, num2);
				button35.Location = location;
				Button033.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button033.Text = nombre;
				}
				break;
			}
			case 34:
			{
				Button034.Visible = true;
				Button button33 = Button034;
				Point location = new Point(num, num2);
				button33.Location = location;
				Button034.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button034.Text = nombre;
				}
				break;
			}
			case 35:
			{
				Button035.Visible = true;
				Button button31 = Button035;
				Point location = new Point(num, num2);
				button31.Location = location;
				Button035.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button035.Text = nombre;
				}
				break;
			}
			case 36:
			{
				Button036.Visible = true;
				Button button29 = Button036;
				Point location = new Point(num, num2);
				button29.Location = location;
				Button036.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button036.Text = nombre;
				}
				break;
			}
			case 37:
			{
				Button037.Visible = true;
				Button button27 = Button037;
				Point location = new Point(num, num2);
				button27.Location = location;
				Button037.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button037.Text = nombre;
				}
				break;
			}
			case 38:
			{
				Button038.Visible = true;
				Button button25 = Button038;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button038.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button038.Text = nombre;
				}
				break;
			}
			case 39:
			{
				Button039.Visible = true;
				Button button23 = Button039;
				Point location = new Point(num, num2);
				button23.Location = location;
				Button039.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button039.Text = nombre;
				}
				break;
			}
			case 40:
			{
				Button040.Visible = true;
				Button button21 = Button040;
				Point location = new Point(num, num2);
				button21.Location = location;
				Button040.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button040.Text = nombre;
				}
				break;
			}
			case 41:
			{
				Button041.Visible = true;
				Button button19 = Button041;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button041.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button041.Text = nombre;
				}
				break;
			}
			case 42:
			{
				Button042.Visible = true;
				Button button17 = Button042;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button042.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button042.Text = nombre;
				}
				break;
			}
			case 43:
			{
				Button043.Visible = true;
				Button button15 = Button043;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button043.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button043.Text = nombre;
				}
				break;
			}
			case 44:
			{
				Button044.Visible = true;
				Button button13 = Button044;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button044.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button044.Text = nombre;
				}
				break;
			}
			case 45:
			{
				Button045.Visible = true;
				Button button11 = Button045;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button045.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button045.Text = nombre;
				}
				break;
			}
			case 46:
			{
				Button046.Visible = true;
				Button button9 = Button046;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button046.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button046.Text = nombre;
				}
				break;
			}
			case 47:
			{
				Button047.Visible = true;
				Button button7 = Button047;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button047.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button047.Text = nombre;
				}
				break;
			}
			case 48:
			{
				Button048.Visible = true;
				Button button5 = Button048;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button048.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button048.Text = nombre;
				}
				break;
			}
			case 49:
			{
				Button049.Visible = true;
				Button button3 = Button049;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button049.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button049.Text = nombre;
				}
				break;
			}
			case 50:
			{
				Button050.Visible = true;
				Button button = Button050;
				Point location = new Point(num, num2);
				button.Location = location;
				Button050.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button050.Text = nombre;
				}
				break;
			}
			}
		}
	}

	private void LeerComponente(int ele, string tipo)
	{
		LPropiedades.Text = "Propiedades de Elemento " + ele;
		Point location;
		if (Operators.CompareString(tipo, "L", TextCompare: false) == 0)
		{
			Panel pEncL = PEncL;
			location = new Point(361, 430);
			pEncL.Location = location;
			PEncL.Visible = true;
			PEncR.Visible = false;
			TBXL.Text = Strings.Format(ingresox[ele], "00");
			TBYL.Text = Strings.Format(ingresoy[ele], "00");
			TBContenidoL.Text = zparam[ele];
			TBSiglaL.Text = zconten[ele];
			CBFuenteL.Text = zfuente[ele];
			CBTipoL.Text = ztipo[ele];
			CBTamanoL.Text = Conversions.ToString(ztam[ele]);
			if (zefecto[ele] == 0)
			{
				CBEfectoL.Text = "";
			}
			if (zefecto[ele] == 1)
			{
				CBEfectoL.Text = "línea";
			}
			if (zefecto[ele] == 2)
			{
				CBEfectoL.Text = "enmarcado";
			}
			if (zefecto[ele] == 3)
			{
				CBEfectoL.Text = "líneas";
			}
			if (zancho[ele] == 95)
			{
				CBAnchoL.Text = "1.5";
			}
			else
			{
				CBAnchoL.Text = Conversions.ToString(zancho[ele]);
			}
			CBAltoL.Text = Conversions.ToString(zalto[ele]);
			if (zini[ele] == 1)
			{
				CHIniL.Checked = true;
			}
			else
			{
				CHIniL.Checked = false;
			}
			if (zvisible[ele] == 3)
			{
				CHVisibleL.Checked = true;
			}
			else
			{
				CHVisibleL.Checked = false;
			}
			return;
		}
		Panel pEncR = PEncR;
		location = new Point(361, 430);
		pEncR.Location = location;
		PEncL.Visible = false;
		PEncR.Visible = true;
		TBXR.Text = Strings.Format(ingresox[ele], "00");
		TBYR.Text = Strings.Format(ingresoy[ele], "00");
		TBParametroR.Text = zparam[ele];
		TBSiglaR.Text = zconten[ele];
		CBFuenteR.Text = zfuente[ele];
		CBTipoR.Text = ztipo[ele];
		CBTamanoR.Text = Conversions.ToString(ztam[ele]);
		if (zefecto[ele] == 0)
		{
			CBEfectoC.Text = "";
		}
		if (zefecto[ele] == 1)
		{
			CBEfectoC.Text = "línea";
		}
		if (zefecto[ele] == 2)
		{
			CBEfectoC.Text = "enmarcado";
		}
		if (zefecto[ele] == 3)
		{
			CBEfectoC.Text = "líneas";
		}
		CBAnchoCH.Text = Conversions.ToString(zanchoh[ele]);
		CBAnchoCV.Text = Conversions.ToString(zanchov[ele]);
		CBAltoCH.Text = Conversions.ToString(zaltoh[ele]);
		CBAltoCV.Text = Conversions.ToString(zaltov[ele]);
		if (zres[ele] == 1)
		{
			CHResC.Checked = true;
		}
		else
		{
			CHResC.Checked = false;
		}
		if (zini[ele] == 1)
		{
			CHIniR.Checked = true;
		}
		else
		{
			CHIniR.Checked = false;
		}
		if (zvisible[ele] == 0)
		{
			CHVisibleR.Checked = false;
			CHVisibleC.Checked = false;
		}
		if (zvisible[ele] == 1)
		{
			CHVisibleR.Checked = true;
			CHVisibleC.Checked = false;
		}
		if (zvisible[ele] == 2)
		{
			CHVisibleR.Checked = false;
			CHVisibleC.Checked = true;
		}
		if (zvisible[ele] == 3)
		{
			CHVisibleR.Checked = true;
			CHVisibleC.Checked = true;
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
			int num = (int)Math.Round(Conversion.Int((double)(e.X - 30 - Location.X) / 45.0));
			int num2 = (int)Math.Round(Conversion.Int((double)(e.Y - 115 - Location.Y) / 19.0));
			if (num > 19)
			{
				num = 19;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 > 15)
			{
				num2 = 15;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			string str = e.Data.GetData(DataFormats.Text).ToString();
			elemento = Conversions.ToInteger(Strings.Right(str, 3));
			ingresox[elemento] = (byte)(num + 1);
			ingresoy[elemento] = (byte)(num2 + 1);
			MostrarElemento(elemento, ingresox[elemento], ingresoy[elemento], "");
			LeerComponente(elemento, tipoelemento[elemento]);
		}
	}

	private void Buttons_MouseDown(object sender, MouseEventArgs e)
	{
		elemento = Conversions.ToInteger(Strings.Right(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString(), 3));
		if (e.Button == MouseButtons.Left)
		{
			LeerComponente(elemento, tipoelemento[elemento]);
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
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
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
				string text = "UPDATE examenesdetL SET ingresox= " + Conversions.ToString(ingresoy[num2] * 100 + ingresox[num2]) + ", numero2= " + Conversions.ToString(zvisible[num2]) + ", ";
				text = text + "texto5= '" + Strings.Left(ztipo[num2] + "          ", 10) + Strings.Left(zfuente[num2] + "          ", 10) + Strings.Format(ztam[num2], "00") + zefecto[num2] + zpos[num2];
				text = ((Operators.CompareString(tipoelemento[num2], "L", TextCompare: false) != 0) ? (text + Strings.Format(zanchoh[num2], "00") + Strings.Format(zaltoh[num2], "00") + zres[num2] + zini[num2] + Strings.Format(zanchov[num2], "00") + Strings.Format(zaltov[num2], "00") + "' ") : (text + Strings.Format(zancho[num2], "00") + Strings.Format(zalto[num2], "00") + zres[num2] + zini[num2] + "' "));
				text = text + "WHERE codigo= '" + LCodigo.Text + "' AND elemento= " + Conversions.ToString(elementos[num2]);
				OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num2++;
			}
			oleDbConnection.Close();
			Hide();
		}
	}

	private void BIgualar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Fijar fuente " + CBFuenteR.Text + ", tipo " + CBTipoR.Text + ", tamaño " + CBTamanoR.Text + ", efecto " + CBEfectoC.Text + ", ancho h. " + CBAnchoCH.Text + ", ancho v. " + CBAnchoCV.Text + " alto h. " + CBAltoCH.Text + " y alto v. " + CBAltoCV.Text + " para todos los elementos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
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
				if (PEncR.Visible)
				{
					ztipo[num2] = CBTipoR.Text;
					zfuente[num2] = CBFuenteR.Text;
					ztam[num2] = Conversions.ToByte(CBTamanoR.Text);
					if (Operators.CompareString(CBEfectoC.Text, "", TextCompare: false) == 0)
					{
						zefecto[num2] = 0;
					}
					if (Operators.CompareString(CBEfectoC.Text, "línea", TextCompare: false) == 0)
					{
						zefecto[num2] = 1;
					}
					if (Operators.CompareString(CBEfectoC.Text, "enmarcado", TextCompare: false) == 0)
					{
						zefecto[num2] = 2;
					}
					if (Operators.CompareString(CBEfectoC.Text, "líneas", TextCompare: false) == 0)
					{
						zefecto[num2] = 3;
					}
					zanchoh[num2] = Conversions.ToByte(CBAnchoCH.Text);
					zanchov[num2] = Conversions.ToByte(CBAnchoCV.Text);
					zaltoh[num2] = Conversions.ToByte(CBAltoCH.Text);
					zaltov[num2] = Conversions.ToByte(CBAltoCV.Text);
				}
				if (PEncL.Visible)
				{
					ztipo[num2] = CBTipoL.Text;
					zfuente[num2] = CBFuenteL.Text;
					ztam[num2] = Conversions.ToByte(CBTamanoL.Text);
					if (Operators.CompareString(CBEfectoL.Text, "", TextCompare: false) == 0)
					{
						zefecto[num2] = 0;
					}
					if (Operators.CompareString(CBEfectoL.Text, "línea", TextCompare: false) == 0)
					{
						zefecto[num2] = 1;
					}
					if (Operators.CompareString(CBEfectoL.Text, "enmarcado", TextCompare: false) == 0)
					{
						zefecto[num2] = 2;
					}
					if (Operators.CompareString(CBEfectoL.Text, "líneas", TextCompare: false) == 0)
					{
						zefecto[num2] = 3;
					}
					if (Operators.CompareString(CBAnchoL.Text, "1.5", TextCompare: false) == 0)
					{
						zancho[num2] = 95;
					}
					else
					{
						zancho[num2] = Conversions.ToByte(CBAnchoL.Text);
					}
					zalto[num2] = Conversions.ToByte(CBAltoL.Text);
				}
				string text = "UPDATE examenesdetL SET ingresox= " + Conversions.ToString(ingresoy[num2] * 100 + ingresox[num2]) + ", numero2= " + Conversions.ToString(zvisible[num2]) + ", ";
				text = text + "texto5= '" + Strings.Left(ztipo[num2] + "          ", 10) + Strings.Left(zfuente[num2] + "          ", 10) + Strings.Format(ztam[num2], "00") + zefecto[num2] + zpos[num2];
				text = ((Operators.CompareString(tipoelemento[num2], "L", TextCompare: false) != 0) ? (text + Strings.Format(zanchoh[num2], "00") + Strings.Format(zaltoh[num2], "00") + zres[num2] + zini[num2] + Strings.Format(zanchov[num2], "00") + Strings.Format(zaltov[num2], "00") + "' ") : (text + Strings.Format(zancho[num2], "00") + Strings.Format(zalto[num2], "00") + zres[num2] + zini[num2] + "' "));
				text = text + "WHERE codigo= '" + LCodigo.Text + "' AND elemento= " + Conversions.ToString(elementos[num2]);
				OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num2++;
			}
			oleDbConnection.Close();
			Hide();
		}
	}

	private void BReubicar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Reubicar posición de todos los elementos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		int num = 101;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num2 = numero;
		int num3 = 1;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				string cmdText = "UPDATE examenesdetL SET ingresox= " + Conversions.ToString(num) + " WHERE codigo= '" + LCodigo.Text + "' AND elemento= " + Conversions.ToString(elementos[num3]);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num++;
				if (num == 121)
				{
					num = 201;
				}
				if (num == 221)
				{
					num = 301;
				}
				num3++;
			}
			oleDbConnection.Close();
			Hide();
		}
	}

	private void BFuente_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Fijar fuente " + CBFuenteR.Text + ", tipo " + CBTipoR.Text + " y tamaño " + CBTamanoR.Text + " para todos los elementos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		int num = numero;
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			ztipo[num2] = CBTipoR.Text;
			zfuente[num2] = CBFuenteR.Text;
			ztam[num2] = Conversions.ToByte(CBTamanoR.Text);
			num2 = checked(num2 + 1);
		}
		MessageBox.Show("proceso finalizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BEfecto_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Fijar efecto " + CBEfectoC.Text + ", ancho h. " + CBAnchoCH.Text + ", ancho v. " + CBAnchoCV.Text + " alto h. " + CBAltoCH.Text + " y alto v. " + CBAltoCV.Text + " para todos los elementos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		int num = numero;
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			if (Operators.CompareString(tipoelemento[num2], "L", TextCompare: false) != 0)
			{
				if (Operators.CompareString(CBEfectoC.Text, "", TextCompare: false) == 0)
				{
					zefecto[num2] = 0;
				}
				if (Operators.CompareString(CBEfectoC.Text, "línea", TextCompare: false) == 0)
				{
					zefecto[num2] = 1;
				}
				if (Operators.CompareString(CBEfectoC.Text, "enmarcado", TextCompare: false) == 0)
				{
					zefecto[num2] = 2;
				}
				if (Operators.CompareString(CBEfectoC.Text, "líneas", TextCompare: false) == 0)
				{
					zefecto[num2] = 3;
				}
				zanchoh[num2] = Conversions.ToByte(CBAnchoCV.Text);
				zanchov[num2] = Conversions.ToByte(CBAnchoCH.Text);
				zaltoh[num2] = Conversions.ToByte(CBAltoCH.Text);
				zaltov[num2] = Conversions.ToByte(CBAltoCV.Text);
			}
			num2 = checked(num2 + 1);
		}
		MessageBox.Show("proceso finalizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void CBTipoL_SelectedIndexChanged(object sender, EventArgs e)
	{
		ztipo[elemento] = CBTipoL.Text;
	}

	private void CBTipoR_SelectedIndexChanged(object sender, EventArgs e)
	{
		ztipo[elemento] = CBTipoR.Text;
	}

	private void CBFuenteL_SelectedIndexChanged(object sender, EventArgs e)
	{
		zfuente[elemento] = CBFuenteL.Text;
	}

	private void CBFuenteR_SelectedIndexChanged(object sender, EventArgs e)
	{
		zfuente[elemento] = CBFuenteR.Text;
	}

	private void CBTamanoL_SelectedIndexChanged(object sender, EventArgs e)
	{
		ztam[elemento] = Conversions.ToByte(CBTamanoL.Text);
	}

	private void CBTamanoR_SelectedIndexChanged(object sender, EventArgs e)
	{
		ztam[elemento] = Conversions.ToByte(CBTamanoR.Text);
	}

	private void CBEfectoC_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBEfectoC.Text, "", TextCompare: false) == 0)
		{
			zefecto[elemento] = 0;
		}
		if (Operators.CompareString(CBEfectoC.Text, "línea", TextCompare: false) == 0)
		{
			zefecto[elemento] = 1;
		}
		if (Operators.CompareString(CBEfectoC.Text, "enmarcado", TextCompare: false) == 0)
		{
			zefecto[elemento] = 2;
		}
		if (Operators.CompareString(CBEfectoC.Text, "líneas", TextCompare: false) == 0)
		{
			zefecto[elemento] = 3;
		}
	}

	private void CBEfectoD_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBEfectoL.Text, "", TextCompare: false) == 0)
		{
			zefecto[elemento] = 0;
		}
		if (Operators.CompareString(CBEfectoL.Text, "línea", TextCompare: false) == 0)
		{
			zefecto[elemento] = 1;
		}
		if (Operators.CompareString(CBEfectoL.Text, "enmarcado", TextCompare: false) == 0)
		{
			zefecto[elemento] = 2;
		}
		if (Operators.CompareString(CBEfectoL.Text, "líneas", TextCompare: false) == 0)
		{
			zefecto[elemento] = 3;
		}
	}

	private void CBubicacionC_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBUbicacionC.Text, "Abajo", TextCompare: false) == 0)
		{
			zefecto[elemento] = 1;
		}
		if (Operators.CompareString(CBUbicacionC.Text, "Al lado", TextCompare: false) == 0)
		{
			zefecto[elemento] = 2;
		}
	}

	private void CBAnchoCV_SelectedIndexChanged(object sender, EventArgs e)
	{
		zanchov[elemento] = Conversions.ToByte(CBAnchoCV.Text);
	}

	private void CBAnchoCH_SelectedIndexChanged(object sender, EventArgs e)
	{
		zanchoh[elemento] = Conversions.ToByte(CBAnchoCH.Text);
	}

	private void CBAnchoD_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBAnchoL.Text, "1.5", TextCompare: false) == 0)
		{
			zancho[elemento] = Conversions.ToByte("95");
		}
		else
		{
			zancho[elemento] = Conversions.ToByte(CBAnchoL.Text);
		}
	}

	private void CBAltoCV_SelectedIndexChanged(object sender, EventArgs e)
	{
		zaltov[elemento] = Conversions.ToByte(CBAltoCV.Text);
	}

	private void CBAltoCH_SelectedIndexChanged(object sender, EventArgs e)
	{
		zaltoh[elemento] = Conversions.ToByte(CBAltoCH.Text);
	}

	private void CBAltoL_SelectedIndexChanged(object sender, EventArgs e)
	{
		zalto[elemento] = Conversions.ToByte(CBAltoL.Text);
	}

	private void CHResC_CheckedChanged(object sender, EventArgs e)
	{
		if (CHResC.Checked)
		{
			zres[elemento] = 1;
		}
		else
		{
			zres[elemento] = 0;
		}
	}

	private void CHIniR_CheckedChanged(object sender, EventArgs e)
	{
		if (CHIniR.Checked)
		{
			zini[elemento] = 1;
		}
		else
		{
			zini[elemento] = 0;
		}
	}

	private void CHIniL_CheckedChanged(object sender, EventArgs e)
	{
		if (CHIniL.Checked)
		{
			zini[elemento] = 1;
		}
		else
		{
			zini[elemento] = 0;
		}
	}

	private void CHVisibleL_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleL.Checked)
		{
			zvisible[elemento] = 3;
		}
		else
		{
			zvisible[elemento] = 0;
		}
	}

	private void CHVisibleR_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleR.Checked & CHVisibleC.Checked)
		{
			zvisible[elemento] = 3;
		}
		if (!CHVisibleR.Checked & CHVisibleC.Checked)
		{
			zvisible[elemento] = 2;
		}
		if (CHVisibleR.Checked & !CHVisibleC.Checked)
		{
			zvisible[elemento] = 1;
		}
		if (!CHVisibleR.Checked & !CHVisibleC.Checked)
		{
			zvisible[elemento] = 0;
		}
	}

	private void CHNoVisibles_CheckedChanged(object sender, EventArgs e)
	{
		int num = numero;
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 <= num4)
			{
				if (CHNoVisibles.Checked)
				{
					MostrarElemento(num2, ingresox[num2], ingresoy[num2], zconten[num2]);
				}
				else if (zvisible[num2] > 0)
				{
					MostrarElemento(num2, ingresox[num2], ingresoy[num2], zconten[num2]);
				}
				else
				{
					OcultarElemento(num2);
				}
				num2 = checked(num2 + 1);
				continue;
			}
			break;
		}
	}

	public string CompactoDe(string tipo, string codigo)
	{
		string cmdText = default;
		if (Operators.CompareString(tipo, "P", TextCompare: false) == 0)
		{
			cmdText = "SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "C", TextCompare: false) == 0)
		{
			cmdText = "SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "A", TextCompare: false) == 0)
		{
			cmdText = "SELECT compacto FROM elementosdetL WHERE codigo= '" + codigo + "' AND numero= 19";
		}
		if (Operators.CompareString(tipo, "B", TextCompare: false) == 0)
		{
			cmdText = "SELECT compacto FROM elementosdetL WHERE codigo= '" + codigo + "' AND numero= 20";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["compacto"].ToString();
			}
			return string.Empty;
		}
	}

	public string SiglaDe(string tipo, string codigo, string texto = "")
	{
		if ((Operators.CompareString(tipo, "L", TextCompare: false) == 0) & (Operators.CompareString(texto, "Título", TextCompare: false) != 0))
		{
			string text = Strings.Mid(codigo, 1, 1);
			int length = codigo.Length;
			int num = 2;
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				if ((Operators.CompareString(Strings.Mid(codigo, num, 1), " ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(codigo, num, 1), "-", TextCompare: false) == 0))
				{
					text += Strings.Mid(codigo, num, 2);
				}
				num = checked(num + 1);
			}
			return text + ":";
		}
		string cmdText = default;
		if ((Operators.CompareString(tipo, "L", TextCompare: false) == 0) & (Operators.CompareString(texto, "Título", TextCompare: false) == 0))
		{
			cmdText = "SELECT sigla FROM examenesdefL WHERE codigo= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "P", TextCompare: false) == 0)
		{
			cmdText = "SELECT sigla FROM examenesdefL WHERE codigo= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "C", TextCompare: false) == 0)
		{
			cmdText = "SELECT sigla FROM examenesdefL WHERE codigo= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "A", TextCompare: false) == 0)
		{
			cmdText = "SELECT sigla FROM elementosdetL WHERE codigo= '" + codigo + "' AND numero= 19";
		}
		if (Operators.CompareString(tipo, "B", TextCompare: false) == 0)
		{
			cmdText = "SELECT sigla FROM elementosdetL WHERE codigo= '" + codigo + "' AND numero= 20";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["sigla"].ToString();
			}
			return string.Empty;
		}
	}
}
