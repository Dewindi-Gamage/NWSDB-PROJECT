using NWSDB.Desktop.Services;
using NWSDB.Models.DTOs;

namespace NWSDB.Desktop
{
    public partial class MakePaymentForm : Form
    {
        private readonly ApiService _apiService;

        private CustomerResponse? _customer;
        private BillResponse? _bill;

        public MakePaymentForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        private async void MakePaymentForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadPaymentDetailsAsync();
        }

        private async Task LoadPaymentDetailsAsync()
        {
            try
            {
                _customer =
                    await _apiService.GetMyCustomerAsync();

                if (_customer == null)
                {
                    MessageBox.Show(
                        "Customer account could not be found.",
                        "Make Payment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                    return;
                }

                _bill =
                    await _apiService.GetCurrentBillAsync();

                if (_bill == null)
                {
                    MessageBox.Show(
                        "No current bill was found.",
                        "Make Payment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                    return;
                }

                if (_bill.Status == "Paid")
                {
                    MessageBox.Show(
                        "This bill has already been paid.",
                        "Make Payment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                    return;
                }

                lblBillingPeriodValue.Text =
                    _bill.BillingPeriod;

                lblDueDateValue.Text =
                    _bill.DueDate.ToString("dd/MM/yyyy");

                lblAmountValue.Text =
                    $"Rs. {_bill.Amount:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Make Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void btnConfirmPayment_Click(
            object sender,
            EventArgs e)
        {
            if (_customer == null ||
                _bill == null)
            {
                return;
            }

            btnConfirmPayment.Enabled = false;

            try
            {
                var payment =
                    await _apiService.MakePaymentAsync(
                        _customer.CustomerId,
                        _bill.BillId,
                        _bill.Amount
                    );

                if (payment == null)
                {
                    MessageBox.Show(
                        "Payment could not be completed.",
                        "Make Payment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                MessageBox.Show(
                    $"Payment successful.\n\n" +
                    $"Reference: {payment.ReferenceNumber}\n\n" +
                    $"Amount: Rs. {payment.Amount:N2}",
                    "Payment Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnConfirmPayment.Enabled = true;
            }
        }

        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}
