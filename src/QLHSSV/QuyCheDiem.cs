namespace QLHSSV
{
    // Các quy định về điểm theo quy chế đào tạo, dùng để tính điểm ngay trên lưới khi đang nhập điểm.
    // Cách tính ở đây phải giống với hàm và view trong SQL thì điểm hiện ra mới khớp nhau.
    static class QuyCheDiem
    {
        // Thi lần 2 thì điểm học phần tối đa chỉ được 6,9.
        public const decimal DiemToiDaThiLan2 = 6.9m;

        // Tính điểm học phần theo thang 10, làm tròn 1 chữ số thập phân.
        // Nếu chưa có điểm thi, hoặc học phần có tính điểm quá trình mà chưa có điểm quá trình thì chưa tính được, trả về null.
        // Nếu có điểm thi lần 2 thì lấy điểm thi lần 2 thay cho lần 1, sau đó giới hạn không vượt quá 6,9.
        public static decimal? diemHocPhan(decimal? diemQuaTrinh, decimal? diemThi, decimal? diemThiLan2, decimal tyLeQuaTrinh)
        {
            if (diemThi == null) return null;
            if (diemQuaTrinh == null && tyLeQuaTrinh > 0) return null;
            decimal diemThiTinh = diemThiLan2 ?? diemThi.Value;
            decimal diem = Math.Round((diemQuaTrinh ?? 0) * tyLeQuaTrinh + diemThiTinh * (1 - tyLeQuaTrinh),
                                      1, MidpointRounding.AwayFromZero);
            if (diemThiLan2 != null && diem > DiemToiDaThiLan2) diem = DiemToiDaThiLan2;
            return diem;
        }

        // Đổi điểm học phần thang 10 sang điểm chữ (A, B+, B, C+, C, D+, D, F).
        public static string diemChu(decimal? diem)
        {
            if (diem == null) return "";
            if (diem >= 9.0m) return "A";
            if (diem >= 8.0m) return "B+";
            if (diem >= 7.0m) return "B";
            if (diem >= 6.5m) return "C+";
            if (diem >= 5.5m) return "C";
            if (diem >= 5.0m) return "D+";
            if (diem >= 4.0m) return "D";
            return "F";
        }
    }
}
