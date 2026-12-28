using System.Net.Http.Headers;
using System.Net.Http.Json;
using NWSDB.Models.DTOs;

namespace NWSDB.Desktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;

        public string? Token { get; private set; }

        public string? Role { get; private set; }

        public int UserId { get; private set; }

        public string? Username { get; private set; }

        public ApiService()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri(
                    "https://localhost:7180/"
                )
            };
        }

        // =========================================================
        // LOGIN
        // =========================================================
        public async Task<bool> LoginAsync(
            string username,
            string password)
        {
            var request = new LoginRequest
            {
                Username = username,
                Password = password
            };

            var response =
                await _client.PostAsJsonAsync(
                    "api/Auth/login",
                    request
                );

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var result =
                await response.Content
                    .ReadFromJsonAsync<LoginResponse>();

            if (result == null)
            {
                return false;
            }

            Token = result.Token;
            Role = result.Role;
            UserId = result.UserId;
            Username = result.Username;

            return true;
        }

        // =========================================================
        // ADD JWT TOKEN TO REQUESTS
        // =========================================================
        private void AddAuthorizationHeader()
        {
            if (string.IsNullOrWhiteSpace(Token))
            {
                return;
            }

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    Token
                );
        }

        // =========================================================
        // GET LOGGED-IN CUSTOMER PROFILE
        // API: GET /api/Customers/me
        // =========================================================
        public async Task<CustomerResponse?>
            GetMyCustomerAsync()
        {
            AddAuthorizationHeader();

            var response =
                await _client.GetAsync(
                    "api/Customers/me"
                );

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<CustomerResponse>();
        }

        // =========================================================
        // ADMIN - GET ALL CUSTOMERS
        // API: GET /api/Customers
        // =========================================================
        public async Task<List<CustomerResponse>>
            GetAllCustomersAsync()
        {
            AddAuthorizationHeader();

            var response =
                await _client.GetAsync(
                    "api/Customers"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<CustomerResponse>();
            }

            var customers =
                await response.Content
                    .ReadFromJsonAsync<List<CustomerResponse>>();

            return customers ??
                   new List<CustomerResponse>();
        }

        // =========================================================
        // GET CURRENT BILL
        // =========================================================
        public async Task<BillResponse?>
            GetCurrentBillAsync()
        {
            AddAuthorizationHeader();

            var customer =
                await GetMyCustomerAsync();

            if (customer == null)
            {
                return null;
            }

            var response =
                await _client.GetAsync(
                    $"api/Bills/current/{customer.CustomerId}"
                );

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<BillResponse>();
        }

        // =========================================================
        // GET BILL HISTORY
        // =========================================================
        public async Task<List<BillResponse>>
            GetBillHistoryAsync()
        {
            AddAuthorizationHeader();

            var customer =
                await GetMyCustomerAsync();

            if (customer == null)
            {
                return new List<BillResponse>();
            }

            var response =
                await _client.GetAsync(
                    $"api/Bills/customer/{customer.CustomerId}"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<BillResponse>();
            }

            var bills =
                await response.Content
                    .ReadFromJsonAsync<List<BillResponse>>();

            return bills ??
                   new List<BillResponse>();
        }

        // =========================================================
        // ADMIN - GET ALL BILLS
        // API: GET /api/Bills
        // =========================================================
        public async Task<List<BillResponse>>
            GetAllBillsAsync()
        {
            AddAuthorizationHeader();

            var response =
                await _client.GetAsync(
                    "api/Bills"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<BillResponse>();
            }

            var bills =
                await response.Content
                    .ReadFromJsonAsync<List<BillResponse>>();

            return bills ??
                   new List<BillResponse>();
        }

        // =========================================================
        // MAKE PAYMENT
        // API: POST /api/Payments
        // =========================================================
        public async Task<PaymentResponse?>
            MakePaymentAsync(
                int customerId,
                int billId,
                decimal amount)
        {
            AddAuthorizationHeader();

            var request =
                new CreatePaymentRequest
                {
                    CustomerId = customerId,
                    BillId = billId,
                    Amount = amount
                };

            var response =
                await _client.PostAsJsonAsync(
                    "api/Payments",
                    request
                );

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<PaymentResponse>();
        }

        // =========================================================
        // GET PAYMENT HISTORY
        // =========================================================
        public async Task<List<PaymentResponse>>
            GetPaymentHistoryAsync()
        {
            AddAuthorizationHeader();

            var customer =
                await GetMyCustomerAsync();

            if (customer == null)
            {
                return new List<PaymentResponse>();
            }

            var response =
                await _client.GetAsync(
                    $"api/Payments/customer/{customer.CustomerId}"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<PaymentResponse>();
            }

            var payments =
                await response.Content
                    .ReadFromJsonAsync<List<PaymentResponse>>();

            return payments ??
                   new List<PaymentResponse>();
        }

        // =========================================================
        // ADMIN - GET ALL PAYMENTS
        // API: GET /api/Payments
        // =========================================================
        public async Task<List<PaymentResponse>>
            GetAllPaymentsAsync()
        {
            AddAuthorizationHeader();

            var response =
                await _client.GetAsync(
                    "api/Payments"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<PaymentResponse>();
            }

            var payments =
                await response.Content
                    .ReadFromJsonAsync<List<PaymentResponse>>();

            return payments ??
                   new List<PaymentResponse>();
        }

        // =========================================================
        // GET WATER USAGE FOR LOGGED-IN CUSTOMER
        // =========================================================
        public async Task<List<UsageResponse>>
            GetUsageHistoryAsync()
        {
            AddAuthorizationHeader();

            var customer =
                await GetMyCustomerAsync();

            if (customer == null)
            {
                return new List<UsageResponse>();
            }

            var response =
                await _client.GetAsync(
                    $"api/Usage/customer/{customer.CustomerId}"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<UsageResponse>();
            }

            var usageRecords =
                await response.Content
                    .ReadFromJsonAsync<List<UsageResponse>>();

            return usageRecords ??
                   new List<UsageResponse>();
        }

        // =========================================================
        // ADMIN - GET ALL WATER USAGE
        // API: GET /api/Usage
        // =========================================================
        public async Task<List<UsageResponse>>
            GetAllUsageAsync()
        {
            AddAuthorizationHeader();

            var response =
                await _client.GetAsync(
                    "api/Usage"
                );

            if (!response.IsSuccessStatusCode)
            {
                return new List<UsageResponse>();
            }

            var usageRecords =
                await response.Content
                    .ReadFromJsonAsync<List<UsageResponse>>();

            return usageRecords ??
                   new List<UsageResponse>();
        }

        // =========================================================
        // LOGOUT
        // =========================================================
        public void Logout()
        {
            Token = null;
            Role = null;
            UserId = 0;
            Username = null;

            _client.DefaultRequestHeaders.Authorization =
                null;
        }
    }

    // =============================================================
    // LOGIN RESPONSE MODEL
    // =============================================================
    public class LoginResponse
    {
        public int UserId { get; set; }

        public string Username { get; set; }
            = string.Empty;

        public string Role { get; set; }
            = string.Empty;

        public string Token { get; set; }
            = string.Empty;
    }
}