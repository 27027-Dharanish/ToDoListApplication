using ToDoApp.Controller;
using ToDoApp.Core.Interface;
using ToDoApp.Core.Model;
using ToDoApp.Repository;
using ToDoApp.Service;

namespace ToDoApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITaskRepository taskRepository = new TaskRepository();
            ITaskManagerService taskManagerService = new TaskManagerService(taskRepository);
            TaskManagerController taskController = new TaskManagerController(taskManagerService);
            IUserRepository userRepository = new UserRepository();
            IUserManagementService userManagementService = new UserManagementService(userRepository);
            UserController userController = new UserController(userManagementService,taskController);
            userController.Start();
        }
    }
}
