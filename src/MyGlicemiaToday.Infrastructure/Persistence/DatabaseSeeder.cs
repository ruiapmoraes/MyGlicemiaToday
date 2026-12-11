using Microsoft.EntityFrameworkCore;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Enums;

namespace MyGlicemiaToday.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task InicializarESeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (await dbContext.UnidadesSaude.AnyAsync(cancellationToken))
            return;

        var ubsCentro = new UnidadeSaude(
            "UBS Centro",
            codigoCnes: "2078451",
            cidade: "Guarulhos",
            uf: "SP");

        var ubsVilaGalvao = new UnidadeSaude(
            "UBS Vila Galvão",
            codigoCnes: "2079120",
            cidade: "Guarulhos",
            uf: "SP");

        await dbContext.UnidadesSaude.AddRangeAsync([ubsCentro, ubsVilaGalvao], cancellationToken);

        var agoraLocal = DateTimeOffset.Now;
        var hoje = new DateTimeOffset(agoraLocal.Year, agoraLocal.Month, agoraLocal.Day, 0, 0, 0, agoraLocal.Offset);

        var maria = new Paciente(
            ubsCentro.Id,
            "Maria Clara Oliveira",
            new DateOnly(1984, 5, 14),
            TipoPerfilGlicemico.Tipo2,
            metaMinimaMgDl: 70,
            metaMaximaMgDl: 140,
            prontuario: "78927",
            observacoes: "Controle com metformina e caminhada diária.");

        var joao = new Paciente(
            ubsCentro.Id,
            "João Pedro Santos",
            new DateOnly(1998, 11, 2),
            TipoPerfilGlicemico.Tipo1,
            metaMinimaMgDl: 70,
            metaMaximaMgDl: 160,
            prontuario: "45102",
            observacoes: "Monitoramento intensivo pré e pós-prandial.");

        var ana = new Paciente(
            ubsVilaGalvao.Id,
            "Ana Beatriz Ferreira",
            new DateOnly(1992, 3, 27),
            TipoPerfilGlicemico.Gestacional,
            metaMinimaMgDl: 65,
            metaMaximaMgDl: 120,
            prontuario: "91304",
            observacoes: "Acompanhamento gestacional rigoroso (jejum e 1h/2h pós-refeição).");

        var random = new Random(42);

        for (var diaOffset = 13; diaOffset >= 0; diaOffset--)
        {
            var dataBase = hoje.AddDays(-diaOffset);

            maria.RegistrarAfericao(random.Next(88, 128), dataBase.AddHours(7).AddMinutes(15), MomentoAfericao.Jejum);
            maria.RegistrarAfericao(random.Next(118, 165), dataBase.AddHours(14).AddMinutes(10), MomentoAfericao.PosRefeicao,
                diaOffset == 1 ? "Almoço com mais carboidratos" : null);
            maria.RegistrarAfericao(random.Next(95, 138), dataBase.AddHours(22), MomentoAfericao.AntesDormir);

            var jejumJoao = diaOffset == 0 ? 64 : random.Next(78, 145);
            joao.RegistrarAfericao(jejumJoao, dataBase.AddHours(7).AddMinutes(30), MomentoAfericao.Jejum,
                jejumJoao < 70 ? "Leve tontura ao acordar" : null);
            joao.RegistrarAfericao(random.Next(95, 155), dataBase.AddHours(12), MomentoAfericao.PreRefeicao);
            var posJoao = diaOffset == 2 ? 214 : random.Next(125, 195);
            joao.RegistrarAfericao(posJoao, dataBase.AddHours(14).AddMinutes(30), MomentoAfericao.PosRefeicao);
            joao.RegistrarAfericao(random.Next(85, 150), dataBase.AddHours(22).AddMinutes(15), MomentoAfericao.AntesDormir);

            ana.RegistrarAfericao(random.Next(72, 96), dataBase.AddHours(7), MomentoAfericao.Jejum);
            ana.RegistrarAfericao(random.Next(98, 132), dataBase.AddHours(13).AddMinutes(45), MomentoAfericao.PosRefeicao);
            ana.RegistrarAfericao(random.Next(84, 118), dataBase.AddHours(21).AddMinutes(30), MomentoAfericao.AntesDormir);
        }

        await dbContext.Pacientes.AddRangeAsync([maria, joao, ana], cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
