using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Services
{
    public class RegistrationReq
    {
        //User
        public bool IsValidUsername(string username)
        {

            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            string trimmed = username.Trim();

            if (trimmed.Length < 4 || trimmed.Length > 20)
            {
                return false;
            }

            return true;
        }

        public bool IsValidPassword(string password)
        {

            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (password.Length < 8 || password.Length > 20)
            {
                return false;
            }

            bool isDigit = false;
            bool isUpper = false;
            bool isLower = false;
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                {
                    isDigit = true;
                }
                if (char.IsUpper(c))
                {
                    isUpper = true;
                }
                if (char.IsLower(c))
                {
                    isLower = true;
                }
            }

            return isDigit && isUpper && isLower;
        }

        public bool IsValidFullname(string fulname)
        {
            if (string.IsNullOrWhiteSpace(fulname))
            {
                return false;
            }

            string trimmed = fulname.Trim();

            if (trimmed.Length < 5 || trimmed.Length > 100)
            {
                return false;
            }

            //remove the secound, third ... spaces beetwen names
            string[] separated = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (separated.Length < 2)
            {
                return false;
            }

            foreach (string s in separated)
            {
                if (!char.IsUpper(s[0]))
                {
                    return false;
                }

                for (int i = 1; i < s.Length; i++)
                {
                    if (!char.IsLower(s[i]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool IsValidBirthDate(DateOnly birthDate)
        {
            if (birthDate < new DateOnly(1800, 1, 1))
            {
                return false;
            }

            if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            {

            }

            return true;
        }

        public bool IsValidBirthAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return false;
            }

            if (address.Length < 2 || address.Length > 40)
            {
                return false;
            }

            return true;
        }

        public bool IsValidNationality(string nationality)
        {
            if (string.IsNullOrWhiteSpace(nationality))
            {
                return false;
            }

            if (nationality.Length < 2 || nationality.Length > 60)
            {
                return false;
            }

            return true;
        }

        public bool IsValidMothername(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string trimmed = name.Trim();

            if (trimmed.Length < 5 || trimmed.Length > 100)
            {
                return false;
            }

            //remove the secound, third ... spaces beetwen names
            string[] separated = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (separated.Length < 2)
            {
                return false;
            }

            foreach (string s in separated)
            {
                if (!char.IsUpper(s[0]))
                {
                    return false;
                }

                for (int i = 1; i < s.Length; i++)
                {
                    if (!char.IsLower(s[i]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }


        //Email validation
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            return MailAddress.TryCreate(email, out _);
        }

    }
}
