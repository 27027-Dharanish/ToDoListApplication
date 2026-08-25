using ToDoApp.Core.Model;
using ToDoApp.Service;
using ToDoApp.View;

namespace ToDoApp.Controller
{
    public class TaskManagerController
    {
        private readonly TaskManagerService _taskManagerService;
        private UserInfo? _userId;
        public TaskManagerController(TaskManagerService service)
        {
            this._taskManagerService = service;
        }
        public void SetUserInfo(UserInfo userInfo)
        {
            this._userId = userInfo;
        }
        public void Start()
        {
            ConsoleActivity.ShowHeader("Dashboard");
            ConsoleActivity.PrintInConsole("Hello, " +  this._userId.Name);
            ConsoleActivity.ShowTaskMenu();
            int userChoice = InputGetter.GetUserChoice();
            switch(userChoice)
            {
                case 1:
                    this.HandleAddNewTask();
                    break;
                case 2:
                    this.HandleViewAllTask();
                    break;
                default:
                    ConsoleActivity.PrintAndWait("Invalid choice");
                    break;
            }

        }

        private void HandleAddNewTask()
        {
            ConsoleActivity.ShowHeader("ADD NEW TASK");
            (string? name, bool isValidName) = InputGetter.GetName();
            if (!isValidName)
            {
                return;
            }
        }

        private void HandleViewAllTask()
        {
            ConsoleActivity.ShowHeader("ADD NEW TASK");
            ConsoleActivity.
        }
    }
}
