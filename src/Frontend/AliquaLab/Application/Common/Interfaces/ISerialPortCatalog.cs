namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Puertos serie de este equipo. Solo los enumera, no los abre.</summary>
public interface ISerialPortCatalog
{
    IReadOnlyList<string> GetPortNames();
}
