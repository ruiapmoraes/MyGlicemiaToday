using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Application.Mappers;
using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Domain.Exceptions;
using MyGlicemiaToday.Domain.Repositories;

namespace MyGlicemiaToday.Application.Afericoes;

public interface IAfericaoUseCases
{
    Task<Result<AfericaoDto>> RegistrarAsync(RegistrarAfericaoRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> RemoverAsync(Guid afericaoId, CancellationToken cancellationToken = default);
}

public sealed class AfericaoUseCases(
    IPacienteRepository pacienteRepository,
    IAfericaoGlicemiaRepository afericaoRepository) : IAfericaoUseCases
{
    public async Task<Result<AfericaoDto>> RegistrarAsync(
        RegistrarAfericaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var paciente = await pacienteRepository.ObterPorIdAsync(request.PacienteId, cancellationToken);
        if (paciente is null)
            return Result<AfericaoDto>.Failure("Paciente não encontrado.", ErrorType.NotFound);

        try
        {
            var afericao = paciente.RegistrarAfericao(
                request.ValorMgDl,
                request.DataHoraAfericao,
                request.Momento.ToDomain(),
                request.Observacao);

            await afericaoRepository.AdicionarAsync(afericao, cancellationToken);
            await afericaoRepository.SalvarAlteracoesAsync(cancellationToken);

            return Result<AfericaoDto>.Success(afericao.ToDto(paciente));
        }
        catch (DomainException ex)
        {
            return Result<AfericaoDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }

    public async Task<Result<bool>> RemoverAsync(Guid afericaoId, CancellationToken cancellationToken = default)
    {
        var afericao = await afericaoRepository.ObterPorIdAsync(afericaoId, cancellationToken);
        if (afericao is null)
            return Result<bool>.Failure("Aferição não encontrada.", ErrorType.NotFound);

        await afericaoRepository.RemoverAsync(afericao, cancellationToken);
        await afericaoRepository.SalvarAlteracoesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
