using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class CustomerPaymentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerPaymentsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // =========================================================
        // GET: /CustomerPayments/Pay
        // Shows current unpaid bill
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Pay()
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

            // Get logged-in customer's details
            var customerResponse =
                await client.GetAsync("api/Customers/me");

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

            // Get current bill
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
                    "Unable to retrieve bill information.";

                return View();
            }

            if (bill.Status == "Paid")
            {
                ViewBag.Error =
                    "This bill has already been paid.";

                return View();
            }

            var model = new CreatePaymentRequest
            {
                CustomerId = customer.CustomerId,
                BillId = bill.BillId,
                Amount = bill.Amount
            };

            ViewBag.BillingPeriod =
                bill.BillingPeriod;

            ViewBag.DueDate =
                bill.DueDate;

            return View(model);
        }


        // =========================================================
        // POST: /CustomerPayments/Pay
        // Sends payment to API
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> Pay(
            CreatePaymentRequest model)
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

            // Get own customer again for security
            var customerResponse =
                await client.GetAsync("api/Customers/me");

            if (!customerResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to verify customer information.";

                return View(model);
            }

            var customer =
                await customerResponse.Content
                    .ReadFromJsonAsync<CustomerResponse>();

            if (customer == null)
            {
                ViewBag.Error =
                    "Customer account could not be found.";

                return View(model);
            }

            // Ensure payment uses logged-in customer
            model.CustomerId =
                customer.CustomerId;

            var response =
                await client.PostAsJsonAsync(
                    "api/Payments",
                    model
                );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Payment could not be completed.";

                return View(model);
            }

            var payment =
                await response.Content
                    .ReadFromJsonAsync<PaymentResponse>();

            TempData["PaymentSuccess"] =
                $"Payment successful. Reference: {payment?.ReferenceNumber}";

            return RedirectToAction(
                "History"
            );
        }


        // =========================================================
        // GET: /CustomerPayments/History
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

            var customerResponse =
                await client.GetAsync("api/Customers/me");

            if (!customerResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve customer information.";

                return View(
                    new List<PaymentResponse>()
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
                    new List<PaymentResponse>()
                );
            }

            var paymentResponse =
                await client.GetAsync(
                    $"api/Payments/customer/{customer.CustomerId}"
                );

            if (!paymentResponse.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve payment history.";

                return View(
                    new List<PaymentResponse>()
                );
            }

            var payments =
                await paymentResponse.Content
                    .ReadFromJsonAsync<List<PaymentResponse>>();

            return View(
                payments ?? new List<PaymentResponse>()
            );
        }
    }
}