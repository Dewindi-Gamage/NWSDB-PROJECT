using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class AdminPaymentsForm : Form
    {
        private readonly ApiService _apiService;

        public AdminPaymentsForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        private async void AdminPaymentsForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadPaymentsAsync();
        }

        private async Task LoadPaymentsAsync()
        {
            try
            {
                var payments =
                    await _apiService
                        .GetAllPaymentsAsync();

                dgvPayments.DataSource = null;
                dgvPayments.AutoGenerateColumns = true;
                dgvPayments.DataSource = payments;

                dgvPayments.ReadOnly = true;
                dgvPayments.AllowUserToAddRows = false;
                dgvPayments.AllowUserToDeleteRows = false;

                dgvPayments.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvPayments.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                if (payments.Count == 0)
                {
                    MessageBox.Show(
                        "No payment records were found.",
                        "Payments",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load payments.\n\n{ex.Message}",
                    "Payments Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
