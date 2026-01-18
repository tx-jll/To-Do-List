namespace To_Do_List.Models
{
    public class ToDoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } =    string.Empty;    
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public AppUser User { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
