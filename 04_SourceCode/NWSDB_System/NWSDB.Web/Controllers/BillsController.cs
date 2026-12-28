using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class BillsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BillsController(IHttpClientFactory httpClientFactory)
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
                $"api/Bills/customer/{customerId}"
            );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve bill information.";

                return View(new List<BillResponse>());
            }

            var bills =
                await response.Content
                    .ReadFromJsonAsync<List<BillResponse>>();

            ViewBag.CustomerId = customerId;

            return View(
                bills ?? new List<BillResponse>()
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

            return View(new CreateBillRequest
            {
                DueDate = DateTime.Today.AddDays(30),
                Status = "Unpaid"
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateBillRequest model)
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

            var token =
                HttpContext.Session.GetString("JWTToken");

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
                "api/Bills",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to create bill."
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