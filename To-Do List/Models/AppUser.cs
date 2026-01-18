using Microsoft.AspNetCore.Identity;

namespace To_Do_List.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        
        //public DateTime BirthDate { get; set; }
        //public string Gender { get; set; } = string.Empty;

        public ICollection<ToDoItem> Tasks { get; set; } = new List<ToDoItem>();
    }
}
