using ToDoApp.Core.Model;
using ToDoApp.Core.Interface;
using ToDoApp.Helper;
using ToDoApp.Service;
using ToDoApp.View;

namespace ToDoApp.Controller
{
    public class UserController
    {
        private readonly IUserManagementService _userService;
        private readonly TaskManagerController _taskController;
        public UserController(IUserManagementService userService, TaskManagerController taskController)
        {
            this._userService = userService;
            this._taskController = taskController;
        }

        public void Start()
        {
            try
            {
                int userChoice;
                do
                {
                    ConsoleActivity.ShowHeader("AUTHENTICATION");
                    ConsoleActivity.PrintInConsole("1.SignUp");
                    ConsoleActivity.PrintInConsole("2.Login");
                    ConsoleActivity.PrintInConsole("3.Exit");
                    userChoice = InputGetter.GetUserChoice();
                    if (userChoice == 1)
                    {
                        this.HandleSignUp();
                    }
                    else if (userChoice == 2)
                    {
                        this.HandleLogin();
                    }
                    else if (userChoice == 3)
                    {
                        return;
                    }
                    else
                    {
                        ConsoleActivity.PrintAndWait("Invalid input!");
                    }
                }
                while (userChoice != 3);
            }
            catch (Exception ex)
            {
                ConsoleActivity.PrintAndWait(ex.Message);
            }
            
        }

        private void HandleSignUp()
        {
            ConsoleActivity.ShowHeader("SIGNUP");
            string? name = Validator.GetValidatedString("user name");
            if (name == null) return;

            string? email = InputGetter.GetEmail();
            if (email == null)
            {
                ConsoleActivity.PrintAndWait("enter valid email");
                return;
            }

            string? password = InputGetter.GetPassword();
            if (password == null) return;

            this._userService.AddNewUser(name, email, password);
            ConsoleActivity.PrintAndWait("Sign up successful!!");

        }

        private void HandleLogin()
        {
            ConsoleActivity.ShowHeader("LOGIN");
            string? name = Validator.GetValidatedString("user name");
            if (name == null) return;

            string? password = InputGetter.GetPassword();
            if (password == null) return;

            UserInfo? userData = this._userService.Login(name, password);
            if (userData == null)
            {
                ConsoleActivity.PrintAndWait("Invalid login details!!");
                return;
            }

            this._taskController.SetUserInfo(userData);
            this._taskController.Start();
        }
    }
}
