using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public static (string?, bool) GetName()
        {
            string? userInput = ConsoleActivity.GetStringInput("name");
            return (userInput, true);
        }
    }
}
