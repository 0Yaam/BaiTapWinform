using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Bai4 : Form
    {
        Random rnd = new Random();

        public Bai4()
        {
            InitializeComponent();
        }

        private void btnRD_Click(object sender, EventArgs e)
        {
            lblDS.Items.Clear();
            for (int i = 0; i < 10; i++)
                lblDS.Items.Add(rnd.Next(1, 11)); 
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            int n;
            if (int.TryParse(txtTim.Text, out n) && lblDS.Items.Contains(n))
            {
                txtKetQua.Text = "Tìm thấy";
                lblDS.SelectedIndex = lblDS.Items.IndexOf(n);
            }
            else
                txtKetQua.Text = "Không tìm thấy";
        }
    }
}


