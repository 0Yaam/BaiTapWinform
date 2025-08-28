using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap04
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            SanPham sp = new SanPham();
            sp.MaSanPham = "SP001";
            sp.TenSanPham = "Sữa tươi";
            sp.LoaiSanPham = "Thực phẩm";
            sp.NgaySanXuat = new DateTime(2025, 8, 28);
            txtThongTin.Text = sp.HienThiThongTin();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTinhLương_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham();
            sp.NgaySanXuat = dtpNgaySX.Value;
            txtNamHetHan.Text = sp.NamHetHan().ToString();
        }

    }
}
