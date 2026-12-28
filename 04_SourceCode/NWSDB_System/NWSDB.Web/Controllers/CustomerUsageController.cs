using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class CustomerUsageController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerUsageController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // =========================================================
        // GET: /CustomerUsage/Index
        // Shows logged-in customer's usage history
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

            // Get logged-in customer's own details
            var customerResponse =
                await client.GetAsync("api/Customers/me");

            if (!customerResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve customer information.";

                return View(
                    new List<UsageResponse>()
                );
            }

            var customer =
                await customerResponse.Content
                    .ReadFromJsonAsync<CustomerResponse>();

            if (customer == null)
            {
                ViewBag.Error =
                    "Customer account could not be found.";

                return View(
                    new List<UsageResponse>()
                );
            }

            // Get usage history for logged-in customer
            var usageResponse =
                await client.GetAsync(
                    $"api/Usage/customer/{customer.CustomerId}"
                );

            if (!usageResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve water usage information.";

                return View(
                    new List<UsageResponse>()
                );
            }

            var usageRecords =
                await usageResponse.Content
                    .ReadFromJsonAsync<List<UsageResponse>>();

            return View(
                usageRecords ?? new List<UsageResponse>()
            );
        }
    }
}