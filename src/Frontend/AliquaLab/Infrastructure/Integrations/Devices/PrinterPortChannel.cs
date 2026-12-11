namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Puerto paralelo (<c>LPTn</c>) o impresora compartida (<c>\\equipo\recurso</c>), escritos como archivo.</summary>
public sealed class PrinterPortChannel : ILabelPortChannel
{
    public bool Handles(string portName)
    {
        return portName.StartsWith("LPT", StringComparison.OrdinalIgnoreCase)
            || portName.StartsWith(@"\\", StringComparison.Ordinal);
    }

    public Stream Open(string portName, TimeSpan writeTimeout)
    {
        var path = portName.StartsWith(@"\\", StringComparison.Ordinal) ? portName : @"\\.\" + portName;

        return new FileStream(path, FileMode.Create, FileAccess.Write);
    }
}
