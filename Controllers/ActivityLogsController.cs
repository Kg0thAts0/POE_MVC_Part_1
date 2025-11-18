using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using POE_MVC_Part_1.Models;

namespace POE_MVC_Part_1.Controllers
{
    public class ActivityLogsController : Controller
    {
        // HR ONLY: View all activity logs
        [HttpGet]
        public IActionResult ViewActivityLogs()
        {
            string role = HttpContext.Session.GetString("role");
            claim_query query = new claim_query();
            query.create_activity_log_table();

            if (role != "HR")
            {
                TempData["Message"] = "Access denied. Only HR can view activity logs.";
                return RedirectToAction("ApprovedClaimsReport", "Report");
            }


            // Fetch logs
            var logs = query.get_all_logs();

            // Log this event
            query.log_action(role, "Viewed Activity Logs");

            return View(logs);
        }

        //HR ONLY: Clear all logs
        [HttpPost]
        public IActionResult ClearLogs()
        {
            string role = HttpContext.Session.GetString("role");
            claim_query query = new claim_query();

            if (role != "HR")
            {
                TempData["Message"] = "Access denied. Only HR can delete logs.";
                return RedirectToAction("ViewActivityLogs");
            }

            query.clear_logs();

            TempData["Message"] = "All logs cleared successfully.";
            return RedirectToAction("ViewActivityLogs");
        }
    }
}

