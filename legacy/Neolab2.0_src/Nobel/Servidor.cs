using System;
using System.Collections;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Nobel;

public class Servidor
{
	private struct InfoDeUnCliente
	{
		public Socket Socket;

		public Thread Thread;

		public string UltimosDatosRecibidos;
	}

	public delegate void NuevaConexionEventHandler(IPEndPoint IDTerminal);

	public delegate void DatosRecibidosEventHandler(IPEndPoint IDTerminal);

	public delegate void ConexionTerminadaEventHandler(IPEndPoint IDTerminal);

	private static ArrayList __ENCList = new ArrayList();

	private TcpListener tcpLsn;

	private Hashtable Clientes;

	private Thread tcpThd;

	private IPEndPoint IDClienteActual;

	private string m_PuertoDeEscucha;

	public string PuertoDeEscucha
	{
		get
		{
			return m_PuertoDeEscucha;
		}
		set
		{
			m_PuertoDeEscucha = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event NuevaConexionEventHandler NuevaConexion;

	[method: DebuggerNonUserCode]
	public event DatosRecibidosEventHandler DatosRecibidos;

	[method: DebuggerNonUserCode]
	public event ConexionTerminadaEventHandler ConexionTerminada;

	public Servidor()
	{
		__ENCList.Add(new WeakReference(this));
		Clientes = new Hashtable();
	}

	public void Escuchar()
	{
		tcpLsn = new TcpListener(Conversions.ToInteger(PuertoDeEscucha));
		tcpLsn.Start();
		tcpThd = new Thread(EsperarCliente);
		tcpThd.Start();
	}

	public string ObtenerDatos(IPEndPoint IDCliente)
	{
		object obj = Clientes[IDCliente];
		InfoDeUnCliente infoDeUnCliente = default;
		return ((obj != null) ? ((InfoDeUnCliente)obj) : infoDeUnCliente).UltimosDatosRecibidos;
	}

	public void Cerrar(IPEndPoint IDCliente)
	{
		object obj = Clientes[IDCliente];
		InfoDeUnCliente infoDeUnCliente = default;
		((obj != null) ? ((InfoDeUnCliente)obj) : infoDeUnCliente).Socket.Close();
	}

	public void Cerrar()
	{
		InfoDeUnCliente infoDeUnCliente = default;
		foreach (object value in Clientes.Values)
		{
			Cerrar((IPEndPoint)((value != null) ? ((InfoDeUnCliente)value) : infoDeUnCliente).Socket.RemoteEndPoint);
		}
	}

	public void EnviarDatos(IPEndPoint IDCliente, string Datos)
	{
		object obj = Clientes[IDCliente];
		InfoDeUnCliente infoDeUnCliente = default;
		((obj != null) ? ((InfoDeUnCliente)obj) : infoDeUnCliente).Socket.Send(Encoding.ASCII.GetBytes(Datos));
	}

	public void EnviarDatos(string Datos)
	{
		InfoDeUnCliente infoDeUnCliente = default;
		foreach (object value in Clientes.Values)
		{
			EnviarDatos((IPEndPoint)((value != null) ? ((InfoDeUnCliente)value) : infoDeUnCliente).Socket.RemoteEndPoint, Datos);
		}
	}

	private void EsperarCliente()
	{
		InfoDeUnCliente infoDeUnCliente = default;
		while (true)
		{
			infoDeUnCliente.Socket = tcpLsn.AcceptSocket();
			IDClienteActual = (IPEndPoint)infoDeUnCliente.Socket.RemoteEndPoint;
			infoDeUnCliente.Thread = new Thread(LeerSocket);
			lock (this)
			{
				Clientes.Add(IDClienteActual, infoDeUnCliente);
			}
			NuevaConexion?.Invoke(IDClienteActual);
			infoDeUnCliente.Thread.Start();
		}
	}

	private void LeerSocket()
	{
		int num = 0;
		IPEndPoint iDClienteActual = IDClienteActual;
		object obj = Clientes[iDClienteActual];
		InfoDeUnCliente infoDeUnCliente2 = default;
		InfoDeUnCliente infoDeUnCliente = ((obj != null) ? ((InfoDeUnCliente)obj) : infoDeUnCliente2);
		while (true)
		{
			if (!infoDeUnCliente.Socket.Connected)
			{
				continue;
			}
			byte[] array = new byte[101];
			try
			{
				num = infoDeUnCliente.Socket.Receive(array, array.Length, SocketFlags.None);
				if (num > 0)
				{
					infoDeUnCliente.UltimosDatosRecibidos = Encoding.ASCII.GetString(array);
					Clientes[iDClienteActual] = infoDeUnCliente;
					DatosRecibidos?.Invoke(iDClienteActual);
					continue;
				}
				ConexionTerminada?.Invoke(iDClienteActual);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (!infoDeUnCliente.Socket.Connected)
				{
					ConexionTerminada?.Invoke(iDClienteActual);
					ProjectData.ClearProjectError();
					break;
				}
				ProjectData.ClearProjectError();
				continue;
			}
			break;
		}
		CerrarThread(iDClienteActual);
	}

	private void CerrarThread(IPEndPoint IDCliente)
	{
		object obj = Clientes[IDCliente];
		InfoDeUnCliente infoDeUnCliente2 = default;
		InfoDeUnCliente infoDeUnCliente = ((obj != null) ? ((InfoDeUnCliente)obj) : infoDeUnCliente2);
		try
		{
			infoDeUnCliente.Thread.Abort();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			lock (this)
			{
				Clientes.Remove(IDCliente);
			}
			ProjectData.ClearProjectError();
		}
	}
}
