using TaskManager.Enums;

namespace TaskManager.DTO
{
    public class UpdateTaskDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
    }
}
