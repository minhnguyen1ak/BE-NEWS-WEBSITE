using API_TinTuc.Models; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace API_TinTuc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaiVietController : ControllerBase
    {
        private readonly tintucContext _db;

        public BaiVietController(tintucContext context)
        {
            _db = context;
        }

        // ==================== DANH SÁCH BÀI VIẾT ====================
        
        [HttpGet("danhsach")]
        public IActionResult getDSBaiViet()
        {
            try
            {
                var ds = _db.Articles
                    .OrderByDescending(t => t.CreationDate)
                    .Select(t => new
                    {
                        ArticleId = t.ArticleId,
                        Title = t.Title,
                        Summary = t.Summary,
                        PublicationDate = t.PublicationDate,
                        CreationDate = t.CreationDate,
                        AuthorName = t.Author.FullName, 
                        CategoryName = t.Category.Name,
                        CategoryId = t.Category.CategoryId,
                        Status = t.Status,
                        AuthorId = t.AuthorId,
                        Image = t.Image
                    })
                    .ToList();

                return Ok(new
                {
                    Message = "✅ Lấy danh sách bài viết thành công",
                    Total = ds.Count,
                    Articles = ds
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi", Error = ex.Message });
            }
        }

        [HttpGet("DanhSach/{id}")]
        public IActionResult getBaiVietDuyet(int id)
        {
            try
            {
                var bv = _db.Articles
                    .Where(t => t.ArticleId == id && t.Status == "DaDuyet")
                    .Select(t => new
                    {
                        ArticleId = t.ArticleId,
                        Title = t.Title,
                        Summary = t.Summary,
                        Content = t.Content,
                        PublicationDate = t.PublicationDate,
                        AuthorName = t.Author.FullName,
                        CategoryName = t.Category.Name,
                        Status = t.Status,
                        Image = t.Image
                    })
                    .FirstOrDefault();
                if (bv == null)
                {
                    return NotFound(new { Message = "❌ Bài viết không tồn tại hoặc chưa được duyệt." });
                }
                return Ok(new
                {
                    Message = "✅ Lấy bài viết thành công",
                    Article = bv
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi", Error = ex.Message });
            }
        }

        // ==================== BÀI VIẾT MỚI NHẤT ====================

        [HttpGet("MoiNhat")]
        public IActionResult getBaiVietMoiNhat()
        {
            try
            {
                var ds = _db.Articles
                           .Where(t => t.Status == "DaDuyet")
                           .OrderByDescending(t => t.PublicationDate) 
                           .Take(5) 
                           .Select(t => new
                           {
                               ArticleId = t.ArticleId,
                               Title = t.Title,
                               Summary = t.Summary,
                               Content = t.Content, 
                               PublicationDate = t.PublicationDate,
                               AuthorName = t.Author.FullName,
                               CategoryName = t.Category.Name,
                               Status = t.Status,
                               Image = t.Image
                           }).ToList();

                return Ok(new
                {
                    Message = "✅ Lấy bài viết mới nhất thành công",
                    Total = ds.Count,
                    Articles = ds
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi", Error = ex.Message });
            }
        }

        // ==================== THÊM BÀI VIẾT (Admin & Editor) ====================

        [HttpPost("them")]
        [Authorize]
        public IActionResult themBaiViet(CArticle x)
        {
            try
            {
                // ✅ Get claims from token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                var roleClaim = User.FindFirst(ClaimTypes.Role);

                if (userIdClaim == null)
                    return Unauthorized(new { Message = "❌ Không tìm thấy thông tin người dùng (NameIdentifier claim)." });

                if (roleClaim == null)
                    return Unauthorized(new { Message = "❌ Không tìm thấy role claim." });

                // ✅ Check for "Admin" or "Editor"
                if (roleClaim.Value != "Admin" && roleClaim.Value != "Editor")
                {
                    return Unauthorized(new 
                    { 
                        Message = "❌ Bạn không có quyền thêm bài viết!",
                        Detail = "Chỉ Editor và Admin mới có thể thêm bài viết.",
                        YourRole = roleClaim.Value
                    });
                }

                int authorId = int.Parse(userIdClaim.Value);
                
                // Validate CategoryId exists
                if (!_db.Categories.Any(c => c.CategoryId == x.CategoryId))
                    return BadRequest(new { Message = "❌ Danh mục không tồn tại." });

                // Validate required fields
                if (string.IsNullOrWhiteSpace(x.Title))
                    return BadRequest(new { Message = "❌ Tiêu đề bài viết không được để trống." });

                if (string.IsNullOrWhiteSpace(x.Summary))
                    return BadRequest(new { Message = "❌ Tóm tắt bài viết không được để trống." });

                if (string.IsNullOrWhiteSpace(x.Content))
                    return BadRequest(new { Message = "❌ Nội dung bài viết không được để trống." });

                Article bv = new Article
                {
                    Title = x.Title,
                    Summary = x.Summary,
                    Content = x.Content,
                    CategoryId = x.CategoryId,
                    SourceId = x.SourceId,
                    AuthorId = authorId,        
                    CreationDate = DateTime.Now,  
                    PublicationDate = DateTime.Now,
                    Image = x.Image,
                    Status = "ChoDuyet"
                };

                _db.Articles.Add(bv);
                _db.SaveChanges();

                return Ok(new 
                { 
                    Message = "✅ Bài viết đã được thêm thành công!",
                    Detail = "Bài viết đang chờ Admin duyệt để hiển thị trên trang chủ.",
                    ArticleId = bv.ArticleId,
                    Status = "ChoDuyet"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { 
                    Message = "❌ Lỗi thêm bài viết", 
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }

        // ==================== DUYỆT BÀI VIẾT (Admin Only) ====================

        [HttpPost("DuyetBai/{id}")]
        [Authorize]
        public IActionResult DuyetBai(int id)
        {
            try
            {
                var roleClaim = User.FindFirst(ClaimTypes.Role);

                // ✅ Check for "Admin" only
                if (roleClaim == null || roleClaim.Value != "Admin")
                {
                    return Unauthorized(new
                    {
                        Message = "❌ Bạn không có quyền duyệt bài viết!",
                        Detail = "Chỉ Admin mới có thể duyệt bài viết.",
                        YourRole = roleClaim?.Value ?? "Unknown"
                    });
                }

                var bv = _db.Articles.Find(id);
                if (bv == null) 
                    return BadRequest(new { Message = "❌ Bài viết không tồn tại" });

                if (bv.Status == "DaDuyet")
                    return BadRequest(new { Message = "⚠️ Bài viết này đã được duyệt rồi!" });

                bv.Status = "DaDuyet";
                bv.PublicationDate = DateTime.Now;
                _db.SaveChanges();

                return Ok(new 
                { 
                    Message = "✅ Duyệt bài thành công!",
                    Detail = "Bài viết sẽ hiển thị trên trang chủ ngay bây giờ.",
                    ArticleId = id,
                    Status = "DaDuyet"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi duyệt bài", Error = ex.Message });
            }
        }

        // ==================== CẬP NHẬT BÀI VIẾT (Admin Only) ====================

        [HttpPut("sua/{id}")]
        [Authorize]
        public IActionResult suaBaiViet(int id, [FromBody] CArticle x)
        {
            try
            {
                var roleClaim = User.FindFirst(ClaimTypes.Role);

                // ✅ Check for "Admin" only
                if (roleClaim == null || (roleClaim.Value != "Admin" && roleClaim.Value != "Editor"))
                {
                    return Unauthorized(new
                    {
                        Message = "❌ Bạn không có quyền sửa bài viết!",
                        Detail = "Chỉ Admin và Editor mới có thể sửa bài viết.",
                        YourRole = roleClaim?.Value ?? "Unknown"
                    });
                }

                Article bv = _db.Articles.Find(id);
                if (bv == null) 
                    return BadRequest(new { Message = "❌ Bài viết không tồn tại." });

                // Validate required fields
                if (string.IsNullOrWhiteSpace(x.Title))
                    return BadRequest(new { Message = "❌ Tiêu đề bài viết không được để trống." });

                if (string.IsNullOrWhiteSpace(x.Summary))
                    return BadRequest(new { Message = "❌ Tóm tắt bài viết không được để trống." });

                if (string.IsNullOrWhiteSpace(x.Content))
                    return BadRequest(new { Message = "❌ Nội dung bài viết không được để trống." });

                // Validate CategoryId exists
                if (!_db.Categories.Any(c => c.CategoryId == x.CategoryId))
                    return BadRequest(new { Message = "❌ Danh mục không tồn tại." });

                bv.Title = x.Title;
                bv.Summary = x.Summary;
                bv.Content = x.Content;
                bv.CategoryId = x.CategoryId;
                bv.SourceId = x.SourceId; 
                bv.ModificationDate = DateTime.Now;

                _db.SaveChanges();
                return Ok(new 
                { 
                    Message = "✅ Cập nhật bài viết thành công!",
                    ArticleId = bv.ArticleId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi cập nhật bài viết", Error = ex.Message });
            }
        }

        // ==================== XÓA BÀI VIẾT (Admin Only) ====================

        [HttpDelete("xoa/{id}")]
        [Authorize]
        public IActionResult xoaBaiViet(int id)
        {
            try
            {
                var roleClaim = User.FindFirst(ClaimTypes.Role);

                // ✅ Check for "Admin" only
                if (roleClaim == null || roleClaim.Value != "Admin")
                {
                    return Unauthorized(new
                    {
                        Message = "❌ Bạn không có quyền xóa bài viết!",
                        Detail = "Chỉ Admin mới có thể xóa bài viết.",
                        YourRole = roleClaim?.Value ?? "Unknown"
                    });
                }

                Article bv = _db.Articles.Find(id);
                if (bv == null) 
                    return BadRequest(new { Message = "❌ Bài viết không tồn tại" });

                _db.Articles.Remove(bv);
                _db.SaveChanges();
                
                return Ok(new 
                { 
                    Message = "✅ Xóa bài viết thành công!",
                    ArticleId = id
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi xóa bài viết", Error = ex.Message });
            }
        }

        // ==================== XEM BÀI VIẾT CÔNG KHAI ====================

        [HttpGet("xem-bai")]
        public IActionResult getDSBaiVietChoDocGia()
        {
            try
            {
                var ds = _db.Articles
                    .Where(t => t.Status == "DaDuyet")
                    .OrderByDescending(t => t.PublicationDate)
                    .Select(t => new
                    {
                        Id = t.ArticleId,
                        TieuDe = t.Title,
                        MoTaNgan = t.Summary,
                        Bai = t.Content, 
                        NgayDang = t.PublicationDate,
                        TacGia = t.Author.FullName,
                        TenDanhMuc = t.Category.Name,
                        Status = t.Status
                    }).ToList();

                return Ok(new
                {
                    Message = "✅ Lấy danh sách bài viết thành công",
                    Total = ds.Count,
                    Articles = ds
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi", Error = ex.Message });
            }
        }

        // ==================== TÌM KIẾM BÀI VIẾT ====================

        [HttpGet("tim-kiem")]
        public IActionResult TimKiem([FromQuery] string tuKhoa)
        {
            try
            {
                if (string.IsNullOrEmpty(tuKhoa))
                {
                    return BadRequest(new { Message = "❌ Vui lòng nhập từ khóa tìm kiếm." });
                }

                var ds = _db.Articles
                    .Where(t => t.Status == "DaDuyet" &&
                               (t.Title.Contains(tuKhoa) || 
                                t.Summary.Contains(tuKhoa) ||
                                t.Category.Name.Contains(tuKhoa)))
                    .OrderByDescending(t => t.PublicationDate) 
                    .Select(t => new
                    {
                        ArticleId = t.ArticleId,
                        Title = t.Title,
                        Summary = t.Summary,
                        Content = t.Content,
                        PublicationDate = t.PublicationDate,
                        CategoryName = t.Category.Name,
                        AuthorName = t.Author.FullName,
                        Status = t.Status,
                        Image = t.Image
                    })
                    .ToList();

                if (ds.Count == 0)
                {
                    return Ok(new 
                    { 
                        Message = "⚠️ Không tìm thấy bài viết nào phù hợp.",
                        Total = 0,
                        Articles = new List<object>()
                    });
                }

                return Ok(new
                {
                    Message = "✅ Tìm kiếm thành công",
                    Total = ds.Count,
                    SearchKeyword = tuKhoa,
                    Articles = ds
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "❌ Lỗi tìm kiếm", Error = ex.Message });
            }
        }
    }
}