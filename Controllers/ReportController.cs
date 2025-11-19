using Microsoft.AspNetCore.Mvc;
using POE_MVC_Part_1.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace POE_MVC_Part_1.Controllers
{
    public class ReportController : Controller
    {
        //Displays approved claims in table format
        [HttpGet]
        public IActionResult ApprovedClaimsReport()
        {
            claim_query query = new claim_query();
            List<Claims> approvedClaims = query.get_approved_claims();
            var reportList = approvedClaims.Select(c => new Report
            {
                ClaimId = c.ClaimId,
                Month = c.month,
                HoursWorked = c.hours,
                HourlyRate = c.rate,
                documentName = c.documentName,
                Status = c.status,
                ApprovedDate = DateTime.Now
            }).ToList();

            Console.WriteLine("gets role (hr): " + HttpContext.Session.GetString("role"));
            ViewData["role"] = HttpContext.Session.GetString("role");

            return View(reportList);
        }

        //Generates PDF version
        [HttpGet]
        public IActionResult GeneratePDF()
        {
            claim_query query = new claim_query();
            List<Claims> approvedClaims = query.get_approved_claims();

            using (MemoryStream stream = new MemoryStream())
            {
                Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                var titleFont = FontFactory.GetFont("Arial", 18, Font.BOLD);
                var textFont = FontFactory.GetFont("Arial", 12, Font.NORMAL);

                pdfDoc.Add(new Paragraph("Approved Claims Report", titleFont));
                pdfDoc.Add(new Paragraph("\nGenerated on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), textFont));
                pdfDoc.Add(new Paragraph("\n"));

                PdfPTable table = new PdfPTable(7);
                table.WidthPercentage = 100;
                table.AddCell("Claim ID");
                table.AddCell("Month");
                table.AddCell("Hours");
                table.AddCell("Rate (R)");
                table.AddCell("Total (R)");
                table.AddCell("Documents");
                table.AddCell("Status");

                foreach (var claim in approvedClaims)
                {

                    table.AddCell(claim.ClaimId.ToString());
                    table.AddCell(claim.month);
                    table.AddCell(claim.hours.ToString());
                    table.AddCell(claim.rate.ToString("F2"));
                    table.AddCell(claim.totalAmount.ToString("F2"));
                    table.AddCell(claim.documentName);
                    table.AddCell(claim.status);
                }

                pdfDoc.Add(table);
                pdfDoc.Close();

                //Log PDF generation
                string role = HttpContext.Session.GetString("role");
                query.log_action(role, "Downloaded Approved Claims Report PDF");

                return File(stream.ToArray(), "application/pdf", "ApprovedClaimsReport.pdf");
            }
        }

        [HttpGet]
        public IActionResult DownloadDocument(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return NotFound("Document not found.");

            string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

            if (!System.IO.File.Exists(uploadPath))
                return NotFound("File does not exist.");

            // Determine MIME type
            string contentType = "application/octet-stream";
            new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider()
                .TryGetContentType(uploadPath, out contentType);

            byte[] fileBytes = System.IO.File.ReadAllBytes(uploadPath);

            return File(fileBytes, contentType, fileName);
        }

    }
}
