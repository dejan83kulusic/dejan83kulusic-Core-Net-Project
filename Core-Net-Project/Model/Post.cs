namespace Core_Net_Project.Model
{
    public class Post
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 
        public string Title { get; set; } 
        public string Body { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public DateTime? UpdatedAt { get; set; } 
        public DateTime? DeletedAt { get; set; } 
    }
}
