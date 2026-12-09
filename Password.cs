using System;
using System.Security.Cryptography.X509Certificates;

namespace Password_checker
{
    public abstract class Password
    {
        protected string passwordText;
        protected int score;

        public Password(string passwordText)
        {
            this.passwordText = passwordText;
            this.score = 0;
        }
        public abstract void AnalysePassword();
        public void CalculateScore()
        {
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            foreach (char c in passwordText)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                if (char.IsLower(c))
                {
                    hasLower = true;
                }
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                if (!char.IsLetterOrDigit(c))
                {
                    hasSpecial = true;
                }
            }
            score = 0;
            if (passwordText.Length >= 8)
            {
                score += 20;
            }
            if (hasUpper)
            {
                score += 20;
            }
            if (hasLower)
            {
                score += 20;
            }
            if (hasDigit)
            {
                score += 20;
            }
            if (hasSpecial)
            {
                score += 20;
            }

        }
        public string GetStrength()
        {
            if (score <= 39)
            {
                return "Weak";
            }
            else if (score <= 69)
            {
                return "Moderate";
            }
            else if (score <= 89)
            {
                return "Strong";
            }
            else
            {
                return "Very Strong";
            }
        }

        public string GenerateRecommendation()
        {
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            foreach (char c in passwordText)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                if (char.IsLower(c))
                {
                    hasLower = true;
                }
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                if (!char.IsLetterOrDigit(c))
                {
                    hasSpecial = true;
                }
            }
            string recommendation = "";
            if (passwordText.Length < 8)
            {
                recommendation += " Add more Characters (Minimum 8).";
            }

            if (!hasUpper)
            {
                recommendation += "Add a uppercase letter.";
            }

            if (!hasLower)
            {
                recommendation += "Add a Lowercase letter";
            }

            if (!hasDigit)
            {
                recommendation += "Add a digit to your password";
            }

            if (!hasSpecial)
            {
                recommendation += "Add a special Character";
            }

            if (recommendation == "")
            { 
                return "Very strong password";
            }

            return recommendation;
        }
        public int Score
        {
            get { return score; } 
        }
    }
}
