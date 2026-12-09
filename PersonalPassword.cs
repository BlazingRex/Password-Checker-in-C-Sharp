using System;
using System.Windows.Forms;

namespace Password_checker
{
    public class PersonalPassword : Password
    {
        public PersonalPassword(string passwordText) : base(passwordText)
        {
        }

        public override void AnalysePassword()
        {
            CalculateScore();
            for (int year = 1950; year <= 2026; year++)
            {
                if (passwordText.Contains(year.ToString()))
                {
                    score -= 10;
                    MessageBox.Show("Warning: Password may contain date of birth");
                    break;
                }
            }
        }
    }
}