using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class AdminBillsForm : Form
    {
        private readonly ApiService _apiService;

        public AdminBillsForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private async void AdminBillsForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadBillsAsync();
        }

        // =========================================================
        // LOAD ALL BILLS
        // =========================================================
        private async Task LoadBillsAsync()
        {
            try
            {
                var bills =
                    await _apiService
                        .GetAllBillsAsync();

                dgvBills.DataSource = null;

                dgvBills.AutoGenerateColumns = true;

                dgvBills.DataSource = bills;

                dgvBills.ReadOnly = true;

                dgvBills.AllowUserToAddRows = false;

                dgvBills.AllowUserToDeleteRows = false;

                dgvBills.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvBills.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                if (bills.Count == 0)
                {
                    MessageBox.Show(
                        "No bills were found.",
                        "Bills",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Unable to connect to the API.\n\n{ex.Message}",
                    "Bills Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load bills.\n\n{ex.Message}",
                    "Bills Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
