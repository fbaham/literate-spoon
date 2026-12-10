using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Nobel.My;

[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "8.0.0.0")]
[CompilerGenerated]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	private static bool addedHandler;

	private static object addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());

	public static MySettings Default
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			if (!addedHandler)
			{
				object obj = addedHandlerLockObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(obj);
				Monitor.Enter(obj);
				try
				{
					if (!addedHandler)
					{
						((WindowsFormsApplicationBase)MyProject.Application).Shutdown += AutoSaveSettings;
						addedHandler = true;
					}
				}
				finally
				{
					Monitor.Exit(obj);
				}
			}
			return defaultInstance;
		}
	}

	[DebuggerNonUserCode]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://serviciowf.hospitalcastro.gov.cl/ServicioCertificadoFonasa.asmx")]
	public string Nobel_cl_gov_hospitalcastro_serviciowf_ServicioCertificadoFonasa => Conversions.ToString(this["Nobel_cl_gov_hospitalcastro_serviciowf_ServicioCertificadoFonasa"]);

	[DefaultSettingValue("http://serviciowebadmision.hospitalcastro.gov.cl/swconsultaadmision.asmx")]
	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Nobel_cl_gov_hospitalcastro_serviciowebadmision_swconsultaadmision => Conversions.ToString(this["Nobel_cl_gov_hospitalcastro_serviciowebadmision_swconsultaadmision"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("Data Source=190.107.176.21;Initial Catalog=labs;Persist Security Info=True;User ID=sa;Password=eirl2000")]
	[DebuggerNonUserCode]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	public string labsConnectionString => Conversions.ToString(this["labsConnectionString"]);

	[DebuggerNonUserCode]
	[DefaultSettingValue("http://190.151.14.99/Saydex.Integracion.Laboratorio/Laboratorio.svc")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	public string Nobel_WebReference_Laboratorio => Conversions.ToString(this["Nobel_WebReference_Laboratorio"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://serviciowebbklab.hospitalcastro.gov.cl/procesosbklab.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_gov_hospitalcastro_serviciowebbklab_procesosbklab => Conversions.ToString(this["Nobel_cl_gov_hospitalcastro_serviciowebbklab_procesosbklab"]);

	[DebuggerNonUserCode]
	[DefaultSettingValue("http://webqa.saydex.local:50013/WebServiceLaboratorio/Laboratorio.svc")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	public string Nobel_RayenWebReferencePruebas_Laboratorio => Conversions.ToString(this["Nobel_RayenWebReferencePruebas_Laboratorio"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DefaultSettingValue("http://prepwsintegraciones.saludenred.cl/WSLaboratorio/Laboratorio.svc")]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string Nobel_cl_saludenred_prepwsintegraciones_Laboratorio => Conversions.ToString(this["Nobel_cl_saludenred_prepwsintegraciones_Laboratorio"]);

	[DebuggerNonUserCode]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	[DefaultSettingValue("https://wsintegraciones.saludenred.cl/WSLaboratorio/Laboratorio.svc")]
	public string Nobel_cl_saludenred_wsintegraciones_Laboratorio => Conversions.ToString(this["Nobel_cl_saludenred_wsintegraciones_Laboratorio"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.weblab.cl/envioinformes.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Nobel_cl_weblab_www_envioinformes_EnvioInformes => Conversions.ToString(this["Nobel_cl_weblab_www_envioinformes_EnvioInformes"]);

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.examenesaltobiobio.cl/envioinformes.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.exameneshmulchen.cl/envioinformes.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Nobel_cl_exameneshmulchen_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_exameneshmulchen_www_ei_EnvioInformes"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.exameneshchanco.cl/envioinformes.asmx")]
	public string Nobel_cl_exameneshchanco_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_exameneshchanco_www_ei_EnvioInformes"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DefaultSettingValue("http://www.exameneshyumbel.cl/envioinformes.asmx")]
	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	public string Nobel_cl_exameneshyumbel_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_exameneshyumbel_www_ei_EnvioInformes"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.examenescopiapo.cl/envioinformes.asmx")]
	public string Nobel_cl_examenescopiapo_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_examenescopiapo_www_ei_EnvioInformes"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.exameneshualpen.cl/envioinformes.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Nobel_cl_exameneshualpen_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_exameneshualpen_www_ei_EnvioInformes"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DefaultSettingValue("http://www.examenessanvicente.cl/envioinformes.asmx")]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string Nobel_cl_examenessanvicente_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_examenessanvicente_www_ei_EnvioInformes"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.examenesbiolab.cl/intercambioslocales.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_examenesbiolab_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_examenesbiolab_www_il_IntercambiosLocales"]);

	[DebuggerNonUserCode]
	[DefaultSettingValue("https://prepwsintegraciones.saludenred.cl/WSLaboratorio/Laboratorio.svc")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	public string Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio => Conversions.ToString(this["Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio"]);

	[DefaultSettingValue("http://www.examenestecmed.cl/intercambioslocales.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string Nobel_cl_examenestecmed_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_examenestecmed_www_il_IntercambiosLocales"]);

	[DebuggerNonUserCode]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.examenessanignacio.cl/envioinformes.asmx")]
	public string Nobel_cl_examenessanignacio_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_examenessanignacio_www_ei_EnvioInformes"]);

	[DefaultSettingValue("http://www.examenesbiomaas.cl/intercambioslocales.asmx")]
	[DebuggerNonUserCode]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	public string Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.weblab.cl/intercambioslocales.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Nobel_cl_weblab_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_weblab_www_il_IntercambiosLocales"]);

	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.exameneshsantabarbara.cl/envioinformes.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	public string Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes"]);

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.exameneslabplaza.cl/intercambioslocales.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales"]);

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.laboratorioenlinea.cl/intercambioslocales.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales"]);

	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.bioreval.cl/intercambioslocales.asmx")]
	public string Nobel_cl_bioreval_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_bioreval_www_il_IntercambiosLocales"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DefaultSettingValue("http://www.examenesplaza.cl/intercambioslocales.asmx")]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string Nobel_cl_examenesplaza_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_examenesplaza_www_il_IntercambiosLocales"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://www.examenes-laboratorio.cl/envioinformes.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes => Conversions.ToString(this["Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes"]);

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.exameneshmulchen.cl/intercambioslocales.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales"]);

	[DefaultSettingValue("https://prepplataformadeintegraciones.saludenred.cl:9192/RayenSalud.Laboratorio.Servicios/Laboratorio.svc")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio => Conversions.ToString(this["Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio"]);

	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://www.examenesbioanalysis.cl/intercambioslocales.asmx")]
	public string Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales"]);

	[DefaultSettingValue("http://biodiagnostico.weblab.cl/intercambioslocales.asmx")]
	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales"]);

	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DefaultSettingValue("http://www.torrejonlab.cl/intercambioslocales.asmx")]
	[DebuggerNonUserCode]
	public string Nobel_cl_torrejonlab_www_il_IntercambiosLocales => Conversions.ToString(this["Nobel_cl_torrejonlab_www_il_IntercambiosLocales"]);

	[DebuggerNonUserCode]
	public MySettings()
	{
	}

	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	private static void AutoSaveSettings(object sender, EventArgs e)
	{
		if (((WindowsFormsApplicationBase)MyProject.Application).SaveMySettingsOnExit)
		{
			MySettingsProperty.Settings.Save();
		}
	}
}
