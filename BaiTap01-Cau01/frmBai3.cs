using System;
using System.Windows.Forms;

namespace BaiTap01_Cau01
{
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void txtn_TextChanged(object sender, EventArgs e)
        {
            if (rdTongAB.Checked && !string.IsNullOrWhiteSpace(txtn.Text))
            {
                MessageBox.Show("Khác phép tính", "Thông báo");
                txtn.Clear();
            }
        }
        private void txta_TextChanged(object sender, EventArgs e)
        {
            if (rdTong1N.Checked && !string.IsNullOrWhiteSpace(txta.Text))
            {
                MessageBox.Show("Khác phép tính", "Thông báo");
                txta.Clear();
            }
        }
        private void txtb_TextChanged(object sender, EventArgs e)
        {
            if (rdTong1N.Checked && !string.IsNullOrWhiteSpace(txtb.Text))
            {
                MessageBox.Show("Khác phép tính", "Thông báo");
                txtb.Clear();
            }
        }
        private void btnTinh_Click(object sender, EventArgs e)
        {
            TinhToan tinhToan = new TinhToan();

            if (rdTongAB.Checked)
            {
                if (!int.TryParse(txta.Text, out int a) || !int.TryParse(txtb.Text, out int b))
                {
                    MessageBox.Show("Vui lòng nhập số ???", "Thông báo");
                    return;
                }
                int tong;
                tinhToan.CongHaiSo(a, b, out tong);
                txtKetQua.Text = tong.ToString();
            }
            else if (rdTong1N.Checked)
            {
                if (!int.TryParse(txtn.Text, out int n))
                {
                    MessageBox.Show("Vui lòng nhập số hợp lệ cho n", "Thông báo");
                    return;
                }

                txtKetQua.Text = tinhToan.TinhTongDaySo(n).ToString();
            }
        }
        private void rdTongAB_CheckedChanged(object sender, EventArgs e)
        {
            txtn.Clear();
        }
        private void rdTong1N_CheckedChanged(object sender, EventArgs e)
        {
            txta.Clear();
            txtb.Clear();
        }
    }
}
