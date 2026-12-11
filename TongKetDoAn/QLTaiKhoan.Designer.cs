namespace DatVe
{
    partial class QLTaiKhoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QLTaiKhoan));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txt_MaTK = new TextBox();
            txt_MatKhau = new TextBox();
            txt_Ten = new TextBox();
            cb_VaiTro = new ComboBox();
            txt_TimKiem = new TextBox();
            btn_TimKiem = new Button();
            btn_Them = new Button();
            btn_Sua = new Button();
            btn_Xoa = new Button();
            btn_DatLai = new Button();
            dgv_QLTaiKhoan = new DataGridView();
            label6 = new Label();
            printPreviewDialog1 = new PrintPreviewDialog();
            txt_TenDN = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgv_QLTaiKhoan).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(391, 12);
            label1.Name = "label1";
            label1.Size = new Size(258, 32);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ TÀI KHOẢN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(71, 93);
            label2.Name = "label2";
            label2.Size = new Size(106, 20);
            label2.TabIndex = 1;
            label2.Text = "Mã Tài Khoản:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(71, 191);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 2;
            label3.Text = "Mật Khẩu:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.Location = new Point(480, 93);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 3;
            label4.Text = "Tên:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label5.Location = new Point(480, 148);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 4;
            label5.Text = "Vai trò:";
            // 
            // txt_MaTK
            // 
            txt_MaTK.Location = new Point(192, 90);
            txt_MaTK.Margin = new Padding(3, 4, 3, 4);
            txt_MaTK.Name = "txt_MaTK";
            txt_MaTK.ReadOnly = true;
            txt_MaTK.Size = new Size(198, 27);
            txt_MaTK.TabIndex = 5;
            // 
            // txt_MatKhau
            // 
            txt_MatKhau.Location = new Point(192, 188);
            txt_MatKhau.Margin = new Padding(3, 4, 3, 4);
            txt_MatKhau.Name = "txt_MatKhau";
            txt_MatKhau.Size = new Size(198, 27);
            txt_MatKhau.TabIndex = 6;
            // 
            // txt_Ten
            // 
            txt_Ten.Location = new Point(556, 90);
            txt_Ten.Margin = new Padding(3, 4, 3, 4);
            txt_Ten.Name = "txt_Ten";
            txt_Ten.Size = new Size(198, 27);
            txt_Ten.TabIndex = 7;
            // 
            // cb_VaiTro
            // 
            cb_VaiTro.FormattingEnabled = true;
            cb_VaiTro.Location = new Point(556, 145);
            cb_VaiTro.Margin = new Padding(3, 4, 3, 4);
            cb_VaiTro.Name = "cb_VaiTro";
            cb_VaiTro.Size = new Size(198, 28);
            cb_VaiTro.TabIndex = 8;
            // 
            // txt_TimKiem
            // 
            txt_TimKiem.Location = new Point(732, 44);
            txt_TimKiem.Margin = new Padding(3, 4, 3, 4);
            txt_TimKiem.Name = "txt_TimKiem";
            txt_TimKiem.Size = new Size(227, 27);
            txt_TimKiem.TabIndex = 9;
            // 
            // btn_TimKiem
            // 
            btn_TimKiem.Location = new Point(980, 40);
            btn_TimKiem.Margin = new Padding(3, 4, 3, 4);
            btn_TimKiem.Name = "btn_TimKiem";
            btn_TimKiem.Size = new Size(65, 31);
            btn_TimKiem.TabIndex = 10;
            btn_TimKiem.Text = "Tìm";
            btn_TimKiem.UseVisualStyleBackColor = true;
            // 
            // btn_Them
            // 
            btn_Them.Location = new Point(332, 235);
            btn_Them.Margin = new Padding(3, 4, 3, 4);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(86, 31);
            btn_Them.TabIndex = 15;
            btn_Them.Text = "Thêm";
            btn_Them.UseVisualStyleBackColor = true;
            // 
            // btn_Sua
            // 
            btn_Sua.Location = new Point(449, 235);
            btn_Sua.Margin = new Padding(3, 4, 3, 4);
            btn_Sua.Name = "btn_Sua";
            btn_Sua.Size = new Size(86, 31);
            btn_Sua.TabIndex = 16;
            btn_Sua.Text = "Sửa";
            btn_Sua.UseVisualStyleBackColor = true;
            // 
            // btn_Xoa
            // 
            btn_Xoa.Location = new Point(563, 235);
            btn_Xoa.Margin = new Padding(3, 4, 3, 4);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(86, 31);
            btn_Xoa.TabIndex = 17;
            btn_Xoa.Text = "Xoá";
            btn_Xoa.UseVisualStyleBackColor = true;
            // 
            // btn_DatLai
            // 
            btn_DatLai.Location = new Point(688, 235);
            btn_DatLai.Margin = new Padding(3, 4, 3, 4);
            btn_DatLai.Name = "btn_DatLai";
            btn_DatLai.Size = new Size(86, 31);
            btn_DatLai.TabIndex = 18;
            btn_DatLai.Text = "Đặt lại";
            btn_DatLai.UseVisualStyleBackColor = true;
            // 
            // dgv_QLTaiKhoan
            // 
            dgv_QLTaiKhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_QLTaiKhoan.Location = new Point(22, 288);
            dgv_QLTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            dgv_QLTaiKhoan.Name = "dgv_QLTaiKhoan";
            dgv_QLTaiKhoan.RowHeadersWidth = 51;
            dgv_QLTaiKhoan.Size = new Size(1010, 268);
            dgv_QLTaiKhoan.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label6.Location = new Point(71, 145);
            label6.Name = "label6";
            label6.Size = new Size(115, 20);
            label6.TabIndex = 20;
            label6.Text = "Tên đăng nhập:";
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // txt_TenDN
            // 
            txt_TenDN.Location = new Point(192, 138);
            txt_TenDN.Margin = new Padding(3, 4, 3, 4);
            txt_TenDN.Name = "txt_TenDN";
            txt_TenDN.Size = new Size(198, 27);
            txt_TenDN.TabIndex = 21;
            // 
            // QLTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1057, 570);
            Controls.Add(txt_TenDN);
            Controls.Add(label6);
            Controls.Add(dgv_QLTaiKhoan);
            Controls.Add(btn_DatLai);
            Controls.Add(btn_Xoa);
            Controls.Add(btn_Sua);
            Controls.Add(btn_Them);
            Controls.Add(btn_TimKiem);
            Controls.Add(txt_TimKiem);
            Controls.Add(cb_VaiTro);
            Controls.Add(txt_Ten);
            Controls.Add(txt_MatKhau);
            Controls.Add(txt_MaTK);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "QLTaiKhoan";
            Text = "QLTaiKhoan";
            ((System.ComponentModel.ISupportInitialize)dgv_QLTaiKhoan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txt_MaTK;
        private TextBox txt_MatKhau;
        private TextBox txt_Ten;
        private ComboBox cb_VaiTro;
        private TextBox txt_TimKiem;
        private Button btn_TimKiem;
        private Button btn_Them;
        private Button btn_Sua;
        private Button btn_Xoa;
        private Button btn_DatLai;
        private DataGridView dgv_QLTaiKhoan;
        private Label label6;
        private PrintPreviewDialog printPreviewDialog1;
        private TextBox txt_TenDN;
    }
}