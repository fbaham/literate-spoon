using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Recepcion.Dtos;

namespace AliquaLab.Application.Features.Recepcion.Services;

// Mantención de las condiciones de recepción y rechazo (condicionesL).
public sealed partial class RecepcionService
{
    public Task<IReadOnlyList<CondicionDto>> GetConditionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return _data.GetConditionsAsync(cancellationToken);
    }

    public async Task SaveConditionAsync(
        CondicionDto condition, bool isNew, CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();
        ArgumentNullException.ThrowIfNull(condition);
        var value = new CondicionDto(condition.Codigo?.Trim() ?? "", condition.Descripcion?.Trim() ?? "");
        await _conditionValidator.ValidateRequestAsync(value, cancellationToken);

        if (isNew)
        {
            if (!await _data.CreateConditionAsync(value, cancellationToken))
            {
                throw new ConflictException("Este código ya está asignado.");
            }
        }
        else if (!await _data.UpdateConditionAsync(value, cancellationToken))
        {
            throw new NotFoundException("La condición ya no existe.");
        }
    }

    public async Task DeleteConditionAsync(string code, CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();

        if (!await _data.DeleteConditionAsync(code, cancellationToken))
        {
            throw new NotFoundException("La condición ya no existe.");
        }
    }

    private void EnsureAdministrator()
    {
        EnsureAccess();

        if (_session.Current?.User.EsAdmin != true)
        {
            throw new ForbiddenAccessException("Solo un administrador puede modificar las condiciones.");
        }
    }
}
