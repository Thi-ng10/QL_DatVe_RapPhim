using System;
using System.Windows.Forms;

namespace DatVe
{
    public partial class MenuNV : Form
    {
        public MenuNV()
        {
            InitializeComponent();
        }

        private void btn_DatVe_Click(object sender, EventArgs e)
        {
            // Mở Form đặt vé
        }

        private void btn_HoaDon_Click(object sender, EventArgs e)
        {
            // Mở Form hóa đơn
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn đăng xuất khỏi hệ thống không?",
                                              "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                DbKetNoi.MaTaiKhoanHienTai = "";
                DbKetNoi.HoTenHienTai = "";
                DbKetNoi.MaRoleHienTai = "";

                this.Hide();
                DangNhap frmDN = new DangNhap();
                frmDN.ShowDialog();
                this.Close();
            }
        }
    }
}