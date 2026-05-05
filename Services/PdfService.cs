using appWPF.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace appWPF.Services;

public class PdfService
{
    public void ExportSalarie(Salarie salarie, string filePath)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(text => text.FontSize(12));

                page.Header()
                    .Text("Fiche salarie")
                    .FontSize(20)
                    .Bold();

                page.Content()
                    .PaddingTop(24)
                    .Column(column =>
                    {
                        column.Spacing(8);
                        column.Item().Text($"Nom : {salarie.NomComplet}");
                        column.Item().Text($"Email : {salarie.Email}");
                        column.Item().Text($"Telephone : {salarie.Telephone}");
                        column.Item().Text($"Fonction : {salarie.Fonction}");
                        column.Item().Text($"Service : {salarie.Service?.Nom}");
                        column.Item().Text($"Site : {salarie.Site?.Nom} - {salarie.Site?.Ville}");
                    });
            });
        }).GeneratePdf(filePath);
    }
}
