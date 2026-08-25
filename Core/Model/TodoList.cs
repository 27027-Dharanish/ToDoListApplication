namespace ToDoApp.Core.Model
{
    public class TodoList
    {
        public TodoList(Guid userId, Guid taskId, string? heading, string? description, DateOnly targetDate, string? recurrence, string? status)
        {
            UserId = userId;
            TaskId = taskId;
            Heading = heading;
            Description = description;
            TargetDate = targetDate;
            Recurrence = recurrence;
            Status = status;
        }

        public Guid? UserId { get; set; }

        public Guid? TaskId { get; set; }

        public string? Heading { get; set; }

        public string? Description { get; set; }

        public DateOnly TargetDate { get; set; }

        public string? Recurrence { get; set; }

        public string? Status { get; set; }
    }
}
