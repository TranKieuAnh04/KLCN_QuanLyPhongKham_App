namespace PhongKham
{
    partial class FormQuenMatKhau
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
            this.btnGuiMa = new Guna.UI2.WinForms.Guna2Button();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLblQMK = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnNhapMa = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGuiMa
            // 
            this.btnGuiMa.BorderRadius = 10;
            this.btnGuiMa.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuiMa.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuiMa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuiMa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuiMa.FillColor = System.Drawing.Color.RoyalBlue;
            this.btnGuiMa.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuiMa.ForeColor = System.Drawing.Color.White;
            this.btnGuiMa.Location = new System.Drawing.Point(25, 275);
            this.btnGuiMa.Name = "btnGuiMa";
            this.btnGuiMa.Size = new System.Drawing.Size(155, 45);
            this.btnGuiMa.TabIndex = 12;
            this.btnGuiMa.Text = "Gửi mã";
            this.btnGuiMa.Click += new System.EventHandler(this.btnGuiMa_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.BorderColor = System.Drawing.Color.Blue;
            this.txtEmail.BorderRadius = 10;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmail.FillColor = System.Drawing.Color.Azure;
            this.txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.ForeColor = System.Drawing.Color.Black;
            this.txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtEmail.Location = new System.Drawing.Point(25, 183);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(381, 48);
            this.txtEmail.TabIndex = 9;
            // 
            // guna2HtmlLblQMK
            // 
            this.guna2HtmlLblQMK.AutoSize = false;
            this.guna2HtmlLblQMK.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLblQMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLblQMK.ForeColor = System.Drawing.Color.RoyalBlue;
            this.guna2HtmlLblQMK.Location = new System.Drawing.Point(85, 121);
            this.guna2HtmlLblQMK.Name = "guna2HtmlLblQMK";
            this.guna2HtmlLblQMK.Size = new System.Drawing.Size(281, 52);
            this.guna2HtmlLblQMK.TabIndex = 8;
            this.guna2HtmlLblQMK.Text = "Quên mật khẩu";
            this.guna2HtmlLblQMK.Click += new System.EventHandler(this.guna2HtmlLblDangNhap_Click);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::PhongKham.Properties.Resources.LoGo;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(0, 1);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(439, 102);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 7;
            this.guna2PictureBox1.TabStop = false;
            // 
            // btnNhapMa
            // 
            this.btnNhapMa.BorderRadius = 10;
            this.btnNhapMa.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNhapMa.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNhapMa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNhapMa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNhapMa.FillColor = System.Drawing.Color.RoyalBlue;
            this.btnNhapMa.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhapMa.ForeColor = System.Drawing.Color.White;
            this.btnNhapMa.Location = new System.Drawing.Point(251, 275);
            this.btnNhapMa.Name = "btnNhapMa";
            this.btnNhapMa.Size = new System.Drawing.Size(155, 45);
            this.btnNhapMa.TabIndex = 13;
            this.btnNhapMa.Text = "Nhập mã";
            this.btnNhapMa.Click += new System.EventHandler(this.btnNhapMa_Click);
            // 
            // FormQuenMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(440, 332);
            this.Controls.Add(this.btnNhapMa);
            this.Controls.Add(this.btnGuiMa);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.guna2HtmlLblQMK);
            this.Controls.Add(this.guna2PictureBox1);
            this.Name = "FormQuenMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QuenMatKhau";
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnGuiMa;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLblQMK;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnNhapMa;
    }
}