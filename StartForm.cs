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
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }


        private void btnStart_Click(object sender, EventArgs e)
        {


            string name = txtName.Text;
            bool isValid = true;
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    isValid = false;
                }
            }

            if (isValid && name.Length > 0)
            {
                MainForm mainForm = new MainForm(name);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Name must contain letters and spaces only. Please try again.");
            }

        }

        private void StartForm_Load(object sender, EventArgs e)
        {

        }


    }
}
