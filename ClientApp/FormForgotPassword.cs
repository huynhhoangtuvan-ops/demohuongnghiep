using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientApp
{
    public partial class FormForgotPassword : Form
    {
        private readonly ApiClient _api;
        public FormForgotPassword()
        {
            InitializeComponent();
            _api = new ApiClient("https://localhost:7108/");
        }

        private async void btnSendOtp_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (email == "")
            {
                MessageBox.Show("Vui lòng nhập email");
                return;
            }

            var res = await _api.ForgotPasswordAsync(email);

            if (res.IsSuccessStatusCode)
            {
                string msg = await res.Content.ReadAsStringAsync();
                MessageBox.Show("OTP đã gửi thành công!\n" + msg);

                // Mở form nhập OTP
                var frm = new FormResetPassword(email);
                frm.ShowDialog();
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
