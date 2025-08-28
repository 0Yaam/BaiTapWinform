namespace BaiTap03
{
    partial class frmBai3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdTachHoTen = new System.Windows.Forms.RadioButton();
            this.rdCheckThuTu = new System.Windows.Forms.RadioButton();
            this.btnTinh = new System.Windows.Forms.Button();
            this.txtA = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(87, 12);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(78, 20);
            this.txtHoTen.TabIndex = 41;
            // 
            // txtKetQua
            // 
            this.txtKetQua.Location = new System.Drawing.Point(87, 164);
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.ReadOnly = true;
            this.txtKetQua.Size = new System.Drawing.Size(78, 20);
            this.txtKetQua.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 167);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 39;
            this.label1.Text = "Kết quả";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 38;
            this.label2.Text = "Nhập họ tên";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdTachHoTen);
            this.groupBox2.Controls.Add(this.rdCheckThuTu);
            this.groupBox2.Controls.Add(this.btnTinh);
            this.groupBox2.Location = new System.Drawing.Point(183, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(113, 140);
            this.groupBox2.TabIndex = 37;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chọn phép toán";
            // 
            // rdTachHoTen
            // 
            this.rdTachHoTen.AutoSize = true;
            this.rdTachHoTen.Checked = true;
            this.rdTachHoTen.Location = new System.Drawing.Point(16, 19);
            this.rdTachHoTen.Name = "rdTachHoTen";
            this.rdTachHoTen.Size = new System.Drawing.Size(83, 17);
            this.rdTachHoTen.TabIndex = 1;
            this.rdTachHoTen.TabStop = true;
            this.rdTachHoTen.Text = "Tách họ tên";
            this.rdTachHoTen.UseVisualStyleBackColor = true;
            this.rdTachHoTen.CheckedChanged += new System.EventHandler(this.rdTachHoTen_CheckedChanged);
            // 
            // rdCheckThuTu
            // 
            this.rdCheckThuTu.AutoSize = true;
            this.rdCheckThuTu.Location = new System.Drawing.Point(16, 55);
            this.rdCheckThuTu.Name = "rdCheckThuTu";
            this.rdCheckThuTu.Size = new System.Drawing.Size(86, 17);
            this.rdCheckThuTu.TabIndex = 0;
            this.rdCheckThuTu.Text = "Check thứ tự";
            this.rdCheckThuTu.UseVisualStyleBackColor = true;
            this.rdCheckThuTu.CheckedChanged += new System.EventHandler(this.rdCheckThuTu_CheckedChanged);
            // 
            // btnTinh
            // 
            this.btnTinh.Location = new System.Drawing.Point(16, 97);
            this.btnTinh.Name = "btnTinh";
            this.btnTinh.Size = new System.Drawing.Size(75, 23);
            this.btnTinh.TabIndex = 23;
            this.btnTinh.Text = "Tính";
            this.btnTinh.UseVisualStyleBackColor = true;
            this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(87, 106);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(78, 20);
            this.txtA.TabIndex = 43;
            this.txtA.TextChanged += new System.EventHandler(this.txtA_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 42;
            this.label3.Text = "Nhập a";
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(87, 132);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(78, 20);
            this.txtB.TabIndex = 45;
            this.txtB.TextChanged += new System.EventHandler(this.txtB_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 44;
            this.label4.Text = "Nhập b";
            // 
            // txtHo
            // 
            this.txtHo.Location = new System.Drawing.Point(87, 38);
            this.txtHo.Name = "txtHo";
            this.txtHo.ReadOnly = true;
            this.txtHo.Size = new System.Drawing.Size(78, 20);
            this.txtHo.TabIndex = 47;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(58, 41);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(21, 13);
            this.label5.TabIndex = 46;
            this.label5.Text = "Họ";
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(87, 64);
            this.txtTen.Name = "txtTen";
            this.txtTen.ReadOnly = true;
            this.txtTen.Size = new System.Drawing.Size(78, 20);
            this.txtTen.TabIndex = 49;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(53, 67);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(26, 13);
            this.label6.TabIndex = 48;
            this.label6.Text = "Tên";
            // 
            // frmBai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 211);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtHo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Name = "frmBai3";
            this.Text = "frmBai3";
//            this.Load += new System.EventHandler(this.frmBai3_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdTachHoTen;
        private System.Windows.Forms.RadioButton rdCheckThuTu;
        private System.Windows.Forms.Button btnTinh;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label label6;
    }
}