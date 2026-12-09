using System;
using System.Windows.Forms;

namespace Password_checker
{
    public class AdministratorPassword : Password
    {
        public AdministratorPassword(string passwordText) : base(passwordText)
        {
        }

        public override void AnalysePassword()
        {
            CalculateScore();

            int specialCount = 0;
            foreach (char c in passwordText)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    specialCount++;
                }
            }
            if (passwordText.Length < 12)
            {
                score -= 10;
                MessageBox.Show("Warning: Administrator passwords must be at least 12 characters.");
            }

            if (specialCount < 2)
            {
                score -= 10;
                MessageBox.Show("Warning: Administrator passwords must contain at least two special characters.");
            }

        }
    }
}