namespace AliquaLab.Presentation.Common;

/// <summary>Crea formularios, cada uno con su propio scope de inyección de dependencias.</summary>
public interface IFormFactory
{
    /// <summary>Crea el formulario; su scope se libera cuando el formulario se desecha.</summary>
    TForm Create<TForm>()
        where TForm : Form;

    /// <inheritdoc cref="Create{TForm}"/>
    Form Create(Type formType);
}
