namespace ClientApp
{
    partial class FormForgotPassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormForgotPassword));
            panel1 = new Panel();
            label1 = new Label();
            btnSendOtp = new Button();
            txtEmail = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnSendOtp);
            panel1.Controls.Add(txtEmail);
            panel1.Location = new Point(145, 90);
            panel1.Name = "panel1";
            panel1.Size = new Size(518, 200);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 59);
            label1.Name = "label1";
            label1.Size = new Size(86, 40);
            label1.TabIndex = 2;
            label1.Text = "Email";
            // 
            // btnSendOtp
            // 
            btnSendOtp.Location = new Point(189, 123);
            btnSendOtp.Name = "btnSendOtp";
            btnSendOtp.Size = new Size(150, 46);
            btnSendOtp.TabIndex = 1;
            btnSendOtp.Text = "Send OTP";
            btnSendOtp.UseVisualStyleBackColor = true;
            btnSendOtp.Click += btnSendOtp_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(101, 59);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(404, 39);
            txtEmail.TabIndex = 0;
            // 
            // FormForgotPassword
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 412);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormForgotPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CareerOrientation";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnSendOtp;
        private TextBox txtEmail;
    }
}