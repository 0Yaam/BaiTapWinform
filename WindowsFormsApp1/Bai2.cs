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
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
                lb2.Items.Add(lb1.SelectedItem);
        }
        private void btnGiam_Click(object sender, EventArgs e)
        {
            lb2.Items.Remove(lb2.SelectedItem);
        }

        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            int tongTien = 0;
            foreach (var item in lb2.Items)
            {
                if (item.ToString() == "Chuột")
                    tongTien += 100000;
                else if (item.ToString() == "Bàn phím")
                    tongTien += 150000;
                else if (item.ToString() == "Máy in")
                    tongTien += 2000000;
                else if (item.ToString() == "USB kingmax")
                    tongTien += 200000;
            }
            txtTongTien.Text = tongTien.ToString();
        }
    }
}
