using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class CustomerProfileController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerProfileController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // =========================================================
        // GET: /CustomerProfile/Index
        // Shows logged-in customer's own profile
        // =========================================================
        public async Task<IActionResult> Index()
        {
            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Customer")
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var token =
                HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var client =
                _httpClientFactory.CreateClient("NWSDB_API");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );

            var response =
                await client.GetAsync(
                    "api/Customers/me"
                );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve profile information.";

                return View();
            }

            var customer =
                await response.Content
                    .ReadFromJsonAsync<CustomerResponse>();

            if (customer == null)
            {
                ViewBag.Error =
                    "Customer profile could not be found.";

                return View();
            }

            return View(customer);
        }
    }
}
