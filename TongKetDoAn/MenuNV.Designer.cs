namespace DatVe
{
    partial class MenuNV
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btn_DatVe = new Button();
            btn_HoaDon = new Button();
            btn_DangXuat = new Button();
            btnBaoCao = new Button();
            SuspendLayout();
            // 
            // btn_DatVe
            // 
            btn_DatVe.Location = new Point(66, 62);
            btn_DatVe.Name = "btn_DatVe";
            btn_DatVe.Size = new Size(150, 40);
            btn_DatVe.TabIndex = 0;
            btn_DatVe.Text = "Đặt vé";
            btn_DatVe.UseVisualStyleBackColor = true;
            btn_DatVe.Click += btn_DatVe_Click;
            // 
            // btn_HoaDon
            // 
            btn_HoaDon.Location = new Point(264, 62);
            btn_HoaDon.Name = "btn_HoaDon";
            btn_HoaDon.Size = new Size(150, 40);
            btn_HoaDon.TabIndex = 1;
            btn_HoaDon.Text = "Hóa đơn";
            btn_HoaDon.UseVisualStyleBackColor = true;
            btn_HoaDon.Click += btn_HoaDon_Click;
            // 
            // btn_DangXuat
            // 
            btn_DangXuat.Location = new Point(66, 139);
            btn_DangXuat.Name = "btn_DangXuat";
            btn_DangXuat.Size = new Size(150, 40);
            btn_DangXuat.TabIndex = 3;
            btn_DangXuat.Text = "Đăng xuất";
            btn_DangXuat.UseVisualStyleBackColor = true;
            btn_DangXuat.Click += btn_DangXuat_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.Location = new Point(264, 139);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Size = new Size(150, 40);
            btnBaoCao.TabIndex = 4;
            btnBaoCao.Text = "Báo Cáo";
            btnBaoCao.UseVisualStyleBackColor = true;
            btnBaoCao.Click += btnBaoCao_Click;
            // 
            // MenuNV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(494, 303);
            Controls.Add(btnBaoCao);
            Controls.Add(btn_DangXuat);
            Controls.Add(btn_HoaDon);
            Controls.Add(btn_DatVe);
            Name = "MenuNV";
            Text = "Menu Nhân Viên Bán Vé";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_DatVe;
        private Button btn_HoaDon;
        private Button btn_DangXuat;
        private Button btnBaoCao;
    }
}