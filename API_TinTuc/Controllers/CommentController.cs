using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API_TinTuc.Models;
using Microsoft.EntityFrameworkCore; 
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace API_TinTuc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly tintucContext _db;

        public CommentController(tintucContext context)
        {
            _db = context;
        }

        [HttpGet("LayTheoBaiViet/{articleId}")]
        public IActionResult GetBinhLuan(int articleId)
        {
            try
            {
                var ds = _db.Comments
                    .Where(c => c.ArticleId == articleId) 
                    .OrderByDescending(c => c.CreatedDate) 
                    .Select(c => new
                    {
                        CommentId = c.CommentId,
                        NoiDung = c.Content,
                        ThoiGian = c.CreatedDate,
                        NguoiBinhLuan = c.User.FullName,
                        TenBaiViet = c.Article.Title
                    })
                    .ToList();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        [HttpPost("them")]
        [Authorize]
        public IActionResult ThemBinhLuan(CComment x)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized("Vui lòng đăng nhập lại.");
                int userId = int.Parse(userIdClaim.Value);
                var baiViet = _db.Articles.Find(x.ArticleId);
                if (baiViet == null) return BadRequest("Bài viết không tồn tại.");
                var commentMoi = new Comment
                {
                    Content = x.Content,
                    ArticleId = x.ArticleId,
                    UserId = userId, 
                    CreatedDate = DateTime.Now
                };

                _db.Comments.Add(commentMoi);
                _db.SaveChanges();

                return Ok(new { Message = "Đã gửi bình luận thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpPut("sua")]
        [Authorize]
        public IActionResult SuaBinhLuan(CComment x)
        {
            try
            {
                var userIdClaim = User.FindFirst("Id");
                int currentUserId = int.Parse(userIdClaim.Value);

                var bl = _db.Comments.Find(x.CommentId);
                if (bl == null) return BadRequest("Không tìm thấy bình luận.");
                if (bl.UserId != currentUserId)
                {
                    return Unauthorized("Bạn không có quyền sửa bình luận của người khác.");
                }
                bl.Content = x.Content;
                _db.SaveChanges();
                return Ok(new { Message = "Đã chỉnh sửa bình luận." });
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }

        [HttpDelete("xoa/{id}")]
        [Authorize]
        public IActionResult XoaBinhLuan(int id)
        {
            try
            {
                var userIdClaim = User.FindFirst("Id");
                var roleClaim = User.FindFirst(ClaimTypes.Role);

                int currentUserId = int.Parse(userIdClaim.Value);
                string userRole = roleClaim?.Value;

                var bl = _db.Comments.Find(id);
                if (bl == null) return BadRequest("Bình luận không tồn tại.");

                if (userRole != "Manager" && bl.UserId != currentUserId)
                {
                    return Unauthorized("Bạn không có quyền xóa bình luận này.");
                }

                _db.Comments.Remove(bl);
                _db.SaveChanges();
                return Ok(new { Message = "Đã xóa bình luận." });
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }
    }
}