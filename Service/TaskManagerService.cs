using ToDoApp.Core.Model;
using ToDoApp.Repository;
namespace ToDoApp.Service
{
    public class TaskManagerService
    {
        private readonly TaskRepository _taskManagerRepository;
        public TaskManagerService(TaskRepository taskRepository)
        {
            this._taskManagerRepository = taskRepository;
        }

        public bool AddNewTask(string heading, string description, DateOnly targetDate, string recurrence, string status)
        {
            if (targetDate <  DateOnly.FromDateTime(DateTime.Today))
            {
                return false;
            }

            TodoList newTask = new TodoList(Guid.NewGuid(), Guid.NewGuid(), heading, description, targetDate, recurrence, status);
            this._taskManagerRepository.AddNewTask(newTask);
            return true;
        }

        public List<TodoList> GetTaskForDay(Guid userId)
        {
            List<TodoList> userTaskList = this._taskManagerRepository.GetTaskById(userId);
            return userTaskList.Where(task =>
                task.TargetDate < DateOnly.FromDateTime(DateTime.Today).AddDays(1) &&
                task.TargetDate > DateOnly.FromDateTime(DateTime.Today).AddDays(-1))
                .ToList();
        }
        public List<TodoList> GetTaskForMonth(Guid userId)
        {
            List<TodoList> userTaskList = this._taskManagerRepository.GetTaskById(userId);
            return userTaskList.Where(task =>
                task.TargetDate < DateOnly.FromDateTime(DateTime.Today).AddDays(30) &&
                task.TargetDate > DateOnly.FromDateTime(DateTime.Today).AddDays(-30))
                .ToList();
        }

        public List<TodoList> GetTaskForYear(Guid userId)
        {
            List<TodoList> userTaskList = this._taskManagerRepository.GetTaskById(userId);
            return userTaskList.Where(task =>
                task.TargetDate < DateOnly.FromDateTime(DateTime.Today).AddDays(365) &&
                task.TargetDate > DateOnly.FromDateTime(DateTime.Today).AddDays(-365))
                .ToList();
        }

    }
}
