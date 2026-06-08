using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.EXPORT
{
    internal class ExportService
    {
        static ExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // Универсальный метод для экспорта любого DataGridView в PDF
        public static byte[] ExportToPdf(DataGridView dgv, string title)
        {
            var visibleColumns = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .ToList();

            if (visibleColumns.Count == 0) return Array.Empty<byte>();

            // Подготовка данных
            var headers = visibleColumns.Select(c => c.HeaderText).ToList();
            var rows = new System.Collections.Generic.List<System.Collections.Generic.List<string>>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    var rowData = new System.Collections.Generic.List<string>();
                    foreach (DataGridViewColumn col in visibleColumns)
                    {
                        rowData.Add(row.Cells[col.Index].Value?.ToString() ?? "");
                    }
                    rows.Add(rowData);
                }
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);

                    // Header
                    page.Header()
                        .AlignCenter()
                        .Column(headerColumn =>
                        {
                            // Заголовок
                            headerColumn.Item().Text(title)
                                .FontSize(20)
                                .Bold()
                                .FontColor(Colors.Blue.Darken3);

                            // Отступ после заголовка
                            headerColumn.Item().PaddingBottom(5);

                            // Дата (пониже, с отступом)
                            headerColumn.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                                .FontSize(10)
                                .FontColor(Colors.Grey.Darken1);
                        });

                    // Content
                    page.Content().PaddingTop(10).Column(column =>
                    {
                        column.Item().Table(table =>
                        {
                            // Настройка столбцов
                            table.ColumnsDefinition(columns =>
                            {
                                foreach (var _ in headers)
                                    columns.RelativeColumn();
                            });

                            // Шапка таблицы
                            table.Header(header =>
                            {
                                foreach (var headerText in headers)
                                {
                                    header.Cell()
                                        .Background(Colors.Grey.Lighten2)
                                        .Padding(5)
                                        .Text(headerText)
                                        .Bold();
                                }
                            });

                            // Данные
                            foreach (var rowData in rows)
                            {
                                foreach (var cellValue in rowData)
                                {
                                    table.Cell()
                                        .Border(0.5f)
                                        .BorderColor(Colors.Grey.Lighten1)
                                        .Padding(3)
                                        .Text(cellValue);
                                }
                            }
                        });
                    });

                    // Footer
                    page.Footer()
                        .AlignCenter()
                        .Text($"Всего записей: {rows.Count}")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken1);
                });
            });

            return document.GeneratePdf();
        }

        // Экспорт в файл
        public static void ExportToPdfFile(DataGridView dgv, string filePath, string title)
        {
            var pdfBytes = ExportToPdf(dgv, title);
            System.IO.File.WriteAllBytes(filePath, pdfBytes);
        }

        // Экспорт в CSV
        public static void ExportToCsv(DataGridView dgv, string filePath)
        {
            using (var sw = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                var visibleColumns = dgv.Columns.Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .ToList();

                sw.WriteLine(string.Join(";", visibleColumns.Select(c => c.HeaderText)));

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = visibleColumns
                            .Select(c => row.Cells[c.Index].Value?.ToString() ?? "");
                        sw.WriteLine(string.Join(";", values.Select(v => v.Contains(";") ? $"\"{v}\"" : v)));
                    }
                }
            }
        }

        // Экспорт в HTML
        public static void ExportToHtml(DataGridView dgv, string filePath, string title)
        {
            var visibleColumns = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .ToList();

            var html = new System.Text.StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='UTF-8'>");
            html.AppendLine($"<title>{title}</title>");
            html.AppendLine("<style>");
            html.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 20px; }");
            html.AppendLine("h1 { text-align: center; color: #2c3e50; margin-bottom: 10px; }");
            html.AppendLine(".date { text-align: center; margin-bottom: 30px; color: #7f8c8d; font-size: 12px; }");
            html.AppendLine("table { border-collapse: collapse; width: 100%; }");
            html.AppendLine("th { background-color: #3498db; color: white; padding: 10px; text-align: left; }");
            html.AppendLine("td { border: 1px solid #ddd; padding: 8px; }");
            html.AppendLine("tr:nth-child(even) { background-color: #f9f9f9; }");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            html.AppendLine($"<h1>{title}</h1>");
            html.AppendLine($"<div class='date'>Дата отчёта: {DateTime.Now:dd.MM.yyyy HH:mm:ss}</div>");

            html.AppendLine("<table>");
            html.AppendLine("<tr>");

            // Заголовки
            foreach (DataGridViewColumn col in visibleColumns)
                html.AppendLine($"<th>{System.Security.SecurityElement.Escape(col.HeaderText)}</th>");
            html.AppendLine("</tr>");

            // Данные
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    html.AppendLine("<tr>");
                    foreach (DataGridViewColumn col in visibleColumns)
                    {
                        string value = row.Cells[col.Index].Value?.ToString() ?? "";
                        html.AppendLine($"<td>{System.Security.SecurityElement.Escape(value)}</td>");
                    }
                    html.AppendLine("</tr>");
                }
            }

            html.AppendLine("</table>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            System.IO.File.WriteAllText(filePath, html.ToString(), System.Text.Encoding.UTF8);
        }
    }
}
