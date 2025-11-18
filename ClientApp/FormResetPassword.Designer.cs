namespace ClientApp
{
    partial class FormResetPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormResetPassword));
            panel1 = new Panel();
            btnReset = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtConfirmPassword = new TextBox();
            txtNewPassword = new TextBox();
            txtOtp = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnReset);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtConfirmPassword);
            panel1.Controls.Add(txtNewPassword);
            panel1.Controls.Add(txtOtp);
            panel1.Location = new Point(174, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(434, 346);
            panel1.TabIndex = 0;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(147, 283);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(150, 46);
            btnReset.TabIndex = 1;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(72, 92);
            label4.Name = "label4";
            label4.Size = new Size(57, 32);
            label4.TabIndex = 6;
            label4.Text = "OTP";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 228);
            label3.Name = "label3";
            label3.Size = new Size(100, 32);
            label3.TabIndex = 5;
            label3.Text = "Confirm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 154);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(147, 215);
            txtConfirmPassword.Multiline = true;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(259, 45);
            txtConfirmPassword.TabIndex = 2;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(147, 141);
            txtNewPassword.Multiline = true;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(259, 45);
            txtNewPassword.TabIndex = 1;
            // 
            // txtOtp
            // 
            txtOtp.Location = new Point(147, 79);
            txtOtp.Multiline = true;
            txtOtp.Name = "txtOtp";
            txtOtp.Size = new Size(165, 45);
            txtOtp.TabIndex = 0;
            // 
            // FormResetPassword
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 487);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormResetPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CareerOrientation";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtConfirmPassword;
        private TextBox txtNewPassword;
        private TextBox txtOtp;
        private Button btnReset;
    }
}