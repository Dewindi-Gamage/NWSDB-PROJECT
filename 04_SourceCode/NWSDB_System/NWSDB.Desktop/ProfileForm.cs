using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class ProfileForm : Form
    {
        private readonly ApiService _apiService;

        public ProfileForm(
            ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private async void ProfileForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadProfileAsync();
        }

        // =========================================================
        // LOAD CUSTOMER PROFILE FROM API
        // =========================================================
        private async Task LoadProfileAsync()
        {
            try
            {
                var customer =
                    await _apiService.GetMyCustomerAsync();

                if (customer == null)
                {
                    MessageBox.Show(
                        "Customer profile could not be found.",
                        "Profile",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                lblCustomerIdValue.Text =
                    customer.CustomerId.ToString();

                lblAccountNumberValue.Text =
                    customer.AccountNumber;

                lblFullNameValue.Text =
                    customer.FullName;

                lblPhoneValue.Text =
                    customer.Phone;

                lblEmailValue.Text =
                    customer.Email;

                lblAddressValue.Text =
                    customer.Address;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Unable to connect to the API.\n\n{ex.Message}",
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load profile.\n\n{ex.Message}",
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}