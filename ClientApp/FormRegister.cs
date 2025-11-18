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
    public partial class FormRegister : Form
    {
        private readonly ApiClient _api;
        public FormRegister()
        {
            InitializeComponent();
            _api = new ApiClient("https://localhost:7108/");
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không trùng khớp!");
                return;
            }

            var res = await _api.RegisterAsync(
                txtEmail.Text,
                txtFullName.Text,
                txtPassword.Text
            );

            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đăng ký thành công!");
                this.Close(); // trở về form login
            }
            else
            {
                MessageBox.Show(await res.Content.ReadAsStringAsync());
            }
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // mở lại FormLogin
            var loginForm = new FormLogin();
            loginForm.Show();

            this.Close(); // tắt form đăng ký
        }
    }
}
