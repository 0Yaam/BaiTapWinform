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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void frmBai3_Load(object sender, EventArgs e)
        {

        }

        private void rdChaoHoi_CheckedChanged(object sender, EventArgs e)
        {
            if(rdChaoHoi.Checked)
            {
                txtA.Clear();
                txtB.Clear();
                txtKetQua.Clear();
            }
            else if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên");
                txtHoTen.Clear();
                txtHoTen.Focus();
                return;
            }
        }

        private void rdUSCLN_CheckedChanged(object sender, EventArgs e)
        {
            if (rdUSCLN.Checked)
            {
                txtHoTen.Clear();
                txtKetQua.Clear();
            }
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
            if (!int.TryParse(txtB.Text, out int soA))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ");
                txtB.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PhepTinh pt = new PhepTinh();
            if(rdChaoHoi.Checked)
            {
                txtKetQua.Text = pt.ChaoHoi(txtHoTen.Text,cbGioiTinh.Text);
            }    
            else if(rdUSCLN.Checked)
            {
                int soA = int.Parse(txtA.Text);
                int soB = int.Parse(txtB.Text);    
                txtKetQua.Text = pt.USCLN(soA,soB).ToString();
            }
        }
    }
}
