using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Password_checker
{
    public partial class ReportForm : Form
    {
        private PasswordManager passwordManager;

        public ReportForm(PasswordManager passwordManager)
        {
            InitializeComponent();
            this.passwordManager = passwordManager;
            lblTotal.Text = "Total Passwords Analysed: " + passwordManager.Allpasswords.Count;
            lblAverage.Text = "Average Score: " + passwordManager.GetAverageScore();
            lblHighest.Text = "Highest Score: " + passwordManager.GetHighestScore();
            lblLowest.Text = "Lowest Score: " + passwordManager.GetMinScore();
            lblWeakCount.Text = "Weak Passwords: " + passwordManager.GetWeakCount();
            lblModerateCount.Text = "Moderate Passwords: " + passwordManager.GetModerateCount();
            lblStrongCount.Text = "Strong Passwords: " + passwordManager.GetStrongCount();
            lblVeryStrongCount.Text = "Very Strong Passwords: " + passwordManager.GetVeryStrongCount();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
