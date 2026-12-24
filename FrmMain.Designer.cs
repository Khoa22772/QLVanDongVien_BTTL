namespace QLVanDongVien
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menu = new System.Windows.Forms.MenuStrip();
            this.dgvBXH = new System.Windows.Forms.DataGridView();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNoiDung = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVDV = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHuyChuong = new System.Windows.Forms.ToolStripMenuItem();
            this.SuspendLayout();
            this.menu.Name = "menu";
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Size = new System.Drawing.Size(700, 24);
            this.menu.TabIndex = 0;
            this.dgvBXH.Name = "dgvBXH";
            this.dgvBXH.Location = new System.Drawing.Point(12, 36);
            this.dgvBXH.Size = new System.Drawing.Size(676, 352);
            this.dgvBXH.TabIndex = 1;
            this.dgvBXH.ReadOnly = true;
            this.dgvBXH.AllowUserToAddRows = false;
            this.dgvBXH.AllowUserToDeleteRows = false;
            this.dgvBXH.MultiSelect = false;
            this.dgvBXH.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBXH.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBXH.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.mnuChucNang.Text = "Chức năng";
            this.mnuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuNoiDung, this.mnuVDV, this.mnuHuyChuong });
            this.mnuNoiDung.Text = "Thêm nội dung thi đấu";
            this.mnuNoiDung.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuNoiDung.Click += new System.EventHandler(this.mnuNoiDung_Click);
            this.mnuVDV.Text = "Quản lý vận động viên";
            this.mnuVDV.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.mnuVDV.Click += new System.EventHandler(this.mnuVDV_Click);
            this.mnuHuyChuong.Text = "Ghi nhận huy chương";
            this.mnuHuyChuong.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.mnuHuyChuong.Click += new System.EventHandler(this.mnuHuyChuong_Click);
            this.menu.Items.Add(this.mnuChucNang);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.dgvBXH);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 400);
            this.Name = "FrmMain";
            this.Text = "Bảng tổng sắp huy chương SEA Games 33";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MainMenuStrip = this.menu;
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.DataGridView dgvBXH;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
        private System.Windows.Forms.ToolStripMenuItem mnuNoiDung;
        private System.Windows.Forms.ToolStripMenuItem mnuVDV;
        private System.Windows.Forms.ToolStripMenuItem mnuHuyChuong;
    }
}
