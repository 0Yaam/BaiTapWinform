using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Bai3 : Form
    {
        Dictionary<string, string> tuDien = new Dictionary<string, string>();

        public Bai3()
        {
            InitializeComponent();
            btnThem.Click += btnThem_Click;
            lbDSTu.SelectedIndexChanged += lbDSTu_SelectedIndexChanged;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tu = txtTuMoi.Text.Trim();
            string nghia = txtNghia.Text.Trim();

            if (string.IsNullOrEmpty(tu) || string.IsNullOrEmpty(nghia))
            {
                MessageBox.Show("Nhập từ và nghĩa!");
                return;
            }

            if (!tuDien.ContainsKey(tu))
            {
                tuDien[tu] = nghia;
                lbDSTu.Items.Add(tu);
                txtTuMoi.Clear();
                txtNghia.Clear();
            }
            else
            {
                MessageBox.Show("Từ này đã có trong từ điển!");
            }
        }

        private void lbDSTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbDSTu.SelectedItem == null) return;
            string tu = lbDSTu.SelectedItem.ToString();
            txtListNghia.Clear();
            txtListNghia.Text = tuDien[tu];
        }

    }
}
