using System;
using System.Windows.Forms;

namespace Password_checker
{
    public partial class MainForm : Form
    {
        private string analystName;
        private PasswordManager passwordManager = new PasswordManager();
        public MainForm(string analystName)
        {
            InitializeComponent();
            this.analystName = analystName;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblPasswordType_Click(object sender, EventArgs e)
        {

        }

        private void cmbpasswordType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblRecommendation_Click(object sender, EventArgs e)
        {

        }

        private void btnAnalyse_Click(object sender, EventArgs e)
        {
            try
            {
                string password = txtPassword.Text;
                if (cmbpasswordType.SelectedItem == null)
                {
                    MessageBox.Show("Please select a password type");
                    return;
                }
                string passwordType = cmbpasswordType.SelectedItem.ToString();
                Password analysedPassword = null;
                switch (passwordType)
                {
                    case "Personal":
                        analysedPassword = new PersonalPassword(password);
                        break;
                    case "Business":
                        analysedPassword = new BusinessPassword(password);
                        break;
                    case "Administrator":
                        analysedPassword = new AdministratorPassword(password);
                        break;
                    default:
                        MessageBox.Show("Unknown Password Type.");
                        return;
                }
                analysedPassword.AnalysePassword();
                lblScore.Text = "Score: " + analysedPassword.Score;
                lblStrength.Text = "Strength: " + analysedPassword.GetStrength();
                lblRecommendation.Text = "Recommendation: " + analysedPassword.GenerateRecommendation();
                passwordManager.AddPassword(analysedPassword);
                lstPasswords.Items.Add(passwordType + " - Score: " + analysedPassword.Score);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred. This was not supposed to happen sir." + ex.Message);
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm(passwordManager);
            reportForm.Show();
        }
    }
}