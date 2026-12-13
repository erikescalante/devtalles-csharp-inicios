namespace TaskMaster
{
    public class Task(string id, string description)
    {
        public string Id { get; set; } = id;
        public string Description { get; set; } = description;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ModifiedAt { get; set; } = DateTime.Now;
        public bool Deleted { get; set; } = false;
        public bool Completed { get; set; } = false;
    }
}