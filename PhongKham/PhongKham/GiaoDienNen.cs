using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class GiaoDienNen : Form
    {
        public GiaoDienNen()
        {
            InitializeComponent();

        }

 

        private void GiaoDienNen_Load(object sender, EventArgs e)
        {
            DangNhap dangNhapForm = new DangNhap();
            dangNhapForm.Show();
        }
    }
}
