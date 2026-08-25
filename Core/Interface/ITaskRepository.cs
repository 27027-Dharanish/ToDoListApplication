using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Model;

namespace ToDoApp.Core.Interface
{
    public interface ITaskRepository
    {

        public void AddNewTask(TodoList newTask);

        public List<TodoList> GetAllTask();


        public List<TodoList> GetTasksByUserId(Guid userId);


        public bool UpdateTask(TodoList updatedTask);

        public bool DeleteTask(Guid taskId);


    }
}
