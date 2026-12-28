using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class BillHistoryForm : Form
    {
        private readonly ApiService _apiService;

        public BillHistoryForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // This method is connected from BillHistoryForm.Designer.cs
        private async void BillHistoryForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadBillsAsync();
        }

        // =========================================================
        // LOAD BILL HISTORY FROM API
        // =========================================================
        private async Task LoadBillsAsync()
        {
            try
            {
                var bills =
                    await _apiService.GetBillHistoryAsync();

                if (bills == null || bills.Count == 0)
                {
                    dgvBills.DataSource = null;

                    MessageBox.Show(
                        "No bill records were found.",
                        "Bill History",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                var billTable = bills
                    .Select(b => new
                    {
                        BillID = b.BillId,
                        BillingPeriod = b.BillingPeriod,
                        Amount = b.Amount,
                        DueDate = b.DueDate.ToString("dd/MM/yyyy"),
                        Status = b.Status
                    })
                    .ToList();

                dgvBills.DataSource = billTable;

                // Bill ID column
                if (dgvBills.Columns["BillID"] != null)
                {
                    dgvBills.Columns["BillID"]!.HeaderText =
                        "Bill ID";
                }

                // Billing Period column
                if (dgvBills.Columns["BillingPeriod"] != null)
                {
                    dgvBills.Columns["BillingPeriod"]!.HeaderText =
                        "Billing Period";
                }

                // Amount column
                if (dgvBills.Columns["Amount"] != null)
                {
                    dgvBills.Columns["Amount"]!.HeaderText =
                        "Amount";

                    dgvBills.Columns["Amount"]!
                        .DefaultCellStyle.Format = "N2";
                }

                // Due Date column
                if (dgvBills.Columns["DueDate"] != null)
                {
                    dgvBills.Columns["DueDate"]!.HeaderText =
                        "Due Date";
                }

                // Status column
                if (dgvBills.Columns["Status"] != null)
                {
                    dgvBills.Columns["Status"]!.HeaderText =
                        "Status";
                }

                dgvBills.ClearSelection();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Unable to connect to the API.\n\n{ex.Message}",
                    "Bill History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Bill History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgvBills_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}