using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using MyGlicemiaToday.Application.Export;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Pacientes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MyGlicemiaToday.Infrastructure.Export;

public sealed class PacienteExportService : IPacienteExportService
{
    static PacienteExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public ExportedFile ExportarExcel(PacienteDetalheAgrupadoDto detalhe)
    {
        using var workbook = new XLWorkbook();

        var resumoSheet = workbook.Worksheets.Add("Resumo");
        resumoSheet.Cell("A1").Value = "My Glicemia Today - Relatório Glicêmico";
        resumoSheet.Range("A1:B1").Merge().Style
            .Font.SetBold(true)
            .Font.SetFontSize(14)
            .Font.SetFontColor(XLColor.FromHtml("#0F766E"));

        resumoSheet.Cell("A3").Value = "Paciente";
        resumoSheet.Cell("B3").Value = detalhe.Nome;
        resumoSheet.Cell("A4").Value = "Perfil";
        resumoSheet.Cell("B4").Value = NomePerfil(detalhe.TipoPerfil);
        resumoSheet.Cell("A5").Value = "Meta (mg/dL)";
        resumoSheet.Cell("B5").Value = $"{detalhe.MetaMinimaMgDl} - {detalhe.MetaMaximaMgDl}";
        resumoSheet.Cell("A6").Value = "Total de Aferições";
        resumoSheet.Cell("B6").Value = detalhe.ResumoPeriodo.TotalAfericoes;
        resumoSheet.Cell("A7").Value = "Média do Período (mg/dL)";
        resumoSheet.Cell("B7").Value = detalhe.ResumoPeriodo.MediaMgDl?.ToString("F1", CultureInfo.InvariantCulture) ?? "-";
        resumoSheet.Cell("A8").Value = "Mínima / Máxima (mg/dL)";
        resumoSheet.Cell("B8").Value = detalhe.ResumoPeriodo.MinimaMgDl.HasValue
            ? $"{detalhe.ResumoPeriodo.MinimaMgDl} / {detalhe.ResumoPeriodo.MaximaMgDl}"
            : "-";
        resumoSheet.Cell("A9").Value = "Dentro da Meta (%)";
        resumoSheet.Cell("B9").Value = $"{detalhe.ResumoPeriodo.PercentualDentroDaMeta:F1}%";
        resumoSheet.Cell("A10").Value = "Hipoglicemias / Hiperglicemias";
        resumoSheet.Cell("B10").Value = $"{detalhe.ResumoPeriodo.QuantidadeHipoglicemia} / {detalhe.ResumoPeriodo.QuantidadeHiperglicemia}";

        resumoSheet.Range("A3:A10").Style.Font.SetBold(true);
        resumoSheet.Columns().AdjustToContents();

        var afericoesSheet = workbook.Worksheets.Add("Aferições");
        var headers = new[] { "Data", "Hora", "Valor (mg/dL)", "Momento", "Classificação", "Média do Dia", "Observação" };
        for (var c = 0; c < headers.Length; c++)
        {
            var cell = afericoesSheet.Cell(1, c + 1);
            cell.Value = headers[c];
            cell.Style.Font.SetBold(true);
            cell.Style.Font.SetFontColor(XLColor.White);
            cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0D9488"));
        }

        var row = 2;
        foreach (var dia in detalhe.DiasAgrupados)
        {
            foreach (var a in dia.Afericoes)
            {
                afericoesSheet.Cell(row, 1).Value = dia.Data.ToString("dd/MM/yyyy");
                afericoesSheet.Cell(row, 2).Value = a.DataHoraAfericao.ToLocalTime().ToString("HH:mm");
                afericoesSheet.Cell(row, 3).Value = a.ValorMgDl;
                afericoesSheet.Cell(row, 4).Value = NomeMomento(a.Momento);
                var classifCell = afericoesSheet.Cell(row, 5);
                classifCell.Value = NomeClassificacao(a.Classificacao);
                classifCell.Style.Fill.SetBackgroundColor(CorClassificacaoExcel(a.Classificacao));
                afericoesSheet.Cell(row, 6).Value = dia.MediaDiariaMgDl;
                afericoesSheet.Cell(row, 7).Value = a.Observacao ?? string.Empty;
                row++;
            }
        }

        afericoesSheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var slug = GerarSlug(detalhe.Nome);
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        return new ExportedFile(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"glicemia-{slug}-{timestamp}.xlsx");
    }

