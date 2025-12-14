namespace API_TinTuc.Models
{
    public class CArticle
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int? SourceId { get; set; }
        public string Status { get; set; }

        public string? Image { get; set; }

        // Hàm chuyển đổi từ CArticle sang Article (Giống mẫu của bạn)
        public static Article chuyendoi(CArticle x)
        {
            return new Article
            {
               ArticleId = x.ArticleId,
                Title = x.Title,
                Summary = x.Summary,
                Content = x.Content,
                CategoryId = x.CategoryId,
                AuthorId = x.AuthorId,
                SourceId = x.SourceId,
                Status = x.Status ?? "Draft", // Mặc định là bản nháp
                Image = x.Image,
                CreationDate = DateTime.Now,  // Tự động lấy ngày hiện tại
                PublicationDate = DateTime.Now
            };
        }
    }
}
