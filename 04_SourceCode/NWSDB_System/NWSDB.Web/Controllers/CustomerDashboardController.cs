using Microsoft.AspNetCore.Mvc;

namespace NWSDB.Web.Controllers
{
    public class CustomerDashboardController : Controller
    {
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Customer")
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            ViewBag.Username =
                HttpContext.Session.GetString("Username");

            return View();
        }
    }
}