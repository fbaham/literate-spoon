using System.ComponentModel;
using System.IO.Ports;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Infrastructure.Integrations.Devices;

public sealed class SerialPortCatalog : ISerialPortCatalog
{
    public IReadOnlyList<string> GetPortNames()
    {
        try
        {
            return SerialPort.GetPortNames().Order(StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (Win32Exception)
        {
            // La lista es solo informativa.
            return [];
        }
    }
}
