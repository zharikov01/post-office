using DbEntitiesContext.Models.Dto;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PostOfficeWpf.Documents;

// Печатная квитанция: шапка и все строки открытого документа.
public class ReceiptPdfDocument(ReceiptDocument receipt) : IDocument
{
    public void Compose(IDocumentContainer container) {

        container.Page(page => {
            page.Size(PageSizes.A5.Landscape());
            page.Margin(1.2f, Unit.Centimetre);
            page.DefaultTextStyle(text => text.FontSize(10));

            page.Header().Column(column => {
                column.Item().Text("Почтовое отделение").FontColor(Colors.Grey.Darken1);
                column.Item().Text($"Квитанция № {receipt.Number} о подписке").FontSize(14).Bold();
                column.Item().Text($"Дата оформления: {receipt.IssueDate:dd.MM.yyyy}");
            });

            page.Content().PaddingTop(10).Column(column => {
                column.Spacing(4);
                column.Item().Text($"Подписчик: {receipt.Subscriber}");
                column.Item().Text($"Адрес доставки: {receipt.Address}");

                column.Item().PaddingTop(4).Table(table => {
                    table.ColumnsDefinition(columns => {
                        columns.ConstantColumn(45);   // индекс
                        columns.RelativeColumn(2.6f); // издание
                        columns.RelativeColumn(1.2f); // вид
                        columns.RelativeColumn(3.2f); // срок подписки
                        columns.ConstantColumn(32);   // месяцев
                        columns.ConstantColumn(32);   // экземпляров
                        columns.RelativeColumn(1.4f); // цена за месяц
                        columns.RelativeColumn(1.5f); // стоимость
                    });

                    table.Header(row => {
                        row.Cell().Element(HeaderCell).Text("Индекс");
                        row.Cell().Element(HeaderCell).Text("Издание");
                        row.Cell().Element(HeaderCell).Text("Вид");
                        row.Cell().Element(HeaderCell).Text("Срок подписки");
                        row.Cell().Element(HeaderCell).AlignRight().Text("Мес.");
                        row.Cell().Element(HeaderCell).AlignRight().Text("Экз.");
                        row.Cell().Element(HeaderCell).AlignRight().Text("За месяц, руб.");
                        row.Cell().Element(HeaderCell).AlignRight().Text("Стоимость, руб.");
                    });

                    foreach (var line in receipt.Lines) {
                        var endDate = line.StartDate.AddMonths(line.Duration);
                        table.Cell().Element(Cell).Text(line.PubIndex);
                        table.Cell().Element(Cell).Text(line.Title);
                        table.Cell().Element(Cell).Text(line.PublicationType);
                        table.Cell().Element(Cell).Text($"с {line.StartDate:dd.MM.yyyy} до {endDate:dd.MM.yyyy}");
                        table.Cell().Element(Cell).AlignRight().Text($"{line.Duration}");
                        table.Cell().Element(Cell).AlignRight().Text($"{line.Copies}");
                        table.Cell().Element(Cell).AlignRight().Text($"{line.Price:n2}");
                        table.Cell().Element(Cell).AlignRight().Text($"{line.Cost:n2}");
                    } // foreach line
                });

                column.Item().PaddingTop(8).AlignRight()
                    .Text($"Итого: {receipt.TotalCost:n2} руб.").FontSize(13).Bold();
            });
        });
    } // Compose


    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Colors.Grey.Lighten3).Padding(3).DefaultTextStyle(text => text.Bold());


    private static IContainer Cell(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(3);
} // class ReceiptPdfDocument
