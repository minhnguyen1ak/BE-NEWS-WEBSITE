using API_TinTuc.Models;

public partial class User
{
    public User()
    {
        ApprovalLogs = new HashSet<ApprovalLog>();
        Articles = new HashSet<Article>();
        Comments = new HashSet<Comment>();
    }

    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public string? Password { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string Role { get; set; } = "User";

    public virtual ICollection<ApprovalLog> ApprovalLogs { get; set; }
    public virtual ICollection<Article> Articles { get; set; }
    public virtual ICollection<Comment> Comments { get; set; }
}
