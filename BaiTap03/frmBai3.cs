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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

     

        private void txtA_TextChanged(object sender, EventArgs e)
        {
            if(!int.TryParse(txtA.Text, out int soA))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtA.Clear();
            }
        }

        private void txtB_TextChanged(object sender, EventArgs e)
        {
            if(!int.TryParse(txtB.Text, out int soB))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtB.Clear();
            }
        }

        private void rdTachHoTen_CheckedChanged(object sender, EventArgs e)
        {
            if(rdTachHoTen.Checked)
            {
                txtA.Clear();
                txtB.Clear();
                txtKetQua.Clear();
            }
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            LopMoi lm = new LopMoi();
            if (rdTachHoTen.Checked)
            {
                if (rdTachHoTen.Checked)
                {
                    if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                    {
                        MessageBox.Show("Vui lòng nhập họ tên");
                        txtHoTen.Clear();
                        txtHoTen.Focus();
                        return;
                    }

                    string ho, ten;
                    lm.TachChuoi(txtHoTen.Text, out ho, out ten);

                    txtHo.Text = ho;
                    txtTen.Text = ten;
                }
            }    
            else if(rdCheckThuTu.Checked)
            {
                int a = int.Parse(txtA.Text);
                int b = int.Parse(txtB.Text);
                txtKetQua.Text = lm.ThuTu(a,b).ToString();
            }
        }


        private void rdCheckThuTu_CheckedChanged(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtHo.Clear();
            txtTen.Clear();
        }
    }
}
