using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class UsageController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UsageController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int customerId = 1)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Administrator")
            {
                return RedirectToAction("Login", "Account");
            }

            var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction("Login", "Account");
            }

            var client =
                _httpClientFactory.CreateClient("NWSDB_API");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );

            var response = await client.GetAsync(
                $"api/Usage/customer/{customerId}"
            );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve water usage information.";

                return View(new List<UsageResponse>());
            }

            var usageRecords =
                await response.Content
                    .ReadFromJsonAsync<List<UsageResponse>>();

            ViewBag.CustomerId = customerId;

            return View(
                usageRecords ?? new List<UsageResponse>()
            );
        }

        [HttpGet]
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Administrator")
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new CreateUsageRequest());
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateUsageRequest model)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Administrator")
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction("Login", "Account");
            }

            var client =
                _httpClientFactory.CreateClient("NWSDB_API");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );

            var response = await client.PostAsJsonAsync(
                "api/Usage",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to create water usage record."
                );

                return View(model);
            }

            return RedirectToAction(
                "Index",
                new
                {
                    customerId = model.CustomerId
                }
            );
        }
    }
}
