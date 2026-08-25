using System;
using ToDoApp.Helper;

namespace ToDoApp.View
{
    public class InputGetter
    {
        public static int GetUserChoice()
        {
            string? userInput = ConsoleActivity.GetStringInput("option");
            int.TryParse(userInput, out int userChoice);
            return userChoice;
        }

        public static string? GetUserStringInput(string label)
        {
            string? userInput = ConsoleActivity.GetStringInput(label);
            return userInput;
        }

        public static (DateOnly, bool) GetDate()
        {
            string? userInput = ConsoleActivity.GetStringInput("date (yyyy-mm-dd)");
            bool isValidDate = DateOnly.TryParse(userInput, out DateOnly dateOnly);
            return (dateOnly, isValidDate);
        }

        public static string? GetEmail()
        {
            string? userInput = ConsoleActivity.GetStringInput("email");
            if (Validator.ValidateEmail(userInput))
            {
                return userInput;
            }

            return null;
        }

        public static string? GetPassword()
        {
            string? userInput = ConsoleActivity.GetStringInput("password");
            if (Validator.ValidatePassword(userInput))
            {
                return userInput;
            }

            return null;
        }
    }
}
