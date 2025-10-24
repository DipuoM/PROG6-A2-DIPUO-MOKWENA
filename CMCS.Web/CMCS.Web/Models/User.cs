namespace CMCS.Web.Models
{
    public enum Role { Lecturer, Coordinator, Manager, HR }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        // For PoE simplicity: store password hash or leave blank if using seeded demo users
        public string PasswordHash { get; set; } = null!;
        public Role Role { get; set; }
    }
}