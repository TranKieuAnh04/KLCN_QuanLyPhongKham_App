namespace PhongKham
{
    partial class FormNhapMaXacNhan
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
            this.btnXacNhan = new Guna.UI2.WinForms.Guna2Button();
            this.txtMaXacNhan = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLblQMK = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BorderRadius = 10;
            this.btnXacNhan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXacNhan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXacNhan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXacNhan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXacNhan.FillColor = System.Drawing.Color.RoyalBlue;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(251, 272);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(155, 45);
            this.btnXacNhan.TabIndex = 18;
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // txtMaXacNhan
            // 
            this.txtMaXacNhan.BorderColor = System.Drawing.Color.Blue;
            this.txtMaXacNhan.BorderRadius = 10;
            this.txtMaXacNhan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMaXacNhan.DefaultText = "";
            this.txtMaXacNhan.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMaXacNhan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMaXacNhan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMaXacNhan.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMaXacNhan.FillColor = System.Drawing.Color.Azure;
            this.txtMaXacNhan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMaXacNhan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaXacNhan.ForeColor = System.Drawing.Color.Black;
            this.txtMaXacNhan.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtMaXacNhan.Location = new System.Drawing.Point(25, 180);
            this.txtMaXacNhan.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.txtMaXacNhan.Name = "txtMaXacNhan";
            this.txtMaXacNhan.PlaceholderText = "";
            this.txtMaXacNhan.SelectedText = "";
            this.txtMaXacNhan.Size = new System.Drawing.Size(381, 48);
            this.txtMaXacNhan.TabIndex = 16;
            // 
            // guna2HtmlLblQMK
            // 
            this.guna2HtmlLblQMK.AutoSize = false;
            this.guna2HtmlLblQMK.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLblQMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLblQMK.ForeColor = System.Drawing.Color.RoyalBlue;
            this.guna2HtmlLblQMK.Location = new System.Drawing.Point(85, 118);
            this.guna2HtmlLblQMK.Name = "guna2HtmlLblQMK";
            this.guna2HtmlLblQMK.Size = new System.Drawing.Size(281, 52);
            this.guna2HtmlLblQMK.TabIndex = 15;
            this.guna2HtmlLblQMK.Text = "Quên mật khẩu";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::PhongKham.Properties.Resources.LoGo;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(0, -2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(439, 102);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 14;
            this.guna2PictureBox1.TabStop = false;
            // 
            // FormNhapMaXacNhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(441, 323);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.txtMaXacNhan);
            this.Controls.Add(this.guna2HtmlLblQMK);
            this.Controls.Add(this.guna2PictureBox1);
            this.Name = "FormNhapMaXacNhan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VerifyCodeForm";
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnXacNhan;
        private Guna.UI2.WinForms.Guna2TextBox txtMaXacNhan;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLblQMK;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}