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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void frmBai2_Load(object sender, EventArgs e)
        {

        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            TinhToan tt = new TinhToan();
            if(rdCong.Checked)
            {
                txtKetQua.Text = tt.Cong(float.Parse(txtSoA.Text), float.Parse(txtSoB.Text)).ToString();
            }    
            else if(rdTru.Checked)
            {
                txtKetQua.Text = tt.Tru(float.Parse(txtSoA.Text), float.Parse(txtSoB.Text)).ToString();
            }    
            else if(rdNhan.Checked)
            {
                txtKetQua.Text = tt.Nhan(float.Parse(txtSoA.Text), float.Parse(txtSoB.Text)).ToString();
            }    
            else if(rdChia.Checked)
            {
                txtKetQua.Text = tt.Chia(float.Parse(txtSoA.Text), float.Parse(txtSoB.Text)).ToString();
            }   
        }

        private void txtSoA_TextChanged(object sender, EventArgs e)
        {
            if(!float.TryParse(txtSoA.Text, out float soA))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtSoA.Clear();
                txtSoA.Focus();
            }
        }

        private void txtSoB_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtSoB.Text, out float soB))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtSoB.Clear();
                txtSoB.Focus();
            }
        }
    }
}
