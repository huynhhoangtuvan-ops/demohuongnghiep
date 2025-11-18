using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ClientApp
{
    public class ApiClient
    {
        private readonly HttpClient _http;

        public ApiClient(string baseUrl)
        {
            // TẠO HANDLER để bỏ qua lỗi certificate
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;

            // Dùng handler này cho HttpClient
            _http = new HttpClient(handler);
            _http.BaseAddress = new Uri(baseUrl);
        }

        public Task<HttpResponseMessage> LoginAsync(string email, string password)
        {
            var payload = new { Email = email, Password = password };
            return _http.PostAsJsonAsync("api/auth/login", payload);
        }

        public Task<HttpResponseMessage> RegisterAsync(string email, string fullName, string password)
        {
            var payload = new { Email = email, FullName = fullName, Password = password };
            return _http.PostAsJsonAsync("api/auth/register", payload);
        }

        public Task<HttpResponseMessage> ForgotPasswordAsync(string email)
        {
            var payload = new { Email = email };
            return _http.PostAsJsonAsync("api/auth/forgot-password", payload);
        }

        public Task<HttpResponseMessage> ResetPasswordAsync(string email, string otp, string newPassword)
        {
            var payload = new { Email = email, Otp = otp, NewPassword = newPassword };
            return _http.PostAsJsonAsync("api/auth/reset-password", payload);
        }

    }
}
