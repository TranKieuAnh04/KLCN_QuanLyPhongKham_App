using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
namespace PhongKham
{
    public partial class XemAnhDV : Form
    {
        public XemAnhDV(string imagePath)
        {
            InitializeComponent();
            guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            if (System.IO.File.Exists(imagePath))
                guna2PictureBox1.Image = Image.FromFile(imagePath);
            else
                guna2PictureBox1.Image = Image.FromFile(
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hinhanh", "no_image.png"));
        }

    }
}
