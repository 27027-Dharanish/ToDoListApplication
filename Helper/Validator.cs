using System;
using System.Text.RegularExpressions;
using ToDoApp.View;

namespace ToDoApp.Helper
{
    public static class Validator
    {
        public static string? GetValidatedString(string fieldName)
        {
            string? value = InputGetter.GetUserStringInput(fieldName);

            if (string.IsNullOrWhiteSpace(value))
            {
                ConsoleActivity.PrintAndWait($"Invalid entry! The field '{fieldName}' cannot be empty.");
                return null;
            }
            else if (value.Any(char.IsDigit))
            {
                ConsoleActivity.PrintAndWait($"Invalid entry! The field '{fieldName}' cannot contain numbers.");
                return null;
            }

            return value;
        }

        public static DateOnly? GetValidatedDate()
        {
            (DateOnly targetDate, bool isValid) = InputGetter.GetDate();

            if (!isValid)
            {
                ConsoleActivity.PrintAndWait("Invalid date format entered.");
                return null;
            }

            return targetDate;
        }

        public static bool ValidateEmail(string? email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ConsoleActivity.PrintAndWait("Email cannot be null!!");
                return false;
            }
            string pattern = @"^[a-zA-Z0-9.]+@[a-zA-Z0-9.]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool ValidatePassword(string? password)
        {
            if (string.IsNullOrEmpty(password))
            {
                ConsoleActivity.PrintAndWait("Email cannot be null!!");
                return false;
            }
            else if (password.Length < 8)
            {
                ConsoleActivity.PrintAndWait("Password must be atleast 8 character!");
                return false;
            }

            return true;
        }
    }
}
