using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Curs.ViewModels;

namespace Curs.Services
{
    public static class PdfReportExporter
    {
        private static readonly CultureInfo RuCulture = CultureInfo.GetCultureInfo("ru-RU");

        public static void Export(ReportsViewModel report)
        {
            if (report == null) throw new ArgumentNullException(nameof(report));

            var document = CreateDocument(report);
            var printDialog = new PrintDialog();

            printDialog.PrintTicket.PageMediaSize =
                new System.Printing.PageMediaSize(
                    System.Printing.PageMediaSizeName.ISOA4);

            printDialog.PrintTicket.PageOrientation =
                System.Printing.PageOrientation.Portrait;

            printDialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, "Отчёт гостиницы Уют");
        }

        private static FlowDocument CreateDocument(ReportsViewModel report)
        {
            var doc = new FlowDocument
            {
                FontFamily = new FontFamily("Arial"),
                FontSize = 10,
                Foreground = Brushes.Black,
                PageWidth = 793.7,
                PageHeight = 1122.5,
                PagePadding = new Thickness(48),
                ColumnWidth = 697.7
            };

            doc.Blocks.Add(new Paragraph(new Run("Гостиница «Уют» — отчётность"))
            {
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(24, 49, 83)),
                Margin = new Thickness(0, 0, 0, 6)
            });

            doc.Blocks.Add(new Paragraph(new Run(
                "Период: " + report.FromDate.Value.ToString("dd.MM.yyyy") + " — " + report.ToDate.Value.ToString("dd.MM.yyyy")))
            {
                FontSize = 11,
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 0, 0, 18)
            });

            AddHeading(doc, "Бронирования");
            AddTable(doc,
                new[] { "Показатель", "Количество" },
                new[]
                {
                    new[] { "Всего", report.BookingCount.ToString(RuCulture) },
                    new[] { "Забронировано", report.ReservedCount.ToString(RuCulture) },
                    new[] { "Заселено", report.SettledCount.ToString(RuCulture) },
                    new[] { "Завершено", report.CompletedCount.ToString(RuCulture) },
                    new[] { "Отменено", report.CancelledCount.ToString(RuCulture) }
                });

            AddHeading(doc, "Финансовые показатели");
            AddTable(doc,
                new[] { "Показатель", "Сумма" },
                new[]
                {
                    new[] { "Общая стоимость бронирований", Money(report.BookingRevenue) },
                    new[] { "Стоимость проживания", Money(report.RoomRevenue) },
                    new[] { "Дополнительные услуги в бронированиях", Money(report.BookingServiceRevenue) }
                });

            AddHeading(doc, "Популярность типов номеров");
            AddTable(doc,
                new[] { "Тип номера", "Количество бронирований", "Доля, %" },
                report.RoomTypeRows.Select(x => new[]
                {
                    x.RoomTypeName ?? "—", x.BookingCount.ToString(RuCulture), x.SharePercent.ToString("N1", RuCulture)
                }));

            AddHeading(doc, "Дополнительные услуги");
            AddTable(doc,
                new[] { "Услуга", "Количество", "Стоимость" },
                report.ServiceRows.Select(x => new[]
                {
                    x.ServiceName ?? "—", x.Count.ToString(RuCulture), Money(x.TotalCost)
                }));

            doc.Blocks.Add(new Paragraph(new Run("Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm")))
            {
                FontSize = 8,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 8, 0, 0)
            });

            return doc;
        }

        private static string Money(decimal value)
        {
            return value.ToString("N2", RuCulture) + " ₽";
        }

        private static void AddHeading(FlowDocument doc, string text)
        {
            doc.Blocks.Add(new Paragraph(new Run(text))
            {
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(52, 127, 232)),
                Margin = new Thickness(0, 14, 0, 7),
                KeepWithNext = true
            });
        }

        private static void AddTable(FlowDocument doc, string[] headers, IEnumerable<string[]> rows)
        {
            var table = new Table { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 8) };
            for (var i = 0; i < headers.Length; i++)
                table.Columns.Add(new TableColumn { Width = new GridLength(1, GridUnitType.Star) });

            var group = new TableRowGroup();
            var header = new TableRow();
            foreach (var item in headers)
                header.Cells.Add(CreateCell(item, true));
            group.Rows.Add(header);

            foreach (var values in rows)
            {
                var row = new TableRow();
                for (var i = 0; i < headers.Length; i++)
                    row.Cells.Add(CreateCell(i < values.Length ? values[i] : string.Empty, false));
                group.Rows.Add(row);
            }

            table.RowGroups.Add(group);
            doc.Blocks.Add(table);
        }

        private static TableCell CreateCell(string text, bool isHeader)
        {
            return new TableCell(new Paragraph(new Run(text ?? string.Empty))
            {
                Margin = new Thickness(0),
                FontWeight = isHeader ? FontWeights.Bold : FontWeights.Normal
            })
            {
                Padding = new Thickness(7, 5, 7, 5),
                Background = isHeader ? new SolidColorBrush(Color.FromRgb(235, 241, 249)) : Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 227, 236)),
                BorderThickness = new Thickness(0.5)
            };
        }
    }
}
