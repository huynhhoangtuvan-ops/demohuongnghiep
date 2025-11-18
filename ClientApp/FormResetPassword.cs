using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ClientApp
{
    public partial class FormResetPassword : Form
    {
        private readonly ApiClient _api;
        private readonly string _email;
        public FormResetPassword(string email)
        {
            InitializeComponent();
            _api = new ApiClient("https://localhost:7108/");
            _email = email;
        }

        private async void btnReset_Click(object sender, EventArgs e)
        {
            string otp = txtOtp.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirm = txtConfirmPassword.Text.Trim();

            // Kiểm tra dữ liệu
            if (otp == "")
            {
                MessageBox.Show("Vui lòng nhập OTP");
                return;
            }

            if (newPass == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới");
                return;
            }

            if (confirm == "")
            {
                MessageBox.Show("Vui lòng nhập lại mật khẩu mới");
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận không trùng khớp");
                return;
            }

            // Gọi API
            var res = await _api.ResetPasswordAsync(_email, otp, newPass);

            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
            else
            {
                string err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Lỗi: " + err);
            }
        }
    }
}
