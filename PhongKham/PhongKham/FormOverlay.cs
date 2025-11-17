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
    public partial class FormOverlay : Form
    {
        public FormOverlay(Form parent)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 0.5; // Độ mờ (0 = trong suốt, 1 = đậm)
            this.BackColor = Color.Black;
            this.ShowInTaskbar = false;
            this.Location = parent.Location;
            this.Size = parent.Size;
            this.Owner = parent;
        }
    }
}
