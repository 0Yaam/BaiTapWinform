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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void txtLyThuyet_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtLyThuyet.Text, out int soN))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtLyThuyet.Clear();
            }
        }

        private void txtThucHanh_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtThucHanh.Text, out int soN))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtThucHanh.Clear();
            }
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            double lyThuyet = double.Parse(txtLyThuyet.Text);
            double thucHanh = double.Parse(txtThucHanh.Text);

            string xepLoai = "";

            if (lyThuyet < 5 || thucHanh < 5)
            {
                xepLoai = "Yếu";
            }
            else
            {
                double dtb = (lyThuyet + thucHanh) / 2;

                if (dtb < 7)
                    xepLoai = "Trung bình";
                else if (dtb < 8)
                    xepLoai = "Khá";
                else if (dtb < 9)
                    xepLoai = "Giỏi";
                else
                    xepLoai = "Xuất sắc";
            }
            txtKetQua.Text = xepLoai;
        }
    }
}
