namespace BaiTap03
{
    partial class frmBai1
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
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTinhLương = new System.Windows.Forms.Button();
            this.cbTenNV = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtThongTin = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtTongTien
            // 
            this.txtTongTien.Location = new System.Drawing.Point(125, 65);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.ReadOnly = true;
            this.txtTongTien.Size = new System.Drawing.Size(165, 20);
            this.txtTongTien.TabIndex = 36;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 35;
            this.label2.Text = "Tổng tiền: ";
            // 
            // btnTinhLương
            // 
            this.btnTinhLương.Location = new System.Drawing.Point(400, 36);
            this.btnTinhLương.Name = "btnTinhLương";
            this.btnTinhLương.Size = new System.Drawing.Size(75, 23);
            this.btnTinhLương.TabIndex = 34;
            this.btnTinhLương.Text = "Tính lương";
            this.btnTinhLương.UseVisualStyleBackColor = true;
            this.btnTinhLương.Click += new System.EventHandler(this.btnTinhLương_Click);
            // 
            // cbTenNV
            // 
            this.cbTenNV.FormattingEnabled = true;
            this.cbTenNV.Items.AddRange(new object[] {
            "Nguyễn Văn A",
            "Phùng Nguyễn Hoài Bo",
            "Nguyễn Ngọc Trường Dân",
            "Phan Khánh Vương",
            "vth",
            "dain"});
            this.cbTenNV.Location = new System.Drawing.Point(125, 38);
            this.cbTenNV.Name = "cbTenNV";
            this.cbTenNV.Size = new System.Drawing.Size(252, 21);
            this.cbTenNV.TabIndex = 33;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 41);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 13);
            this.label5.TabIndex = 30;
            this.label5.Text = "Tên nhân viên";
            // 
            // txtThongTin
            // 
            this.txtThongTin.Location = new System.Drawing.Point(125, 12);
            this.txtThongTin.Name = "txtThongTin";
            this.txtThongTin.Size = new System.Drawing.Size(350, 20);
            this.txtThongTin.TabIndex = 29;
            this.txtThongTin.TextChanged += new System.EventHandler(this.txtThongTin_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 13);
            this.label1.TabIndex = 28;
            this.label1.Text = "Thông tin nhân viên";
            // 
            // frmBai1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(518, 117);
            this.Controls.Add(this.txtTongTien);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnTinhLương);
            this.Controls.Add(this.cbTenNV);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtThongTin);
            this.Controls.Add(this.label1);
            this.Name = "frmBai1";
            this.Text = "Bài 1";
            this.Load += new System.EventHandler(this.frmBai1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnTinhLương;
        private System.Windows.Forms.ComboBox cbTenNV;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtThongTin;
        private System.Windows.Forms.Label label1;
    }
}