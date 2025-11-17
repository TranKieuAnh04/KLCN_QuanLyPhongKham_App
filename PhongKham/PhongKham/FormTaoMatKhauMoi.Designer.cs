namespace PhongKham
{
    partial class FormTaoMatKhauMoi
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
            this.btnTaoMatKhau = new Guna.UI2.WinForms.Guna2Button();
            this.txtMatKhauMoi = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLblQMK = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.txtXacNhan = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTaoMatKhau
            // 
            this.btnTaoMatKhau.BorderRadius = 10;
            this.btnTaoMatKhau.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTaoMatKhau.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTaoMatKhau.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTaoMatKhau.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTaoMatKhau.FillColor = System.Drawing.Color.RoyalBlue;
            this.btnTaoMatKhau.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoMatKhau.ForeColor = System.Drawing.Color.White;
            this.btnTaoMatKhau.Location = new System.Drawing.Point(250, 313);
            this.btnTaoMatKhau.Name = "btnTaoMatKhau";
            this.btnTaoMatKhau.Size = new System.Drawing.Size(155, 45);
            this.btnTaoMatKhau.TabIndex = 22;
            this.btnTaoMatKhau.Text = "Tạo mật khẩu";
            this.btnTaoMatKhau.Click += new System.EventHandler(this.btnTaoMatKhau_Click);
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.BorderColor = System.Drawing.Color.Blue;
            this.txtMatKhauMoi.BorderRadius = 10;
            this.txtMatKhauMoi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMatKhauMoi.DefaultText = "";
            this.txtMatKhauMoi.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMatKhauMoi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMatKhauMoi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMatKhauMoi.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMatKhauMoi.FillColor = System.Drawing.Color.Azure;
            this.txtMatKhauMoi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMatKhauMoi.ForeColor = System.Drawing.Color.Black;
            this.txtMatKhauMoi.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtMatKhauMoi.Location = new System.Drawing.Point(24, 183);
            this.txtMatKhauMoi.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.PlaceholderText = "";
            this.txtMatKhauMoi.SelectedText = "";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(381, 48);
            this.txtMatKhauMoi.TabIndex = 21;
            // 
            // guna2HtmlLblQMK
            // 
            this.guna2HtmlLblQMK.AutoSize = false;
            this.guna2HtmlLblQMK.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLblQMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLblQMK.ForeColor = System.Drawing.Color.RoyalBlue;
            this.guna2HtmlLblQMK.Location = new System.Drawing.Point(84, 121);
            this.guna2HtmlLblQMK.Name = "guna2HtmlLblQMK";
            this.guna2HtmlLblQMK.Size = new System.Drawing.Size(281, 52);
            this.guna2HtmlLblQMK.TabIndex = 20;
            this.guna2HtmlLblQMK.Text = "Quên mật khẩu";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::PhongKham.Properties.Resources.LoGo;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(-1, 1);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(439, 102);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 19;
            this.guna2PictureBox1.TabStop = false;
            // 
            // txtXacNhan
            // 
            this.txtXacNhan.BorderColor = System.Drawing.Color.Blue;
            this.txtXacNhan.BorderRadius = 10;
            this.txtXacNhan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtXacNhan.DefaultText = "";
            this.txtXacNhan.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtXacNhan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtXacNhan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtXacNhan.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtXacNhan.FillColor = System.Drawing.Color.Azure;
            this.txtXacNhan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtXacNhan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtXacNhan.ForeColor = System.Drawing.Color.Black;
            this.txtXacNhan.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtXacNhan.Location = new System.Drawing.Point(24, 245);
            this.txtXacNhan.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.txtXacNhan.Name = "txtXacNhan";
            this.txtXacNhan.PlaceholderText = "";
            this.txtXacNhan.SelectedText = "";
            this.txtXacNhan.Size = new System.Drawing.Size(381, 48);
            this.txtXacNhan.TabIndex = 23;
            // 
            // FormTaoMatKhauMoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(441, 370);
            this.Controls.Add(this.txtXacNhan);
            this.Controls.Add(this.btnTaoMatKhau);
            this.Controls.Add(this.txtMatKhauMoi);
            this.Controls.Add(this.guna2HtmlLblQMK);
            this.Controls.Add(this.guna2PictureBox1);
            this.Name = "FormTaoMatKhauMoi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ResetPasswordForm";
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnTaoMatKhau;
        private Guna.UI2.WinForms.Guna2TextBox txtMatKhauMoi;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLblQMK;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2TextBox txtXacNhan;
    }
}