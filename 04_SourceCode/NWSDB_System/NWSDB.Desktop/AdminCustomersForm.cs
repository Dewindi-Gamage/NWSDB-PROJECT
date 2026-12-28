using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class AdminCustomersForm : Form
    {
        private readonly ApiService _apiService;

        public AdminCustomersForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private async void AdminCustomersForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // =========================================================
        // LOAD ALL CUSTOMERS
        // =========================================================
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers =
                    await _apiService
                        .GetAllCustomersAsync();

                dgvCustomers.DataSource = null;

                dgvCustomers.AutoGenerateColumns = true;

                dgvCustomers.DataSource = customers;

                dgvCustomers.ReadOnly = true;

                dgvCustomers.AllowUserToAddRows = false;

                dgvCustomers.AllowUserToDeleteRows = false;

                dgvCustomers.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvCustomers.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                if (customers.Count == 0)
                {
                    MessageBox.Show(
                        "No customers were found.",
                        "Customers",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Unable to connect to the API.\n\n{ex.Message}",
                    "Customer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load customers.\n\n{ex.Message}",
                    "Customer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}