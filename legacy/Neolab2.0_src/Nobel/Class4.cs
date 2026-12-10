using System;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Nobel.My;

namespace Nobel;

public class Class4
{
	[DebuggerNonUserCode]
	public Class4()
	{
	}

	public static string LeerSerieLogica()
	{
		ManagementObject managementObject = new ManagementObject("Win32_LogicalDisk.DeviceId='C:'");
		return Conversions.ToString(managementObject["VolumeSerialNumber"]);
	}

	public static string FechaInicio()
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT finicio FROM parametrosgloL", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["finicio"].ToString();
				return result;
			}
		}
		return result;
	}

	public static string AdeInicio()
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT aa FROM ordenesL ORDER BY aa", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["aa"].ToString();
			}
			return DateAndTime.Now.Year.ToString();
		}
	}

	public static string FVencimiento()
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT licencia FROM parametrosgloL", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string str = oleDbDataReader["licencia"].ToString();
				string text2 = Strings.Mid(str, 6, 1) + Strings.Mid(str, 12, 1) + "." + Strings.Mid(str, 4, 1) + Strings.Mid(str, 10, 1) + ".20" + Strings.Mid(str, 2, 1) + Strings.Mid(str, 8, 1);
				if (Operators.CompareString(text2, "00.00.2000", TextCompare: false) == 0)
				{
					text2 = "00.00.0000";
				}
				result = text2;
				return result;
			}
		}
		return result;
	}

	public static int SemanaDe(DateTime fecha)
	{
		DateTime dateValue = Conversions.ToDate("01.01." + fecha.Year);
		while (dateValue.DayOfWeek != DayOfWeek.Monday)
		{
			dateValue = DateAndTime.DateAdd(DateInterval.Day, 1.0, dateValue);
		}
		checked
		{
			int num = fecha.DayOfYear - dateValue.Day;
			if (num < 0)
			{
				return 1;
			}
			string[] array = ((double)num / 7.0).ToString().Split(',');
			if (Information.UBound(array) == 1)
			{
				return Conversions.ToInteger(array[0]) + 2;
			}
			array = ((double)num / 7.0).ToString().Split('.');
			return Conversions.ToInteger(array[0]) + 2;
		}
	}

	public static string DigitoVerificador(string txt)
	{
		checked
		{
			string result;
			try
			{
				if (Operators.CompareString(txt, "", TextCompare: false) == 0)
				{
					result = string.Empty;
				}
				else
				{
					int num = 2;
					int num2 = 0;
					int num3 = 10;
					int num4;
					int num5;
					do
					{
						if (num3 == 7)
						{
							num3 = 6;
						}
						if (num3 == 3)
						{
							num3 = 2;
						}
						num2 += Conversions.ToInteger(Strings.Mid(txt, num3, 1)) * num;
						num++;
						if (num == 8)
						{
							num = 2;
						}
						num3 += -1;
						num4 = num3;
						num5 = 1;
					}
					while (num4 >= num5);
					int num6 = (int)Math.Round(11.0 - ((double)num2 - Conversion.Int((double)num2 / 11.0) * 11.0));
					result = num6 switch
					{
						11 => "0", 
						10 => "K", 
						_ => num6.ToString(), 
					};
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = string.Empty;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static int SoloNumeros(string rut)
	{
		if (Operators.CompareString(rut, "", TextCompare: false) == 0)
		{
			return 0;
		}
		string text = "";
		checked
		{
			int num = rut.Length - 2;
			int num2 = 1;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Versioned.IsNumeric(Strings.Mid(rut, num2, 1)))
				{
					text += Strings.Mid(rut, num2, 1);
				}
				num2++;
			}
			return Conversions.ToInteger(text);
		}
	}

	public static string RutsinPuntos(string txt)
	{
		string text = "";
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
			if (Operators.CompareString(Strings.Mid(txt, num, 1), ".", TextCompare: false) != 0)
			{
				text += Strings.Mid(txt, num, 1);
			}
			num = checked(num + 1);
		}
		return text;
	}

	public static string RutsinFormato(string txt)
	{
		if (Operators.CompareString(txt, "", TextCompare: false) == 0)
		{
			return string.Empty;
		}
		string text = "";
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
			if ((Operators.CompareString(Strings.Mid(txt, num, 1), "0", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "2", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "3", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "4", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "5", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "6", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "7", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "8", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "9", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "K", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, num, 1), "k", TextCompare: false) == 0))
			{
				text += Strings.Mid(txt, num, 1);
			}
			num = checked(num + 1);
		}
		return text;
	}

	public static string RutconFormato(string txt)
	{
		if (Operators.CompareString(txt, "", TextCompare: false) == 0)
		{
			return string.Empty;
		}
		if (Operators.CompareString(Strings.Right(txt, 1).ToUpper(), "P", TextCompare: false) == 0)
		{
			return txt;
		}
		if ((Operators.CompareString(Strings.Mid(txt, 1, 1), "0", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "2", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "3", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "4", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "5", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "6", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "7", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "8", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(txt, 1, 1), "9", TextCompare: false) == 0))
		{
			txt = Strings.Right("000000000000" + txt, 12);
			string text = "";
			int num = 1;
			int num2;
			int num3;
			do
			{
				if ((Operators.CompareString(Strings.Mid(txt, num, 1), ".", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(txt, num, 1), "-", TextCompare: false) != 0))
				{
					text += Strings.Mid(txt, num, 1);
				}
				num = checked(num + 1);
				num2 = num;
				num3 = 12;
			}
			while (num2 <= num3);
			text = Strings.Right("000000000000" + text, 12);
			return Strings.Mid(text, 4, 2) + "." + Strings.Mid(text, 6, 3) + "." + Strings.Mid(text, 9, 3) + "-" + Strings.Mid(text, 12, 1).ToUpper();
		}
		return txt;
	}

	public static string FechaconFormato(string txt)
	{
		if (Operators.CompareString(txt, "", TextCompare: false) == 0)
		{
			return string.Empty;
		}
		txt = Strings.Left(txt + "0000000000", 10);
		string text = "";
		int num = 1;
		int num2;
		int num3;
		do
		{
			if ((Operators.CompareString(Strings.Mid(txt, num, 1), "0", TextCompare: false) >= 0) & (Operators.CompareString(Strings.Mid(txt, num, 1), "9", TextCompare: false) <= 0))
			{
				text += Strings.Mid(txt, num, 1);
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 10;
		}
		while (num2 <= num3);
		text = Strings.Left(txt + "0000000000", 10);
		return Strings.Mid(text, 1, 2) + "-" + Strings.Mid(text, 3, 2) + "-" + Strings.Mid(text, 5, 4);
	}

	public static string NumeroDeDiaDe(string fecha)
	{
		return Strings.Format(Conversions.ToDate(fecha).DayOfYear, "000");
	}

	public static string DiaDeSemanaDe(string fecha)
	{
		int dayOfWeek = (int)Conversions.ToDate(fecha).DayOfWeek;
		if (dayOfWeek > 0)
		{
			return dayOfWeek.ToString();
		}
		return "7";
	}

	public static string edad(string fecha)
	{
		if ((Operators.CompareString(fecha, "", TextCompare: false) == 0) | (Operators.CompareString(fecha, "---", TextCompare: false) == 0) | (DateTime.Compare(Conversions.ToDate(fecha), DateAndTime.Now.Date) > 0))
		{
			return string.Empty;
		}
		bool flag = true;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		int num = 1;
		int length = fecha.Length;
		int num2 = 1;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = length;
				if (num3 > num4)
				{
					break;
				}
				if ((Operators.CompareString(Strings.Mid(fecha, num2, 1), "-", TextCompare: false) != 0) & (num == 1))
				{
					text2 += Strings.Mid(fecha, num2, 1);
				}
				if ((Operators.CompareString(Strings.Mid(fecha, num2, 1), "-", TextCompare: false) != 0) & (num == 2))
				{
					text3 += Strings.Mid(fecha, num2, 1);
				}
				if ((Operators.CompareString(Strings.Mid(fecha, num2, 1), "-", TextCompare: false) != 0) & (num == 3))
				{
					text4 += Strings.Mid(fecha, num2, 1);
				}
				if (Operators.CompareString(Strings.Mid(fecha, num2, 1), "-", TextCompare: false) == 0)
				{
					num++;
				}
				num2++;
			}
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			if (Versioned.IsNumeric(text2))
			{
				num5 = Conversions.ToInteger(text2);
			}
			if (Versioned.IsNumeric(text3))
			{
				num6 = Conversions.ToInteger(text3);
			}
			if (Versioned.IsNumeric(text4))
			{
				num7 = Conversions.ToInteger(text4);
			}
			if (num5 + num6 + num7 == 0)
			{
				return string.Empty;
			}
			int num8 = DateTime.Now.Year - num7;
			int num9 = DateTime.Now.Month - num6;
			int num10 = DateTime.Now.Day - num5;
			if (num10 < 0)
			{
				num9--;
				num10 += 30;
			}
			if (num9 < 0)
			{
				num8--;
				num9 += 12;
			}
			if (!flag)
			{
				if (num8 > 0)
				{
					if (num8 == 1)
					{
						return "1 año";
					}
					return Strings.Format(num8) + " años";
				}
				if (num9 > 0)
				{
					if (num9 == 1)
					{
						return "1 mes";
					}
					return Strings.Format(num9) + " meses";
				}
				if (num10 > 0)
				{
					if (num10 == 1)
					{
						return "1 día";
					}
					return Strings.Format(num10) + " días";
				}
				return "Recién nacido";
			}
			if (num8 > 0)
			{
				text = ((num8 != 1) ? (Strings.Format(num8) + " años") : "1 año");
				if (num9 > 0)
				{
					text = ((num9 != 1) ? (text + " y " + Strings.Format(num9) + " meses") : (text + " y 1 mes"));
				}
				return text;
			}
			if (num9 > 0)
			{
				text = ((num9 != 1) ? (Strings.Format(num9) + " meses") : "1 mes");
				if (num10 > 0)
				{
					text = ((num10 != 1) ? (text + " y " + Strings.Format(num10) + " días") : (text + " y 1 día"));
				}
				return text;
			}
			if (num10 > 0)
			{
				if (num10 == 1)
				{
					return "1 día";
				}
				return Strings.Format(num10) + " días";
			}
			return "Recién nacido";
		}
	}

	public static string EdadActual(string fechanac)
	{
		if (!Information.IsDate(fechanac))
		{
			return string.Empty;
		}
		DateTime dateTime = Conversions.ToDate(fechanac);
		string text = "";
		checked
		{
			int num = DateTime.Now.Year - dateTime.Year;
			int num2 = DateTime.Now.Month - dateTime.Month;
			int num3 = DateTime.Now.Day - dateTime.Day;
			if (num3 < 0)
			{
				num2--;
				num3 += 30;
			}
			if (num2 < 0)
			{
				num--;
				num2 += 12;
			}
			if (num > 0)
			{
				text = ((num != 1) ? (Strings.Format(num) + " años") : "1 año");
				if (num2 > 0)
				{
					text = ((num2 != 1) ? (text + " y " + Strings.Format(num2) + " meses") : (text + " y 1 mes"));
				}
				return text;
			}
			if (num2 > 0)
			{
				text = ((num2 != 1) ? (Strings.Format(num2) + " meses") : "1 mes");
				if (num3 > 0)
				{
					text = ((num3 != 1) ? (text + " y " + Strings.Format(num3) + " días") : (text + " y 1 día"));
				}
				return text;
			}
			if (num3 > 0)
			{
				if (num3 == 1)
				{
					return "1 día";
				}
				return Strings.Format(num3) + " días";
			}
			return "Recién nacido";
		}
	}

	public static string EdadActualAA(string fechanac, string edad)
	{
		if (Information.IsDate(fechanac))
		{
			DateTime dateTime = Conversions.ToDate(fechanac);
			return checked(DateTime.Now.Year - dateTime.Year).ToString();
		}
		if (Operators.CompareString(Strings.Mid(edad, 2, 1), " ", TextCompare: false) == 0)
		{
			return Strings.Mid(edad, 1, 1);
		}
		if (Operators.CompareString(Strings.Mid(edad, 3, 1), " ", TextCompare: false) == 0)
		{
			return Strings.Mid(edad, 1, 2);
		}
		if (Operators.CompareString(Strings.Mid(edad, 4, 1), " ", TextCompare: false) == 0)
		{
			return Strings.Mid(edad, 1, 3);
		}
		return string.Empty;
	}

	public static int DiasCumplidos(string fnac, string edad)
	{
		checked
		{
			if (Information.IsDate(fnac))
			{
				int num = DateAndTime.Now.Year - Conversions.ToInteger(Strings.Right(fnac, 4));
				int num2 = DateAndTime.Now.Month - Conversions.ToInteger(Strings.Mid(fnac, 4, 2));
				int num3 = DateAndTime.Now.Day - Conversions.ToInteger(Strings.Left(fnac, 2));
				if (num3 < 0)
				{
					num2--;
					num3 += 30;
				}
				if (num2 < 0)
				{
					num--;
					num2 += 12;
				}
				return num * 365 + num2 * 30 + num3;
			}
			if (!Versioned.IsNumeric(edad))
			{
				edad = Strings.Mid(edad, 1, 3);
			}
			if (Versioned.IsNumeric(edad))
			{
				return (int)Math.Round(Conversions.ToDouble(edad) * 365.0);
			}
			return -1;
		}
	}

	public static string FechaCompleta(string dd, string mm, string aa)
	{
		if (Operators.CompareString(dd, "", TextCompare: false) == 0)
		{
			dd = "0";
		}
		if (Operators.CompareString(mm, "", TextCompare: false) == 0)
		{
			mm = "0";
		}
		if (Operators.CompareString(aa, "", TextCompare: false) == 0)
		{
			aa = "0";
		}
		return Strings.Format(Conversions.ToInteger(dd), "00") + "-" + Strings.Format(Conversions.ToInteger(mm), "00") + "-" + Strings.Format(Conversions.ToInteger(aa), "0000");
	}

	public static string FechaLarga(string fecha)
	{
		return Strings.Mid(fecha, 1, 2) + "." + Strings.Mid(fecha, 4, 2) + ".20" + Strings.Mid(fecha, 7, 2);
	}

	public static int FAbsolutaF(DateTime fecha)
	{
		return checked(fecha.Year * 10000 + fecha.Month * 100 + fecha.Day);
	}

	public static int FAbsoluta(string fecha)
	{
		if (!Information.IsDate(fecha))
		{
			return 0;
		}
		DateTime dateTime = Conversions.ToDate(fecha);
		string value = Strings.Format(dateTime.Year, "0000") + Strings.Format(dateTime.Month, "00") + Strings.Format(dateTime.Day, "00");
		return Conversions.ToInteger(value);
	}

	public static int HAbsoluta(string hora)
	{
		return 1200;
	}

	public static string FechaLegible(string fecha)
	{
		if ((Operators.CompareString(fecha, "", TextCompare: false) == 0) | (Operators.CompareString(fecha, "0", TextCompare: false) == 0))
		{
			return string.Empty;
		}
		if (fecha.Length == 8)
		{
			return Strings.Mid(fecha, 7, 2) + "." + Strings.Mid(fecha, 5, 2) + "." + Strings.Mid(fecha, 1, 4);
		}
		if (fecha.Length == 12)
		{
			return Strings.Mid(fecha, 7, 2) + "." + Strings.Mid(fecha, 5, 2) + "." + Strings.Mid(fecha, 1, 4) + "  " + Strings.Mid(fecha, 9, 2) + ":" + Strings.Mid(fecha, 11, 2);
		}
		string result = default;
		return result;
	}

	public static string HoraLegible(string hora)
	{
		return Strings.Mid(hora, 1, 2) + ":" + Strings.Mid(hora, 3, 2);
	}

	public static string NombreLegible(string nombre)
	{
		int length = nombre.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(nombre, num, 1), "Ñ", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "N");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "ñ", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "n");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "Á", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "A");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "á", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "a");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "É", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "E");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "é", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "e");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "Í", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "I");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "í", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "i");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "Ó", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "O");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "ó", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "o");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "Ú", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "U");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "ú", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "u");
			}
			else if (Operators.CompareString(Strings.Mid(nombre, num, 1), "Ü", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "U");
			}
			num = checked(num + 1);
		}
		return nombre;
	}

	public static string mensual(string ffecha)
	{
		int num = DateAndTime.Month(Conversions.ToDate(ffecha));
		checked
		{
			int num2 = DateAndTime.Year(Conversions.ToDate(ffecha)) - 2000;
			string text = Strings.Format(9999 - (Conversions.ToInteger(Strings.Right(Strings.Format(num * num2), 2)) * 100 + (num + num2)), "0000");
			if ((num == 1) | (num == 5) | (num == 9))
			{
				text = text;
			}
			if ((num == 2) | (num == 6) | (num == 10))
			{
				text = Strings.Right(text, 3) + Strings.Left(text, 1);
			}
			if ((num == 3) | (num == 7) | (num == 11))
			{
				text = Strings.Right(text, 2) + Strings.Left(text, 2);
			}
			if ((num == 4) | (num == 8) | (num == 12))
			{
				text = Strings.Right(text, 1) + Strings.Left(text, 3);
			}
			return text;
		}
	}

	public static string Codif(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		string text = "";
		int length = txt.Length;
		int num = 1;
		checked
		{
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				text += Conversions.ToString(Strings.Chr(Strings.Asc(Strings.Mid(txt, num, 1)) + 64));
				num++;
			}
			return text;
		}
	}

	public static string Codif2(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		string text = "";
		int length = txt.Length;
		int num = 1;
		checked
		{
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				text += Strings.Format(Strings.Asc(Strings.Mid(txt, num, 1)) + 64, "000");
				num++;
			}
			return text;
		}
	}

	public static string Decodif(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		string text = "";
		int length = txt.Length;
		int num = 1;
		checked
		{
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				text += Conversions.ToString(Strings.Chr(Strings.Asc(Strings.Mid(txt, num, 1)) - 64));
				num++;
			}
			return text;
		}
	}

	public static string Decodif2(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		string text = "";
		int length = txt.Length;
		int num = 1;
		checked
		{
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				text += Conversions.ToString(Strings.Chr(Conversions.ToInteger(Strings.Mid(txt, num, 3)) - 64));
				num += 3;
			}
			return text;
		}
	}

	public static void ActivarCambio()
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		string cmdText = "UPDATE ingresosL SET estado= 1 ";
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	public static void EscribirUbicacion(string ruta, string archivo, string tipo, string ubicacion, string catalogo, string usuario, string clave)
	{
		try
		{
			if (!Directory.Exists(ruta))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(ruta);
			}
			StreamWriter streamWriter = new StreamWriter(ruta + "\\" + archivo);
			string txt = default;
			if (Operators.CompareString(tipo, "SQL", TextCompare: false) == 0)
			{
				txt = "SQL:" + ubicacion + "," + catalogo + "," + usuario + "," + clave;
			}
			if (Operators.CompareString(tipo, "MDB", TextCompare: false) == 0)
			{
				txt = "MDB:" + ubicacion + "\\," + catalogo;
			}
			txt = Codif(txt);
			streamWriter.WriteLine(txt);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public static void EscribirUbicacion2(string ruta, string archivo, string tipo, string ubicacion, string catalogo, string usuario, string clave)
	{
		try
		{
			if (!Directory.Exists(ruta))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(ruta);
			}
			StreamWriter streamWriter = new StreamWriter(ruta + "\\" + archivo);
			string txt = default;
			if (Operators.CompareString(tipo, "SQL", TextCompare: false) == 0)
			{
				txt = "SQL:" + ubicacion + "," + catalogo + "," + usuario + "," + clave;
			}
			if (Operators.CompareString(tipo, "MDB", TextCompare: false) == 0)
			{
				txt = "MDB:" + ubicacion + "\\," + catalogo;
			}
			txt = Codif2(txt);
			streamWriter.WriteLine(txt);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public static void EscribirEstacion(string ruta, string archivo, string estacion)
	{
		try
		{
			if (!Directory.Exists(ruta))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(ruta);
			}
			StreamWriter streamWriter = new StreamWriter(ruta + "\\" + archivo);
			streamWriter.WriteLine(estacion);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public static string LeerUbicacion(string ruta, string archivo)
	{
		checked
		{
			string result;
			try
			{
				string archivo2 = "nobel.lab";
				StreamReader streamReader = new StreamReader(ruta + "\\" + archivo);
				string text = "";
				string txt = streamReader.ReadLine();
				txt = Decodif(txt);
				string text2 = Strings.Left(txt, 3);
				if (Operators.CompareString(text2, "SQL", TextCompare: false) == 0)
				{
					string text3 = "";
					string text4 = "";
					string text5 = "";
					string text6 = "";
					int num = 1;
					int length = txt.Length;
					int num2 = 5;
					while (true)
					{
						int num3 = num2;
						int num4 = length;
						if (num3 > num4)
						{
							break;
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 1))
						{
							text3 += Strings.Mid(txt, num2, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 2))
						{
							text4 += Strings.Mid(txt, num2, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 3))
						{
							text5 += Strings.Mid(txt, num2, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 4))
						{
							text6 += Strings.Mid(txt, num2, 1);
						}
						if (Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) == 0)
						{
							num++;
						}
						num2++;
					}
					EscribirUbicacion2(ruta, archivo2, text2, text3, text4, text5, text6);
					result = "Provider=SQLOLEDB;data source=" + text3 + "; initial catalog=" + text4 + "; user id=" + text5 + "; password=" + text6 + ";";
				}
				else if (Operators.CompareString(text2, "MDB", TextCompare: false) == 0)
				{
					string text7 = "";
					string text8 = "";
					int num5 = 1;
					int length2 = txt.Length;
					int num6 = 5;
					while (true)
					{
						int num7 = num6;
						int num4 = length2;
						if (num7 > num4)
						{
							break;
						}
						if ((Operators.CompareString(Strings.Mid(txt, num6, 1), ",", TextCompare: false) != 0) & (num5 == 1))
						{
							text7 += Strings.Mid(txt, num6, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num6, 1), ",", TextCompare: false) != 0) & (num5 == 2))
						{
							text8 += Strings.Mid(txt, num6, 1);
						}
						if (Operators.CompareString(Strings.Mid(txt, num6, 1), ",", TextCompare: false) == 0)
						{
							num5++;
						}
						num6++;
					}
					result = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + text7 + text8 + ".mdb";
				}
				else
				{
					result = "?";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "?";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static string LeerUbicacion2(string ruta, string archivo, bool datos4 = false)
	{
		checked
		{
			string result;
			try
			{
				StreamReader streamReader = new StreamReader(ruta + "\\" + archivo);
				string text = "";
				string txt = streamReader.ReadLine();
				txt = Decodif2(txt);
				string left = Strings.Left(txt, 3);
				if (Operators.CompareString(left, "SQL", TextCompare: false) == 0)
				{
					string text2 = "";
					string text3 = "";
					string text4 = "";
					string text5 = "";
					int num = 1;
					int length = txt.Length;
					int num2 = 5;
					while (true)
					{
						int num3 = num2;
						int num4 = length;
						if (num3 > num4)
						{
							break;
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 1))
						{
							text2 += Strings.Mid(txt, num2, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 2))
						{
							text3 += Strings.Mid(txt, num2, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 3))
						{
							text4 += Strings.Mid(txt, num2, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) != 0) & (num == 4))
						{
							text5 += Strings.Mid(txt, num2, 1);
						}
						if (Operators.CompareString(Strings.Mid(txt, num2, 1), ",", TextCompare: false) == 0)
						{
							num++;
						}
						num2++;
					}
					result = (datos4 ? (Strings.Mid(text2 + "               ", 1, 15) + Strings.Mid(text3 + "               ", 1, 15) + Strings.Mid(text4 + "               ", 1, 15) + Strings.Mid(text5 + "               ", 1, 15)) : ("Provider=SQLOLEDB;data source=" + text2 + "; initial catalog=" + text3 + "; user id=" + text4 + "; password=" + text5 + ";"));
				}
				else if (Operators.CompareString(left, "MDB", TextCompare: false) == 0)
				{
					string text6 = "";
					string text7 = "";
					int num5 = 1;
					int length2 = txt.Length;
					int num6 = 5;
					while (true)
					{
						int num7 = num6;
						int num4 = length2;
						if (num7 > num4)
						{
							break;
						}
						if ((Operators.CompareString(Strings.Mid(txt, num6, 1), ",", TextCompare: false) != 0) & (num5 == 1))
						{
							text6 += Strings.Mid(txt, num6, 1);
						}
						if ((Operators.CompareString(Strings.Mid(txt, num6, 1), ",", TextCompare: false) != 0) & (num5 == 2))
						{
							text7 += Strings.Mid(txt, num6, 1);
						}
						if (Operators.CompareString(Strings.Mid(txt, num6, 1), ",", TextCompare: false) == 0)
						{
							num5++;
						}
						num6++;
					}
					result = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + text6 + text7 + ".mdb";
				}
				else
				{
					result = "?";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "?";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static string LeerUbicacion0(string ruta, string archivo)
	{
		string result;
		try
		{
			StreamReader streamReader = new StreamReader(ruta + "\\" + archivo);
			string text = streamReader.ReadLine();
			streamReader.Close();
			streamReader.Dispose();
			result = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "?";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string LeerUbicacionWeb0(string ruta, string archivo)
	{
		string text = "190.107.176.21";
		return "Provider=SQLOLEDB;data source=" + text + "; initial catalog=labs; user id=sa; password=eirl2000;";
	}

	public static string LeerEstacion(string ruta, string archivo)
	{
		string result;
		try
		{
			StreamReader streamReader = new StreamReader(ruta + "\\" + archivo);
			string text = streamReader.ReadLine();
			result = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "?";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string NombreDe(string tipo, string codigo, string campo = "nombre")
	{
		if (Information.IsDBNull(codigo))
		{
			return string.Empty;
		}
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		int num = default;
		if (Operators.CompareString(tipo, "N", TextCompare: false) == 0 || Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
		{
			num = -1;
		}
		else if (Operators.CompareString(tipo, "P", TextCompare: false) == 0 || Operators.CompareString(tipo, "examen", TextCompare: false) == 0)
		{
			num = 0;
		}
		else if (Operators.CompareString(tipo, "C", TextCompare: false) == 0 || Operators.CompareString(tipo, "caracteristica", TextCompare: false) == 0)
		{
			num = 0;
		}
		else if (Operators.CompareString(tipo, "A", TextCompare: false) == 0 || Operators.CompareString(tipo, "antibiotico", TextCompare: false) == 0)
		{
			num = 0;
		}
		else if (Operators.CompareString(tipo, "B", TextCompare: false) == 0 || Operators.CompareString(tipo, "bacteria", TextCompare: false) == 0)
		{
			num = 20;
		}
		else
		{
			switch (tipo)
			{
			case "E2":
			case "S":
			case "seccion":
				if (true)
				{
					num = 2;
					break;
				}
				goto default;
			default:
				if (Operators.CompareString(tipo, "M", TextCompare: false) == 0 || Operators.CompareString(tipo, "muestra", TextCompare: false) == 0)
				{
					num = 17;
					break;
				}
				if (Operators.CompareString(tipo, "E3", TextCompare: false) == 0 || Operators.CompareString(tipo, "subseccion", TextCompare: false) == 0)
				{
					num = 3;
					break;
				}
				switch (tipo)
				{
				case "categoria":
					num = 4;
					break;
				default:
					if (0 == 0)
					{
						if (Operators.CompareString(tipo, "E2", TextCompare: false) == 0 || Operators.CompareString(tipo, "2", TextCompare: false) == 0)
						{
							num = 2;
							break;
						}
						if (Operators.CompareString(tipo, "E5", TextCompare: false) == 0 || Operators.CompareString(tipo, "5", TextCompare: false) == 0)
						{
							num = 5;
							break;
						}
						if (Operators.CompareString(tipo, "E6", TextCompare: false) == 0 || Operators.CompareString(tipo, "6", TextCompare: false) == 0)
						{
							num = 6;
							break;
						}
						if (Operators.CompareString(tipo, "E7", TextCompare: false) == 0 || Operators.CompareString(tipo, "7", TextCompare: false) == 0)
						{
							num = 7;
							break;
						}
						if (Operators.CompareString(tipo, "E8", TextCompare: false) == 0 || Operators.CompareString(tipo, "8", TextCompare: false) == 0)
						{
							num = 8;
							break;
						}
						if (Operators.CompareString(tipo, "E9", TextCompare: false) == 0 || Operators.CompareString(tipo, "9", TextCompare: false) == 0)
						{
							num = 9;
							break;
						}
						if (Operators.CompareString(tipo, "E10", TextCompare: false) == 0 || Operators.CompareString(tipo, "10", TextCompare: false) == 0)
						{
							num = 10;
							break;
						}
						if (Operators.CompareString(tipo, "E16", TextCompare: false) == 0 || Operators.CompareString(tipo, "16", TextCompare: false) == 0)
						{
							num = 16;
							break;
						}
						switch (tipo)
						{
						case "forma":
							num = 22;
							break;
						case "prestador":
							num = 21;
							break;
						case "medico":
							num = 7;
							break;
						case "grupo":
							num = 45;
							break;
						case "SG":
						case "G":
						case "subgrupo":
							if (true)
							{
								num = 90;
								break;
							}
							goto default;
						default:
							if (Operators.CompareString(tipo, "condicion", TextCompare: false) == 0)
							{
								num = 99;
							}
							break;
						}
						break;
					}
					goto case "E1";
				case "E1":
				case "1":
					num = 1;
					break;
				}
				break;
			}
		}
		string cmdText = num switch
		{
			-1 => "SELECT nombre FROM pacientesL WHERE id= " + codigo, 
			0 => "SELECT " + campo + " FROM examenesdefL WHERE codigo= '" + codigo + "'", 
			1 => "SELECT " + campo + " FROM elementos1L WHERE codigo= '" + codigo + "'", 
			90 => "SELECT " + campo + " FROM examenesgruL WHERE codigo= '" + codigo + "'", 
			99 => "SELECT " + campo + " FROM condicionesL WHERE codigo= '" + codigo + "'", 
			_ => "SELECT " + campo + " FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " AND codigo= '" + codigo + "'", 
		};
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				result = string.Empty;
				return result;
			}
			oleDbDataReader.Read();
			switch (campo)
			{
			case "nombre":
				result = oleDbDataReader["nombre"].ToString();
				return result;
			case "compacto":
				result = oleDbDataReader["compacto"].ToString();
				return result;
			case "sigla":
				result = oleDbDataReader["sigla"].ToString();
				return result;
			case "descripcion":
				result = oleDbDataReader["descripcion"].ToString();
				return result;
			}
		}
		return result;
	}

	public static string NombreDe(int numero)
	{
		bool flag = false;
		if (numero == 320)
		{
			numero = 32;
			flag = true;
		}
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM elementosdefL WHERE numero= " + Conversions.ToString(numero), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (flag)
				{
					return "DV";
				}
				return oleDbDataReader["nombre"].ToString();
			}
			return string.Empty;
		}
	}

	public static string CodigoDe(string tipo, string nombre, string campo = "nombre")
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		int num = default;
		if ((Operators.CompareString(tipo, "N", TextCompare: false) == 0) | (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0))
		{
			num = -1;
		}
		if ((Operators.CompareString(tipo, "P", TextCompare: false) == 0) | (Operators.CompareString(tipo, "examen", TextCompare: false) == 0))
		{
			num = 0;
		}
		if ((Operators.CompareString(tipo, "C", TextCompare: false) == 0) | (Operators.CompareString(tipo, "caracteristica", TextCompare: false) == 0))
		{
			num = 0;
		}
		if ((Operators.CompareString(tipo, "A", TextCompare: false) == 0) | (Operators.CompareString(tipo, "antibiotico", TextCompare: false) == 0))
		{
			num = 0;
		}
		if ((Operators.CompareString(tipo, "B", TextCompare: false) == 0) | (Operators.CompareString(tipo, "bacteria", TextCompare: false) == 0))
		{
			num = 20;
		}
		if ((Operators.CompareString(tipo, "S", TextCompare: false) == 0) | (Operators.CompareString(tipo, "seccion", TextCompare: false) == 0))
		{
			num = 2;
		}
		if ((Operators.CompareString(tipo, "M", TextCompare: false) == 0) | (Operators.CompareString(tipo, "muestra", TextCompare: false) == 0))
		{
			num = 17;
		}
		if ((Operators.CompareString(tipo, "I", TextCompare: false) == 0) | (Operators.CompareString(tipo, "insumo", TextCompare: false) == 0))
		{
			num = 0;
		}
		if ((Operators.CompareString(tipo, "E1", TextCompare: false) == 0) | (Operators.CompareString(tipo, "1", TextCompare: false) == 0))
		{
			num = 1;
		}
		if ((Operators.CompareString(tipo, "E2", TextCompare: false) == 0) | (Operators.CompareString(tipo, "2", TextCompare: false) == 0))
		{
			num = 2;
		}
		if ((Operators.CompareString(tipo, "E5", TextCompare: false) == 0) | (Operators.CompareString(tipo, "5", TextCompare: false) == 0))
		{
			num = 5;
		}
		if ((Operators.CompareString(tipo, "E6", TextCompare: false) == 0) | (Operators.CompareString(tipo, "6", TextCompare: false) == 0))
		{
			num = 6;
		}
		if ((Operators.CompareString(tipo, "E7", TextCompare: false) == 0) | (Operators.CompareString(tipo, "7", TextCompare: false) == 0))
		{
			num = 7;
		}
		if ((Operators.CompareString(tipo, "E8", TextCompare: false) == 0) | (Operators.CompareString(tipo, "8", TextCompare: false) == 0))
		{
			num = 8;
		}
		if ((Operators.CompareString(tipo, "E9", TextCompare: false) == 0) | (Operators.CompareString(tipo, "9", TextCompare: false) == 0))
		{
			num = 9;
		}
		if ((Operators.CompareString(tipo, "E10", TextCompare: false) == 0) | (Operators.CompareString(tipo, "10", TextCompare: false) == 0))
		{
			num = 10;
		}
		if ((Operators.CompareString(tipo, "E16", TextCompare: false) == 0) | (Operators.CompareString(tipo, "16", TextCompare: false) == 0))
		{
			num = 16;
		}
		if (Operators.CompareString(tipo, "subseccion", TextCompare: false) == 0)
		{
			num = 3;
		}
		if (Operators.CompareString(tipo, "forma", TextCompare: false) == 0)
		{
			num = 22;
		}
		if (Operators.CompareString(tipo, "prestador", TextCompare: false) == 0)
		{
			num = 21;
		}
		if (Operators.CompareString(tipo, "categoria", TextCompare: false) == 0)
		{
			num = 4;
		}
		if ((Operators.CompareString(tipo, "SG", TextCompare: false) == 0) | (Operators.CompareString(tipo, "G", TextCompare: false) == 0))
		{
			num = 90;
		}
		if (Operators.CompareString(tipo, "condicion", TextCompare: false) == 0)
		{
			num = 99;
		}
		string cmdText = num switch
		{
			0 => "SELECT codigo FROM examenesdefL WHERE " + campo + "= '" + nombre + "'", 
			1 => "SELECT codigo FROM elementos1L WHERE " + campo + "= '" + nombre + "'", 
			90 => "SELECT codigo FROM examenesgruL WHERE " + campo + "= '" + nombre + "' AND tipo= '" + tipo + "'", 
			99 => "SELECT codigo FROM condicionesL WHERE " + campo + "= '" + nombre + "'", 
			_ => "SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " AND " + campo + "= '" + nombre + "'", 
		};
		OleDbConnection oleDbConnection = new OleDbConnection(text);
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

	public static int OrdenDe(string ncorrel, int unico)
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT " + ncorrel + " FROM ordenesL WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				result = 0;
				return result;
			}
			oleDbDataReader.Read();
			switch (ncorrel)
			{
			case "diario":
				result = Conversions.ToInteger(oleDbDataReader["diario"]);
				return result;
			case "mensual":
				result = Conversions.ToInteger(oleDbDataReader["mensual"]);
				return result;
			case "anual":
				result = Conversions.ToInteger(oleDbDataReader["anual"]);
				return result;
			case "unico":
				result = Conversions.ToInteger(oleDbDataReader["unico"]);
				return result;
			case "gdiario":
				result = Conversions.ToInteger(oleDbDataReader["gdiario"]);
				return result;
			case "gmensual":
				result = Conversions.ToInteger(oleDbDataReader["gmensual"]);
				return result;
			case "ganual":
				result = Conversions.ToInteger(oleDbDataReader["ganual"]);
				return result;
			case "gunico":
				result = Conversions.ToInteger(oleDbDataReader["gunico"]);
				return result;
			}
		}
		return result;
	}

	public static string CodigoDeUsuario(string nombre)
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		string cmdText = "SELECT codigo FROM usuariosL WHERE nombre= '" + nombre + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(text);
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

	public static string NombreDeUsuario(string usuario)
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM usuariosL WHERE codigo= '" + usuario + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return usuario;
		}
	}

	public static bool EsAdmin(object usuario)
	{
		bool result;
		try
		{
			string text = MyProject.Forms.Menu00_Base.LServidor.Text;
			OleDbConnection oleDbConnection = new OleDbConnection(text);
			OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT admin FROM usuariosL WHERE nombre= '", usuario), "' AND admin> 0")), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool EsSoporte(object usuario)
	{
		bool result;
		try
		{
			string text = MyProject.Forms.Menu00_Base.LServidor.Text;
			OleDbConnection oleDbConnection = new OleDbConnection(text);
			OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT admin FROM usuariosL WHERE nombre= '", usuario), "' AND admin> 1")), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool EsEspecialista(object usuario)
	{
		bool result;
		try
		{
			string text = MyProject.Forms.Menu00_Base.LServidor.Text;
			OleDbConnection oleDbConnection = new OleDbConnection(text);
			OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT funcion FROM usuariosL WHERE nombre= '", usuario), "' AND funcion= 'E'")), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string IngresoDe(string estacion, string usuario)
	{
		string text = "";
		string text2 = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text2);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM usuariosL WHERE nombre= '" + usuario + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				usuario = oleDbDataReader["codigo"].ToString();
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(text2);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT fechahora FROM ingresosL WHERE estacion= '" + estacion + "' AND usuario= '" + usuario + "' ORDER BY fechahora DESC", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				text = oleDbDataReader2["fechahora"].ToString();
			}
		}
		checked
		{
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				DateTime dateTime = Conversions.ToDate(Strings.Mid(text, 5, 2) + "." + Strings.Mid(text, 3, 2) + ".20" + Strings.Mid(text, 1, 2) + " " + Strings.Mid(text, 7, 2) + ":" + Strings.Mid(text, 9, 2));
				int num = DateAndTime.Now.DayOfYear - dateTime.DayOfYear;
				if (num < 0)
				{
					num += 365;
				}
				int num2 = DateAndTime.Now.Minute - dateTime.Minute;
				int num3 = DateAndTime.Now.Hour - dateTime.Hour;
				if (num2 < 0)
				{
					num2 += 60;
					num3++;
				}
				if (num3 < 0)
				{
					num3 += 24;
					num--;
				}
				return num + ":" + num3.ToString("00") + ":" + num2.ToString("00");
			}
			return "0:00:00";
		}
	}

	public static bool CierrePara(string estacion, int sesion)
	{
		string text = MyProject.Forms.Menu00_Base.LServidor.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(text);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cierre FROM ingresosL WHERE estacion= '" + estacion + "' AND sesion= " + Conversions.ToString(sesion) + " AND condicion= 1 AND cierre= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public static void CerrarSesion()
	{
		if (Versioned.IsNumeric(MyProject.Forms.Menu00_Base.LSesion.Text))
		{
			string text = MyProject.Forms.Menu00_Base.LServidor.Text;
			OleDbConnection oleDbConnection = new OleDbConnection(text);
			string cmdText = "UPDATE ingresosL SET condicion= 2 WHERE estacion= '" + MyProject.Forms.Menu00_Base.TSSLEstacion.Text + "' AND sesion= " + MyProject.Forms.Menu00_Base.LSesion.Text;
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
	}

	public static string NombreFiltrado(string texto)
	{
		string text = "";
		int length = texto.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			text = ((Operators.CompareString(Strings.Mid(texto, num, 1), "'", TextCompare: false) != 0) ? (text + Strings.Mid(texto, num, 1)) : (text + "^"));
			num = checked(num + 1);
		}
		return text;
	}

	public static string PuntoDe(string texto)
	{
		int length = texto.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(texto, num, 1), ",", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref texto, num, 1, ".");
			}
			num = checked(num + 1);
		}
		if (Operators.CompareString(Strings.Left(texto, 1), ".", TextCompare: false) == 0)
		{
			texto = "0" + texto;
		}
		return texto;
	}

	public static int DecimalDe(string hex)
	{
		int length = hex.Length;
		int num = 0;
		int num2 = length;
		int num3 = 1;
		checked
		{
			int num6 = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				switch (Strings.Mid(hex, num3, 1))
				{
				case "0":
					num6 = 0;
					break;
				case "1":
					num6 = 1;
					break;
				case "2":
					num6 = 2;
					break;
				case "3":
					num6 = 3;
					break;
				case "4":
					num6 = 4;
					break;
				case "5":
					num6 = 5;
					break;
				case "6":
					num6 = 6;
					break;
				case "7":
					num6 = 7;
					break;
				case "8":
					num6 = 8;
					break;
				case "9":
					num6 = 9;
					break;
				case "A":
					num6 = 10;
					break;
				case "B":
					num6 = 11;
					break;
				case "C":
					num6 = 12;
					break;
				case "D":
					num6 = 13;
					break;
				case "E":
					num6 = 14;
					break;
				case "F":
					num6 = 15;
					break;
				}
				num = (int)Math.Round((double)num + (double)num6 * Math.Pow(16.0, length - num3));
				num3++;
			}
			return num;
		}
	}

	public static bool MultiploDe(int numero, int @base)
	{
		if (((double)numero / (double)@base).ToString().Contains(",") | ((double)numero / (double)@base).ToString().Contains("."))
		{
			return false;
		}
		return true;
	}

	public static void Pausa(int segundos)
	{
		int second = DateAndTime.Now.Second;
		checked
		{
			second += segundos;
			if (second >= 60)
			{
				second -= 60;
			}
			while (second != DateAndTime.Now.Second)
			{
			}
		}
	}
}
