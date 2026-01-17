using TaskManager.Enums;

namespace TaskManager
{
    public class UpdateTask
    {
        public string Titulo { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
    }
}
