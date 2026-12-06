namespace QLHSSV
{
    // Ràng buộc nhập liệu dùng chung cho các form:
    //   - Lọc ký tự ngay khi gõ hoặc dán (chỉ số, chỉ chữ, không khoảng trắng, mã viết hoa...),
    //     gõ sai thì hiện hộp thông báo.
    //   - Các danh sách cố định cho ComboBox (dân tộc, tôn giáo, quốc tịch, tỉnh thành...),
    //     viết sẵn trong chương trình, không lấy từ CSDL.
    static class RangBuoc
    {
        // Hiện hộp thông báo khi người dùng nhập sai, sau đó đưa con trỏ quay lại ô vừa nhập.
        static void canhBao(TextBox o, string thongBao)
        {
            MessageBox.Show(thongBao, "Nhập chưa đúng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            o.Focus();
        }

        // Gắn bộ lọc: ký tự không hợp lệ bị chặn khi gõ và bị loại bỏ khi dán vào
        static void locKyTu(TextBox o, int doDaiToiDa, Func<char, bool> hopLe, string thongBao)
        {
            o.MaxLength = doDaiToiDa;
            o.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !hopLe(e.KeyChar))
                {
                    e.Handled = true;
                    canhBao(o, thongBao);
                }
            };
            o.TextChanged += (s, e) =>
            {
                string sach = new string(o.Text.Where(hopLe).ToArray());
                if (sach == o.Text) return;
                int viTri = Math.Max(0, o.SelectionStart - (o.Text.Length - sach.Length));
                o.Text = sach;
                o.SelectionStart = Math.Min(viTri, sach.Length);
                canhBao(o, thongBao);
            };
        }

        // Kiểm tra ký tự có phải chữ cái tiếng Anh (không dấu) hay không, dùng cho các ô nhập mã.
        static bool laChuKhongDau(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

        // Chỉ nhập chữ số, ví dụ số CCCD, số điện thoại, năm
        public static void chiNhapSo(TextBox o, int doDaiToiDa, string thongBao)
        {
            locKyTu(o, doDaiToiDa, char.IsDigit, thongBao);
        }

        // Chỉ nhập số thập phân (chữ số và một dấu chấm hoặc phẩy), ví dụ điểm, số năm đào tạo
        public static void chiNhapSoThapPhan(TextBox o, int doDaiToiDa, string thongBao)
        {
            locKyTu(o, doDaiToiDa, c => char.IsDigit(c) || c == '.' || c == ',', thongBao);
        }

        // Họ tên người: chỉ chữ cái (có dấu tiếng Việt) và khoảng trắng
        public static void chiNhapHoTen(TextBox o, int doDaiToiDa)
        {
            locKyTu(o, doDaiToiDa, c => char.IsLetter(c) || c == ' ',
                    "Họ tên chỉ gồm chữ cái và khoảng trắng, không nhập số hay ký hiệu.");
        }

        // Mã (khoa, bộ môn, học phần, lớp...): chữ không dấu và số, tự viết hoa, không khoảng trắng
        public static void chiNhapMa(TextBox o, int doDaiToiDa)
        {
            o.CharacterCasing = CharacterCasing.Upper;
            locKyTu(o, doDaiToiDa, c => laChuKhongDau(c) || char.IsDigit(c),
                    "Mã chỉ gồm chữ cái không dấu và chữ số, không có khoảng trắng.");
        }

        // Không cho khoảng trắng, ví dụ email, website, tên đăng nhập
        public static void khongKhoangTrang(TextBox o, int doDaiToiDa, string thongBao)
        {
            locKyTu(o, doDaiToiDa, c => !char.IsWhiteSpace(c), thongBao);
        }

        // Năm học dạng 2025-2026
        public static void chiNhapNamHoc(TextBox o)
        {
            locKyTu(o, 9, c => char.IsDigit(c) || c == '-',
                    "Năm học chỉ gồm chữ số và dấu gạch ngang, ví dụ 2025-2026.");
        }

        // Kiểm tra email có đúng dạng ten@tenmien.xx hay không. Để trống thì vẫn cho qua vì email không bắt buộc.
        public static bool emailHopLe(string email)
        {
            email = email.Trim();
            return email == "" || System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Đổ danh sách cố định vào ComboBox, chỉ cho chọn, không cho gõ tự do
        public static void ganDanhSach(ComboBox c, IEnumerable<string> danhSach, bool coDongTrong)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Items.Clear();
            if (coDongTrong) c.Items.Add("");
            foreach (string muc in danhSach) c.Items.Add(muc);
        }

        // ---------------- Các danh sách cố định ----------------

        // 54 dân tộc Việt Nam
        public static readonly string[] DanToc =
        {
            "Kinh", "Tày", "Thái", "Mường", "Khmer", "Hoa", "Nùng", "Mông", "Dao", "Gia Rai",
            "Ê Đê", "Ba Na", "Sán Chay", "Chăm", "Cơ Ho", "Xơ Đăng", "Sán Dìu", "Hrê", "Raglai", "Mnông",
            "Thổ", "Xtiêng", "Khơ Mú", "Bru-Vân Kiều", "Cơ Tu", "Giáy", "Tà Ôi", "Mạ", "Giẻ Triêng", "Co",
            "Chơ Ro", "Xinh Mun", "Hà Nhì", "Chu Ru", "Lào", "La Chí", "Kháng", "Phù Lá", "La Hủ", "La Ha",
            "Pà Thẻn", "Lự", "Ngái", "Chứt", "Lô Lô", "Mảng", "Cơ Lao", "Bố Y", "Cống", "Si La",
            "Pu Péo", "Rơ Măm", "Brâu", "Ơ Đu"
        };

        // Dân tộc dùng cho sinh viên có quốc tịch khác Việt Nam
        public static readonly string[] DanTocNuocNgoai = { "Người nước ngoài" };

        // Danh sách tôn giáo, "Không" là cho người không theo tôn giáo nào.
        public static readonly string[] TonGiao =
        {
            "Không", "Phật giáo", "Công giáo", "Tin lành", "Cao Đài", "Phật giáo Hòa Hảo", "Hồi giáo",
            "Bà-la-môn giáo", "Baha'i", "Bửu Sơn Kỳ Hương", "Minh Sư đạo", "Khác"
        };

        // Danh sách quốc tịch thường gặp.
        public static readonly string[] QuocTich =
        {
            "Việt Nam", "Lào", "Campuchia", "Trung Quốc", "Hàn Quốc", "Nhật Bản", "Thái Lan", "Hoa Kỳ", "Khác"
        };

        // 34 tỉnh, thành phố sau sắp xếp đơn vị hành chính năm 2025 (dùng cho nơi sinh, quê quán)
        public static readonly string[] TinhThanh =
        {
            "An Giang", "Bắc Ninh", "Cà Mau", "Cao Bằng", "Cần Thơ", "Đà Nẵng", "Đắk Lắk", "Điện Biên",
            "Đồng Nai", "Đồng Tháp", "Gia Lai", "Hà Nội", "Hà Tĩnh", "Hải Phòng", "Hồ Chí Minh", "Huế",
            "Hưng Yên", "Khánh Hòa", "Lai Châu", "Lâm Đồng", "Lạng Sơn", "Lào Cai", "Nghệ An", "Ninh Bình",
            "Phú Thọ", "Quảng Ngãi", "Quảng Ninh", "Quảng Trị", "Sơn La", "Tây Ninh", "Thái Nguyên",
            "Thanh Hóa", "Tuyên Quang", "Vĩnh Long", "Nước ngoài"
        };

        // Các phương thức xét tuyển đại học.
        public static readonly string[] PhuongThucXetTuyen =
        {
            "Điểm thi tốt nghiệp THPT", "Học bạ THPT", "Đánh giá năng lực", "Xét tuyển thẳng"
        };

        // Các tổ hợp môn xét tuyển (A00, A01, D01...).
        public static readonly string[] ToHopXetTuyen =
        {
            "A00", "A01", "A02", "B00", "B08", "C00", "C01", "C04", "C14", "D01", "D07", "D09", "D14", "D15", "D66"
        };

        // Đối tượng ưu tiên theo quy chế tuyển sinh: 01 - 07
        public static readonly string[] DoiTuongUuTien = { "01", "02", "03", "04", "05", "06", "07" };

        // Khu vực ưu tiên theo quy chế tuyển sinh.
        public static readonly string[] KhuVucUuTien = { "KV1", "KV2-NT", "KV2", "KV3" };
    }
}
