using ToDoApp.Helper;
using ToDoApp.Core.Model;
using ToDoApp.Service;
using ToDoApp.View;
using System.Diagnostics.CodeAnalysis;
using System.Data.SqlTypes;
using ToDoApp.Core.Interface;

namespace ToDoApp.Controller
{
    public class TaskManagerController
    {
        private readonly ITaskManagerService _taskManagerService;
        private UserInfo? _user;

        public TaskManagerController(ITaskManagerService service)
        {
            this._taskManagerService = service;
        }

        public void SetUserInfo(UserInfo userInfo)
        {
            this._user = userInfo;
        }

        public void Start()
        {
            if (this._user == null)
            {
                ConsoleActivity.PrintAndWait("Cannot enter dashboard without user information!!");
                return;
            }

            int userChoice;
            do
            {
                ConsoleActivity.ShowHeader("Dashboard");
                ConsoleActivity.PrintInConsole("Hello, " + this._user.Name);
                ConsoleActivity.PrintEmptyLine();
                ConsoleActivity.ShowTaskMenu();
                userChoice = InputGetter.GetUserChoice();

                switch (userChoice)
                {
                    case 1:
                        this.HandleAddNewTask();
                        break;
                    case 2:
                        this.HandleViewAllTask();
                        break;
                    case 3:
                        this.HandleEditTask();
                        break;
                    case 4:
                        this.HandleDeleteTask();
                        break;
                    case 5:
                        ConsoleActivity.PrintAndWait("Exiting Task Manager. Goodbye!");
                        break;
                    default:
                        ConsoleActivity.PrintAndWait("Invalid choice");
                        break;
                }
            }
            while (userChoice != 5);
        }

        private void HandleAddNewTask()
        {
            if (this._user == null) return;

            ConsoleActivity.ShowHeader("ADD NEW TASK");

            string? header = Validator.GetValidatedString("header");
            if (header == null) return;

            string? description = Validator.GetValidatedString("description");
            if (description == null) return;

            DateOnly? targetDate = Validator.GetValidatedDate();
            if (targetDate == null) return;

            string? recurrence = Validator.GetValidatedString("recurrence");
            if (recurrence == null) return;

            string? status = Validator.GetValidatedString("status");
            if (status == null) return;

            if (this._taskManagerService.AddNewTask(this._user.UserId, header, description, targetDate.Value, recurrence, status))
            {
                ConsoleActivity.PrintAndWait("Task Added successfully");
            }
            else
            {
                ConsoleActivity.PrintAndWait("Task add failed (Target date cannot be in the past)");
            }
        }

        private void HandleViewAllTask()
        {
            ConsoleActivity.ShowHeader("VIEW TASK");
            ConsoleActivity.PrintInConsole("Choose options");
            ConsoleActivity.ShowViewMenu();

            int userChoice = InputGetter.GetUserChoice();
            switch (userChoice)
            {
                case 1:
                    this.GetAllTasks();
                    break;
                case 2:
                    this.ShowTaskByDate();
                    break;
                case 3:
                    this.ShowTaskByMonth();
                    break;
                case 4:
                    this.ShowTaskByYear();
                    break;
                default:
                    ConsoleActivity.PrintAndWait("Invalid option");
                    break;
            }
        }

        private void GetAllTasks()
        {
            if (this._user == null) return;

            ConsoleActivity.ShowHeader("VIEW ALL TASK");
            List<TodoList> taskList = this._taskManagerService.GetAllTask(this._user.UserId);
            if(taskList.Count <= 0)
            {
                ConsoleActivity.PrintAndWait("No task are there to display");
                return;
            }
            ConsoleActivity.ShowListOfTask(taskList);
        }

        private void ShowTaskByDate()
        {
            if (this._user == null) return;

            ConsoleActivity.ShowHeader("VIEW TASK BY DATE");
            List<TodoList> taskList = this._taskManagerService.GetTaskForDay(this._user.UserId);
            if (taskList.Count <= 0)
            {
                ConsoleActivity.PrintAndWait("No task are there on today!");
                return;
            }
            ConsoleActivity.ShowListOfTask(taskList);
        }

