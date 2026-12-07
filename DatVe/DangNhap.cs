using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DatVe
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txt_TenDangNhap.Text.Trim();
            string matKhau = txt_MatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_TenDangNhap.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = DbKetNoi.MoKetNoi())
                {
                    string query = @"
                        SELECT TK_Ma, TK_HoTen, TK_TrangThai, R_Ma 
                        FROM TaiKhoan 
                        WHERE TK_TenDangNhap = @TenDN AND TK_MatKhau = @MatKhau";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDN", tenDN);
                        cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string trangThai = reader["TK_TrangThai"].ToString();
                                if (trangThai != "Hoạt động")
                                {
                                    MessageBox.Show("Tài khoản này đã bị khóa! Vui lòng liên hệ Quản trị viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return;
                                }

                                // Lưu thông tin phiên đăng nhập vào DbKetNoi
                                DbKetNoi.MaTaiKhoanHienTai = reader["TK_Ma"].ToString();
                                DbKetNoi.HoTenHienTai = reader["TK_HoTen"].ToString();
                                DbKetNoi.MaRoleHienTai = reader["R_Ma"].ToString();

                                MessageBox.Show($"Đăng nhập thành công! Xin chào {DbKetNoi.HoTenHienTai}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Ẩn form Đăng nhập và mở Menu tương ứng với quyền
                                this.Hide();
                                if (DbKetNoi.MaRoleHienTai == "R01")
                                {
                                    MenuQTV frmQTV = new MenuQTV();
                                    frmQTV.ShowDialog();
                                }
                                else
                                {
                                    MenuNV frmNV = new MenuNV();
                                    frmNV.ShowDialog();
                                }
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txt_MatKhau.Clear();
                                txt_MatKhau.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chk_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txt_MatKhau.UseSystemPasswordChar = !chk_HienMatKhau.Checked;
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}