    public ExportedFile ExportarPdf(PacienteDetalheAgrupadoDto detalhe)
    {
        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontSize(10).FontColor("#0F172A"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("My Glicemia Today").FontSize(18).Bold().FontColor("#0D9488");
                            c.Item().Text($"Relatório Glicêmico — {detalhe.Nome}").FontSize(12).SemiBold();
                        });
                        row.ConstantItem(150).AlignRight().Column(c =>
                        {
                            c.Item().Text($"Gerado em {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8).FontColor("#64748B");
                            c.Item().Text($"Meta: {detalhe.MetaMinimaMgDl}–{detalhe.MetaMaximaMgDl} mg/dL").FontSize(9).SemiBold();
                        });
                    });
                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor("#E2E8F0");
                });

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Background("#F8FAFC").Border(1).BorderColor("#E2E8F0").Padding(10).Row(row =>
                    {
                        row.RelativeItem().Text($"Perfil: {NomePerfil(detalhe.TipoPerfil)}");
                        row.RelativeItem().Text($"Aferições: {detalhe.ResumoPeriodo.TotalAfericoes}");
                        row.RelativeItem().Text($"Média: {(detalhe.ResumoPeriodo.MediaMgDl.HasValue ? $"{detalhe.ResumoPeriodo.MediaMgDl:F1} mg/dL" : "—")}");
                        row.RelativeItem().Text($"Na meta: {detalhe.ResumoPeriodo.PercentualDentroDaMeta:F1}%");
                    });

                    if (detalhe.DiasAgrupados.Count > 1)
                    {
                        var svgGrafico = GerarGraficoSvg(detalhe);
                        col.Item().Border(1).BorderColor("#E2E8F0").Padding(8).Column(chartCol =>
                        {
                            chartCol.Item().PaddingBottom(4)
                                .Text($"Tendência das Médias Diárias (faixa verde: meta {detalhe.MetaMinimaMgDl}–{detalhe.MetaMaximaMgDl} mg/dL)")
                                .FontSize(9).SemiBold().FontColor("#0F766E");
                            chartCol.Item().Svg(svgGrafico);
                        });
                    }

                    if (detalhe.DiasAgrupados.Count == 0)
                    {
                        col.Item().Text("Nenhuma aferição registrada para o período selecionado.").Italic().FontColor("#64748B");
                    }
                    else
                    {
                        foreach (var dia in detalhe.DiasAgrupados)
                        {
                            col.Item().Column(dayCol =>
                            {
                                dayCol.Item().Background("#CCFBF1").Padding(6).Row(r =>
                                {
                                    r.RelativeItem().Text(dia.Data.ToString("dd/MM/yyyy (dddd)")).Bold().FontColor("#0F766E");
                                    r.ConstantItem(220).AlignRight()
                                        .Text($"Média: {dia.MediaDiariaMgDl:F1} mg/dL | Mín/Máx: {dia.MinimaDiariaMgDl}/{dia.MaximaDiariaMgDl}")
                                        .FontSize(9).FontColor("#0F766E");
                                });

                                dayCol.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(cols =>
                                    {
                                        cols.ConstantColumn(55);
                                        cols.ConstantColumn(80);
                                        cols.ConstantColumn(95);
                                        cols.ConstantColumn(110);
                                        cols.RelativeColumn();
                                    });

                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#CBD5E1").Padding(4).Text("Hora").Bold();
                                        h.Cell().BorderBottom(1).BorderColor("#CBD5E1").Padding(4).Text("Valor").Bold();
                                        h.Cell().BorderBottom(1).BorderColor("#CBD5E1").Padding(4).Text("Momento").Bold();
                                        h.Cell().BorderBottom(1).BorderColor("#CBD5E1").Padding(4).Text("Classificação").Bold();
                                        h.Cell().BorderBottom(1).BorderColor("#CBD5E1").Padding(4).Text("Observação").Bold();
                                    });

                                    foreach (var a in dia.Afericoes)
                                    {
                                        table.Cell().BorderBottom(1).BorderColor("#F1F5F9").Padding(4)
                                            .Text(a.DataHoraAfericao.ToLocalTime().ToString("HH:mm"));
                                        table.Cell().BorderBottom(1).BorderColor("#F1F5F9").Padding(4)
                                            .Text($"{a.ValorMgDl} mg/dL").SemiBold();
                                        table.Cell().BorderBottom(1).BorderColor("#F1F5F9").Padding(4)
                                            .Text(NomeMomento(a.Momento));
                                        table.Cell().BorderBottom(1).BorderColor("#F1F5F9").Padding(4)
                                            .Text(NomeClassificacao(a.Classificacao));
                                        table.Cell().BorderBottom(1).BorderColor("#F1F5F9").Padding(4)
                                            .Text(a.Observacao ?? "—").FontColor("#475569");
                                    }
                                });
                            });
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("My Glicemia Today • Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf();

        var slug = GerarSlug(detalhe.Nome);
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        return new ExportedFile(bytes, "application/pdf", $"glicemia-{slug}-{timestamp}.pdf");
    }

    public ExportedFile ExportarPdfMapaMensalAmgc(
        PacienteDetalheAgrupadoDto detalhe,
        int ano,
        int mes,
        string? unidade = null,
        string? prontuario = null)
    {
        var diasNoMes = detalhe.DiasAgrupados.ToDictionary(d => d.Data.Day, d => d);

        var colunas = new (string Titulo, string Svg)[]
        {
            ("Jejum", SvgSol()),
            ("2h após o\ncafé", SvgCafe()),
            ("Antes do\nalmoço", SvgPratoVazio()),
            ("2h após o\nalmoço", SvgPratoCheio()),
            ("Antes do\njantar", SvgPratoVazio()),
            ("2h após o\njantar", SvgPratoCheio()),
            ("Ao deitar", SvgLuaZzz()),
            ("Madrugada", SvgMadrugada())
        };

        var unidadeTexto = string.IsNullOrWhiteSpace(unidade) ? "____________________________" : unidade.Trim();
        var prontuarioTexto = string.IsNullOrWhiteSpace(prontuario) ? "________________" : prontuario.Trim();

        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(22);
                page.MarginVertical(18);
                page.DefaultTextStyle(x => x.FontSize(9).FontColor("#111827"));

                page.Content().Column(col =>
                {
                    col.Item().Text("Protocolo de Automonitoramento Domiciliar da Glicemia Capilar (AMGC) - Secretaria da Saúde")
                        .FontSize(8.5f).FontColor("#4B5563");
                    col.Item().PaddingBottom(6).LineHorizontal(0.75f).LineColor("#6B7280");

                    col.Item().AlignCenter().PaddingBottom(8)
                        .Text("ANEXO 5 – AUTOMONITORAMENTO DA GLICEMIA CAPILAR DOMICILIAR (AMGC)")
                        .FontSize(10).Bold();

                    col.Item().PaddingBottom(3).Text(t =>
                    {
                        t.Span("Unidade: ").SemiBold();
                        t.Span(unidadeTexto);
                    });

                    col.Item().PaddingBottom(3).Text(t =>
                    {
                        t.Span("Mês: ").SemiBold();
                        t.Span($"{mes:00} / {ano}");
                    });

                    col.Item().PaddingBottom(8).Row(r =>
                    {
                        r.RelativeItem().Text(t =>
                        {
                            t.Span("Nome: ").SemiBold();
                            t.Span(detalhe.Nome);
                        });
                        r.ConstantItem(170).AlignRight().Text(t =>
                        {
                            t.Span("Prontuário: ").SemiBold();
                            t.Span(prontuarioTexto);
                        });
                    });

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(34);
                            for (var i = 0; i < 8; i++)
                                cols.RelativeColumn();
                        });

                        table.Header(h =>
                        {
                            h.Cell().Border(0.75f).BorderColor("#374151").Padding(3).AlignCenter().AlignMiddle()
                                .Text("Data").FontSize(8.5f).Bold();

                            foreach (var (titulo, svg) in colunas)
                            {
                                h.Cell().Border(0.75f).BorderColor("#374151").Padding(3).Column(hc =>
                                {
                                    hc.Item().AlignCenter().Text(titulo).FontSize(7.5f).Bold().AlignCenter();
                                    hc.Item().PaddingTop(2).AlignCenter().Width(24).Height(22).Svg(svg);
                                });
                            }
                        });

                        for (var dia = 1; dia <= 31; dia++)
                        {
                            var bg = dia % 2 == 0 ? "#FAFAFA" : "#FFFFFF";
                            table.Cell().Background(bg).Border(0.6f).BorderColor("#4B5563")
                                .Height(18).AlignCenter().AlignMiddle()
                                .Text(dia.ToString()).FontSize(8.5f);

                            diasNoMes.TryGetValue(dia, out var registroDia);
                            var slots = AgruparPorSlotAmgc(registroDia);

                            for (var slot = 0; slot < 8; slot++)
                            {
                                var texto = slots[slot];
                                table.Cell().Background(bg).Border(0.6f).BorderColor("#4B5563")
                                    .Height(18).AlignCenter().AlignMiddle()
                                    .Text(texto).FontSize(8.5f).SemiBold();
                            }
                        }
                    });

                    col.Item().PaddingTop(8).AlignCenter()
                        .Text("Atenção: Este mapa deve ser apresentado no dia de retirada de insumos.")
                        .FontSize(8.5f).Bold();
                });

                page.Footer().AlignRight().Text($"My Glicemia Today • Meta: {detalhe.MetaMinimaMgDl}–{detalhe.MetaMaximaMgDl} mg/dL")
                    .FontSize(7).FontColor("#6B7280");
            });
        }).GeneratePdf();

        var slug = GerarSlug(detalhe.Nome);
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        return new ExportedFile(bytes, "application/pdf", $"mapa-amgc-{slug}-{ano}{mes:00}-{timestamp}.pdf");
    }

    private static string[] AgruparPorSlotAmgc(AfericoesPorDiaDto? registroDia)
    {
        var slots = new string[8];
        if (registroDia is null)
            return slots;

        var buckets = Enumerable.Range(0, 8).Select(_ => new List<string>()).ToArray();

        foreach (var a in registroDia.Afericoes)
        {
            var slot = MapearSlotAmgc(a.Momento, a.DataHoraAfericao.ToLocalTime().Hour);
            buckets[slot].Add(a.ValorMgDl.ToString(CultureInfo.InvariantCulture));
        }

        for (var i = 0; i < 8; i++)
            slots[i] = buckets[i].Count > 0 ? string.Join(" / ", buckets[i]) : string.Empty;

        return slots;
    }

    private static int MapearSlotAmgc(MomentoAfericaoDto momento, int horaLocal) => momento switch
    {
        MomentoAfericaoDto.Jejum => 0,
        MomentoAfericaoDto.PreRefeicao => horaLocal < 16 ? 2 : 4,
        MomentoAfericaoDto.PosRefeicao => horaLocal < 11 ? 1 : horaLocal < 17 ? 3 : 5,
        MomentoAfericaoDto.AntesDormir => 6,
        MomentoAfericaoDto.Madrugada => 7,
        _ => horaLocal switch
        {
            < 6 => 7,
            < 10 => 0,
            < 12 => 1,
            < 14 => 2,
            < 17 => 3,
            < 20 => 4,
            < 22 => 5,
            _ => 6
        }
    };

    private static string SvgSol() =>
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#111827\" stroke-width=\"1.5\"><circle cx=\"12\" cy=\"12\" r=\"4.5\"/><path d=\"M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M4.93 19.07l1.41-1.41M17.66 6.34l1.41-1.41\"/></svg>";

    private static string SvgCafe() =>
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#111827\" stroke-width=\"1.5\"><path d=\"M5 10h10v5a4 4 0 0 1-4 4H9a4 4 0 0 1-4-4v-5z\"/><path d=\"M15 11h2a2 2 0 0 1 0 4h-2\"/><path d=\"M4 20h13\"/><path d=\"M8 6c0-1 1-1.5 1-2.5M12 6c0-1 1-1.5 1-2.5\"/></svg>";

    private static string SvgPratoVazio() =>
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#111827\" stroke-width=\"1.5\"><circle cx=\"12\" cy=\"12\" r=\"6\"/><circle cx=\"12\" cy=\"12\" r=\"3.5\"/><path d=\"M3 6v6a1.5 1.5 0 0 0 1.5 1.5V19M4.5 6v4M6 6v4\"/><path d=\"M20 6v13M20 6c1 1.5 1 4 0 5.5\"/></svg>";

    private static string SvgPratoCheio() =>
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#111827\" stroke-width=\"1.5\"><circle cx=\"12\" cy=\"12\" r=\"6\"/><circle cx=\"10.5\" cy=\"11\" r=\"1.5\"/><circle cx=\"13.8\" cy=\"12.8\" r=\"1.5\"/><path d=\"M10 14h3.5\"/><path d=\"M3 6v6a1.5 1.5 0 0 0 1.5 1.5V19M4.5 6v4\"/><path d=\"M20 6v13\"/></svg>";

    private static string SvgLuaZzz() =>
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#111827\" stroke-width=\"1.5\"><path d=\"M15.5 15.5A6.5 6.5 0 0 1 8.5 6a6.5 6.5 0 1 0 9.5 8.5 6.5 6.5 0 0 1-2.5 1z\"/><path d=\"M14 5h3l-3 3h3M18 8h2.5l-2.5 2.5h2.5\"/></svg>";

    private static string SvgMadrugada() =>
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#111827\" stroke-width=\"1.5\"><path d=\"M16 14.5A6 6 0 0 1 9.5 6a6 6 0 1 0 8.5 8.5 6 6 0 0 1-2 0z\"/><circle cx=\"16\" cy=\"6\" r=\"0.8\" fill=\"#111827\"/><circle cx=\"19\" cy=\"9\" r=\"0.8\" fill=\"#111827\"/></svg>";

    private static string GerarGraficoSvg(PacienteDetalheAgrupadoDto detalhe)
    {
        var diasOrdenados = detalhe.DiasAgrupados.OrderBy(d => d.Data).ToList();
        var minY = Math.Min(50, Math.Min(detalhe.MetaMinimaMgDl - 15, diasOrdenados.Min(d => d.MinimaDiariaMgDl) - 10));
        var maxY = Math.Max(220, Math.Max(detalhe.MetaMaximaMgDl + 25, diasOrdenados.Max(d => d.MaximaDiariaMgDl) + 10));

        const double width = 520;
        const double height = 135;
        const double padLeft = 34;
        const double padRight = 14;
        const double padTop = 12;
        const double padBottom = 22;
        var plotW = width - padLeft - padRight;
        var plotH = height - padTop - padBottom;

        double MapY(double v) => padTop + plotH - ((v - minY) / (maxY - minY) * plotH);
        double MapX(int i) => diasOrdenados.Count == 1 ? padLeft + plotW / 2 : padLeft + (double)i / (diasOrdenados.Count - 1) * plotW;

        var metaTopY = MapY(detalhe.MetaMaximaMgDl);
        var metaBottomY = MapY(detalhe.MetaMinimaMgDl);
        var metaHeight = Math.Max(1, metaBottomY - metaTopY);

        var sb = new StringBuilder();
        sb.Append(CultureInfo.InvariantCulture,
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {width} {height}\">");
        sb.Append(CultureInfo.InvariantCulture,
            $"<rect x=\"{padLeft}\" y=\"{metaTopY:F1}\" width=\"{plotW}\" height=\"{metaHeight:F1}\" fill=\"#DCFCE7\" rx=\"3\" />");

        sb.Append(CultureInfo.InvariantCulture,
            $"<text x=\"4\" y=\"{padTop + 8}\" font-size=\"8\" fill=\"#64748B\">{maxY}</text>");
        sb.Append(CultureInfo.InvariantCulture,
            $"<text x=\"4\" y=\"{padTop + plotH}\" font-size=\"8\" fill=\"#64748B\">{minY}</text>");

        var points = string.Join(" ", diasOrdenados.Select((d, i) =>
            string.Create(CultureInfo.InvariantCulture, $"{MapX(i):F1},{MapY(d.MediaDiariaMgDl):F1}")));

        sb.Append($"<polyline fill=\"none\" stroke=\"#0D9488\" stroke-width=\"2.5\" points=\"{points}\" />");

        for (var i = 0; i < diasOrdenados.Count; i++)
        {
            var cx = MapX(i);
            var cy = MapY(diasOrdenados[i].MediaDiariaMgDl);
            sb.Append(CultureInfo.InvariantCulture,
                $"<circle cx=\"{cx:F1}\" cy=\"{cy:F1}\" r=\"3.5\" fill=\"#0F766E\" stroke=\"#FFFFFF\" stroke-width=\"1\" />");
        }

        sb.Append(CultureInfo.InvariantCulture,
            $"<text x=\"{padLeft}\" y=\"{height - 5}\" font-size=\"8\" fill=\"#64748B\">{diasOrdenados[0].Data:dd/MM}</text>");
        sb.Append(CultureInfo.InvariantCulture,
            $"<text x=\"{padLeft + plotW - 24}\" y=\"{height - 5}\" font-size=\"8\" fill=\"#64748B\">{diasOrdenados[^1].Data:dd/MM}</text>");
        sb.Append("</svg>");
        return sb.ToString();
    }

    private static XLColor CorClassificacaoExcel(ClassificacaoGlicemicaDto classificacao) => classificacao switch
    {
        ClassificacaoGlicemicaDto.Hipoglicemia => XLColor.FromHtml("#DBEAFE"),
        ClassificacaoGlicemicaDto.DentroDaMeta => XLColor.FromHtml("#DCFCE7"),
        ClassificacaoGlicemicaDto.AlertaElevada => XLColor.FromHtml("#FEF3C7"),
        ClassificacaoGlicemicaDto.Hiperglicemia => XLColor.FromHtml("#FEE2E2"),
        _ => XLColor.NoColor
    };

    private static string GerarSlug(string nome)
    {
        var sb = new StringBuilder();
        foreach (var ch in nome.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch))
                sb.Append(ch);
            else if (ch == ' ' && (sb.Length == 0 || sb[^1] != '-'))
                sb.Append('-');
        }
        return sb.Length > 0 ? sb.ToString().Trim('-') : "paciente";
    }

    private static string NomePerfil(TipoPerfilDto perfil) => perfil switch
    {
        TipoPerfilDto.Tipo1 => "Diabetes Tipo 1",
        TipoPerfilDto.Tipo2 => "Diabetes Tipo 2",
        TipoPerfilDto.Gestacional => "Gestacional",
        TipoPerfilDto.PreDiabetes => "Pré-diabetes",
        TipoPerfilDto.Monitoramento => "Monitoramento",
        _ => perfil.ToString()
    };

    private static string NomeMomento(MomentoAfericaoDto momento) => momento switch
    {
        MomentoAfericaoDto.Jejum => "Jejum",
        MomentoAfericaoDto.PreRefeicao => "Pré-refeição",
        MomentoAfericaoDto.PosRefeicao => "Pós-refeição",
        MomentoAfericaoDto.AntesDormir => "Antes de dormir",
        MomentoAfericaoDto.Madrugada => "Madrugada",
        MomentoAfericaoDto.Outro => "Outro",
        _ => momento.ToString()
    };

    private static string NomeClassificacao(ClassificacaoGlicemicaDto classificacao) => classificacao switch
    {
        ClassificacaoGlicemicaDto.Hipoglicemia => "Hipoglicemia",
        ClassificacaoGlicemicaDto.DentroDaMeta => "Dentro da meta",
        ClassificacaoGlicemicaDto.AlertaElevada => "Alerta elevada",
        ClassificacaoGlicemicaDto.Hiperglicemia => "Hiperglicemia",
        _ => classificacao.ToString()
    };
}
