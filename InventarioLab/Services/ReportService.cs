using InventarioLab.Data;
using InventarioLab.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InventarioLab.Services;

public class ReportService
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    public ReportService(IDbContextFactory<AppDbContext> factory) { _factory = factory; }

    void Header(IContainer c, string title) => c.Row(r =>
    {
        r.RelativeItem().Column(col =>
        {
            col.Item().Text("InventarioLab").FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
            col.Item().Text(title).FontSize(13).SemiBold();
            col.Item().Text($"Generado: {DateTime.Now:yyyy-MM-dd HH:mm}").FontSize(9).FontColor(Colors.Grey.Medium);
        });
    });

    public byte[] InventarioPorLab()
    {
        using var db = _factory.CreateDbContext();
        var labs = db.Laboratorios.Include(l => l.Equipos).OrderBy(l => l.Nombre).ToList();

        return Document.Create(doc =>
        {
            doc.Page(p =>
            {
                p.Margin(30);
                p.Size(PageSizes.A4);
                p.Header().Element(c => Header(c, "Inventario por laboratorio"));
                p.Content().PaddingVertical(10).Column(col =>
                {
                    foreach (var lab in labs)
                    {
                        col.Item().PaddingTop(8).Text(lab.Nombre).FontSize(12).Bold().FontColor(Colors.Blue.Darken1);
                        col.Item().Text($"Ubicación: {lab.Ubicacion ?? "-"}  •  Responsable: {lab.Responsable ?? "-"}").FontSize(9);
                        col.Item().PaddingTop(4).Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2); });
                            t.Header(h =>
                            {
                                foreach (var head in new[] { "Tipo", "Marca/Modelo", "Serie", "Estado" })
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(head).Bold().FontSize(9);
                            });

                            if (lab.Equipos != null)
                            {
                                foreach (var e in lab.Equipos)
                                {
                                    t.Cell().Padding(3).Text(e.Tipo).FontSize(9);
                                    t.Cell().Padding(3).Text($"{e.Marca} {e.Modelo}").FontSize(9);
                                    t.Cell().Padding(3).Text(e.NumeroSerie).FontSize(9);
                                    t.Cell().Padding(3).Text(e.Estado).FontSize(9);
                                }
                            }
                        });
                    }
                });
                p.Footer().AlignCenter().Text(t => { t.Span("Página "); t.CurrentPageNumber(); t.Span(" de "); t.TotalPages(); });
            });
        }).GeneratePdf();
    }

    public byte[] PrestamosActivos()
    {
        using var db = _factory.CreateDbContext();
        var data = db.Prestamos.Include(p => p.Equipo).Where(p => p.Estado == "activo").OrderByDescending(p => p.FechaSalida).ToList();
        return Document.Create(doc => doc.Page(p =>
        {
            p.Margin(30); p.Size(PageSizes.A4);
            p.Header().Element(c => Header(c, "Préstamos activos"));
            p.Content().PaddingVertical(10).Table(t =>
            {
                t.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(); });
                t.Header(h => { foreach (var head in new[] { "#", "Equipo", "Solicitante", "Salida", "Curso" }) h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(head).Bold().FontSize(9); });
                int i = 1;
                foreach (var pr in data)
                {
                    t.Cell().Padding(3).Text(i++.ToString()).FontSize(9);
                    t.Cell().Padding(3).Text(pr.Equipo != null ? $"{pr.Equipo.Marca} {pr.Equipo.Modelo} ({pr.Equipo.NumeroSerie})" : "Sin equipo").FontSize(9);
                    t.Cell().Padding(3).Text(pr.Solicitante).FontSize(9);
                    t.Cell().Padding(3).Text(pr.FechaSalida.ToString("yyyy-MM-dd")).FontSize(9);
                    t.Cell().Padding(3).Text(pr.Curso ?? "-").FontSize(9);
                }
            });
            p.Footer().AlignCenter().Text(t => { t.Span("Página "); t.CurrentPageNumber(); t.Span(" de "); t.TotalPages(); });
        })).GeneratePdf();
    }

    public byte[] HistorialMantenimientos()
    {
        using var db = _factory.CreateDbContext();
        var data = db.Mantenimientos.Include(m => m.Equipo).OrderByDescending(m => m.Fecha).ToList();
        return Document.Create(doc => doc.Page(p =>
        {
            p.Margin(30); p.Size(PageSizes.A4);
            p.Header().Element(c => Header(c, "Historial de mantenimientos"));
            p.Content().PaddingVertical(10).Table(t =>
            {
                
                t.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(2.5f); c.RelativeColumn(); c.RelativeColumn(1.5f); });
                t.Header(h => { foreach (var head in new[] { "Fecha", "Equipo", "Tipo", "Descripción", "Técnico", "Costo" }) h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(head).Bold().FontSize(9); });
                foreach (var m in data)
                {
                    t.Cell().Padding(3).Text(m.Fecha.ToString("yyyy-MM-dd")).FontSize(9);
                    t.Cell().Padding(3).Text(m.Equipo != null ? $"{m.Equipo.Marca} {m.Equipo.NumeroSerie}" : "Sin equipo").FontSize(9);
                    t.Cell().Padding(3).Text(m.Tipo).FontSize(9);
                    t.Cell().Padding(3).Text(m.Descripcion).FontSize(9);
                    t.Cell().Padding(3).Text(m.Tecnico ?? "-").FontSize(9);
                    t.Cell().Padding(3).Text(m.Costo.HasValue ? m.Costo.Value.ToString("C2") : "-").FontSize(9);
                }
            });
            p.Footer().AlignCenter().Text(t => { t.Span("Página "); t.CurrentPageNumber(); t.Span(" de "); t.TotalPages(); });
        })).GeneratePdf();
    }

    public byte[] InventarioPerifericos()
    {
        using var db = _factory.CreateDbContext();
        var data = db.Perifericos.OrderBy(p => p.Tipo).ToList();
        return Document.Create(doc => doc.Page(p =>
        {
            p.Margin(30); p.Size(PageSizes.A4);
            p.Header().Element(c => Header(c, "Inventario de periféricos"));
            p.Content().PaddingVertical(10).Table(t =>
            {
                t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(1); c.RelativeColumn(2); });
                t.Header(h => { foreach (var head in new[] { "Tipo", "Marca", "Cantidad", "Estado" }) h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(head).Bold().FontSize(9); });
                foreach (var item in data)
                {
                    t.Cell().Padding(3).Text(item.Tipo).FontSize(9);
                    t.Cell().Padding(3).Text(item.Marca ?? "-").FontSize(9);
                    t.Cell().Padding(3).Text(item.Cantidad.ToString()).FontSize(9);
                    t.Cell().Padding(3).Text(item.Estado).FontSize(9);
                }
            });
            p.Footer().AlignCenter().Text(t => { t.Span("Página "); t.CurrentPageNumber(); t.Span(" de "); t.TotalPages(); });
        })).GeneratePdf();
    }

    public byte[] DistribucionSoftware()
    {
        using var db = _factory.CreateDbContext();
        var data = db.Softwares.OrderBy(s => s.Nombre).ToList();
        return Document.Create(doc => doc.Page(p =>
        {
            p.Margin(30); p.Size(PageSizes.A4);
            p.Header().Element(c => Header(c, "Software por equipo"));
            p.Content().PaddingVertical(10).Table(t =>
            {
                t.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(1.5f); c.RelativeColumn(2); c.RelativeColumn(2); });
                t.Header(h => { foreach (var head in new[] { "Software / Programa", "Versión", "Licencia", "Cant. Licencias" }) h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(head).Bold().FontSize(9); });
                foreach (var soft in data)
                {
                    t.Cell().Padding(3).Text(soft.Nombre).FontSize(9);
                    t.Cell().Padding(3).Text(soft.Version ?? "-").FontSize(9);
                    t.Cell().Padding(3).Text(soft.Licencia).FontSize(9);
                    t.Cell().Padding(3).Text(soft.CantidadLicencias?.ToString() ?? "Ilimitada").FontSize(9);
                }
            });
            p.Footer().AlignCenter().Text(t => { t.Span("Página "); t.CurrentPageNumber(); t.Span(" de "); t.TotalPages(); });
        })).GeneratePdf();
    }
}