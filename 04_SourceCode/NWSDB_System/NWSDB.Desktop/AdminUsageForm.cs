using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class AdminUsageForm : Form
    {
        private readonly ApiService _apiService;

        public AdminUsageForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private async void AdminUsageForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadUsageAsync();
        }

        // =========================================================
        // LOAD ALL WATER USAGE
        // =========================================================
        private async Task LoadUsageAsync()
        {
            try
            {
                var usageRecords =
                    await _apiService
                        .GetAllUsageAsync();

                dgvUsage.DataSource = null;

                dgvUsage.AutoGenerateColumns = true;

                dgvUsage.DataSource = usageRecords;

                dgvUsage.ReadOnly = true;

                dgvUsage.AllowUserToAddRows = false;

                dgvUsage.AllowUserToDeleteRows = false;

                dgvUsage.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvUsage.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                if (usageRecords.Count == 0)
                {
                    MessageBox.Show(
                        "No water usage records were found.",
                        "Water Usage",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Unable to connect to the API.\n\n{ex.Message}",
                    "Water Usage Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load water usage.\n\n{ex.Message}",
                    "Water Usage Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}