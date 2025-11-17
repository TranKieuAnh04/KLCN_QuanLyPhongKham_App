using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham.Interfaces
{
    public interface IFormCha
    {
        void OpenChildForm(Form childForm);
        Label LabelTieuDe { get; }   // ✅ đổi tên để không trùng
        Label labelTenNV { get; }
    }
}

