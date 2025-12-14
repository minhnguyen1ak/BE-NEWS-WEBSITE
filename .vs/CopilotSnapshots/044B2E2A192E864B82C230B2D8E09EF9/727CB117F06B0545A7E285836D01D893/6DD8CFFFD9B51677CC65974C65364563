using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API_TinTuc.Models;

namespace API_TinTuc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhMucController : ControllerBase
    {
        private readonly tintucContext _db;

        public DanhMucController(tintucContext context)
        {
            _db = context;
        }

        [HttpGet]
        public IActionResult getDSDanhMuc()
        {
            try
            {
                var ds = _db.Categories.Select(t => new
                {
                    CategoryId = t.CategoryId,
                    Name = t.Name,
                    Description = t.Description
                }).ToList();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult themDanhMuc(CCategory x)
        {
            try
            {
                _db.Categories.Add(CCategory.chuyendoi(x));
                _db.SaveChanges();
                return Ok(new { Message = "Thêm danh mục thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult xoaDanhMuc(int id)
        {
            try
            {
                Category x = _db.Categories.Find(id);
                if (x == null) return BadRequest("Không tìm thấy danh mục");
                if (_db.Articles.Any(a => a.CategoryId == id))
                {
                    return BadRequest("Danh mục này đang chứa bài viết, không thể xóa!");
                }

                _db.Categories.Remove(x);
                _db.SaveChanges();
                return Ok(new { Message = "Đã xóa danh mục" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public IActionResult suaDanhMuc(CCategory x)
        {
            try
            {
                Category dm = _db.Categories.Find(x.CategoryId);

                if (dm == null) return BadRequest("Không tìm thấy danh mục để sửa");
                dm.Name = x.Name;
                dm.Description = x.Description;
                _db.SaveChanges();
                return Ok(new { Message = "Cập nhật thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}