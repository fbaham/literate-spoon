using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Nobel;

public class Cliente
{
	public delegate void ConexionTerminadaEventHandler();

	public delegate void DatosRecibidosEventHandler(string datos);

	private static ArrayList __ENCList = new ArrayList();

	private Stream Stm;

	private string m_IPDelHost;

	private string m_PuertoDelHost;

	public string IPDelHost
	{
		get
		{
			return m_IPDelHost;
		}
		set
		{
			m_IPDelHost = value;
		}
	}

	public string PuertoDelHost
	{
		get
		{
			return m_PuertoDelHost;
		}
		set
		{
			m_PuertoDelHost = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event ConexionTerminadaEventHandler ConexionTerminada;

	[method: DebuggerNonUserCode]
	public event DatosRecibidosEventHandler DatosRecibidos;

	[DebuggerNonUserCode]
	public Cliente()
	{
		__ENCList.Add(new WeakReference(this));
	}

	public void Conectar()
	{
		TcpClient tcpClient = new TcpClient();
		tcpClient.Connect(IPDelHost, Conversions.ToInteger(PuertoDelHost));
		Stm = tcpClient.GetStream();
		Thread thread = new Thread(LeerSocket);
		thread.Start();
	}

	public void EnviarDatos(string Datos)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(Datos);
		if (Stm != null)
		{
			Stm.Write(bytes, 0, bytes.Length);
		}
	}

	private void LeerSocket()
	{
		while (true)
		{
			try
			{
				byte[] array = new byte[101];
				Stm.Read(array, 0, array.Length);
				DatosRecibidos?.Invoke(Encoding.ASCII.GetString(array));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
				break;
			}
		}
		ConexionTerminada?.Invoke();
	}
}
