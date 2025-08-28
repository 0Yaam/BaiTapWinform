using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap01_Cau01
{
    public partial class frmChinh : Form
    {
        public frmChinh()
        {
            InitializeComponent();
        }

        private void tsbBai1_Click(object sender, EventArgs e)
        {
            frmBai1 frmbai1 = new frmBai1();
            frmbai1.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            frmBai2 frmbai2 = new frmBai2();
            frmbai2.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            frmBai3 frmbai3 = new frmBai3();
            frmbai3.Show();
        }
    }
}
