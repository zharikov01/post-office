using DbEntitiesContext.Models.Dto;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PostOfficeWpf.Documents;

// Печатный отчет: таблица доставляемых изданий, два списка итогов и итоги по отделению.
public class DeliveryReportPdfDocument(DateOnly reportDate, Report report) : IDocument
{
    public void Compose(IDocumentContainer container) {
        container.Page(page => {
            page.Size(PageSizes.A4);
            page.Margin(1.5f, Unit.Centimetre);
            page.DefaultTextStyle(text => text.FontSize(9));

            page.Header().PaddingBottom(8).Column(column => {
                column.Item().Text("Почтовое отделение").FontColor(Colors.Grey.Darken1);
                column.Item().Text($"Отчет о доставке почтой газет и журналов на {reportDate:dd.MM.yyyy}")
                    .FontSize(14).Bold();
            });

            page.Content().Column(column => {
                column.Spacing(14);
                column.Item().ShowEntire().Element(ComposeTotals);
                column.Item().EnsureSpace(120).Element(ComposeLines);
                column.Item().EnsureSpace(120).Element(ComposePublicationTotals);
                column.Item().EnsureSpace(120).Element(ComposeDistrictTotals);
            });

            page.Footer().AlignCenter().Text(text => {
                text.Span("Страница ");
                text.CurrentPageNumber();
                text.Span(" из ");
                text.TotalPages();
            });
        });
    } // Compose


    private void ComposeTotals(IContainer container) {

        container.Column(column => {
            column.Item().Text("Итоги по отделению").FontSize(11).Bold();
            column.Item().Text($"Работает почтальонов: {report.TotalPostmen}. Участков: {report.TotalDistricts}. " +
                               $"Различных изданий: {report.TotalPublications}.");
        });
    } // ComposeTotals


    private void ComposeLines(IContainer container) {
        container.Column(column => {
            column.Item().PaddingBottom(4)
                .Text("Перечень доставляемых изданий по участкам").FontSize(11).Bold();
            if (report.Lines.Count == 0) {
                column.Item().Text("Нет доставляемых изданий.");
                return;
            } // if

            column.Item().Table(table => {
                table.ColumnsDefinition(columns => {
                    columns.ConstantColumn(44);   // участок
                    columns.ConstantColumn(84);   // почтальон
                    columns.ConstantColumn(48);   // индекс
                    columns.RelativeColumn(2.4f); // издание
                    columns.RelativeColumn(3);    // адрес
                    columns.ConstantColumn(46);   // срок
                    columns.ConstantColumn(39);   // экземпляры
                });

                table.Header(row => {
                    row.Cell().Element(HeaderCell).Text("Участок");
                    row.Cell().Element(HeaderCell).Text("Почтальон");
                    row.Cell().Element(HeaderCell).Text("Индекс");
                    row.Cell().Element(HeaderCell).Text("Издание");
                    row.Cell().Element(HeaderCell).Text("Адрес доставки");
                    row.Cell().Element(HeaderCell).AlignRight().Text("Срок, мес.");
                    row.Cell().Element(HeaderCell).AlignRight().Text("Экз.");
                });

                foreach (var line in report.Lines) {
                    table.Cell().Element(Cell).Text($"{line.DistrictNumber}");
                    table.Cell().Element(Cell).Text(line.PostmanShortName);
                    table.Cell().Element(Cell).Text(line.PubIndex);
                    table.Cell().Element(Cell).Text(line.Title);
                    table.Cell().Element(Cell).Text(line.Address);
                    table.Cell().Element(Cell).AlignRight().Text($"{line.Duration}");
                    table.Cell().Element(Cell).AlignRight().Text($"{line.Copies}");
                } // foreach line
            });
        });
    } // ComposeLines


    private void ComposePublicationTotals(IContainer container) {
        container.Column(column => {
            column.Item().PaddingBottom(4)
                .Text("Итоги по изданиям на участке").FontSize(11).Bold();
            if (report.PublicationTotals.Count == 0) {
                column.Item().Text("Нет строк.");
                return;
            } // if

            foreach (var total in report.PublicationTotals) {
                column.Item().Text($"Участок {total.DistrictNumber}, {total.PubIndex} {total.Title}: " +
                                   $"средний срок {total.AvgDuration:n1} мес., {total.TotalCopies} экз.");
            } // foreach total
        });
    } // ComposePublicationTotals


    private void ComposeDistrictTotals(IContainer container) {
        container.Column(column => {
            column.Item().PaddingBottom(4).Text("Итоги по участкам").FontSize(11).Bold();
            if (report.DistrictTotals.Count == 0) {
                column.Item().Text("Нет строк.");
                return;
            } // if

            foreach (var total in report.DistrictTotals) {
                column.Item().Text($"Участок {total.DistrictNumber}, {total.PostmanShortName}: " +
                                   $"изданий {total.TotalPublications}.");
            } // foreach total
        });
    } // ComposeDistrictTotals


    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Colors.Grey.Lighten3).Padding(3).DefaultTextStyle(text => text.Bold());


    private static IContainer Cell(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3);
} // class DeliveryReportPdfDocument