        private void ShowTaskByMonth()
        {
            if (this._user == null) return;

            ConsoleActivity.ShowHeader("VIEW TASK BY MONTH");
            List<TodoList> taskList = this._taskManagerService.GetTaskForMonth(this._user.UserId);
            if (taskList.Count <= 0)
            {
                ConsoleActivity.PrintAndWait("No task are there on this month!!");
            }
            ConsoleActivity.ShowListOfTask(taskList);
        }

        private void ShowTaskByYear()
        {
            if (this._user == null) return;

            ConsoleActivity.ShowHeader("VIEW TASK BY YEAR");
            List<TodoList> taskList = this._taskManagerService.GetTaskForYear(this._user.UserId);
            if (taskList.Count <= 0)
            {
                ConsoleActivity.PrintAndWait("No task are there on this year!!");
                return;
            }
            ConsoleActivity.ShowListOfTask(taskList);
        }

        private void HandleEditTask()
        {
            ConsoleActivity.ShowHeader("EDIT TASK");
            List<TodoList> taskList = this._taskManagerService.GetAllTask(this._user.UserId);
            if (taskList.Count <= 0)
            {
                ConsoleActivity.PrintAndWait("No task are there to edit!!");
                return;
            }
            ConsoleActivity.ShowListOfTask(taskList);
            ConsoleActivity.PrintInConsole($"Select the task from the above list[1-{taskList.Count}]:");
            int userChoice = InputGetter.GetUserChoice();
            if (userChoice > 0 && userChoice <= taskList.Count())
            {
                TodoList task = taskList[userChoice - 1];
                ConsoleActivity.PrintInConsole("The task to be edited:");
                ConsoleActivity.PrintInConsole($"\nHeader = {taskList[userChoice - 1].Heading}, Description = {taskList[userChoice - 1].Description}, Target Date = {taskList[userChoice - 1].TargetDate}, Task recurrence = {taskList[userChoice - 1].Recurrence}, Task status = {taskList[userChoice - 1].Status}");
                ConsoleActivity.PrintInConsole("\nSelect the field to be edited: ");
                ConsoleActivity.ShowEditMenu();
                ConsoleActivity.PrintInConsole("Select the task from the above list:");
                int editChoice = InputGetter.GetUserChoice();
                if (editChoice == 1)
                {
                    string? header = Validator.GetValidatedString("new header");
                    if (header == null) return;
                    task.Heading = header;
                }
                else if(editChoice == 2)
                {
                    string? description = Validator.GetValidatedString("new description");
                    if (description == null) return;
                    task.Description = description;
                }
                else if(editChoice == 3)
                {
                    DateOnly? targetDate = Validator.GetValidatedDate();
                    if (targetDate == null) return;
                    task.TargetDate = (DateOnly)targetDate;
                }
                else if (editChoice == 4)
                {
                    string? recurrence = Validator.GetValidatedString("new recurrence");
                    if (recurrence == null) return;
                    task.Recurrence = recurrence;
                }
                else if (editChoice == 5)
                {
                    string? status = Validator.GetValidatedString("new status");
                    if (status == null) return;
                    task.Status = status;
                }
                else
                {
                    ConsoleActivity.PrintAndWait("Invalid option");
                    return;
                }
                this._taskManagerService.UpdateExistingTask(task);
            }
            else
            {
                ConsoleActivity.PrintAndWait("Enter a valid task number");
            }
        }

        private void HandleDeleteTask()
        {
            ConsoleActivity.ShowHeader("DELETE TASK");
            List<TodoList> taskList = this._taskManagerService.GetAllTask(this._user.UserId);
            if (taskList.Count <= 0)
            {
                ConsoleActivity.PrintAndWait("No task there to delete!!");
                return;
            }
            ConsoleActivity.ShowListOfTask(taskList);
            ConsoleActivity.PrintInConsole($"Select the task from the above list[1-{taskList.Count}]:");
            int userChoice = InputGetter.GetUserChoice();
            if (userChoice > 0 && userChoice <= taskList.Count())
            {
                TodoList task = taskList[userChoice - 1];
                if(this._taskManagerService.DeleteExistingTask((Guid)task.TaskId))
                {
                    ConsoleActivity.PrintAndWait("Task deleted successfully!!");
                    return;
                }
                else
                {
                    ConsoleActivity.PrintAndWait("No such task found!!");
                }
            }
            else
            {
                ConsoleActivity.PrintAndWait("Enter a valid task number");
            }
        }
    }
}
