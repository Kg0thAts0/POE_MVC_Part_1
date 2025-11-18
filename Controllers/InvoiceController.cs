using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using POE_MVC_Part_1.Models;

public class InvoiceController : Controller
{
    // HR VIEW INVOICE
    public IActionResult ApprovedInvoice()
    {
        string role = HttpContext.Session.GetString("role");

        if (role != "HR")
        {
            TempData["Message"] = "Access denied. Only HR can view invoices.";
            return RedirectToAction("Index", "Home");
        }

        claim_query query = new claim_query();
        var list = query.GetApprovedClaimsForInvoice();

        query.log_action(role, "Viewed Approved Claims Invoice");

        return View(list);
    }

    // HR DOWNLOAD PDF
    public IActionResult DownloadInvoicePDF()
    {
        string role = HttpContext.Session.GetString("role");

        if (role != "HR")
        {
            TempData["Message"] = "Access denied. Only HR can download invoice PDFs.";
            return RedirectToAction("ApprovedInvoice");
        }

        claim_query query = new claim_query();
        var claims = query.GetApprovedClaimsForInvoice();

        using (MemoryStream stream = new MemoryStream())
        {
            Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
            PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();

            var titleFont = FontFactory.GetFont("Arial", 18, Font.BOLD);
            var textFont = FontFactory.GetFont("Arial", 12, Font.NORMAL);

            pdfDoc.Add(new Paragraph("Approved Claims Invoice", titleFont));
            pdfDoc.Add(new Paragraph("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), textFont));
            pdfDoc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(4);
            table.WidthPercentage = 100;

            table.AddCell("Month");
            table.AddCell("Hours Worked");
            table.AddCell("Rate (R)");
            table.AddCell("Total (R)");

            foreach (var claim in claims)
            {
                table.AddCell(claim.month);
                table.AddCell(claim.hours.ToString());
                table.AddCell(claim.rate.ToString("F2"));
                table.AddCell(claim.totalAmount.ToString("F2"));
            }

            pdfDoc.Add(table);

            pdfDoc.Add(new Paragraph("\nTotal Payout: R " +
                                     claims.Sum(x => x.totalAmount).ToString("F2"),
                                     titleFont));

            pdfDoc.Close();

            query.log_action(role, "Downloaded Invoice PDF");

            return File(stream.ToArray(), "application/pdf", "ApprovedClaimsInvoice.pdf");
        }
    }
}

