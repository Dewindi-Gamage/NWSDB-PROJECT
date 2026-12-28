using Microsoft.AspNetCore.Mvc;

namespace NWSDB.Web.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role")
                != "Administrator")
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            return View();
        }
    }
}