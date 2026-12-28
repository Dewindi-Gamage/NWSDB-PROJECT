using Microsoft.AspNetCore.Mvc;
using NWSDB.Models.DTOs;
using NWSDB.Web.ViewModels;
using System.Net.Http.Json;

namespace NWSDB.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        // =========================================================
        // LOGIN - GET
        // =========================================================
        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, redirect to correct dashboard
            var role = HttpContext.Session.GetString("Role");

            if (role == "Administrator")
            {
                return RedirectToAction(
                    "Index",
                    "AdminDashboard"
                );
            }

            if (role == "Customer")
            {
                return RedirectToAction(
                    "Index",
                    "CustomerDashboard"
                );
            }

            return View();
        }


        // =========================================================
        // LOGIN - POST
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client =
                _httpClientFactory.CreateClient("NWSDB_API");

            var request = new LoginRequest
            {
                Username = model.Username,
                Password = model.Password
            };

            try
            {
                var response =
                    await client.PostAsJsonAsync(
                        "api/Auth/login",
                        request
                    );

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid username or password."
                    );

                    return View(model);
                }

                var result =
                    await response.Content
                        .ReadFromJsonAsync<LoginResponseViewModel>();

                if (result == null ||
                    string.IsNullOrWhiteSpace(result.Token))
                {
                    ModelState.AddModelError(
                        "",
                        "Unable to process login."
                    );

                    return View(model);
                }

                // Store login information in session
                HttpContext.Session.SetString(
                    "JWTToken",
                    result.Token
                );

                HttpContext.Session.SetString(
                    "Username",
                    result.Username
                );

                HttpContext.Session.SetString(
                    "Role",
                    result.Role
                );

                HttpContext.Session.SetInt32(
                    "UserId",
                    result.UserId
                );

                // Redirect based on role
                if (result.Role == "Administrator")
                {
                    return RedirectToAction(
                        "Index",
                        "AdminDashboard"
                    );
                }

                if (result.Role == "Customer")
                {
                    return RedirectToAction(
                        "Index",
                        "CustomerDashboard"
                    );
                }

                // Unknown role
                HttpContext.Session.Clear();

                ModelState.AddModelError(
                    "",
                    "User role is not valid."
                );

                return View(model);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to connect to the NWSDB API."
                );

                return View(model);
            }
        }


        // =========================================================
        // REGISTER - GET
        // =========================================================
        [HttpGet]
        public IActionResult Register()
        {
            // Logged-in users do not need registration page
            var role = HttpContext.Session.GetString("Role");

            if (role == "Administrator")
            {
                return RedirectToAction(
                    "Index",
                    "AdminDashboard"
                );
            }

            if (role == "Customer")
            {
                return RedirectToAction(
                    "Index",
                    "CustomerDashboard"
                );
            }

            return View(
                new RegisterRequest()
            );
        }


        // =========================================================
        // REGISTER - POST
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> Register(
            RegisterRequest model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client =
                _httpClientFactory.CreateClient("NWSDB_API");

            try
            {
                var response =
                    await client.PostAsJsonAsync(
                        "api/Auth/register",
                        model
                    );

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage =
                        await response.Content
                            .ReadAsStringAsync();

                    if (string.IsNullOrWhiteSpace(errorMessage))
                    {
                        errorMessage =
                            "Registration failed. Please try again.";
                    }

                    ModelState.AddModelError(
                        "",
                        errorMessage
                    );

                    return View(model);
                }

                TempData["RegistrationSuccess"] =
                    "Registration successful. Please login.";

                return RedirectToAction(
                    nameof(Login)
                );
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to connect to the NWSDB API."
                );

                return View(model);
            }
        }


        // =========================================================
        // LOGOUT
        // =========================================================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                nameof(Login)
            );
        }
    }
}