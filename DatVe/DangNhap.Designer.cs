namespace DatVe
{
    partial class DangNhap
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
            lbl_TieuDe = new Label();
            lbl_TaiKhoan = new Label();
            lbl_MatKhau = new Label();
            txt_TenDangNhap = new TextBox();
            txt_MatKhau = new TextBox();
            chk_HienMatKhau = new CheckBox();
            btn_DangNhap = new Button();
            btn_Thoat = new Button();
            SuspendLayout();
            // 
            // lbl_TieuDe
            // 
            lbl_TieuDe.AutoSize = true;
            lbl_TieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbl_TieuDe.Location = new Point(105, 25);
            lbl_TieuDe.Name = "lbl_TieuDe";
            lbl_TieuDe.Size = new Size(215, 32);
            lbl_TieuDe.TabIndex = 0;
            lbl_TieuDe.Text = "ĐĂNG NHẬP HỆ THỐNG";
            // 
            // lbl_TaiKhoan
            // 
            lbl_TaiKhoan.AutoSize = true;
            lbl_TaiKhoan.Location = new Point(45, 82);
            lbl_TaiKhoan.Name = "lbl_TaiKhoan";
            lbl_TaiKhoan.Size = new Size(98, 20);
            lbl_TaiKhoan.TabIndex = 1;
            lbl_TaiKhoan.Text = "Tên đăng nhập:";
            // 
            // lbl_MatKhau
            // 
            lbl_MatKhau.AutoSize = true;
            lbl_MatKhau.Location = new Point(45, 130);
            lbl_MatKhau.Name = "lbl_MatKhau";
            lbl_MatKhau.Size = new Size(69, 20);
            lbl_MatKhau.TabIndex = 2;
            lbl_MatKhau.Text = "Mật khẩu:";
            // 
            // txt_TenDangNhap
            // 
            txt_TenDangNhap.Location = new Point(160, 79);
            txt_TenDangNhap.MaxLength = 50;
            txt_TenDangNhap.Name = "txt_TenDangNhap";
            txt_TenDangNhap.Size = new Size(210, 27);
            txt_TenDangNhap.TabIndex = 3;
            // 
            // txt_MatKhau
            // 
            txt_MatKhau.Location = new Point(160, 127);
            txt_MatKhau.MaxLength = 10;
            txt_MatKhau.Name = "txt_MatKhau";
            txt_MatKhau.Size = new Size(210, 27);
            txt_MatKhau.TabIndex = 4;
            txt_MatKhau.UseSystemPasswordChar = true;
            // 
            // chk_HienMatKhau
            // 
            chk_HienMatKhau.AutoSize = true;
            chk_HienMatKhau.Location = new Point(160, 165);
            chk_HienMatKhau.Name = "chk_HienMatKhau";
            chk_HienMatKhau.Size = new Size(125, 24);
            chk_HienMatKhau.TabIndex = 5;
            chk_HienMatKhau.Text = "Hiện mật khẩu";
            chk_HienMatKhau.UseVisualStyleBackColor = true;
            chk_HienMatKhau.CheckedChanged += chk_HienMatKhau_CheckedChanged;
            // 
            // btn_DangNhap
            // 
            btn_DangNhap.Location = new Point(105, 210);
            btn_DangNhap.Name = "btn_DangNhap";
            btn_DangNhap.Size = new Size(110, 35);
            btn_DangNhap.TabIndex = 6;
            btn_DangNhap.Text = "Đăng nhập";
            btn_DangNhap.UseVisualStyleBackColor = true;
            btn_DangNhap.Click += btn_DangNhap_Click;
            // 
            // btn_Thoat
            // 
            btn_Thoat.Location = new Point(235, 210);
            btn_Thoat.Name = "btn_Thoat";
            btn_Thoat.Size = new Size(110, 35);
            btn_Thoat.TabIndex = 7;
            btn_Thoat.Text = "Thoát";
            btn_Thoat.UseVisualStyleBackColor = true;
            btn_Thoat.Click += btn_Thoat_Click;
            // 
            // DangNhap
            // 
            AcceptButton = btn_DangNhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 275);
            Controls.Add(btn_Thoat);
            Controls.Add(btn_DangNhap);
            Controls.Add(chk_HienMatKhau);
            Controls.Add(txt_MatKhau);
            Controls.Add(txt_TenDangNhap);
            Controls.Add(lbl_MatKhau);
            Controls.Add(lbl_TaiKhoan);
            Controls.Add(lbl_TieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý đặt vé rạp chiếu phim";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_TieuDe;
        private Label lbl_TaiKhoan;
        private Label lbl_MatKhau;
        private TextBox txt_TenDangNhap;
        private TextBox txt_MatKhau;
        private CheckBox chk_HienMatKhau;
        private Button btn_DangNhap;
        private Button btn_Thoat;
    }
}