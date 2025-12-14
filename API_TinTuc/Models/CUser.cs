namespace API_TinTuc.Models
{
    public class CUser
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        // ⭐ THÊM ROLE
        public string Role { get; set; } = "User";
    }
}
