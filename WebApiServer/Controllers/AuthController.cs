using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiServer.Services;

namespace WebApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly EmailService _emailService;

        public AuthController(AppDbContext db, EmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        // Đăng ký
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            var existed = await _db.Users.AnyAsync(u => u.Email == request.Email);
            if (existed)
                return BadRequest("Email đã được đăng ký");

            var user = new User
            {
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok("Đăng ký thành công");
        }

        // Đăng nhập
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) return BadRequest("Sai email hoặc mật khẩu");

            bool valid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!valid) return BadRequest("Sai email hoặc mật khẩu");

            return Ok("Đăng nhập thành công");
        }

        // Gửi OTP
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return BadRequest("Email không tồn tại");

            // Tạo OTP
            string otp = new Random().Next(100000, 999999).ToString();

            // Xóa OTP cũ
            var old = await _db.PasswordResets.Where(x => x.Email == dto.Email).ToListAsync();
            _db.PasswordResets.RemoveRange(old);

            // Lưu OTP mới
            _db.PasswordResets.Add(new PasswordReset
            {
                Email = dto.Email,
                Otp = otp,
                ExpireAt = DateTime.Now.AddMinutes(5)
            });

            await _db.SaveChangesAsync();

            // Gửi OTP thật
            await _emailService.SendOtpAsync(dto.Email, otp);

            return Ok("OTP đã được gửi vào email!");
        }

        // Reset password
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var otpRecord = await _db.PasswordResets
                .FirstOrDefaultAsync(x => x.Email == dto.Email && x.Otp == dto.Otp);

            if (otpRecord == null)
                return BadRequest("OTP không đúng");

            if (otpRecord.ExpireAt < DateTime.Now)
                return BadRequest("OTP đã hết hạn");

            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (user == null)
                return BadRequest("Email không tồn tại");

            // Đổi mật khẩu
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _db.SaveChangesAsync();

            // Xóa OTP sau khi dùng
            _db.PasswordResets.Remove(otpRecord);
            await _db.SaveChangesAsync();

            return Ok("Đặt lại mật khẩu thành công");
        }
    }

    // DTOs
    public class RegisterRequestDto
    {
        public string Email { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginRequestDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class ForgotPasswordDto
    {
        public string Email { get; set; }
    }

    public class ResetPasswordDto
    {
        public string Email { get; set; }
        public string Otp { get; set; }
        public string NewPassword { get; set; }
    }
}
