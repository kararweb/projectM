// =======================================================
// Faz 14 – Raporlama Çıktıları ve Mobil Bildirimler
// =======================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Accounting.Application.Reporting;
using Accounting.Infrastructure;
using ClosedXML.Excel; // Excel kütüphanesi
using iText.Kernel.Pdf; // PDF kütüphanesi
using iText.Layout;
using iText.Layout.Element;

namespace Accounting.Application.Reporting
{
    public class ReportExportService
    {
        private readonly AdvancedReportService _reportService;

        public ReportExportService(AdvancedReportService reportService)
        {
            _reportService = reportService;
        }

        // Excel Çıktısı
        public void ExportBalanceSheetToExcel(Guid companyId, string filePath)
        {
            var report = _reportService.GetBalanceSheet(companyId);
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Balance Sheet");

            ws.Cell(1, 1).Value = "Account Code";
            ws.Cell(1, 2).Value = "Account Name";
            ws.Cell(1, 3).Value = "Debit";
            ws.Cell(1, 4).Value = "Credit";
            ws.Cell(1, 5).Value = "Balance";

            int row = 2;
            foreach(var acc in report)
            {
                ws.Cell(row, 1).Value = acc.AccountCode;
                ws.Cell(row, 2).Value = acc.AccountName;
                ws.Cell(row, 3).Value = acc.Debit;
                ws.Cell(row, 4).Value = acc.Credit;
                ws.Cell(row, 5).Value = acc.Balance;
                row++;
            }

            workbook.SaveAs(filePath);
        }

        // PDF Çıktısı
        public void ExportBalanceSheetToPdf(Guid companyId, string filePath)
        {
            var report = _reportService.GetBalanceSheet(companyId);
            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            document.Add(new Paragraph("Balance Sheet"));
            var table = new Table(5);
            table.AddHeaderCell("Account Code");
            table.AddHeaderCell("Account Name");
            table.AddHeaderCell("Debit");
            table.AddHeaderCell("Credit");
            table.AddHeaderCell("Balance");

            foreach(var acc in report)
            {
                table.AddCell(acc.AccountCode);
                table.AddCell(acc.AccountName);
                table.AddCell(acc.Debit.ToString());
                table.AddCell(acc.Credit.ToString());
                table.AddCell(acc.Balance.ToString());
            }

            document.Add(table);
            document.Close();
        }
    }

    // ---------------------------
    // Mobil Bildirim Örneği
    // ---------------------------
    public class MobileNotificationService
    {
        public void SendNotification(string userId, string title, string message)
        {
            // FCM / APNS / SignalR / Push Notification altyapısı ile entegre edilebilir
            Console.WriteLine($"Notification to {userId}: {title} - {message}");
        }
    }
}
