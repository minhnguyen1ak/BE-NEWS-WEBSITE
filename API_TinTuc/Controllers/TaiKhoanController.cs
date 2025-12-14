using API_TinTuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_TinTuc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaiKhoanController : ControllerBase
    {
        private readonly tintucContext _db;
        private readonly IConfiguration _config;

        // ✅ Constructor đúng
        public TaiKhoanController(tintucContext context, IConfiguration config)
        {
            _db = context;
            _config = config;
        }

        // ===================== ĐĂNG KÝ =====================
        [HttpPost("DangKy")]
        public IActionResult DangKy([FromBody] CUser request)
        {
            if (_db.Users.Any(u => u.Username == request.Username))
                return BadRequest("Tên đăng nhập đã tồn tại.");

            // Chỉ cho đăng ký User hoặc Editor
            var allowedRoles = new[] { "User", "Editor" };
            var role = allowedRoles.Contains(request.Role) ? request.Role : "User";

            var newUser = new User
            {
                Username = request.Username,
                Password = request.Password,
                FullName = request.FullName,
                Email = request.Email,
                Role = role
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();

            return Ok(new
            {
                Message = "Đăng ký thành công",
                Role = role
            });
        }

        // ===================== ĐĂNG NHẬP =====================
        [HttpPost("DangNhap")]
        public IActionResult DangNhap([FromBody] CLogin request)
        {
            var user = _db.Users.FirstOrDefault(u =>
                u.Username == request.Username &&
                u.Password == request.Password);

            if (user == null)
                return BadRequest("Sai tài khoản hoặc mật khẩu.");

            // Tạo JWT
            var secretKey = _config["Jwt:Key"]
                ?? "Chuoi_Bi_Mat_Nay_Can_Phai_Dai_Va_Kho_Doan_Nhat_Co_The_ABCXYZ_123456";

            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("FullName", user.FullName ?? "")
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(keyBytes),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new
            {
                Message = "Đăng nhập thành công",
                UserId = user.UserId,
                FullName = user.FullName,
                Role = user.Role,
                Token = tokenHandler.WriteToken(token)
            });
        }

        // ===================== LẤY DANH SÁCH USER (ADMIN) =====================
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllUsers()
        {
            var users = _db.Users.Select(u => new
            {
                u.UserId,
                u.Username,
                u.FullName,
                u.Email,
                u.Role
            }).ToList();

            return Ok(users);
        }

        // ===================== ĐỔI ROLE USER (ADMIN) =====================
        [HttpPut("users/{id}/role")]
        [Authorize(Roles = "Admin")]
        public IActionResult ChangeUserRole(int id, [FromBody] string newRole)
        {
            var user = _db.Users.Find(id);
            if (user == null)
                return BadRequest("Tài khoản không tồn tại.");

            var allowedRoles = new[] { "User", "Editor", "Admin" };
            if (!allowedRoles.Contains(newRole))
                return BadRequest("Role không hợp lệ.");

            user.Role = newRole;
            _db.SaveChanges();

            return Ok(new
            {
                Message = "Cập nhật role thành công",
                UserId = user.UserId,
                NewRole = newRole
            });
        }

        // ===================== XÓA USER (ADMIN) =====================
        [HttpDelete("users/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user == null)
                return BadRequest("User không tồn tại.");

            if (user.Role == "Admin")
                return BadRequest("Không thể xóa Admin.");

            _db.Users.Remove(user);
            _db.SaveChanges();

            return Ok("Xóa tài khoản thành công.");
        }
    }
}
