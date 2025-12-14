using API_TinTuc.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace API_TinTuc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BinhLuanController : ControllerBase
    {
        private readonly tintucContext _db;

        public BinhLuanController(tintucContext context)
        {
            _db = context;
        }

        [HttpGet("TheoBaiViet/{articleId}")]
        public IActionResult getBinhLuanTheoBai(int articleId)
        {
            try
            {
                var ds = _db.Comments
                           .Where(c => c.ArticleId == articleId)
                           .OrderByDescending(c => c.CreatedDate)
                           .Select(c => new
                           {
                               CommentId = c.CommentId,
                               Content = c.Content,
                               NgayTao = c.CreatedDate,
                               NguoiBinhLuan = c.User.FullName,
                               UserId = c.UserId
                           }).ToList();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("them")]
        public IActionResult themBinhLuan(CComment x)
        {
            try
            {
                if (string.IsNullOrEmpty(x.Content))
                    return BadRequest("Nội dung bình luận không được để trống");
                Comment c = CComment.chuyendoi(x);
                _db.Comments.Add(c);
                _db.SaveChanges();

                return Ok(new { Message = "Đã gửi bình luận", NewId = c.CommentId });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("xoa/{id}")]
        public IActionResult xoaBinhLuan(int id)
        {
            try
            {
                var comment = _db.Comments.Find(id);
                if (comment == null) return BadRequest("Bình luận không tồn tại");

                _db.Comments.Remove(comment);
                _db.SaveChanges();
                return Ok(new { Message = "Đã xóa bình luận" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("sua")]
        public IActionResult suaBinhLuan(CComment x)
        {
            try
            {
                var comment = _db.Comments.Find(x.CommentId);
                if (comment == null) return BadRequest("Không tìm thấy bình luận");
                comment.Content = x.Content;
                _db.SaveChanges();
                return Ok(new { Message = "Đã chỉnh sửa nội dung" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}