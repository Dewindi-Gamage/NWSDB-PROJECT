using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PaymentsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int customerId = 1)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Administrator")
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

            var response = await client.GetAsync(
                $"api/Payments/customer/{customerId}"
            );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve payment information.";

                return View(
                    new List<PaymentResponse>()
                );
            }

            var payments =
                await response.Content
                    .ReadFromJsonAsync<List<PaymentResponse>>();

            ViewBag.CustomerId = customerId;

            return View(
                payments ?? new List<PaymentResponse>()
            );
        }
    }
}
