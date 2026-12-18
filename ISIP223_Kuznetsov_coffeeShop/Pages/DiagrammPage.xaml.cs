using ISIP223_Kuznetsov_coffeeShop.Helpers;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Диаграммы и отчёты администратора: выручка по кофейням,
    /// топ продаваемых товаров, заказы по статусам, динамика выручки
    /// по месяцам, выработка сотрудников, средний чек по кофейням.
    /// Каждый отчёт сопровождается сводкой (итог, среднее, лидер)
    /// и выгружается в .docx, .pdf и .xlsx.
    /// </summary>
    public partial class DiagrammPage : Page
    {
        public DiagrammPage()
        {
            InitializeComponent();
        }

        /// <summary>Инициализация области диаграммы и первичная отрисовка отчёта.</summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ChartPayments.ChartAreas.Add(new ChartArea("Main"));
            var currentSeries = new Series("Выручка")
            {
                IsValueShownAsLabel = true
            };
            ChartPayments.Series.Add(currentSeries);

            UpdateChart();
        }

        /// <summary>Перерисовка диаграммы при смене типа отчёта.</summary>
        private void CmbReportType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateChart();
        }

        /// <summary>
        /// Данные текущего отчета: название строки и значение.
        /// </summary>
        private class ReportRow
        {
            public string Name { get; set; }
            public decimal Value { get; set; }
        }

        /// <summary>true — отчёт считает заказы (шт.), false — деньги (руб.).</summary>
        private bool IsCountReport => CmbReportType.SelectedIndex == 2
                                   || CmbReportType.SelectedIndex == 4;

        /// <summary>Заголовок текущего отчета (для диаграммы и файлов).</summary>
        private string GetReportTitle()
        {
            switch (CmbReportType.SelectedIndex)
            {
                case 1: return "Топ продаваемых товаров";
                case 2: return "Заказы по статусам";
                case 3: return "Выручка по месяцам";
                case 4: return "Заказы по сотрудникам";
                case 5: return "Средний чек по кофейням";
                default: return "Выручка по кофейням";
            }
        }

        /// <summary>Название колонки значений в отчете.</summary>
        private string GetValueColumnName()
        {
            if (IsCountReport) return "Количество заказов";
            if (CmbReportType.SelectedIndex == 5) return "Средний чек (руб.)";
            return "Сумма (руб.)";
        }

        /// <summary>Форматирует значение по типу отчёта (шт. или руб.).</summary>
        private string FormatValue(decimal value)
        {
            return IsCountReport
                ? value.ToString("N0") + " шт."
                : value.ToString("N2") + " руб.";
        }

        /// <summary>Данные текущего отчета из базы.</summary>
        private List<ReportRow> GetReportData()
        {
            using (var db = DbHelper.GetContext())
            {
                switch (CmbReportType.SelectedIndex)
                {
                    case 1: // топ товаров — суммы по позициям заказов
                        return db.OrderItems
                            .GroupBy(i => i.Products.Name)
                            .Select(g => new ReportRow
                            {
                                Name = g.Key,
                                Value = g.Sum(i => i.Quantity * i.Price)
                            })
                            .OrderByDescending(r => r.Value)
                            .ToList();

                    case 2: // заказы по статусам
                        return db.Orders
                            .GroupBy(o => o.OrderStatuses.StatusName)
                            .Select(g => new ReportRow
                            {
                                Name = g.Key,
                                Value = g.Count()
                            })
                            .ToList();

                    case 3: // динамика выручки по месяцам
                        return db.OrderItems
                            .GroupBy(i => new { i.Orders.OrderDate.Year, i.Orders.OrderDate.Month })
                            .Select(g => new
                            {
                                g.Key.Year,
                                g.Key.Month,
                                Sum = g.Sum(i => i.Quantity * i.Price)
                            })
                            .ToList()
                            .OrderBy(x => x.Year).ThenBy(x => x.Month)
                            .Select(x => new ReportRow
                            {
                                Name = $"{x.Month:00}.{x.Year}",
                                Value = x.Sum
                            })
                            .ToList();

                    case 4: // выработка сотрудников (количество оформленных заказов)
                        return db.Orders
                            .GroupBy(o => o.Users.FullName)
                            .Select(g => new ReportRow
                            {
                                Name = g.Key,
                                Value = g.Count()
                            })
                            .OrderByDescending(r => r.Value)
                            .ToList();

                    case 5: // средний чек = выручка кофейни / количество её заказов
                        var revenue = db.OrderItems
                            .GroupBy(i => i.Orders.CafeId)
                            .Select(g => new { CafeId = g.Key, Sum = g.Sum(i => i.Quantity * i.Price) })
                            .ToList();
                        var counts = db.Orders
                            .GroupBy(o => o.CafeId)
                            .Select(g => new { CafeId = g.Key, Cnt = g.Count() })
                            .ToList();

                        var result = new List<ReportRow>();
                        foreach (var cafe in db.Cafes.ToList())
                        {
                            int cnt = counts.FirstOrDefault(x => x.CafeId == cafe.CafeId)?.Cnt ?? 0;
                            decimal sum = revenue.FirstOrDefault(x => x.CafeId == cafe.CafeId)?.Sum ?? 0m;
                            result.Add(new ReportRow
                            {
                                Name = cafe.Name,
                                Value = cnt == 0 ? 0m : Math.Round(sum / cnt, 2)
                            });
                        }
                        return result.OrderByDescending(r => r.Value).ToList();

                    default: // выручка по кофейням
                        return db.OrderItems
                            .GroupBy(i => i.Orders.Cafes.Name)
                            .Select(g => new ReportRow
                            {
                                Name = g.Key,
                                Value = g.Sum(i => i.Quantity * i.Price)
                            })
                            .ToList();
                }
            }
        }

        /// <summary>Сводная строка по отчёту: итог, число строк, среднее, лидер.</summary>
        private string GetSummaryText(List<ReportRow> data)
        {
            if (data.Count == 0) return "Нет данных для отчёта.";

            decimal total = data.Sum(r => r.Value);
            decimal average = Math.Round(data.Average(r => r.Value), 2);
            var leader = data.OrderByDescending(r => r.Value).First();

            string totalLabel = IsCountReport ? "Всего заказов" : "Итого";
            return $"{totalLabel}: {FormatValue(total)}      Строк: {data.Count}      " +
                   $"Среднее: {FormatValue(average)}      Лидер: {leader.Name} ({FormatValue(leader.Value)})";
        }

        /// <summary>Пересчитывает данные и перерисовывает диаграмму со сводкой.</summary>
        private void UpdateChart()
        {
            if (ChartPayments == null || ChartPayments.Series.Count == 0)
                return;

            var currentSeries = ChartPayments.Series[0];
            currentSeries.Points.Clear();
            currentSeries.Name = GetReportTitle();

            // Круговая для долей (кофейни, статусы), столбчатая для остальных
            currentSeries.ChartType = (CmbReportType.SelectedIndex == 0 || CmbReportType.SelectedIndex == 2)
                ? SeriesChartType.Pie
                : SeriesChartType.Column;

            var data = GetReportData();
            foreach (var row in data)
            {
                currentSeries.Points.AddXY(row.Name, row.Value);
            }

            TbSummary.Text = GetSummaryText(data);
        }

        /// <summary>Диалог выбора пути сохранения файла.</summary>
        private string AskSavePath(string filter, string extension)
        {
            var dialog = new SaveFileDialog
            {
                Filter = filter,
                DefaultExt = extension,
                FileName = $"Отчет_{GetReportTitle()}_{DateTime.Now:yyyy-MM-dd}"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        // ==================== ЭКСПОРТ В EXCEL (.xlsx) ====================
        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            string path = AskSavePath("Файл Excel (*.xlsx)|*.xlsx", ".xlsx");
            if (path == null) return;

            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            try
            {
                var data = GetReportData();
                decimal total = data.Sum(r => r.Value);

                excelApp = new Excel.Application();
                workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

                worksheet.Cells[1, 1] = GetReportTitle();
                worksheet.Cells[1, 1].Font.Bold = true;
                worksheet.Cells[1, 1].Font.Size = 14;

                worksheet.Cells[2, 1] = $"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}";
                worksheet.Cells[3, 1] = GetSummaryText(data);

                worksheet.Cells[4, 1] = "Название";
                worksheet.Cells[4, 2] = GetValueColumnName();
                worksheet.Cells[4, 3] = "Доля, %";
                worksheet.Cells[4, 1].Font.Bold = true;
                worksheet.Cells[4, 2].Font.Bold = true;
                worksheet.Cells[4, 3].Font.Bold = true;

                int row = 5;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1] = item.Name;
                    worksheet.Cells[row, 2] = (double)item.Value;
                    if (total != 0)
                    {
                        worksheet.Cells[row, 3] = (double)(item.Value / total);
                        worksheet.Cells[row, 3].NumberFormat = "0.0%";
                    }
                    row++;
                }

                worksheet.Cells[row, 1] = "ИТОГО";
                worksheet.Cells[row, 2] = (double)total;
                worksheet.Cells[row, 1].Font.Bold = true;
                worksheet.Cells[row, 2].Font.Bold = true;

                worksheet.Columns.AutoFit();
                workbook.SaveAs(path);
                workbook.Close(false);
                MessageHelper.Info($"Отчет сохранен:\n{path}");
            }
            catch (Exception ex)
            {
                MessageHelper.Error("Ошибка при экспорте в Excel: " + ex.Message);
            }
            finally
            {
                if (excelApp != null) excelApp.Quit();
            }
        }

        // ==================== ЭКСПОРТ В WORD (.docx) ====================
        private void BtnExportWord_Click(object sender, RoutedEventArgs e)
        {
            string path = AskSavePath("Документ Word (*.docx)|*.docx", ".docx");
            if (path == null) return;

            ExportViaWord(path, isPdf: false);
        }

        // ==================== ЭКСПОРТ В PDF (.pdf) ====================
        private void BtnExportPdf_Click(object sender, RoutedEventArgs e)
        {
            string path = AskSavePath("Файл PDF (*.pdf)|*.pdf", ".pdf");
            if (path == null) return;

            ExportViaWord(path, isPdf: true);
        }

        /// <summary>
        /// Формирует документ Word с заголовком, сводкой и таблицей отчёта
        /// (значение + доля + строка ИТОГО) и сохраняет его в .docx или .pdf.
        /// </summary>
        private void ExportViaWord(string path, bool isPdf)
        {
            Word.Application application = null;
            Word.Document document = null;
            try
            {
                var data = GetReportData();
                decimal total = data.Sum(r => r.Value);

                application = new Word.Application();
                document = application.Documents.Add();

                Word.Paragraph titleParagraph = document.Paragraphs.Add();
                titleParagraph.Range.Text = $"Отчет: {GetReportTitle()}";
                titleParagraph.set_Style("Заголовок 1");
                titleParagraph.Range.ParagraphFormat.Alignment =
                    Word.WdParagraphAlignment.wdAlignParagraphCenter;
                titleParagraph.Range.InsertParagraphAfter();

                Word.Paragraph summaryParagraph = document.Paragraphs.Add();
                summaryParagraph.Range.Text =
                    $"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}\n{GetSummaryText(data)}";
                summaryParagraph.Range.InsertParagraphAfter();

                Word.Paragraph tableParagraph = document.Paragraphs.Add();
                Word.Table table = document.Tables.Add(tableParagraph.Range, data.Count + 2, 3);
                table.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
                table.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;

                table.Cell(1, 1).Range.Text = "Название";
                table.Cell(1, 2).Range.Text = GetValueColumnName();
                table.Cell(1, 3).Range.Text = "Доля, %";
                table.Rows[1].Range.Font.Bold = 1;

                for (int i = 0; i < data.Count; i++)
                {
                    table.Cell(i + 2, 1).Range.Text = data[i].Name;
                    table.Cell(i + 2, 2).Range.Text = FormatValue(data[i].Value);
                    table.Cell(i + 2, 3).Range.Text = total != 0
                        ? (data[i].Value / total).ToString("0.0%")
                        : "—";
                }

                int totalRow = data.Count + 2;
                table.Cell(totalRow, 1).Range.Text = "ИТОГО";
                table.Cell(totalRow, 2).Range.Text = FormatValue(total);
                table.Cell(totalRow, 3).Range.Text = "100%";
                table.Rows[totalRow].Range.Font.Bold = 1;

                if (isPdf)
                {
                    document.ExportAsFixedFormat(path, Word.WdExportFormat.wdExportFormatPDF);
                }
                else
                {
                    document.SaveAs2(path);
                }

                document.Close(false);
                MessageHelper.Info($"Отчет сохранен:\n{path}");
            }
            catch (Exception ex)
            {
                MessageHelper.Error("Ошибка при экспорте: " + ex.Message);
            }
            finally
            {
                if (application != null) application.Quit();
            }
        }
    }
}
