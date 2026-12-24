namespace QLVanDongVien
{
    partial class FrmNoiDung
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.txtMon = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new System.Drawing.Point(100, 12);
            this.lblTieuDe.Size = new System.Drawing.Size(300, 30);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Nội dung thi đấu";
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            this.lblTen.Name = "lblTen";
            this.lblTen.Location = new System.Drawing.Point(20, 66);
            this.lblTen.Size = new System.Drawing.Size(95, 20);
            this.lblTen.TabIndex = 1;
            this.lblTen.Text = "Tên nội dung";
            this.txtTen.Name = "txtTen";
            this.txtTen.Location = new System.Drawing.Point(130, 63);
            this.txtTen.Size = new System.Drawing.Size(220, 20);
            this.txtTen.TabIndex = 2;
            this.txtTen.MaxLength = 100;
            this.lblMon.Name = "lblMon";
            this.lblMon.Location = new System.Drawing.Point(20, 106);
            this.lblMon.Size = new System.Drawing.Size(95, 20);
            this.lblMon.TabIndex = 3;
            this.lblMon.Text = "Môn thi";
            this.txtMon.Name = "txtMon";
            this.txtMon.Location = new System.Drawing.Point(130, 103);
            this.txtMon.Size = new System.Drawing.Size(220, 20);
            this.txtMon.TabIndex = 4;
            this.txtMon.MaxLength = 50;
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(140, 142);
            this.btnThem.Size = new System.Drawing.Size(90, 28);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.txtMon);
            this.Controls.Add(this.btnThem);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 190);
            this.Name = "FrmNoiDung";
            this.Text = "Thêm mới nội dung thi đấu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.TextBox txtMon;
        private System.Windows.Forms.Button btnThem;
    }
}
