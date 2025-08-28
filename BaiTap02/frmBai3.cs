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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            TinhToan tt = new TinhToan();
            if(rdGiaiThua.Checked)
            {
                txtA.Clear();
                txtB.Clear();
                txtKetQua.Text = tt.TinhGiaiThua(int.Parse(txtN.Text)).ToString();
            }    
            else if(rdNoiChuoi.Checked)
            {
                txtN.Clear();
                tt.NoiChuoi(txtA.Text, txtB.Text, out string result);
                txtKetQua.Text = result;
            }
        }

        private void txtN_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text, out int n))
            {
                MessageBox.Show("Vui lòng nhập số ???");
                txtN.Clear();
                txtN.Focus();
            }
        }
    }
}
