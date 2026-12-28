using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class CustomerBillsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerBillsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // =========================================================
        // CURRENT BILL
        // URL: /CustomerBills/Current
        // =========================================================
        public async Task<IActionResult> Current()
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
                await client.GetAsync(
                    "api/Customers/me"
                );

            if (!customerResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve customer information.";

                return View();
            }

            var customer =
                await customerResponse.Content
                    .ReadFromJsonAsync<CustomerResponse>();

            if (customer == null)
            {
                ViewBag.Error =
                    "Customer account could not be found.";

                return View();
            }

            // Get current bill using customer's own CustomerId
            var billResponse =
                await client.GetAsync(
                    $"api/Bills/current/{customer.CustomerId}"
                );

            if (!billResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "No current bill was found.";

                return View();
            }

            var bill =
                await billResponse.Content
                    .ReadFromJsonAsync<BillResponse>();

            if (bill == null)
            {
                ViewBag.Error =
                    "Unable to read bill information.";

                return View();
            }

            return View(bill);
        }


        // =========================================================
        // BILL HISTORY
        // URL: /CustomerBills/History
        // =========================================================
        public async Task<IActionResult> History()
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
                await client.GetAsync(
                    "api/Customers/me"
                );

            if (!customerResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve customer information.";

                return View(
                    new List<BillResponse>()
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
                    new List<BillResponse>()
                );
            }

            // Get all bills for the logged-in customer
            var billsResponse =
                await client.GetAsync(
                    $"api/Bills/customer/{customer.CustomerId}"
                );

            if (!billsResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve bill history.";

                return View(
                    new List<BillResponse>()
                );
            }

            var bills =
                await billsResponse.Content
                    .ReadFromJsonAsync<List<BillResponse>>();

            return View(
                bills ?? new List<BillResponse>()
            );
        }
    }
}