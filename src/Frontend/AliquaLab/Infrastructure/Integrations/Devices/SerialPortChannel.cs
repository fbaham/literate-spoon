using System.IO.Ports;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>
/// Puerto serie con los valores que usa el legacy (los predeterminados de <see cref="SerialPort"/>:
/// 9600 baudios, 8 bits, sin paridad, 1 bit de parada y sin control de flujo).
/// </summary>
public sealed class SerialPortChannel : ILabelPortChannel
{
    public bool Handles(string portName)
    {
        return portName.StartsWith("COM", StringComparison.OrdinalIgnoreCase);
    }

    public Stream Open(string portName, TimeSpan writeTimeout)
    {
        var port = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
        {
            WriteTimeout = (int)writeTimeout.TotalMilliseconds,
        };

        try
        {
            port.Open();
            return new SerialPortStream(port);
        }
        catch
        {
            port.Dispose();
            throw;
        }
    }

    /// <summary>Stream de solo escritura que cierra el puerto al liberarse.</summary>
    private sealed class SerialPortStream(SerialPort port) : Stream
    {
        public override bool CanRead => false;

        public override bool CanSeek => false;

        public override bool CanWrite => true;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Write(byte[] buffer, int offset, int count) => port.Write(buffer, offset, count);

        public override void Flush() => port.BaseStream.Flush();

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                port.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
