using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DatVe
{
    public partial class QLTaiKhoan : Form
    {
        public QLTaiKhoan()
        {
            InitializeComponent();
            this.Load += QLTaiKhoan_Load;
            dgv_QLTaiKhoan.CellClick += dgv_QLTaiKhoan_CellClick;
            btn_Them.Click += btn_Them_Click;
            btn_Sua.Click += btn_Sua_Click;
            btn_Xoa.Click += btn_Xoa_Click;
            btn_TimKiem.Click += btn_TimKiem_Click;
            btn_DatLai.Click += btn_DatLai_Click;
        }

        private static SqlConnection MoKetNoiAnToan()
        {
            SqlConnection conn = DbKetNoi.MoKetNoi();
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
            return conn;
        }

        private static string SinhMaTaiKhoanTrong(SqlConnection conn, string prefix = "TK", int width = 2)
        {
            const string sql = "SELECT TK_Ma FROM TaiKhoan WHERE TK_Ma LIKE @pattern";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@pattern", SqlDbType.VarChar, 20).Value = prefix + "%";

            HashSet<int> daDung = new();
            using SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string ma = rd.GetString(0).Trim();
                if (ma.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string phanSo = ma.Substring(prefix.Length);
                    if (int.TryParse(phanSo, out int so) && so > 0)
                    {
                        daDung.Add(so);
                    }
                }
            }

            int soTiepTheo = 1;
            while (daDung.Contains(soTiepTheo))
            {
                soTiepTheo++;
            }

            return prefix + soTiepTheo.ToString().PadLeft(width, '0');
        }

        private void HienThiMaTaiKhoanTiepTheo()
        {
            using SqlConnection conn = MoKetNoiAnToan();
            txt_MaTK.Text = SinhMaTaiKhoanTrong(conn, "TK", 2);
            txt_MaTK.ReadOnly = true;
            txt_MaTK.Enabled = true;
        }

        private string? LayMaVaiTroChon()
        {
            if (cb_VaiTro.SelectedIndex < 0 || cb_VaiTro.SelectedValue == null || cb_VaiTro.SelectedValue is DataRowView)
                return null;

            string? ma = cb_VaiTro.SelectedValue.ToString()?.Trim();
            return string.IsNullOrWhiteSpace(ma) ? null : ma;
        }

        private void QLTaiKhoan_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadRoles();
                LoadTaiKhoan();
                HienThiMaTaiKhoanTiepTheo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu quản lý tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRoles()
        {
            using SqlConnection conn = MoKetNoiAnToan();
            using SqlDataAdapter da = new SqlDataAdapter("SELECT R_Ma, R_Ten FROM Roles ORDER BY R_Ma", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cb_VaiTro.DataSource = dt;
            cb_VaiTro.DisplayMember = "R_Ten";
            cb_VaiTro.ValueMember = "R_Ma";
            if (cb_VaiTro.Items.Count > 0)
            {
                cb_VaiTro.SelectedIndex = 0;
            }
        }

        private void DinhDangBangTaiKhoan()
        {
            dgv_QLTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_QLTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_QLTaiKhoan.MultiSelect = false;
            dgv_QLTaiKhoan.AllowUserToAddRows = false;
            dgv_QLTaiKhoan.ReadOnly = true;

            if (dgv_QLTaiKhoan.Columns["R_Ma"] != null) dgv_QLTaiKhoan.Columns["R_Ma"]!.Visible = false;
            if (dgv_QLTaiKhoan.Columns["TK_Ma"] != null) dgv_QLTaiKhoan.Columns["TK_Ma"]!.HeaderText = "Mã TK";
            if (dgv_QLTaiKhoan.Columns["TK_TenDangNhap"] != null) dgv_QLTaiKhoan.Columns["TK_TenDangNhap"]!.HeaderText = "Tên đăng nhập";
            if (dgv_QLTaiKhoan.Columns["TK_MatKhau"] != null) dgv_QLTaiKhoan.Columns["TK_MatKhau"]!.HeaderText = "Mật khẩu";
            if (dgv_QLTaiKhoan.Columns["TK_HoTen"] != null) dgv_QLTaiKhoan.Columns["TK_HoTen"]!.HeaderText = "Họ tên";
            if (dgv_QLTaiKhoan.Columns["R_Ten"] != null) dgv_QLTaiKhoan.Columns["R_Ten"]!.HeaderText = "Vai trò";
            if (dgv_QLTaiKhoan.Columns["TK_TrangThai"] != null) dgv_QLTaiKhoan.Columns["TK_TrangThai"]!.HeaderText = "Trạng thái";
        }

        private void LoadTaiKhoan()
        {
            using SqlConnection conn = MoKetNoiAnToan();
            const string sql = @"
                SELECT tk.TK_Ma, tk.TK_TenDangNhap, tk.TK_MatKhau, tk.TK_HoTen, tk.R_Ma, r.R_Ten, tk.TK_TrangThai
                FROM TaiKhoan tk
                INNER JOIN Roles r ON tk.R_Ma = r.R_Ma
                ORDER BY tk.TK_Ma";

            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv_QLTaiKhoan.DataSource = dt;
            DinhDangBangTaiKhoan();
        }

        private void dgv_QLTaiKhoan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv_QLTaiKhoan.Rows.Count) return;

            DataGridViewRow row = dgv_QLTaiKhoan.Rows[e.RowIndex];
            txt_MaTK.Text = row.Cells["TK_Ma"].Value?.ToString() ?? "";
            txt_TenDN.Text = row.Cells["TK_TenDangNhap"].Value?.ToString() ?? "";
            txt_Ten.Text = row.Cells["TK_HoTen"].Value?.ToString() ?? "";
            txt_MatKhau.Text = row.Cells["TK_MatKhau"].Value?.ToString() ?? "";

            if (row.Cells["R_Ma"].Value != null && row.Cells["R_Ma"].Value != DBNull.Value)
            {
                cb_VaiTro.SelectedValue = row.Cells["R_Ma"].Value;
            }

            txt_MaTK.ReadOnly = true;
            txt_MaTK.Enabled = false;
        }

        private bool KiemTraNhapLieu()
        {
            if (string.IsNullOrWhiteSpace(txt_TenDN.Text) ||
                string.IsNullOrWhiteSpace(txt_Ten.Text) ||
                string.IsNullOrWhiteSpace(txt_MatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Họ tên và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (LayMaVaiTroChon() == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò cho tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btn_Them_Click(object? sender, EventArgs e)
        {
            if (!KiemTraNhapLieu()) return;

            try
            {
                using SqlConnection conn = MoKetNoiAnToan();
                string maMoi = SinhMaTaiKhoanTrong(conn, "TK", 2);
                string tenDangNhap = txt_TenDN.Text.Trim();
                string maVaiTro = LayMaVaiTroChon()!;

                const string sqlCheck = "SELECT COUNT(*) FROM TaiKhoan WHERE TK_Ma = @ma OR TK_TenDangNhap = @tdn";
                using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = maMoi;
                    cmdCheck.Parameters.Add("@tdn", SqlDbType.VarChar, 50).Value = tenDangNhap;
                    if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Mã hoặc tên đăng nhập tài khoản đã tồn tại!", "Trùng khóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                const string sqlInsert = @"
                    INSERT INTO TaiKhoan (TK_Ma, R_Ma, TK_TenDangNhap, TK_MatKhau, TK_HoTen, TK_TrangThai)
                    VALUES (@ma, @role, @tdn, @mk, @ten, N'Hoạt động')";

                using (SqlCommand cmd = new SqlCommand(sqlInsert, conn))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = maMoi;
                    cmd.Parameters.Add("@role", SqlDbType.VarChar, 10).Value = maVaiTro;
                    cmd.Parameters.Add("@tdn", SqlDbType.VarChar, 50).Value = tenDangNhap;
                    cmd.Parameters.Add("@mk", SqlDbType.VarChar, 255).Value = txt_MatKhau.Text.Trim();
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = txt_Ten.Text.Trim();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Thêm tài khoản thành công ({maMoi})!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btn_DatLai_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Sua_Click(object? sender, EventArgs e)
        {
            if (txt_MaTK.Enabled || string.IsNullOrWhiteSpace(txt_MaTK.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraNhapLieu()) return;

            try
            {
                using SqlConnection conn = MoKetNoiAnToan();
                string maTk = txt_MaTK.Text.Trim();
                string tenDangNhap = txt_TenDN.Text.Trim();
                string maVaiTro = LayMaVaiTroChon()!;

                const string sqlCheck = "SELECT COUNT(*) FROM TaiKhoan WHERE TK_TenDangNhap = @tdn AND TK_Ma <> @ma";
                using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.Add("@tdn", SqlDbType.VarChar, 50).Value = tenDangNhap;
                    cmdCheck.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = maTk;
                    if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Tên đăng nhập đã được tài khoản khác sử dụng!", "Trùng tên đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                const string sql = @"
                    UPDATE TaiKhoan
                    SET R_Ma = @role, TK_TenDangNhap = @tdn, TK_MatKhau = @mk, TK_HoTen = @ten
                    WHERE TK_Ma = @ma";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = maTk;
                    cmd.Parameters.Add("@role", SqlDbType.VarChar, 10).Value = maVaiTro;
                    cmd.Parameters.Add("@tdn", SqlDbType.VarChar, 50).Value = tenDangNhap;
                    cmd.Parameters.Add("@mk", SqlDbType.VarChar, 255).Value = txt_MatKhau.Text.Trim();
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = txt_Ten.Text.Trim();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xoa_Click(object? sender, EventArgs e)
        {
            if (txt_MaTK.Enabled || string.IsNullOrWhiteSpace(txt_MaTK.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using SqlConnection conn = MoKetNoiAnToan();
                    const string sql = "DELETE FROM TaiKhoan WHERE TK_Ma = @ma";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = txt_MaTK.Text.Trim();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btn_DatLai_Click(null, EventArgs.Empty);
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("Không thể xóa tài khoản vì đã có dữ liệu liên quan (như hóa đơn)!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_TimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                string tuKhoa = "%" + txt_TimKiem.Text.Trim() + "%";
                using SqlConnection conn = MoKetNoiAnToan();
                const string sql = @"
                    SELECT tk.TK_Ma, tk.TK_TenDangNhap, tk.TK_MatKhau, tk.TK_HoTen, tk.R_Ma, r.R_Ten, tk.TK_TrangThai
                    FROM TaiKhoan tk
                    INNER JOIN Roles r ON tk.R_Ma = r.R_Ma
                    WHERE tk.TK_Ma LIKE @kw OR tk.TK_TenDangNhap LIKE @kw OR tk.TK_HoTen LIKE @kw OR r.R_Ten LIKE @kw
                    ORDER BY tk.TK_Ma";

                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = tuKhoa;
                using SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv_QLTaiKhoan.DataSource = dt;
                DinhDangBangTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_DatLai_Click(object? sender, EventArgs e)
        {
            txt_TenDN.Clear();
            txt_MatKhau.Clear();
            txt_Ten.Clear();
            txt_TimKiem.Clear();
            if (cb_VaiTro.Items.Count > 0) cb_VaiTro.SelectedIndex = 0;
            LoadTaiKhoan();
            HienThiMaTaiKhoanTiepTheo();
            txt_TenDN.Focus();
        }

    }
}