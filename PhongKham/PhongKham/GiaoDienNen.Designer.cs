namespace PhongKham
{
    partial class GiaoDienNen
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
            this.guna2PBAnhNen = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PBAnhNen)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2PBAnhNen
            // 
            this.guna2PBAnhNen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2PBAnhNen.ErrorImage = null;
            this.guna2PBAnhNen.Image = global::PhongKham.Properties.Resources.da09fde1_7177_4406_8855_06549f97ffd1;
            this.guna2PBAnhNen.ImageRotate = 0F;
            this.guna2PBAnhNen.InitialImage = null;
            this.guna2PBAnhNen.Location = new System.Drawing.Point(0, 0);
            this.guna2PBAnhNen.Name = "guna2PBAnhNen";
            this.guna2PBAnhNen.Size = new System.Drawing.Size(1122, 546);
            this.guna2PBAnhNen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PBAnhNen.TabIndex = 0;
            this.guna2PBAnhNen.TabStop = false;
            // 
            // GiaoDienNen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1122, 546);
            this.Controls.Add(this.guna2PBAnhNen);
            this.Name = "GiaoDienNen";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.GiaoDienNen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PBAnhNen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox guna2PBAnhNen;
    }
}

