using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class PaymentHistoryForm : Form
    {
        private readonly ApiService _apiService;

        public PaymentHistoryForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private async void PaymentHistoryForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadPaymentsAsync();
        }

        // =========================================================
        // LOAD PAYMENT HISTORY FROM API
        // =========================================================
        private async Task LoadPaymentsAsync()
        {
            try
            {
                dgvPayments.DataSource = null;

                var payments =
                    await _apiService.GetPaymentHistoryAsync();

                if (payments == null ||
                    payments.Count == 0)
                {
                    MessageBox.Show(
                        "No payment records were found.",
                        "Payment History",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                var paymentTable = payments
                    .Select(p => new
                    {
                        PaymentID =
                            p.PaymentId,

                        BillID =
                            p.BillId,

                        Amount =
                            p.Amount,

                        PaymentDate =
                            p.PaymentDate.ToString(
                                "dd/MM/yyyy HH:mm"
                            ),

                        Reference =
                            p.ReferenceNumber,

                        Status =
                            p.Status
                    })
                    .ToList();

                dgvPayments.DataSource =
                    paymentTable;

                // Payment ID
                if (dgvPayments.Columns["PaymentID"] != null)
                {
                    dgvPayments.Columns["PaymentID"]!
                        .HeaderText = "Payment ID";
                }

                // Bill ID
                if (dgvPayments.Columns["BillID"] != null)
                {
                    dgvPayments.Columns["BillID"]!
                        .HeaderText = "Bill ID";
                }

                // Amount
                if (dgvPayments.Columns["Amount"] != null)
                {
                    dgvPayments.Columns["Amount"]!
                        .HeaderText = "Amount";

                    dgvPayments.Columns["Amount"]!
                        .DefaultCellStyle.Format = "N2";
                }

                // Payment Date
                if (dgvPayments.Columns["PaymentDate"] != null)
                {
                    dgvPayments.Columns["PaymentDate"]!
                        .HeaderText = "Payment Date";
                }

                // Reference
                if (dgvPayments.Columns["Reference"] != null)
                {
                    dgvPayments.Columns["Reference"]!
                        .HeaderText = "Reference";
                }

                // Status
                if (dgvPayments.Columns["Status"] != null)
                {
                    dgvPayments.Columns["Status"]!
                        .HeaderText = "Status";
                }

                dgvPayments.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvPayments.ReadOnly = true;

                dgvPayments.AllowUserToAddRows = false;

                dgvPayments.AllowUserToDeleteRows = false;

                dgvPayments.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvPayments.MultiSelect = false;

                dgvPayments.ClearSelection();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Unable to connect to the API.\n\n{ex.Message}",
                    "Payment History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load payment history.\n\n{ex.Message}",
                    "Payment History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}