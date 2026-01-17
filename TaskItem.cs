using TaskManager.Enums;

namespace TaskManager
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }

        public TaskItem() { }

        public TaskItem(int id, string title, string description, Status status)
        {
            Id = id;
            Title = title;
            Description = description;
            Status = status;
        }
    }
}
