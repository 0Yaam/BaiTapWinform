using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap02
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            ThietBi tb = new ThietBi();
            tb.MaThietBi = "1";
            tb.TenThietBi = "Su-32";
            tb.NuocSanXuat = "VietNam";
            tb.DonGia = 200000000000;
            tb.SoLuong = 10;
            txtThongTin.Text = tb.HienThi();
        }

        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            ThietBi tb = new ThietBi();
            txtTongTien.Text = tb.ThanhTien(double.Parse(txtDonGia.Text), (int)nudSoLuong.Value).ToString();
        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {
            switch(cbTenHang.SelectedIndex)
            {
                case 0:
                    txtDonGia.Text = "1000000";
                    break;
                case 1:
                    txtDonGia.Text = "2000000";
                    break;
                case 2:
                    txtDonGia.Text = "3000000";
                    break;
                case 3:
                    txtDonGia.Text = "4000000";
                    break;
                case 4:
                    txtDonGia.Text = "5000000";
                    break;
                default:
                    txtDonGia.Text = "0";
                    break;
            }
        }

        private void cbTenHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cbTenHang.Text)
            {
                case "Su-32":
                    txtDonGia.Text = "200000000000";
                    break;
                case "Gạo":
                    txtDonGia.Text = "20000";
                    break;
                case "Thép":
                    txtDonGia.Text = "50000000";
                    break;
                case "Hồ tiêu":
                    txtDonGia.Text = "80000";
                    break;
            }
        }
    }
}
