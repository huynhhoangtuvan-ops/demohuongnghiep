using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PasswordResetRepository
    {
        private readonly AppDbContext _db;

        public PasswordResetRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task SaveOtp(string email, string otp)
        {
            // xoá OTP cũ
            var old = await _db.PasswordResets.Where(x => x.Email == email).ToListAsync();
            _db.PasswordResets.RemoveRange(old);

            // tạo OTP mới
            var pr = new PasswordReset
            {
                Email = email,
                Otp = otp,
                ExpireAt = DateTime.Now.AddMinutes(5)
            };

            _db.PasswordResets.Add(pr);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> VerifyOtp(string email, string otp)
        {
            var record = await _db.PasswordResets
                .FirstOrDefaultAsync(x => x.Email == email && x.Otp == otp);

            if (record == null) return false;
            if (record.ExpireAt < DateTime.Now) return false;

            return true;
        }

        public async Task RemoveOtp(string email)
        {
            var list = await _db.PasswordResets.Where(x => x.Email == email).ToListAsync();
            _db.PasswordResets.RemoveRange(list);
            await _db.SaveChangesAsync();
        }
    }
}
