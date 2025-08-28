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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnBai1_Click(object sender, EventArgs e)
        {
            frmBai1 f1 = new frmBai1();
            f1.Show();
        }

        private void btnBai2_Click(object sender, EventArgs e)
        {
            frmBai2 f2 = new frmBai2();
            f2.Show();
        }

        private void btnBai3_Click(object sender, EventArgs e)
        {
            frmBai3 f3 = new frmBai3();
            f3.Show();
        }
    }
}
