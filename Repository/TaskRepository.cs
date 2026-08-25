using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ToDoApp.Core.Interface;
using ToDoApp.Core.Model;

namespace ToDoApp.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _fileRepositoryName = "tasks.csv";
        private readonly List<TodoList> _todoLists;

        public TaskRepository()
        {
            _todoLists = ReadTaskRecordFromFile();
        }

        public void AddNewTask(TodoList newTask)
        {
            _todoLists.Add(newTask);
            AppendTaskRecordInFile(newTask);
        }

        public List<TodoList> GetAllTask()
        {
            return _todoLists.ToList();
        }

        public List<TodoList> GetTasksByUserId(Guid userId)
        {
            return _todoLists.Where(task => task.UserId == userId).ToList();
        }

        public bool UpdateTask(TodoList updatedTask)
        {
            var existingTask = _todoLists.FirstOrDefault(t => t.TaskId == updatedTask.TaskId);
            if (existingTask == null)
            {
                return false;
            }

            _todoLists.Remove(existingTask);
            _todoLists.Add(updatedTask);

            WriteTaskRecord(_todoLists);
            return true;
        }

        public bool DeleteTask(Guid taskId)
        {
            var taskToBeRemove = _todoLists.FirstOrDefault(t => t.TaskId == taskId);
            if (taskToBeRemove == null)
            {
                return false;
            }

            _todoLists.Remove(taskToBeRemove);

            WriteTaskRecord(_todoLists);
            return true;
        }


        private void WriteTaskRecord(List<TodoList> tasks)
        {
            string[] taskRecords = new string[tasks.Count];
            int counter = 0;

            foreach (TodoList task in tasks)
            {
                taskRecords[counter] = $"{task.UserId},{task.TaskId},{task.Heading},{task.Description},{task.TargetDate},{task.Recurrence},{task.Status}";
                counter++;
            }

            File.WriteAllLines(this._fileRepositoryName, taskRecords);
        }

        private void AppendTaskRecordInFile(TodoList task)
        {
            string recordLine = $"{task.UserId},{task.TaskId},{task.Heading},{task.Description},{task.TargetDate},{task.Recurrence},{task.Status}\n";
            File.AppendAllText(this._fileRepositoryName, recordLine);
        }

        private List<TodoList> ReadTaskRecordFromFile()
        {
            List<TodoList> taskList = new List<TodoList>();
            if (!File.Exists(this._fileRepositoryName))
            {
                return taskList;
            }

            string[] lines = File.ReadAllLines(this._fileRepositoryName);
            string[] context;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                context = line.Split(",");

                Guid.TryParse(context[0], out Guid userId);
                Guid.TryParse(context[1], out Guid taskId);
                string heading = context[2];
                string description = context[3];
                DateOnly.TryParse(context[4], out DateOnly targetDate);
                string recurrence = context[5];
                string status = context[6];
                TodoList todoItem = new TodoList(userId, taskId, heading, description, targetDate, recurrence, status);
                taskList.Add(todoItem);
            }

            return taskList;
        }
    }
}
