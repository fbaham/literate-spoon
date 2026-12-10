using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.cl.saludenred.prepplataformadeintegraciones;
using Nobel.cl.saludenred.prepwsintegraciones2;
using Nobel.cl.saludenred.wsintegraciones;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Rayen : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBEstab")]
	private TextBox _TBEstab;

	[AccessedThroughProperty("TBOrden")]
	private TextBox _TBOrden;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("BConsultar")]
	private Button _BConsultar;

	[AccessedThroughProperty("RBPro")]
	private RadioButton _RBPro;

	[AccessedThroughProperty("RBPre")]
	private RadioButton _RBPre;

	[AccessedThroughProperty("RBPrePro")]
	private RadioButton _RBPrePro;

	[AccessedThroughProperty("RBProPro")]
	private RadioButton _RBProPro;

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

	internal virtual TextBox TBEstab
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEstab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEstab = value;
		}
	}

	internal virtual TextBox TBOrden
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBOrden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBOrden = value;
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

	internal virtual Button BConsultar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConsultar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConsultar != null)
			{
				_BConsultar.Click -= BConsultar_Click;
			}
			_BConsultar = value;
			if (_BConsultar != null)
			{
				_BConsultar.Click += BConsultar_Click;
			}
		}
	}

	internal virtual RadioButton RBPro
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPro = value;
		}
	}

	internal virtual RadioButton RBPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPre = value;
		}
	}

	internal virtual RadioButton RBPrePro
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPrePro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBPrePro != null)
			{
				_RBPrePro.CheckedChanged -= RBPrePro_CheckedChanged;
			}
			_RBPrePro = value;
			if (_RBPrePro != null)
			{
				_RBPrePro.CheckedChanged += RBPrePro_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBProPro
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBProPro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBProPro = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Rayen()
	{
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
		this.Label1 = new System.Windows.Forms.Label();
		this.TBEstab = new System.Windows.Forms.TextBox();
		this.TBOrden = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._BConsultar = new System.Windows.Forms.Button();
		this._BConsultar.Click += new System.EventHandler(this.BConsultar_Click);
		this.RBPro = new System.Windows.Forms.RadioButton();
		this.RBPre = new System.Windows.Forms.RadioButton();
		this._RBPrePro = new System.Windows.Forms.RadioButton();
		this._RBPrePro.CheckedChanged += new System.EventHandler(this.RBPrePro_CheckedChanged);
		this.RBProPro = new System.Windows.Forms.RadioButton();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(23, 48);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(132, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Código de Establecimiento";
		this.TBEstab.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstab = this.TBEstab;
		location = new System.Drawing.Point(161, 41);
		tBEstab.Location = location;
		this.TBEstab.Name = "TBEstab";
		System.Windows.Forms.TextBox tBEstab2 = this.TBEstab;
		size = new System.Drawing.Size(95, 27);
		tBEstab2.Size = size;
		this.TBEstab.TabIndex = 1;
		this.TBEstab.Text = "04-303";
		this.TBOrden.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBOrden = this.TBOrden;
		location = new System.Drawing.Point(161, 138);
		tBOrden.Location = location;
		this.TBOrden.Name = "TBOrden";
		System.Windows.Forms.TextBox tBOrden2 = this.TBOrden;
		size = new System.Drawing.Size(95, 27);
		tBOrden2.Size = size;
		this.TBOrden.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(23, 145);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(91, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Número de Orden";
		System.Windows.Forms.Button bConsultar = this._BConsultar;
		location = new System.Drawing.Point(104, 180);
		bConsultar.Location = location;
		this._BConsultar.Name = "BConsultar";
		System.Windows.Forms.Button bConsultar2 = this._BConsultar;
		size = new System.Drawing.Size(75, 23);
		bConsultar2.Size = size;
		this._BConsultar.TabIndex = 4;
		this._BConsultar.Text = "Consultar";
		this._BConsultar.UseVisualStyleBackColor = true;
		this.RBPro.AutoSize = true;
		this.RBPro.Checked = true;
		System.Windows.Forms.RadioButton rBPro = this.RBPro;
		location = new System.Drawing.Point(51, 73);
		rBPro.Location = location;
		this.RBPro.Name = "RBPro";
		System.Windows.Forms.RadioButton rBPro2 = this.RBPro;
		size = new System.Drawing.Size(78, 17);
		rBPro2.Size = size;
		this.RBPro.TabIndex = 5;
		this.RBPro.TabStop = true;
		this.RBPro.Text = "producción";
		this.RBPro.UseVisualStyleBackColor = true;
		this.RBPre.AutoSize = true;
		System.Windows.Forms.RadioButton rBPre = this.RBPre;
		location = new System.Drawing.Point(137, 73);
		rBPre.Location = location;
		this.RBPre.Name = "RBPre";
		System.Windows.Forms.RadioButton rBPre2 = this.RBPre;
		size = new System.Drawing.Size(96, 17);
		rBPre2.Size = size;
		this.RBPre.TabIndex = 6;
		this.RBPre.Text = "pre-producción";
		this.RBPre.UseVisualStyleBackColor = true;
		this._RBPrePro.AutoSize = true;
		System.Windows.Forms.RadioButton rBPrePro = this._RBPrePro;
		location = new System.Drawing.Point(137, 96);
		rBPrePro.Location = location;
		this._RBPrePro.Name = "RBPrePro";
		System.Windows.Forms.RadioButton rBPrePro2 = this._RBPrePro;
		size = new System.Drawing.Size(143, 17);
		rBPrePro2.Size = size;
		this._RBPrePro.TabIndex = 7;
		this._RBPrePro.Text = "pre-producción protegido";
		this._RBPrePro.UseVisualStyleBackColor = true;
		this.RBProPro.AutoSize = true;
		System.Windows.Forms.RadioButton rBProPro = this.RBProPro;
		location = new System.Drawing.Point(8, 96);
		rBProPro.Location = location;
		this.RBProPro.Name = "RBProPro";
		System.Windows.Forms.RadioButton rBProPro2 = this.RBProPro;
		size = new System.Drawing.Size(125, 17);
		rBProPro2.Size = size;
		this.RBProPro.TabIndex = 8;
		this.RBProPro.Text = "producción protegido";
		this.RBProPro.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(284, 231);
		this.ClientSize = size;
		this.Controls.Add(this.RBProPro);
		this.Controls.Add(this._RBPrePro);
		this.Controls.Add(this.RBPre);
		this.Controls.Add(this.RBPro);
		this.Controls.Add(this._BConsultar);
		this.Controls.Add(this.TBOrden);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.TBEstab);
		this.Controls.Add(this.Label1);
		this.Name = "Ventana_Rayen";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Ventana_Rayen";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void LeerOrdenRayen(string norden)
	{
		checked
		{
			try
			{
				string text = "";
				Nobel.cl.saludenred.wsintegraciones.Laboratorio laboratorio = new Nobel.cl.saludenred.wsintegraciones.Laboratorio();
				Nobel.cl.saludenred.wsintegraciones.TypeParametroBaseConsulta typeParametroBaseConsulta = new Nobel.cl.saludenred.wsintegraciones.TypeParametroBaseConsulta();
				Nobel.cl.saludenred.wsintegraciones.TypeRespuestaBase typeRespuestaBase = new Nobel.cl.saludenred.wsintegraciones.TypeRespuestaBase();
				Nobel.cl.saludenred.wsintegraciones.TypeOrden typeOrden = new Nobel.cl.saludenred.wsintegraciones.TypeOrden();
				Nobel.cl.saludenred.wsintegraciones.TypeProfesional typeProfesional = new Nobel.cl.saludenred.wsintegraciones.TypeProfesional();
				Nobel.cl.saludenred.wsintegraciones.TypePaciente typePaciente = new Nobel.cl.saludenred.wsintegraciones.TypePaciente();
				Nobel.cl.saludenred.wsintegraciones.TypeDiagnostico typeDiagnostico = new Nobel.cl.saludenred.wsintegraciones.TypeDiagnostico();
				Nobel.cl.saludenred.wsintegraciones.TypePrevision typePrevision = new Nobel.cl.saludenred.wsintegraciones.TypePrevision();
				Nobel.cl.saludenred.wsintegraciones.TypeExamen typeExamen = new Nobel.cl.saludenred.wsintegraciones.TypeExamen();
				typeParametroBaseConsulta.TipoMensaje = "1";
				typeParametroBaseConsulta.FechaHoraMensaje = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00");
				typeParametroBaseConsulta.IdSoftwareInforma = "1";
				typeParametroBaseConsulta.VersionSoftwareInforma = "1";
				typeParametroBaseConsulta.IdSitioInforma = "1";
				typeParametroBaseConsulta.CodigoEstablecimientoConsulta = TBEstab.Text;
				Nobel.cl.saludenred.wsintegraciones.ParametroObtenerOrdenPorNumero parametroObtenerOrdenPorNumero = new Nobel.cl.saludenred.wsintegraciones.ParametroObtenerOrdenPorNumero();
				parametroObtenerOrdenPorNumero.NumeroOrden = Conversions.ToInteger(norden);
				parametroObtenerOrdenPorNumero.ParametroBaseConsulta = typeParametroBaseConsulta;
				Nobel.cl.saludenred.wsintegraciones.RespuestaObtenerOrdenPorNumero respuestaObtenerOrdenPorNumero = laboratorio.ObtenerOrdenExamenPorNumero(parametroObtenerOrdenPorNumero);
				typeRespuestaBase = respuestaObtenerOrdenPorNumero.RespuestaBase;
				if (typeRespuestaBase.Estatus == 0)
				{
					object[] ordenes = respuestaObtenerOrdenPorNumero.Ordenes;
					text = text + "órdenes= " + ordenes.Length + "\r\n";
					int num = 0;
					typeOrden = (Nobel.cl.saludenred.wsintegraciones.TypeOrden)ordenes[num];
					string text2 = Strings.Mid(typeOrden.FechaHoraRegistro, 1, 8);
					text = text + "fecha =" + text2 + "\r\n";
					string text3 = Strings.Mid(typeOrden.FechaHoraRegistro, 10, 5);
					text = text + "hora= " + text3 + "\r\n";
					text = text + "orden= " + typeOrden.NumeroOrden + "\r\n";
					typeProfesional = typeOrden.ProfesionalSolicita;
					string text4 = Class4.RutconFormato(typeProfesional.Run);
					string text5 = (typeProfesional.TipoProfesional + " " + typeProfesional.Nombres + " " + typeProfesional.PrimerApellido + " " + typeProfesional.SegundoApellido).Trim();
					text = text + "solicitante= " + typeProfesional.Run + " " + typeProfesional.TipoProfesional + " " + typeProfesional.Nombres + " " + typeProfesional.PrimerApellido + " " + typeProfesional.SegundoApellido + "\r\n";
					typePaciente = typeOrden.Paciente;
					string text6 = Class4.RutconFormato(typePaciente.Run);
					text = text + "id paciente= " + typePaciente.NumeroIdentificacion + "\r\n";
					text = text + "tipo id= " + typePaciente.TipoIdentificacion + "\r\n";
					text = text + "rut paciente= " + typePaciente.Run + "\r\n";
					text = text + "nombres paciente= " + typePaciente.Nombres + "\r\n";
					text = text + "apellido1= " + typePaciente.PrimerApellido + "\r\n";
					text = text + "apellido2= " + typePaciente.SegundoApellido + "\r\n";
					string text7 = "";
					if ((double)typePaciente.Sexo == Conversions.ToDouble("3"))
					{
						text7 = "Masculino";
					}
					if ((double)typePaciente.Sexo == Conversions.ToDouble("2"))
					{
						text7 = "Femenino";
					}
					text = text + "sexo paciente= " + Conversions.ToString(typePaciente.Sexo) + "\r\n";
					string fecha = Strings.Mid(typePaciente.FechaNacimiento, 1, 8);
					text = text + "fecha nacimiento paciente= " + typePaciente.FechaNacimiento + "\r\n";
					fecha = Class4.FechaLegible(fecha);
					typePrevision = typePaciente.Prevision;
					string institucionPrevisional = typePrevision.InstitucionPrevisional;
					typeDiagnostico = typeOrden.Diagnostico;
					string descripcionDiagnostico = typeDiagnostico.DescripcionDiagnostico;
					string codigoDeisEstablecimiento = typeOrden.CodigoDeisEstablecimiento;
					string nombreEstablecimiento = typeOrden.NombreEstablecimiento;
					object[] examenes = typeOrden.Examenes;
					int num2 = examenes.Length;
					text = text + "exámenes= " + num2 + "\r\n";
					int num3 = num2 - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						typeExamen = (Nobel.cl.saludenred.wsintegraciones.TypeExamen)examenes[num4];
						if (typeExamen != null)
						{
							string codigoLOINC = typeExamen.CodigoLOINC;
							text = text + "examen" + (num4 + 1) + "= " + typeExamen.CodigoLOINC + "\r\n";
							bool urgente = typeExamen.Urgente;
							string observacion = typeExamen.Observacion;
						}
						num4++;
					}
					MessageBox.Show(text);
				}
				else
				{
					MessageBox.Show(typeRespuestaBase.Descripcion, typeRespuestaBase.Estatus.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al leer Orden", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void LeerOrdenRayenPre(string norden)
	{
		checked
		{
			try
			{
				string text = "";
				Nobel.cl.saludenred.prepwsintegraciones2.Laboratorio laboratorio = new Nobel.cl.saludenred.prepwsintegraciones2.Laboratorio();
				Nobel.cl.saludenred.prepwsintegraciones2.TypeParametroBaseConsulta typeParametroBaseConsulta = new Nobel.cl.saludenred.prepwsintegraciones2.TypeParametroBaseConsulta();
				Nobel.cl.saludenred.prepwsintegraciones2.TypeRespuestaBase typeRespuestaBase = new Nobel.cl.saludenred.prepwsintegraciones2.TypeRespuestaBase();
				Nobel.cl.saludenred.prepwsintegraciones2.TypeOrden typeOrden = new Nobel.cl.saludenred.prepwsintegraciones2.TypeOrden();
				Nobel.cl.saludenred.prepwsintegraciones2.TypeProfesional typeProfesional = new Nobel.cl.saludenred.prepwsintegraciones2.TypeProfesional();
				Nobel.cl.saludenred.prepwsintegraciones2.TypePaciente typePaciente = new Nobel.cl.saludenred.prepwsintegraciones2.TypePaciente();
				Nobel.cl.saludenred.prepwsintegraciones2.TypeDiagnostico typeDiagnostico = new Nobel.cl.saludenred.prepwsintegraciones2.TypeDiagnostico();
				Nobel.cl.saludenred.prepwsintegraciones2.TypePrevision typePrevision = new Nobel.cl.saludenred.prepwsintegraciones2.TypePrevision();
				Nobel.cl.saludenred.prepwsintegraciones2.TypeExamen typeExamen = new Nobel.cl.saludenred.prepwsintegraciones2.TypeExamen();
				typeParametroBaseConsulta.TipoMensaje = "1";
				typeParametroBaseConsulta.FechaHoraMensaje = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00");
				typeParametroBaseConsulta.IdSoftwareInforma = "1";
				typeParametroBaseConsulta.VersionSoftwareInforma = "1";
				typeParametroBaseConsulta.IdSitioInforma = "1";
				typeParametroBaseConsulta.CodigoEstablecimientoConsulta = TBEstab.Text;
				Nobel.cl.saludenred.prepwsintegraciones2.ParametroObtenerOrdenPorNumero parametroObtenerOrdenPorNumero = new Nobel.cl.saludenred.prepwsintegraciones2.ParametroObtenerOrdenPorNumero();
				parametroObtenerOrdenPorNumero.NumeroOrden = Conversions.ToInteger(norden);
				parametroObtenerOrdenPorNumero.ParametroBaseConsulta = typeParametroBaseConsulta;
				Nobel.cl.saludenred.prepwsintegraciones2.RespuestaObtenerOrdenPorNumero respuestaObtenerOrdenPorNumero = laboratorio.ObtenerOrdenExamenPorNumero(parametroObtenerOrdenPorNumero);
				typeRespuestaBase = respuestaObtenerOrdenPorNumero.RespuestaBase;
				if (typeRespuestaBase.Estatus == 0)
				{
					object[] ordenes = respuestaObtenerOrdenPorNumero.Ordenes;
					text = text + "órdenes= " + ordenes.Length + "\r\n";
					int num = 0;
					typeOrden = (Nobel.cl.saludenred.prepwsintegraciones2.TypeOrden)ordenes[num];
					string text2 = Strings.Mid(typeOrden.FechaHoraRegistro, 1, 8);
					text = text + "fecha =" + text2 + "\r\n";
					string text3 = Strings.Mid(typeOrden.FechaHoraRegistro, 10, 5);
					text = text + "hora= " + text3 + "\r\n";
					text = text + "orden= " + typeOrden.NumeroOrden + "\r\n";
					typeProfesional = typeOrden.ProfesionalSolicita;
					string text4 = Class4.RutconFormato(typeProfesional.Run);
					string text5 = (typeProfesional.TipoProfesional + " " + typeProfesional.Nombres + " " + typeProfesional.PrimerApellido + " " + typeProfesional.SegundoApellido).Trim();
					text = text + "solicitante= " + typeProfesional.Run + " " + typeProfesional.TipoProfesional + " " + typeProfesional.Nombres + " " + typeProfesional.PrimerApellido + " " + typeProfesional.SegundoApellido + "\r\n";
					typePaciente = typeOrden.Paciente;
					string text6 = Class4.RutconFormato(typePaciente.Run);
					text = text + "id paciente= " + typePaciente.NumeroIdentificacion + "\r\n";
					text = text + "tipo id= " + typePaciente.TipoIdentificacion + "\r\n";
					text = text + "rut paciente= " + typePaciente.Run + "\r\n";
					text = text + "nombres paciente= " + typePaciente.Nombres + "\r\n";
					text = text + "apellido1= " + typePaciente.PrimerApellido + "\r\n";
					text = text + "apellido2= " + typePaciente.SegundoApellido + "\r\n";
					string text7 = "";
					if ((double)typePaciente.Sexo == Conversions.ToDouble("3"))
					{
						text7 = "Masculino";
					}
					if ((double)typePaciente.Sexo == Conversions.ToDouble("2"))
					{
						text7 = "Femenino";
					}
					text = text + "sexo paciente= " + Conversions.ToString(typePaciente.Sexo) + "\r\n";
					string fecha = Strings.Mid(typePaciente.FechaNacimiento, 1, 8);
					text = text + "fecha nacimiento paciente= " + typePaciente.FechaNacimiento + "\r\n";
					fecha = Class4.FechaLegible(fecha);
					typePrevision = typePaciente.Prevision;
					string institucionPrevisional = typePrevision.InstitucionPrevisional;
					typeDiagnostico = typeOrden.Diagnostico;
					string descripcionDiagnostico = typeDiagnostico.DescripcionDiagnostico;
					string codigoDeisEstablecimiento = typeOrden.CodigoDeisEstablecimiento;
					string nombreEstablecimiento = typeOrden.NombreEstablecimiento;
					object[] examenes = typeOrden.Examenes;
					int num2 = examenes.Length;
					text = text + "exámenes= " + num2 + "\r\n";
					int num3 = num2 - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						typeExamen = (Nobel.cl.saludenred.prepwsintegraciones2.TypeExamen)examenes[num4];
						if (typeExamen != null)
						{
							string codigoLOINC = typeExamen.CodigoLOINC;
							text = text + "examen" + (num4 + 1) + "= " + typeExamen.CodigoLOINC + "\r\n";
							bool urgente = typeExamen.Urgente;
							string observacion = typeExamen.Observacion;
						}
						num4++;
					}
					MessageBox.Show(text);
				}
				else
				{
					MessageBox.Show(typeRespuestaBase.Descripcion, typeRespuestaBase.Estatus.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al leer Orden", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void LeerOrdenRayenPreProtegido(string norden)
	{
		checked
		{
			try
			{
				string text = "";
				Nobel.cl.saludenred.prepplataformadeintegraciones.Laboratorio laboratorio = new Nobel.cl.saludenred.prepplataformadeintegraciones.Laboratorio();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypeParametroBaseConsulta typeParametroBaseConsulta = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypeParametroBaseConsulta();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypeRespuestaBase typeRespuestaBase = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypeRespuestaBase();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypeOrden typeOrden = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypeOrden();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypeProfesional typeProfesional = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypeProfesional();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypePaciente typePaciente = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypePaciente();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypeDiagnostico typeDiagnostico = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypeDiagnostico();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypePrevision typePrevision = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypePrevision();
				Nobel.cl.saludenred.prepplataformadeintegraciones.TypeExamen typeExamen = new Nobel.cl.saludenred.prepplataformadeintegraciones.TypeExamen();
				laboratorio.UseDefaultCredentials = true;
				typeParametroBaseConsulta.TipoMensaje = "1";
				typeParametroBaseConsulta.FechaHoraMensaje = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00");
				typeParametroBaseConsulta.IdSoftwareInforma = "1";
				typeParametroBaseConsulta.VersionSoftwareInforma = "1";
				typeParametroBaseConsulta.IdSitioInforma = "1";
				typeParametroBaseConsulta.CodigoEstablecimientoConsulta = TBEstab.Text;
				Nobel.cl.saludenred.prepplataformadeintegraciones.ParametroObtenerOrdenPorNumero parametroObtenerOrdenPorNumero = new Nobel.cl.saludenred.prepplataformadeintegraciones.ParametroObtenerOrdenPorNumero();
				parametroObtenerOrdenPorNumero.NumeroOrden = Conversions.ToInteger(norden);
				parametroObtenerOrdenPorNumero.ParametroBaseConsulta = typeParametroBaseConsulta;
				Nobel.cl.saludenred.prepplataformadeintegraciones.RespuestaObtenerOrdenPorNumero respuestaObtenerOrdenPorNumero = laboratorio.ObtenerOrdenExamenPorNumero(parametroObtenerOrdenPorNumero);
				typeRespuestaBase = respuestaObtenerOrdenPorNumero.RespuestaBase;
				if (typeRespuestaBase.Estatus == 0)
				{
					object[] ordenes = respuestaObtenerOrdenPorNumero.Ordenes;
					text = text + "órdenes= " + ordenes.Length + "\r\n";
					int num = 0;
					typeOrden = (Nobel.cl.saludenred.prepplataformadeintegraciones.TypeOrden)ordenes[num];
					string text2 = Strings.Mid(typeOrden.FechaHoraRegistro, 1, 8);
					text = text + "fecha =" + text2 + "\r\n";
					string text3 = Strings.Mid(typeOrden.FechaHoraRegistro, 10, 5);
					text = text + "hora= " + text3 + "\r\n";
					text = text + "orden= " + typeOrden.NumeroOrden + "\r\n";
					typeProfesional = typeOrden.ProfesionalSolicita;
					string text4 = Class4.RutconFormato(typeProfesional.Run);
					string text5 = (typeProfesional.TipoProfesional + " " + typeProfesional.Nombres + " " + typeProfesional.PrimerApellido + " " + typeProfesional.SegundoApellido).Trim();
					text = text + "solicitante= " + typeProfesional.Run + " " + typeProfesional.TipoProfesional + " " + typeProfesional.Nombres + " " + typeProfesional.PrimerApellido + " " + typeProfesional.SegundoApellido + "\r\n";
					typePaciente = typeOrden.Paciente;
					string text6 = Class4.RutconFormato(typePaciente.Run);
					text = text + "id paciente= " + typePaciente.NumeroIdentificacion + "\r\n";
					text = text + "tipo id= " + typePaciente.TipoIdentificacion + "\r\n";
					text = text + "rut paciente= " + typePaciente.Run + "\r\n";
					text = text + "nombres paciente= " + typePaciente.Nombres + "\r\n";
					text = text + "apellido1= " + typePaciente.PrimerApellido + "\r\n";
					text = text + "apellido2= " + typePaciente.SegundoApellido + "\r\n";
					string text7 = "";
					if ((double)typePaciente.Sexo == Conversions.ToDouble("3"))
					{
						text7 = "Masculino";
					}
					if ((double)typePaciente.Sexo == Conversions.ToDouble("2"))
					{
						text7 = "Femenino";
					}
					text = text + "sexo paciente= " + Conversions.ToString(typePaciente.Sexo) + "\r\n";
					string fecha = Strings.Mid(typePaciente.FechaNacimiento, 1, 8);
					text = text + "fecha nacimiento paciente= " + typePaciente.FechaNacimiento + "\r\n";
					fecha = Class4.FechaLegible(fecha);
					typePrevision = typePaciente.Prevision;
					string institucionPrevisional = typePrevision.InstitucionPrevisional;
					typeDiagnostico = typeOrden.Diagnostico;
					string descripcionDiagnostico = typeDiagnostico.DescripcionDiagnostico;
					string codigoDeisEstablecimiento = typeOrden.CodigoDeisEstablecimiento;
					string nombreEstablecimiento = typeOrden.NombreEstablecimiento;
					object[] examenes = typeOrden.Examenes;
					int num2 = examenes.Length;
					text = text + "exámenes= " + num2 + "\r\n";
					int num3 = num2 - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						typeExamen = (Nobel.cl.saludenred.prepplataformadeintegraciones.TypeExamen)examenes[num4];
						if (typeExamen != null)
						{
							string codigoLOINC = typeExamen.CodigoLOINC;
							text = text + "examen" + (num4 + 1) + "= " + typeExamen.CodigoLOINC + "\r\n";
							bool urgente = typeExamen.Urgente;
							string observacion = typeExamen.Observacion;
						}
						num4++;
					}
					MessageBox.Show(text);
				}
				else
				{
					MessageBox.Show(typeRespuestaBase.Descripcion, typeRespuestaBase.Estatus.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al leer Orden", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BConsultar_Click(object sender, EventArgs e)
	{
		if (RBPro.Checked)
		{
			LeerOrdenRayen(TBOrden.Text);
		}
		if (RBPre.Checked)
		{
			LeerOrdenRayenPre(TBOrden.Text);
		}
		if (RBPrePro.Checked)
		{
			LeerOrdenRayenPreProtegido(TBOrden.Text);
		}
	}

	private void RBPrePro_CheckedChanged(object sender, EventArgs e)
	{
	}
}
