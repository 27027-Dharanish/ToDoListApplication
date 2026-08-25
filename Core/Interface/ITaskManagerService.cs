using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Model;

namespace ToDoApp.Core.Interface
{
    public interface ITaskManagerService
    {
        public bool AddNewTask(Guid userId, string heading, string decription, DateOnly targetDate, string recurrence, string status);

        public List<TodoList> GetAllTask(Guid userId);

        public List<TodoList> GetTaskForDay(Guid userId);

        public List<TodoList> GetTaskForMonth(Guid userId);

        public List<TodoList> GetTaskForYear(Guid userId);

        public bool UpdateExistingTask(TodoList updatedTask);


        public bool DeleteExistingTask(Guid taskId);
    }
}
