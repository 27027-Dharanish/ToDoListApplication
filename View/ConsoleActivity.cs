using System.Diagnostics;
using ToDoApp.Core.Model;

namespace ToDoApp.View
{
    public class ConsoleActivity
    {
        /// <summary>
        /// Print the given content in the console.
        /// </summary>
        /// <param name="content">Content that need to be printed.</param>
        public static void PrintInConsole(string content)
        {
            Console.WriteLine(content);
        }

        /// <summary>
        /// Prompts the user and reads their text input from the console.
        /// </summary>
        /// <param name="label">Label that requested for input.</param>
        /// <returns>Text entered by the user.</returns>
        public static string? GetStringInput(string label)
        {
            PrintEmptyLine();
            Console.Write($"Enter the {label} : ");
            return Console.ReadLine();
        }

        /// <summary>
        /// Wait in the console until user presses any key.
        /// </summary>
        public static void WaitInConsole()
        {
            PrintEmptyLine();
            PrintInConsole("Press any key to continue!!");
            Console.ReadKey();
        }

        /// <summary>
        /// Print invalid field warning in console.
        /// </summary>
        /// <param name="content">Invalid message to be printed.</param>
        public static void PrintInvalidMessage(string content)
        {
            PrintEmptyLine();
            PrintInConsole(content);
            WaitInConsole();
        }

        /// <summary>
        /// Print empty line in console.
        /// </summary>
        public static void PrintEmptyLine()
        {
            Console.WriteLine();
        }

        /// <summary>
        /// Show the header for the transaction operation.
        /// </summary>
        /// <param name="header">Name of the header.</param>
        public static void ShowHeader(string header)
        {
            ClearConsole();
            PrintInConsole(new string('=', 40));
            PrintInConsole($"          {header}");
            PrintInConsole(new string('=', 40));
        }

        /// <summary>
        /// Clear the console.
        /// </summary>
        public static void ClearConsole()
        {
            Console.Clear();
        }

        public static void ShowTaskMenu()
        {
            PrintInConsole("1.Add new task");
            PrintInConsole("2.View task");
            PrintInConsole("3.Edit task");
            PrintInConsole("4.Delete task");
        }

        public static void PrintAndWait(string content)
        {
            PrintInConsole(content);
            WaitInConsole();
        }

        public static void ShowViewMenu()
        {
            PrintInConsole("1.View all task");
            PrintInConsole("2.View by day");
            PrintInConsole("3.View by month");
            PrintInConsole("4.View by year");
        }

        public static void ShowListOfTask(List<TodoList> tasks)
        {
            int i = 0;
            foreach (TodoList todo in tasks)
            {
                PrintInConsole($"{++i}. Header = {todo.Heading}, Description = {todo.Description}, Target Date = {todo.TargetDate}, Task recurrence = {todo.Recurrence}, Task status = {todo.Status}");
            }
            Console.ReadKey();
        }

        public static void ShowEditMenu()
        {
            ConsoleActivity.PrintInConsole("1.Header");
            ConsoleActivity.PrintInConsole("2.Description");
            ConsoleActivity.PrintInConsole("3.Target Date");
            ConsoleActivity.PrintInConsole("4.Task recurrence");
            ConsoleActivity.PrintInConsole("5.Status");
        }
    }
}
