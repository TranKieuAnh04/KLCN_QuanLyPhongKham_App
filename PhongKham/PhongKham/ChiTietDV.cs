using PhongKham.ApiServices;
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
    public partial class ChiTietDV : Form
    {
        public class DVCT_DaChon
        {
            public string MADV { get; set; }
            public string MACTDV { get; set; }
            public string TEN_CTDV { get; set; }
            public string TENPHONG { get; set; }
        }
        private string _maDV;
        private string _tenDV;
        public List<DVCT_DaChon> dsChon = new List<DVCT_DaChon>();
        public ChiTietDV(string maDV, string tenDV)
        {
            InitializeComponent();
            _maDV = maDV;
            _tenDV = tenDV;
            lbHeader.Text = $"Chi tiết dịch vụ: {_tenDV}";
        }

        private async void ChiTietDV_Load(object sender, EventArgs e)
        {
            var api = new ApiPhieuChiDinh();
            var ds = await api.GetChiTietDichVuTheoMaDVAsync(_maDV);

            dgvCT.Rows.Clear(); // Xóa dữ liệu cũ

            foreach (var item in ds)
            {
                dgvCT.Rows.Add(item.Ten_CTDV, false); // Cột 1: Tên chi tiết DV | Cột 2: Check
            }
        }

        private async void guna2BtnLuu_Click(object sender, EventArgs e)
        {
            dsChon.Clear();
            var api = new ApiPhieuChiDinh();

            foreach (DataGridViewRow row in dgvCT.Rows)
            {
                bool isChecked = Convert.ToBoolean(row.Cells["CK"].Value);
                if (isChecked)
                {
                    string tenCTDV = row.Cells["TEN_CTDV"].Value.ToString();

                    // Gọi API backend để lấy chi tiết
                    var chiTiet = await api.GetChiTietDVAsync(tenCTDV);
                    if (chiTiet != null)
                    {
                        dsChon.Add(chiTiet);
                    }
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
