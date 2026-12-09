using System;
using System.Windows.Forms;

namespace Password_checker
{
    public class BusinessPassword : Password
    {
        public BusinessPassword(string passwordText) : base(passwordText)
        {
        }

        public override void AnalysePassword()
        {
            CalculateScore();

            if (passwordText.Length < 10)
            {
                score -= 10;
                MessageBox.Show("Warning: Too short. Minimum 10 chararcters");
            }
        }
    }
}