using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap03
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void txtThongTin_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            NhanVien nhanVien = new NhanVien();
            nhanVien.MaNV = "NV001";
            nhanVien.HoTen = "Nguyen Van A";
            nhanVien.NgaySinh = new DateTime(1990, 1, 1);
            nhanVien.HeSoLuong = 2.5f;
            nhanVien.HeSoPhuCap = 1.0f;
            txtThongTin.Text = nhanVien.HienThiThongTin();
        }

        private void btnTinhLương_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien();
            float heSoLuong = 0;
            float heSoPhuCap = 0;

            switch (cbTenNV.Text)
            {
                case "Nguyễn Văn A":
                    heSoLuong = 2.0f;
                    heSoPhuCap = 0.5f;
                    txtTongTien.Text = nv.TinhLuong(heSoLuong,heSoPhuCap).ToString();
                    break;

                case "Phùng Nguyễn Hoài Bo":
                    heSoLuong = 1.8f;
                    heSoPhuCap = 0.7f;
                    txtTongTien.Text = nv.TinhLuong(heSoLuong,heSoPhuCap).ToString();
                    break;

                case "Nguyễn Ngọc Trường Dân":
                    heSoLuong = 100000000000f;
                    heSoPhuCap = 3.7f;
                    txtTongTien.Text = nv.TinhLuong(heSoLuong,heSoPhuCap).ToString();
                    break;

                case "Phan Khánh Vương":
                    heSoLuong = 1.5f;
                    heSoPhuCap = 0.6f;
                    txtTongTien.Text = nv.TinhLuong(heSoLuong,heSoPhuCap).ToString();
                    break;

                case "vth":
                    heSoLuong = 2.1f;
                    heSoPhuCap = 0.3f;
                    txtTongTien.Text = nv.TinhLuong(heSoLuong,heSoPhuCap).ToString();
                    break;

                case "dain":
                    heSoLuong = 1.9f;
                    heSoPhuCap = 0.5f;
                    txtTongTien.Text = nv.TinhLuong(heSoLuong,heSoPhuCap).ToString();
                    break;

            }
        }

    }
}
