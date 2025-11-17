using PhongKham.Models;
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
    public partial class FormNhanVienQuanLyCapPhatThuoc : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        public FormNhanVienQuanLyCapPhatThuoc(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
    }
}
