using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DatVe
{
    public partial class QLPhim : Form
    {
        public QLPhim()
        {
            InitializeComponent();
            dgvPhim.CellClick += dgvPhim_CellClick;
            dgvPhim.CellContentClick += dgvPhim_CellContentClick;
        }

        private void QLPhim_Load(object? sender, EventArgs e)
        {
            txtMaPhim.ReadOnly = true;
            if (cbTT.Items.Count > 0)
                cbTT.SelectedIndex = 0;
            LoadDanhSachPhim();
        }

        private void LoadDanhSachPhim(string query = "", SqlParameter[]? parameters = null)
        {
            try
            {
                using SqlConnection conn = DbKetNoi.MoKetNoi();
                if (string.IsNullOrEmpty(query))
                {
                    query = @"SELECT P_Ma AS [Mã phim],
                                     P_Ten AS [Tên phim],
                                     P_TheLoai AS [Thể loại],
                                     P_ThoiLuong AS [Thời lượng (phút)],
                                     P_DaoDien AS [Đạo diễn],
                                     P_DienVien AS [Diễn viên],
                                     P_GioiHanTuoi AS [Giới hạn tuổi],
                                     P_NgayKhoiChieu AS [Ngày khởi chiếu],
                                     P_TrangThai AS [Trạng thái],
                                     P_MoTa AS [Mô tả]
                              FROM Phim
                              ORDER BY P_Ma ASC";
                }

                using SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPhim.DataSource = dt;
                dgvPhim.ReadOnly = true;
                dgvPhim.AllowUserToAddRows = false;
                dgvPhim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phim: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DienThongTinDong(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvPhim.Rows.Count) return;

            DataGridViewRow row = dgvPhim.Rows[rowIndex];
            txtMaPhim.Text = row.Cells["Mã phim"].Value?.ToString() ?? "";
            txtTenPhim.Text = row.Cells["Tên phim"].Value?.ToString() ?? "";
            txtTheLoai.Text = row.Cells["Thể loại"].Value?.ToString() ?? "";
            txtThoiLuong.Text = row.Cells["Thời lượng (phút)"].Value?.ToString() ?? "";
            txtDaoDien.Text = row.Cells["Đạo diễn"].Value?.ToString() ?? "";
            txtDienVien.Text = row.Cells["Diễn viên"].Value?.ToString() ?? "";
            txtGHTuoi.Text = row.Cells["Giới hạn tuổi"].Value?.ToString() ?? "";

            if (row.Cells["Ngày khởi chiếu"].Value != DBNull.Value && row.Cells["Ngày khởi chiếu"].Value != null)
            {
                dtpNgayKhoiChieu.Value = Convert.ToDateTime(row.Cells["Ngày khởi chiếu"].Value);
            }

            cbTT.Text = row.Cells["Trạng thái"].Value?.ToString() ?? "";
            txtMoTa.Text = row.Cells["Mô tả"].Value?.ToString() ?? "";
        }

        private void dgvPhim_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            DienThongTinDong(e.RowIndex);
        }

        private void dgvPhim_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            DienThongTinDong(e.RowIndex);
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtTenPhim.Text))
            {
                MessageBox.Show("Tên phim không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhim.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtThoiLuong.Text) && (!int.TryParse(txtThoiLuong.Text.Trim(), out int thoiLuong) || thoiLuong <= 0))
            {
                MessageBox.Show("Thời lượng phim phải là số nguyên dương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtThoiLuong.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtGHTuoi.Text) && (!int.TryParse(txtGHTuoi.Text.Trim(), out int gioiHanTuoi) || gioiHanTuoi < 0))
            {
                MessageBox.Show("Giới hạn tuổi phải là số nguyên không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGHTuoi.Focus();
                return false;
            }

            return true;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using SqlConnection conn = DbKetNoi.MoKetNoi();
                string maMoi = DbKetNoi.TaoMaTuDong("Phim", "P_Ma", "P", 2, conn);

                string sql = @"INSERT INTO Phim (P_Ma, P_Ten, P_TheLoai, P_ThoiLuong, P_DaoDien, P_DienVien, P_GioiHanTuoi, P_NgayKhoiChieu, P_MoTa, P_TrangThai)
                       VALUES (@Ma, @Ten, @TheLoai, @ThoiLuong, @DaoDien, @DienVien, @GioiHanTuoi, @NgayKhoiChieu, @MoTa, @TrangThai)";

                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 10).Value = maMoi;
                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = txtTenPhim.Text.Trim();
                cmd.Parameters.Add("@TheLoai", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(txtTheLoai.Text) ? DBNull.Value : txtTheLoai.Text.Trim();
                cmd.Parameters.Add("@ThoiLuong", SqlDbType.Int).Value = string.IsNullOrWhiteSpace(txtThoiLuong.Text) ? DBNull.Value : int.Parse(txtThoiLuong.Text.Trim());
                cmd.Parameters.Add("@DaoDien", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(txtDaoDien.Text) ? DBNull.Value : txtDaoDien.Text.Trim();
                cmd.Parameters.Add("@DienVien", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(txtDienVien.Text) ? DBNull.Value : txtDienVien.Text.Trim();
                cmd.Parameters.Add("@GioiHanTuoi", SqlDbType.Int).Value = string.IsNullOrWhiteSpace(txtGHTuoi.Text) ? DBNull.Value : int.Parse(txtGHTuoi.Text.Trim());
                cmd.Parameters.Add("@NgayKhoiChieu", SqlDbType.Date).Value = dtpNgayKhoiChieu.Value.Date;
                cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(txtMoTa.Text) ? DBNull.Value : txtMoTa.Text.Trim();
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 100).Value = cbTT.Text;

                cmd.ExecuteNonQuery();
                MessageBox.Show($"Thêm phim mới thành công ({maMoi})!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phim: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            string maPhim = txtMaPhim.Text.Trim();
            if (string.IsNullOrWhiteSpace(maPhim))
            {
                MessageBox.Show("Vui lòng chọn phim cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDuLieu()) return;

            try
            {
                using SqlConnection conn = DbKetNoi.MoKetNoi();
                string sql = @"UPDATE Phim
                               SET P_Ten = @Ten,
                                   P_TheLoai = @TheLoai,
                                   P_ThoiLuong = @ThoiLuong,
                                   P_DaoDien = @DaoDien,
                                   P_DienVien = @DienVien,
                                   P_GioiHanTuoi = @GioiHanTuoi,
                                   P_NgayKhoiChieu = @NgayKhoiChieu,
                                   P_MoTa = @MoTa,
                                   P_TrangThai = @TrangThai
                               WHERE P_Ma = @MaPhim";

                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MaPhim", SqlDbType.VarChar, 10).Value = maPhim;
                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = txtTenPhim.Text.Trim();
                cmd.Parameters.Add("@TheLoai", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(txtTheLoai.Text) ? DBNull.Value : txtTheLoai.Text.Trim();
                cmd.Parameters.Add("@ThoiLuong", SqlDbType.Int).Value = string.IsNullOrWhiteSpace(txtThoiLuong.Text) ? DBNull.Value : int.Parse(txtThoiLuong.Text.Trim());
                cmd.Parameters.Add("@DaoDien", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(txtDaoDien.Text) ? DBNull.Value : txtDaoDien.Text.Trim();
                cmd.Parameters.Add("@DienVien", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(txtDienVien.Text) ? DBNull.Value : txtDienVien.Text.Trim();
                cmd.Parameters.Add("@GioiHanTuoi", SqlDbType.Int).Value = string.IsNullOrWhiteSpace(txtGHTuoi.Text) ? DBNull.Value : int.Parse(txtGHTuoi.Text.Trim());
                cmd.Parameters.Add("@NgayKhoiChieu", SqlDbType.Date).Value = dtpNgayKhoiChieu.Value.Date;
                cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(txtMoTa.Text) ? DBNull.Value : txtMoTa.Text.Trim();
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 100).Value = cbTT.Text;

                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật phim thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa phim: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maPhim = txtMaPhim.Text.Trim();
            if (string.IsNullOrWhiteSpace(maPhim))
            {
                MessageBox.Show("Vui lòng chọn phim cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using SqlConnection conn = DbKetNoi.MoKetNoi();
                string checkSql = "SELECT COUNT(*) FROM SuatChieu WHERE P_Ma = @MaPhim";
                using SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.Add("@MaPhim", SqlDbType.VarChar, 10).Value = maPhim;
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Không thể xóa phim này vì đã có suất chiếu trong hệ thống!", "Chặn xóa", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa phim này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    string deleteSql = "DELETE FROM Phim WHERE P_Ma = @MaPhim";
                    using SqlCommand delCmd = new SqlCommand(deleteSql, conn);
                    delCmd.Parameters.Add("@MaPhim", SqlDbType.VarChar, 10).Value = maPhim;
                    delCmd.ExecuteNonQuery();

                    MessageBox.Show("Xóa phim thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnLamMoi_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phim: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTKPhim_TextChanged(object? sender, EventArgs e)
        {
            string tuKhoa = txtTKPhim.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadDanhSachPhim();
                return;
            }

            string sql = @"SELECT P_Ma AS [Mã phim],
                                 P_Ten AS [Tên phim],
                                 P_TheLoai AS [Thể loại],
                                 P_ThoiLuong AS [Thời lượng (phút)],
                                 P_DaoDien AS [Đạo diễn],
                                 P_DienVien AS [Diễn viên],
                                 P_GioiHanTuoi AS [Giới hạn tuổi],
                                 P_NgayKhoiChieu AS [Ngày khởi chiếu],
                                 P_TrangThai AS [Trạng thái],
                                 P_MoTa AS [Mô tả]
                          FROM Phim
                          WHERE P_Ma LIKE @TuKhoa
                             OR P_Ten LIKE @TuKhoa
                             OR P_TheLoai LIKE @TuKhoa
                             OR P_DaoDien LIKE @TuKhoa";

            SqlParameter[] p = { new SqlParameter("@TuKhoa", "%" + tuKhoa + "%") };
            LoadDanhSachPhim(sql, p);
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtMaPhim.Clear();
            txtTenPhim.Clear();
            txtTheLoai.Clear();
            txtThoiLuong.Clear();
            txtDaoDien.Clear();
            txtDienVien.Clear();
            txtGHTuoi.Clear();
            txtMoTa.Clear();
            txtTKPhim.Clear();
            dtpNgayKhoiChieu.Value = DateTime.Now;
            if (cbTT.Items.Count > 0)
                cbTT.SelectedIndex = 0;
            dgvPhim.ClearSelection();
            LoadDanhSachPhim();
        }
    }
}