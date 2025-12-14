using API_TinTuc.Models;
using System;

namespace API_TinTuc.Models
{
    public class CComment
    {
        public int CommentId { get; set; }
        public string Content { get; set; }
        public int UserId { get; set; }   // Người bình luận
        public int ArticleId { get; set; } // Bài viết nào

        // Hàm chuyển đổi dữ liệu đầu vào thành Entity Database
        public static Comment chuyendoi(CComment x)
        {
            return new Comment
            {
                // Không gán CommentId vì tự tăng
                Content = x.Content,
                UserId = x.UserId,
                ArticleId = x.ArticleId,
                // QUAN TRỌNG: Tự động lấy giờ hiện tại khi thêm mới
                CreatedDate = DateTime.Now
            };
        }
    }
}