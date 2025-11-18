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
    public partial class FormLogin : Form
    {
        private readonly ApiClient _api;
        public FormLogin()
        {
            InitializeComponent();
            _api = new ApiClient("https://localhost:7108/");
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và Mật khẩu");
                return;
            }

            var response = await _api.LoginAsync(email, password);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Đăng nhập thành công!");

                FormMain f = new FormMain();
                f.Show();
                this.Hide();
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Lỗi: " + err);
            }
        }

        // Mở form đăng ký
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var f = new FormRegister();
            f.ShowDialog();
        }

        // Mở form quên mật khẩu
        private void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var f = new FormForgotPassword();
            f.ShowDialog();
        }
    }
}
