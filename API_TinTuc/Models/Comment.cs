namespace API_TinTuc.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedDate { get; set; }

        // Khóa ngoại
        public int UserId { get; set; }
        public int ArticleId { get; set; }

        // Liên kết
        public virtual User User { get; set; } = null!;
        public virtual Article Article { get; set; } = null!;
    }
}
