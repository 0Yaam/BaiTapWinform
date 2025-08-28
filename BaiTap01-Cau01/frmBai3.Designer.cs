namespace BaiTap01_Cau01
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
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdTongAB = new System.Windows.Forms.RadioButton();
            this.rdTong1N = new System.Windows.Forms.RadioButton();
            this.txta = new System.Windows.Forms.TextBox();
            this.txtn = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtb = new System.Windows.Forms.TextBox();
            this.sadhfjs = new System.Windows.Forms.Label();
            this.btnTinh = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtKetQua
            // 
            this.txtKetQua.Location = new System.Drawing.Point(65, 92);
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.ReadOnly = true;
            this.txtKetQua.Size = new System.Drawing.Size(133, 20);
            this.txtKetQua.TabIndex = 25;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 24;
            this.label1.Text = "Kết quả";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(13, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "a";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdTongAB);
            this.groupBox2.Controls.Add(this.rdTong1N);
            this.groupBox2.Location = new System.Drawing.Point(160, 14);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(122, 72);
            this.groupBox2.TabIndex = 18;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Phép toán";
            // 
            // rdTongAB
            // 
            this.rdTongAB.AutoSize = true;
            this.rdTongAB.Checked = true;
            this.rdTongAB.Location = new System.Drawing.Point(16, 19);
            this.rdTongAB.Name = "rdTongAB";
            this.rdTongAB.Size = new System.Drawing.Size(90, 17);
            this.rdTongAB.TabIndex = 1;
            this.rdTongAB.TabStop = true;
            this.rdTongAB.Text = "Tính tổng a,b";
            this.rdTongAB.UseVisualStyleBackColor = true;
            this.rdTongAB.CheckedChanged += new System.EventHandler(this.rdTongAB_CheckedChanged);
            // 
            // rdTong1N
            // 
            this.rdTong1N.AutoSize = true;
            this.rdTong1N.Location = new System.Drawing.Point(16, 49);
            this.rdTong1N.Name = "rdTong1N";
            this.rdTong1N.Size = new System.Drawing.Size(86, 17);
            this.rdTong1N.TabIndex = 0;
            this.rdTong1N.TabStop = true;
            this.rdTong1N.Text = "Tổng từ 1 - n";
            this.rdTong1N.UseVisualStyleBackColor = true;
            this.rdTong1N.CheckedChanged += new System.EventHandler(this.rdTong1N_CheckedChanged);
            // 
            // txta
            // 
            this.txta.Location = new System.Drawing.Point(42, 14);
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(100, 20);
            this.txta.TabIndex = 28;
            this.txta.TextChanged += new System.EventHandler(this.txta_TextChanged);
            // 
            // txtn
            // 
            this.txtn.Location = new System.Drawing.Point(42, 66);
            this.txtn.Name = "txtn";
            this.txtn.Size = new System.Drawing.Size(100, 20);
            this.txtn.TabIndex = 30;
            this.txtn.TextChanged += new System.EventHandler(this.txtn_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(13, 13);
            this.label5.TabIndex = 29;
            this.label5.Text = "n";
            // 
            // txtb
            // 
            this.txtb.Location = new System.Drawing.Point(42, 40);
            this.txtb.Name = "txtb";
            this.txtb.Size = new System.Drawing.Size(100, 20);
            this.txtb.TabIndex = 32;
            this.txtb.TextChanged += new System.EventHandler(this.txtb_TextChanged);
            // 
            // sadhfjs
            // 
            this.sadhfjs.AutoSize = true;
            this.sadhfjs.Location = new System.Drawing.Point(17, 43);
            this.sadhfjs.Name = "sadhfjs";
            this.sadhfjs.Size = new System.Drawing.Size(13, 13);
            this.sadhfjs.TabIndex = 31;
            this.sadhfjs.Text = "b";
            // 
            // btnTinh
            // 
            this.btnTinh.Location = new System.Drawing.Point(207, 90);
            this.btnTinh.Name = "btnTinh";
            this.btnTinh.Size = new System.Drawing.Size(75, 23);
            this.btnTinh.TabIndex = 33;
            this.btnTinh.Text = "Tính";
            this.btnTinh.UseVisualStyleBackColor = true;
            this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
            // 
            // frmBai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 171);
            this.Controls.Add(this.btnTinh);
            this.Controls.Add(this.txtb);
            this.Controls.Add(this.sadhfjs);
            this.Controls.Add(this.txtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Name = "frmBai3";
            this.Text = "frmBai3";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdTongAB;
        private System.Windows.Forms.RadioButton rdTong1N;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.TextBox txtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtb;
        private System.Windows.Forms.Label sadhfjs;
        private System.Windows.Forms.Button btnTinh;
    }
}