using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using POE_MVC_Part_1.Models;

namespace POE_MVC_Part_1.Controllers
{
    public class ClaimsController : Controller
    {
        // GET: /Claims/Create
        [HttpGet]
        public IActionResult Create()
        {
            claim_query query = new claim_query();
            query.create_table();
            return View();
        }

        // POST: /Claims/Create
        [HttpPost]
        public IActionResult Create(Claims claim)
        {
            if (ModelState.IsValid)
            {
                claim_query query = new claim_query();

                // Check if a file was uploaded
                if (claim.DocumentFile != null && claim.DocumentFile.Length > 0)
                {
                    // Validate file extension
                    var extension = Path.GetExtension(claim.DocumentFile.FileName).ToLower();

                    // Allowed types
                    var allowedExtensions = new[] { ".pdf", ".txt", ".docx", ".xlsx" };

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("DocumentFile", "Only PDF, TXT, DOCX, or XLSX files are allowed.");
                        return View(claim);
                    }

                    // Generate unique file name
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(claim.DocumentFile.FileName);

                    // Create the "Uploads" folder if it doesn’t exist
                    string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    // Full file path
                    string filePath = Path.Combine(uploadPath, uniqueFileName);

                    // Save the file to server
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        claim.DocumentFile.CopyTo(stream);
                    }

                    // Save file name in the database
                    claim.documentName = uniqueFileName;
                    claim.totalAmount = claim.hours * claim.rate;
                    claim.status = "Pending";

                    // Store claim in DB
                    query.store_claim(claim.month, claim.hours, claim.rate, claim.totalAmount, claim.documentName, claim.status);

                    // Redirect to MyClaims page
                    return RedirectToAction("MyClaims");
                }
                else
                {
                    ModelState.AddModelError("DocumentFile", "Please upload a supporting document.");
                }
                //logging action
                query.log_action(HttpContext.Session.GetString("role"), "Submitted claim");
            }

            return View(claim);
        }

        // GET: /Claims/MyClaims
       [HttpGet]
        public IActionResult MyClaims()
        {
            Console.WriteLine("gets role (claim): " + HttpContext.Session.GetString("role"));
            ViewData["role"] = HttpContext.Session.GetString("role");

            claim_query query = new claim_query();
            List<Claims> claim = query.get_all_claims();
            return View(claim);
        }


        //  GET: /Claims/Details
        [HttpGet]
        public IActionResult Details(int id)
        {
            claim_query query = new claim_query();
            var allClaims = query.get_all_claims();
            var claim = allClaims.Find(c => c.ClaimId == id);

            if (claim == null)
                return NotFound();

            return View(claim);
        }



        [HttpPost]
        public IActionResult PreApprove(int claimId, string status)
        {
            claim_query query = new claim_query();
            bool success = false;

            Console.WriteLine("ID : "+claimId);
            Console.WriteLine("status : " + status);

            try
            {
                // Updating claim status in database
                success = query.update_claim_status(claimId, status);
            }
            catch (Exception ex)
            {
                // Catching exceptions and store message in TempData to show after redirecting
                TempData["Message"] = $"Error updating claim status: {ex.Message}";
                return RedirectToAction("MyClaims");
            }

            //logging action
            HttpContext.Session.GetString("role");
            query.log_action("role",$"Pre-Approved claim ID {claimId}");

            // Displaying success or error message after redirect
            TempData["Message"] = success
                ? "Claim status updated successfully!"
                : "Error updating claim status.";

            return RedirectToAction("MyClaims");
        }

        [HttpPost]
        public IActionResult Approve(int claimId, string status)
        {
            claim_query query = new claim_query();
            bool success = false;

            Console.WriteLine("ID : " + claimId);
            Console.WriteLine("statusD : " + status);

            try
            {
                // Calling database method to update claim status for final approval
                success = query.UpdateClaimStatusForFinalApproval(claimId, status);
            }
            catch (Exception ex) // Catching exceptions if database update fails
            {
                TempData["Message"] = $"Error updating final approval status: {ex.Message}";
                return RedirectToAction("MyClaims");
            }

            //logging action
            //HttpContext.Session.GetString("role");
            query.log_action(HttpContext.Session.GetString("role"), $"Approved claim ID {claimId}");

            // Storing the message in TempData to display after redirect
            TempData["Message"] = success
                ? "Claim final approval status updated successfully!"
                : "Error updating final approval status.";

            return RedirectToAction("MyClaims");
        }

    }
}
