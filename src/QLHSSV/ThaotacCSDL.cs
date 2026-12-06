using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    
    // LỚP TRUY CẬP DỮ LIỆU: là lớp duy nhất làm việc trực tiếp với SQL Server.
    // Các lớp xử lý khác (Khoa, BoMon, SinhVien...) đều gọi qua lớp này chứ không tự mở kết nối.
    class ThaotacCSDL
    {
        SqlConnection sqlCon;

        // Hàm khởi tạo: tạo sẵn chuỗi kết nối tới cơ sở dữ liệu QLHSSV trên máy (SQL Server Express).
        // Muốn chạy trên máy khác thì chỉ cần sửa lại Data Source ở đây.
        public ThaotacCSDL()
        {
            string strCon = @"Data Source=localhost\SQLEXPRESS; Database=QLHSSV; " +
                            @"Integrated Security=True; TrustServerCertificate=True";
            sqlCon = new SqlConnection(strCon);
        }

        
        // Dùng cho câu lệnh lấy dữ liệu (SELECT, EXEC thủ tục trả về bảng).
        // Câu lệnh được truyền vào cùng các tham số, kết quả trả về là một DataTable để đưa lên lưới.
        // SqlDataAdapter tự mở và đóng kết nối nên ở đây không cần Open/Close.
        public DataTable execute(string sqlStr, params SqlParameter[] thamSo)
        {
            SqlCommand cmd = new SqlCommand(sqlStr, sqlCon);
            cmd.Parameters.AddRange(thamSo);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);           
            return dt;
        }

        
        // Dùng cho câu lệnh thay đổi dữ liệu (INSERT, UPDATE, DELETE).
        // Trả về số dòng bị ảnh hưởng, lớn hơn 0 nghĩa là thao tác đã thành công.
        public int executeNonQuery(string sqlStr, params SqlParameter[] thamSo)
        {
            SqlCommand cmd = new SqlCommand(sqlStr, sqlCon);
            cmd.Parameters.AddRange(thamSo);
            try
            {
                sqlCon.Open();
                return cmd.ExecuteNonQuery();
            }
            // Dù câu lệnh chạy được hay bị lỗi thì kết nối vẫn luôn được đóng lại ở đây.
            finally
            {
                sqlCon.Close();     
            }
        }
    }
}