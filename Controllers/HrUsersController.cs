using Microsoft.AspNetCore.Mvc;
using POE_MVC_Part_1.Models;

public class HrUsersController : Controller
{
    // VIEW ALL REGISTERED USERS (HR Only)
    [HttpGet]
    public IActionResult ManageUser()
    {
        string role = HttpContext.Session.GetString("role");

        if (role != "HR")
        {
            TempData["Message"] = "Access Denied.";
            return RedirectToAction("HR");
        }

        sql_queries_register query = new sql_queries_register();
        var users = query.GetAllRecords();

        return View(users);
    }

    // GET: EDIT USER FORM
    [HttpGet]
    public IActionResult EditUser(int id)
    {
        string role = HttpContext.Session.GetString("role");

        if (role != "HR")
        {
            TempData["Message"] = "Access Denied.";
            return RedirectToAction("ManageUser");
        }

        sql_queries_register query = new sql_queries_register();
        var user = query.GetUserById(id);

        if (user == null)
        {
            TempData["Message"] = "User not found.";
            return RedirectToAction("ManageUser");
        }

        return View(user);
    }

    // POST: UPDATE USER
    [HttpPost]
    public IActionResult EditUser(Register model)
    {
        string role = HttpContext.Session.GetString("role");

        if (role != "HR")
        {
            TempData["Message"] = "Access Denied.";
            return RedirectToAction("ManageUser");
        }

        sql_queries_register query = new sql_queries_register();
        claim_query Query = new claim_query();

        if (query.UpdateUser(model))
        {
            Query.log_action(role, $"Updated user: {model.name}");
            TempData["Message"] = "User updated successfully.";
        }
        else
        {
            TempData["Message"] = "Update failed.";
        }

        return RedirectToAction("ManageUser");
    }
}
