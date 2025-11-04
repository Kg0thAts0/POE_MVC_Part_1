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
            Register r = new Register();
            var reportList = approvedClaims.Select(c => new Report
            {
                ClaimId = c.ClaimId,
                LecturerName = r.name,
                Month = c.month,
                HoursWorked = c.hours,
                HourlyRate = c.rate,
                Status = c.status,
                ApprovedDate = DateTime.Now
            }).ToList();

            string role = HttpContext.Session.GetString("role");
            query.log_action(role, "Viewed Approved Claims Report");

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

                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;
                table.AddCell("Claim ID");
                table.AddCell("Month");
                table.AddCell("Hours");
                table.AddCell("Rate (R)");
                table.AddCell("Total (R)");
                table.AddCell("Status");

                foreach (var claim in approvedClaims)
                {
                    table.AddCell(claim.ClaimId.ToString());
                    table.AddCell(claim.month);
                    table.AddCell(claim.hours.ToString());
                    table.AddCell(claim.rate.ToString("F2"));
                    table.AddCell(claim.totalAmount.ToString("F2"));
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
        public IActionResult ViewLog()
        {
            string role = HttpContext.Session.GetString("role");
            claim_query query = new claim_query();

            //Only HR can view system logs
            if (role == "HR")
            {
                var logs = query.get_all_logs();
                query.log_action(role, "Viewed system activity logs");
                return View(logs);
            }
            else
            {
                TempData["Message"] = "Access denied. Only HR can view system logs.";
                return RedirectToAction("ApprovedClaimsReport");
            }
        }
    }
}
