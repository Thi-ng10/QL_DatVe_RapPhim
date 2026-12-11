using System;
using Microsoft.Data.SqlClient;

namespace DatVe
{
    public class DbKetNoi
    {
        private static string chuoiKetNoi = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=DatVe;Integrated Security=True;TrustServerCertificate=True";

        // Lưu thông tin tài khoản sau khi đăng nhập thành công
        public static string MaTaiKhoanHienTai = "TK01"; // Mặc định test QTV nếu chạy thẳng Menu
        public static string HoTenHienTai = "Quản Trị Viên";
        public static string MaRoleHienTai = "R01";      // R01: Quản lý (QTV), R02: Nhân viên bán vé

        public static SqlConnection MoKetNoi()
        {
            SqlConnection conn = new SqlConnection(chuoiKetNoi);
            conn.Open();
            return conn;
        }

        // Hàm sinh mã tự tăng dạng chuỗi (VD: PC01, G0001, P01, VE0001...)
        public static string TaoMaTuDong(string tenBang, string tenCotMa, string tienTo, int soChuSo, SqlConnection conn = null, SqlTransaction tran = null)
        {
            bool tuMoKetNoi = (conn == null);
            if (tuMoKetNoi) conn = MoKetNoi();

            try
            {
                string sql = $"SELECT TOP 1 {tenCotMa} FROM {tenBang} WHERE {tenCotMa} LIKE '{tienTo}%' ORDER BY LEN({tenCotMa}) DESC, {tenCotMa} DESC";
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        return tienTo + 1.ToString("D" + soChuSo);
                    }

                    string maCu = result.ToString();
                    string phanSo = maCu.Substring(tienTo.Length);
                    int soMoi = int.Parse(phanSo) + 1;
                    return tienTo + soMoi.ToString("D" + soChuSo);
                }
            }
            finally
            {
                if (tuMoKetNoi && conn != null) conn.Dispose();
            }
        }
    }
}