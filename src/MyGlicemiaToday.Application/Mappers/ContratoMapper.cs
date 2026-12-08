using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Enums;

namespace MyGlicemiaToday.Application.Mappers;

public static class ContratoMapper
{
    public static TipoPerfilGlicemico ToDomain(this TipoPerfilDto dto) => (TipoPerfilGlicemico)(int)dto;
    public static TipoPerfilDto ToDto(this TipoPerfilGlicemico domain) => (TipoPerfilDto)(int)domain;

    public static MomentoAfericao ToDomain(this MomentoAfericaoDto dto) => (MomentoAfericao)(int)dto;
    public static MomentoAfericaoDto ToDto(this MomentoAfericao domain) => (MomentoAfericaoDto)(int)domain;

    public static ClassificacaoGlicemicaDto ToDto(this ClassificacaoGlicemica domain) => (ClassificacaoGlicemicaDto)(int)domain;

    public static AfericaoDto ToDto(this AfericaoGlicemia afericao, Paciente paciente) =>
        new(
            afericao.Id,
            afericao.PacienteId,
            afericao.ValorMgDl,
            afericao.DataHoraAfericao,
            afericao.Momento.ToDto(),
            paciente.ClassificarValor(afericao.ValorMgDl).ToDto(),
            afericao.Observacao);
}
