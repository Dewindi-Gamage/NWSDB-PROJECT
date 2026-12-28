using NWSDB.Desktop.Services;

namespace NWSDB.Desktop
{
    public partial class LoginForm : Form
    {
        private readonly ApiService _apiService;

        public LoginForm()
        {
            InitializeComponent();

            _apiService = new ApiService();

            lblMessage.Text = "";
        }

        private async void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            lblMessage.Text = "";

            if (string.IsNullOrWhiteSpace(
                txtUsername.Text))
            {
                lblMessage.Text =
                    "Please enter username.";

                txtUsername.Focus();

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtPassword.Text))
            {
                lblMessage.Text =
                    "Please enter password.";

                txtPassword.Focus();

                return;
            }

            btnLogin.Enabled = false;

            try
            {
                bool success =
                    await _apiService.LoginAsync(
                        txtUsername.Text.Trim(),
                        txtPassword.Text
                    );

                if (!success)
                {
                    lblMessage.Text =
                        "Invalid username or password.";

                    return;
                }

                // =================================================
                // CUSTOMER LOGIN
                // =================================================
                if (_apiService.Role == "Customer")
                {
                    var dashboard =
                        new CustomerDashboardForm(
                            _apiService
                        );

                    Hide();

                    dashboard.ShowDialog();

                    Show();

                    txtPassword.Clear();

                    lblMessage.Text = "";
                }

                // =================================================
                // ADMINISTRATOR LOGIN
                // =================================================
                else if (_apiService.Role ==
                         "Administrator")
                {
                    var adminDashboard =
                        new AdminDashboardForm(
                            _apiService
                        );

                    Hide();

                    adminDashboard.ShowDialog();

                    Show();

                    txtPassword.Clear();

                    lblMessage.Text = "";
                }

                // =================================================
                // UNKNOWN ROLE
                // =================================================
                else
                {
                    lblMessage.Text =
                        "Unknown user role.";
                }
            }
            catch (HttpRequestException ex)
            {
                lblMessage.Text =
                    "Unable to connect to API.";

                MessageBox.Show(
                    ex.Message,
                    "API Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "An unexpected error occurred.";

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}