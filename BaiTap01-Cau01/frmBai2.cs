using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap01_Cau01
{
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }
        private void cbTenHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbTenHang.Text)
            {
                case "Chuột": txtDonGia.Text = "100000"; break;
                case "Máy in": txtDonGia.Text = "2000000"; break;
                case "Bàn phím": txtDonGia.Text = "150000"; break;
            }
        }
        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            int giam = 5;
            int tongtien = (int.Parse(txtDonGia.Text) * (int)nudSoLuong.Value);
            if (rdChuyenKhoan.Checked)
            {
                tongtien = tongtien - (tongtien * giam / 100);
            }
            txtTongTien.Text = tongtien.ToString();
        }
    }
}
