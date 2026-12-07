using System;
using System.Windows.Forms;

namespace DatVe
{
    public partial class MenuQTV : Form
    {
        public MenuQTV()
        {
            InitializeComponent();
        }

        private void btn_Phong_Click(object sender, EventArgs e)
        {
            QLPhongChieu frm = new QLPhongChieu();
            frm.ShowDialog();
        }

        private void btn_Ghe_Click(object sender, EventArgs e)
        {
            QLGhe frm = new QLGhe();
            frm.ShowDialog();
        }

        private void btn_Phim_Click(object sender, EventArgs e)
        {
            // Mở Form quản lý phim
        }

        private void btn_SuatChieu_Click(object sender, EventArgs e)
        {
            // Mở Form quản lý suất chiếu
        }

        private void btn_DatVe_Click(object sender, EventArgs e)
        {
            // Mở Form đặt vé
        }

        private void btn_HoaDon_Click(object sender, EventArgs e)
        {
            // Mở Form hóa đơn
        }

        private void btn_BaoCao_Click(object sender, EventArgs e)
        {
            // Mở Form báo cáo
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