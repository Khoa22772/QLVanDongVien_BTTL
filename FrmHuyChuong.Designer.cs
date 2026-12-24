namespace QLVanDongVien
{
    partial class FrmHuyChuong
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
            this.lblVDV = new System.Windows.Forms.Label();
            this.cboVDV = new System.Windows.Forms.ComboBox();
            this.lblQT = new System.Windows.Forms.Label();
            this.txtQuocTich = new System.Windows.Forms.TextBox();
            this.lblND = new System.Windows.Forms.Label();
            this.cboND = new System.Windows.Forms.ComboBox();
            this.lblMT = new System.Windows.Forms.Label();
            this.txtMonThi = new System.Windows.Forms.TextBox();
            this.lblHC = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            this.lblTieuDe.Location = new System.Drawing.Point(200, 15);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(278, 29);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thành tích Huy Chương";
            // 
            // lblVDV
            // 
            this.lblVDV.Location = new System.Drawing.Point(27, 81);
            this.lblVDV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVDV.Name = "lblVDV";
            this.lblVDV.Size = new System.Drawing.Size(127, 25);
            this.lblVDV.TabIndex = 1;
            this.lblVDV.Text = "Vận động viên";
            // 
            // cboVDV
            // 
            this.cboVDV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVDV.Location = new System.Drawing.Point(167, 78);
            this.cboVDV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboVDV.Name = "cboVDV";
            this.cboVDV.Size = new System.Drawing.Size(265, 24);
            this.cboVDV.TabIndex = 2;
            this.cboVDV.SelectedIndexChanged += new System.EventHandler(this.cboVDV_Changed);
            // 
            // lblQT
            // 
            this.lblQT.Location = new System.Drawing.Point(460, 81);
            this.lblQT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQT.Name = "lblQT";
            this.lblQT.Size = new System.Drawing.Size(100, 25);
            this.lblQT.TabIndex = 3;
            this.lblQT.Text = "Quốc tịch:";
            // 
            // txtQuocTich
            // 
            this.txtQuocTich.Location = new System.Drawing.Point(567, 78);
            this.txtQuocTich.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtQuocTich.Name = "txtQuocTich";
            this.txtQuocTich.ReadOnly = true;
            this.txtQuocTich.Size = new System.Drawing.Size(292, 22);
            this.txtQuocTich.TabIndex = 4;
            // 
            // lblND
            // 
            this.lblND.Location = new System.Drawing.Point(27, 130);
            this.lblND.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblND.Name = "lblND";
            this.lblND.Size = new System.Drawing.Size(127, 25);
            this.lblND.TabIndex = 5;
            this.lblND.Text = "Nội dung thi đấu";
            // 
            // cboND
            // 
            this.cboND.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboND.Location = new System.Drawing.Point(167, 127);
            this.cboND.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboND.Name = "cboND";
            this.cboND.Size = new System.Drawing.Size(265, 24);
            this.cboND.TabIndex = 6;
            this.cboND.SelectedIndexChanged += new System.EventHandler(this.cboND_Changed);
            // 
            // lblMT
            // 
            this.lblMT.Location = new System.Drawing.Point(460, 130);
            this.lblMT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMT.Name = "lblMT";
            this.lblMT.Size = new System.Drawing.Size(100, 25);
            this.lblMT.TabIndex = 7;
            this.lblMT.Text = "Môn thi:";
            // 
            // txtMonThi
            // 
            this.txtMonThi.Location = new System.Drawing.Point(567, 127);
            this.txtMonThi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMonThi.Name = "txtMonThi";
            this.txtMonThi.ReadOnly = true;
            this.txtMonThi.Size = new System.Drawing.Size(292, 22);
            this.txtMonThi.TabIndex = 8;
            // 
            // lblHC
            // 
            this.lblHC.Location = new System.Drawing.Point(27, 180);
            this.lblHC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHC.Name = "lblHC";
            this.lblHC.Size = new System.Drawing.Size(127, 25);
            this.lblHC.TabIndex = 9;
            this.lblHC.Text = "Huy chương";
            // 
            // cboLoai
            // 
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Location = new System.Drawing.Point(167, 176);
            this.cboLoai.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(265, 24);
            this.cboLoai.TabIndex = 10;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(287, 228);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(120, 34);
            this.btnThem.TabIndex = 11;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // FrmHuyChuong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(887, 283);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblVDV);
            this.Controls.Add(this.cboVDV);
            this.Controls.Add(this.lblQT);
            this.Controls.Add(this.txtQuocTich);
            this.Controls.Add(this.lblND);
            this.Controls.Add(this.cboND);
            this.Controls.Add(this.lblMT);
            this.Controls.Add(this.txtMonThi);
            this.Controls.Add(this.lblHC);
            this.Controls.Add(this.cboLoai);
            this.Controls.Add(this.btnThem);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmHuyChuong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ghi nhận huy chương";
            this.Load += new System.EventHandler(this.FrmHuyChuong_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblVDV;
        private System.Windows.Forms.ComboBox cboVDV;
        private System.Windows.Forms.Label lblQT;
        private System.Windows.Forms.TextBox txtQuocTich;
        private System.Windows.Forms.Label lblND;
        private System.Windows.Forms.ComboBox cboND;
        private System.Windows.Forms.Label lblMT;
        private System.Windows.Forms.TextBox txtMonThi;
        private System.Windows.Forms.Label lblHC;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Button btnThem;
    }
}