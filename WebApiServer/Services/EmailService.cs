using System.Net;
using System.Net.Mail;

namespace WebApiServer.Services
{
    public class EmailService
    {
        private readonly string _email = "careerorientation414@gmail.com";
        private readonly string _password = "tvzt ydxa yxkp qxkg";

        public async Task SendOtpAsync(string to, string otp)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_email, _password)
            };

            var mail = new MailMessage(_email, to,
                "Mã OTP Khôi phục mật khẩu",
                $"Mã OTP của bạn là: {otp}\nOTP hết hạn sau 5 phút.");

            await client.SendMailAsync(mail);
        }
    }
}
