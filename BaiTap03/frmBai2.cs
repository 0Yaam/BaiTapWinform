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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void txtSoA_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text, out int soA))
            {
                txtN.Clear();
            }
        }

        private void rdGiaiThua_CheckedChanged(object sender, EventArgs e)
        {
            txtN.Clear();
        }

        private void rdTongN_CheckedChanged_1(object sender, EventArgs e)
        {
            txtN.Clear();

        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            PhepTinh pt = new PhepTinh();
            if (rdGiaiThua.Checked)
            {
                txtKetQua.Text = pt.GiaiThua(int.Parse(txtN.Text)).ToString();
            }    
            else if(rdTongN.Checked)
            {
                txtKetQua.Text = pt.Tong1n(int.Parse(txtN.Text)).ToString();
            }
        }
    }
}
