using ToDoApp.Core.Interface;
using ToDoApp.Core.Model;

namespace ToDoApp.Service
{
    public class TaskManagerService : ITaskManagerService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskManagerService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public bool AddNewTask(Guid userId, string heading, string decription, DateOnly targetDate, string recurrence, string status)
        {
            if (targetDate < DateOnly.FromDateTime(DateTime.Today))
            {
                return false;
            }
            TodoList newTask = new TodoList(userId, Guid.NewGuid(), heading, decription, targetDate, recurrence, status);
            this._taskRepository.AddNewTask(newTask);
            return true;
        }

        public List<TodoList> GetAllTask(Guid userId)
        {
            return this._taskRepository.GetTasksByUserId(userId);
        }

        public List<TodoList> GetTaskForDay(Guid userId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            List<TodoList> userTaskList = _taskRepository.GetTasksByUserId(userId);
            return userTaskList.Where(task => task.TargetDate == today).ToList();
        }

        public List<TodoList> GetTaskForMonth(Guid userId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            List<TodoList> userTaskList = _taskRepository.GetTasksByUserId(userId);
            return userTaskList.Where(task =>
                task.TargetDate.Month == today.Month &&
                task.TargetDate.Year == today.Year)
                .ToList();
        }

        public List<TodoList> GetTaskForYear(Guid userId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            List<TodoList> userTaskList = _taskRepository.GetTasksByUserId(userId);
            return userTaskList.Where(task => task.TargetDate.Year == today.Year).ToList();
        }

        public bool UpdateExistingTask(TodoList updatedTask)
        {
            if (updatedTask.TargetDate < DateOnly.FromDateTime(DateTime.Today))
            {
                return false;
            }

            return this._taskRepository.UpdateTask(updatedTask);
        }
        
        public bool DeleteExistingTask(Guid taskId)
        {
            return this._taskRepository.DeleteTask(taskId);
        }
    }
}
