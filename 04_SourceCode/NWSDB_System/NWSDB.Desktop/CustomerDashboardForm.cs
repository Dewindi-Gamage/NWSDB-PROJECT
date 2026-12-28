using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class CustomerDashboardForm : Form
    {
        private readonly ApiService _apiService;

        public CustomerDashboardForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;

            lblWelcome.Text =
                $"Welcome, {_apiService.Username}";
        }

        // Keeps the Designer Load event working
        private void CustomerDashboardForm_Load(
            object sender,
            EventArgs e)
        {
        }

        // =========================================================
        // CURRENT BILL
        // =========================================================
        private async void btnCurrentBill_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                var bill =
                    await _apiService
                        .GetCurrentBillAsync();

                if (bill == null)
                {
                    MessageBox.Show(
                        "No current bill was found.",
                        "Current Bill",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                string message =
                    $"Bill ID: {bill.BillId}\n\n" +
                    $"Billing Period: {bill.BillingPeriod}\n\n" +
                    $"Amount: Rs. {bill.Amount:N2}\n\n" +
                    $"Due Date: {bill.DueDate:dd/MM/yyyy}\n\n" +
                    $"Status: {bill.Status}";

                MessageBox.Show(
                    message,
                    "Current Bill",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Current Bill Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // BILL HISTORY
        // =========================================================
        private void btnBillHistory_Click(
            object sender,
            EventArgs e)
        {
            var billHistoryForm =
                new BillHistoryForm(
                    _apiService
                );

            billHistoryForm.ShowDialog();
        }

        // =========================================================
        // PAYMENT HISTORY
        // =========================================================
        private void btnPaymentHistory_Click(
            object sender,
            EventArgs e)
        {
            var paymentHistoryForm =
                new PaymentHistoryForm(
                    _apiService
                );

            paymentHistoryForm.ShowDialog();
        }

        // =========================================================
        // WATER USAGE
        // =========================================================
        private void btnWaterUsage_Click(
            object sender,
            EventArgs e)
        {
            var waterUsageForm =
                new WaterUsageForm(
                    _apiService
                );

            waterUsageForm.ShowDialog();
        }

        // =========================================================
        // PROFILE
        // =========================================================
        private void btnProfile_Click(
            object sender,
            EventArgs e)
        {
            var profileForm =
                new ProfileForm(
                    _apiService
                );

            profileForm.ShowDialog();
        }

        // =========================================================
        // MAKE PAYMENT
        // =========================================================
        private void btnMakePayment_Click(
            object sender,
            EventArgs e)
        {
            var makePaymentForm =
                new MakePaymentForm(
                    _apiService
                );

            makePaymentForm.ShowDialog();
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