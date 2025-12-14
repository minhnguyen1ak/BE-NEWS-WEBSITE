using API_TinTuc.Models;

namespace API_TinTuc.Models
{
    public class CCategory
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Hàm chuyển đổi tĩnh giống mẫu CArticle.chuyendoi(x)
        public static Category chuyendoi(CCategory x)
        {
            return new Category
            {
                // Không gán CategoryId ở đây vì thường là tự tăng (Identity)
                Name = x.Name,
                Description = x.Description
            };
        }
    }
}