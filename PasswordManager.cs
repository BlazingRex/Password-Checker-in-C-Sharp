using System.Collections.Generic;

namespace Password_checker
{
    public class PasswordManager
    {
        private List<Password> passwords = new List<Password>();

        public void AddPassword(Password p)
        {
            passwords.Add(p);
        }

        public double GetAverageScore()
        {
            if (passwords.Count == 0)
            {
                return 0;
            }
            int total = 0;
            foreach (Password p in passwords)
            {
                total += p.Score;
            }
            return (double)total / passwords.Count;
        }
        public int GetHighestScore()
        {
            if (passwords.Count == 0)
            {
                return 0;
            }
            int highest = passwords[0].Score;
            foreach (Password p in passwords)
            {
                if (highest < p.Score)
                {
                    highest = p.Score;
                }
            }
            return highest;
        }
        public int GetMinScore()
        {
            if (passwords.Count == 0)
            {
                return 0;
            }
            int minimum = passwords[0].Score;
            foreach (Password p in passwords)
            {
                if (minimum >p.Score)
                {
                    minimum =p.Score;
                }

            }
            return minimum;
        }
        public int GetWeakCount()
        {
            int count = 0;
            foreach (Password p in passwords)
            {
                if (p.GetStrength() == "Weak")
                {
                    count++;
                }
            }
            return count;
        }
        public int GetModerateCount()
        {
            int count = 0;
            foreach (Password p in passwords)
            {
                if (p.GetStrength() == "Moderate")
                {
                    count++;
                }
            }
            return count;
        }

        public int GetStrongCount()
        {
            int count = 0;
            foreach (Password p in passwords)
            {
                if (p.GetStrength() == "Strong")
                {
                    count++;
                }
            }
            return count;
        }

        public int GetVeryStrongCount()
        {
            int count = 0;
            foreach (Password p in passwords)
            {
                if (p.GetStrength() == "Very Strong")
                {
                    count++;
                }
            }
            return count;
        }

        public List<Password> Allpasswords
        {
            get 
            {
                return passwords;
            }
        }

    }
}   
