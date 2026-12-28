using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class AdminDashboardForm : Form
    {
        private readonly ApiService _apiService;

        public AdminDashboardForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;

            lblWelcome.Text =
                $"Welcome, {_apiService.Username}";
        }

        // =========================================================
        // CUSTOMERS
        // =========================================================
        private void btnCustomers_Click(
            object sender,
            EventArgs e)
        {
            var customersForm =
                new AdminCustomersForm(
                    _apiService
                );

            customersForm.ShowDialog();
        }

        // =========================================================
        // BILLS
        // =========================================================
        private void btnBills_Click(
            object sender,
            EventArgs e)
        {
            var billsForm =
                new AdminBillsForm(
                    _apiService
                );

            billsForm.ShowDialog();
        }

        // =========================================================
        // WATER USAGE
        // =========================================================
        private void btnUsage_Click(
            object sender,
            EventArgs e)
        {
            var usageForm =
                new AdminUsageForm(
                    _apiService
                );

            usageForm.ShowDialog();
        }

        // =========================================================
        // PAYMENTS
        // =========================================================
        private void btnPayments_Click(
            object sender,
            EventArgs e)
        {
            var paymentsForm =
                new AdminPaymentsForm(
                    _apiService
                );

            paymentsForm.ShowDialog();
        }

        // =========================================================
        // LOGOUT
        // =========================================================
        private void btnLogout_Click(
            object sender,
            EventArgs e)
        {
            _apiService.Logout();

            Close();
        }
    }
}