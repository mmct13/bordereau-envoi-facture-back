using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using NumeroBordereaux.Domain.Entities;

namespace NumeroBordereaux.Infrastructure.Services;

public class PdfService(QrCodeService qrCodeService)
{
    public byte[] GenerateBordereauPdf(Bordereau bordereau)
    {
        // Générer le QR Code
        var qrCodeBase64 = qrCodeService.GenerateQrCodeData(bordereau.NumeroBord);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text("BORDEREAU DE TRANSMISSION")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Darken2);

                page.Content()
                    .Column(column =>
                    {
                        column.Spacing(10);

                        // Informations du bordereau
                        column.Item().Text($"Numéro : {bordereau.NumeroBord}").Bold();
                        column.Item().Text($"Date d'émission : {bordereau.DateEmissionBord:dd/MM/yyyy}");
                        column.Item().Text($"Émetteur : {bordereau.Emetteur}");
                        column.Item().Text($"Entité émettrice : {bordereau.EntiteEmettriceBord}");
                        column.Item().Text($"Destinataire : {bordereau.DestinataireBord}");
                        column.Item().Text($"Fonction : {bordereau.FonctionDestinataireBord}");
                        column.Item().Text($"Objet : {bordereau.ObjetMissionBord}");
                        column.Item().Text($"Mention : {bordereau.MentionFinaliteBord}");

                        if (bordereau.MontantTtcBord.HasValue)
                            column.Item().Text($"Montant TTC : {bordereau.MontantTtcBord.Value:C}");

                        // Tableau des pièces
                        column.Item().PaddingTop(20).Text("Pièces transmises :").Bold();
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(50);
                                columns.RelativeColumn(2);
                                columns.ConstantColumn(80);
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("#").Bold();
                                header.Cell().Text("Désignation").Bold();
                                header.Cell().Text("Exemplaires").Bold();
                                header.Cell().Text("Observations").Bold();
                            });

                            foreach (var piece in bordereau.PiecesJointeBord.OrderBy(p => p.IdPiece))
                            {
                                table.Cell().Text(piece.IdPiece.ToString());
                                table.Cell().Text(piece.NomPie);
                                table.Cell().Text(piece.NbExemplaires.ToString());
                                table.Cell().Text(piece.ObservationsPie ?? "");
                            }
                        });

                        // QR Code
                        if (!string.IsNullOrEmpty(qrCodeBase64))
        {
            column.Item().PaddingTop(20).AlignCenter().Width(100, Unit.Millimetre).Image(qrCodeBase64);
        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
            });
        }).GeneratePdf();
    }
}
