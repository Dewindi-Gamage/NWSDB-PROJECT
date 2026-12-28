using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class WaterUsageForm : Form
    {
        private readonly ApiService _apiService;

        public WaterUsageForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private async void WaterUsageForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadUsageAsync();
        }

        // =========================================================
        // LOAD WATER USAGE FROM API
        // =========================================================
        private async Task LoadUsageAsync()
        {
            try
            {
                dgvUsage.DataSource = null;

                var usageRecords =
                    await _apiService.GetUsageHistoryAsync();

                if (usageRecords == null ||
                    usageRecords.Count == 0)
                {
                    MessageBox.Show(
                        "No water usage records were found.",
                        "Water Usage",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                var usageTable = usageRecords
                    .Select(u => new
                    {
                        UsageID = u.UsageId,

                        Period = u.Period,

                        UsageValue = u.UsageValue
                    })
                    .ToList();

                dgvUsage.DataSource =
                    usageTable;

                // Usage ID
                if (dgvUsage.Columns["UsageID"] != null)
                {
                    dgvUsage.Columns["UsageID"]!
                        .HeaderText = "Usage ID";
                }

                // Period
                if (dgvUsage.Columns["Period"] != null)
                {
                    dgvUsage.Columns["Period"]!
                        .HeaderText = "Period";
                }

                // Usage Value
                if (dgvUsage.Columns["UsageValue"] != null)
                {
                    dgvUsage.Columns["UsageValue"]!
                        .HeaderText = "Usage Value";

                    dgvUsage.Columns["UsageValue"]!
                        .DefaultCellStyle.Format = "N2";
                }

                dgvUsage.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvUsage.ReadOnly = true;

                dgvUsage.AllowUserToAddRows = false;

                dgvUsage.AllowUserToDeleteRows = false;

                dgvUsage.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvUsage.MultiSelect = false;

                dgvUsage.ClearSelection();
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