using ToDoApp.Core.Model;

namespace ToDoApp.Repository
{
    public class TaskRepository
    {
        private readonly List<TodoList> todoLists = new();
        
        public void AddNewTask(TodoList newTask)
        {
            this.todoLists.Add(newTask);
        }

        public void GetAllTask()
        {
            this.todoLists.ToList();
        }

        public List<TodoList> GetTaskById(Guid userId)
        {
            return this.todoLists
                .Where(task => task.UserId == userId)
                .ToList();
        }
    }
}
