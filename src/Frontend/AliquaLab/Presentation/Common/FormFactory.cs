using Microsoft.Extensions.DependencyInjection;

namespace AliquaLab.Presentation.Common;

public sealed class FormFactory : IFormFactory
{
    private readonly IServiceScopeFactory _scopeFactory;

    public FormFactory(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public TForm Create<TForm>()
        where TForm : Form
    {
        return (TForm)Create(typeof(TForm));
    }

    public Form Create(Type formType)
    {
        var scope = _scopeFactory.CreateScope();
        try
        {
            var form = (Form)scope.ServiceProvider.GetRequiredService(formType);

            // Un formulario no modal se desecha al cerrarse; uno modal, cuando lo desecha quien lo abrió.
            form.Disposed += (_, _) => scope.Dispose();

            return form;
        }
        catch
        {
            scope.Dispose();
            throw;
        }
    }
}
