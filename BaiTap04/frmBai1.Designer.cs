namespace BaiTap04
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
            this.btnTinhLương = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtThongTin = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNamHetHan = new System.Windows.Forms.TextBox();
            this.dtpNgaySX = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnTinhLương
            // 
            this.btnTinhLương.Location = new System.Drawing.Point(240, 58);
            this.btnTinhLương.Name = "btnTinhLương";
            this.btnTinhLương.Size = new System.Drawing.Size(75, 23);
            this.btnTinhLương.TabIndex = 41;
            this.btnTinhLương.Text = "Thực thi";
            this.btnTinhLương.UseVisualStyleBackColor = true;
            this.btnTinhLương.Click += new System.EventHandler(this.btnTinhLương_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 39;
            this.label5.Text = "Năm hết hạn";
            // 
            // txtThongTin
            // 
            this.txtThongTin.Location = new System.Drawing.Point(95, 6);
            this.txtThongTin.Name = "txtThongTin";
            this.txtThongTin.Size = new System.Drawing.Size(350, 20);
            this.txtThongTin.TabIndex = 38;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 37;
            this.label1.Text = "Thông tin";
            // 
            // txtNamHetHan
            // 
            this.txtNamHetHan.Location = new System.Drawing.Point(95, 58);
            this.txtNamHetHan.Name = "txtNamHetHan";
            this.txtNamHetHan.Size = new System.Drawing.Size(101, 20);
            this.txtNamHetHan.TabIndex = 44;
            this.txtNamHetHan.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // dtpNgaySX
            // 
            this.dtpNgaySX.Location = new System.Drawing.Point(95, 32);
            this.dtpNgaySX.Name = "dtpNgaySX";
            this.dtpNgaySX.Size = new System.Drawing.Size(220, 20);
            this.dtpNgaySX.TabIndex = 45;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 46;
            this.label2.Text = "Ngày sản xuất";
            // 
            // frmBai1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 99);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpNgaySX);
            this.Controls.Add(this.txtNamHetHan);
            this.Controls.Add(this.btnTinhLương);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtThongTin);
            this.Controls.Add(this.label1);
            this.Name = "frmBai1";
            this.Text = "frmBai1";
            this.Load += new System.EventHandler(this.frmBai1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnTinhLương;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtThongTin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNamHetHan;
        private System.Windows.Forms.DateTimePicker dtpNgaySX;
        private System.Windows.Forms.Label label2;
    }
}