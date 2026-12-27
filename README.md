# Xây dựng ứng dụng quản lý hồ sơ sinh viên

Đồ án Thực tập Cơ sở ngành, Khoa Công nghệ Thông tin, Trường Kỹ thuật và Công nghệ, Đại học Trà Vinh.

| | |
|---|---|
| Sinh viên | Nguyễn Hoàng Mỹ |
| MSSV | 110124242 |
| Lớp | DA24TTC |
| GVHD | TS. Nguyễn Trần Diễm Hạnh |
| Email | 110124242@st.tvu.edu.vn |
| Điện thoại | 0392698374 |

## Giới thiệu

Ứng dụng desktop giúp bộ phận giáo vụ quản lý hồ sơ và kết quả học tập của sinh viên, từ lúc nhập học cho đến khi in bảng điểm toàn khóa. Dữ liệu được lưu trên SQL Server với đầy đủ ràng buộc khóa ngoại, nên việc sửa hay xóa một khoa, một ngành không để lại bản ghi mồ côi như khi quản lý bằng nhiều file Excel rời rạc.

## Chức năng chính

- Quản lý danh mục: khoa, bộ môn (thuộc khoa), ngành học (thuộc bộ môn), khóa học, học kỳ
- Quản lý sinh viên theo ngành và khóa, gồm hồ sơ nhập học và địa chỉ (tỉnh/thành phố, xã/phường, số nhà, tên đường)
- Quản lý học phần và chương trình học của từng ngành
- Đăng ký học theo học kỳ: chỉ được đăng ký học phần thuộc chương trình học, không đăng ký trùng
- Quản lý điểm: tính điểm trung bình học kỳ, điểm trung bình tích lũy (hệ 10 và hệ 4), xếp loại học lực
- In hồ sơ sinh viên, bảng điểm toàn khóa, danh sách sinh viên theo lớp và báo cáo thống kê
- Đăng nhập, phân quyền: quản trị viên, cán bộ giáo vụ, sinh viên
- Thống kê sinh viên theo khoa, ngành, khóa và theo xếp loại học lực; xuất Excel

## Công nghệ

- Ngôn ngữ: C# (Windows Forms), .NET 10 (`net10.0-windows`)
- Cơ sở dữ liệu: Microsoft SQL Server 2025 Express, truy cập qua ADO.NET (`Microsoft.Data.SqlClient` 7.1.2)
- Kiến trúc: 3 lớp (giao diện `frm*` – xử lý nghiệp vụ theo từng bảng – truy cập dữ liệu `ThaotacCSDL`)
- In ấn: RDLC + ReportViewer (`ReportViewerCore.WinForms` 15.1.33); xuất Excel: `ClosedXML` 0.105.1
- Công cụ: Visual Studio, SQL Server Management Studio, PowerDesigner (CDM/PDM), Git/GitHub

## Cấu trúc thư mục

```
├── setup/             Script tạo CSDL, dữ liệu mẫu, hướng dẫn cài đặt
├── src/               Mã nguồn ứng dụng
├── progress-report/   Báo cáo tiến độ hằng tuần
└── thesis/
    ├── doc/           Tài liệu dạng .docx (đề cương, quyển báo cáo)
    ├── pdf/           Tài liệu dạng .pdf
    ├── html/          Tài liệu dạng web
    ├── abs/           Slide, video demo
    └── refs/          Tài liệu tham khảo
```

## Cài đặt và chạy chương trình

### 1. Yêu cầu

- Windows 10/11
- SQL Server (bản Express trở lên), instance mặc định `localhost\SQLEXPRESS`, đăng nhập bằng Windows Authentication
- SQL Server Management Studio (SSMS)
- Visual Studio 2026 có workload *.NET desktop development* (hoặc .NET 10 SDK)

### 2. Tạo cơ sở dữ liệu

Mở SSMS, chạy lần lượt các script trong thư mục `setup` **đúng thứ tự**:

| Script | Nội dung |
|---|---|
| `01_TaoCSDL.sql` | Tạo CSDL `QLHSSV`, 14 bảng, khóa chính, khóa ngoại (sinh từ PDM của PowerDesigner) |
| `02_DuLieuMau.sql` | Danh mục: 3 khoa, 9 bộ môn, 10 ngành, 4 khóa học, tỉnh/thành, xã/phường, giấy tờ; tài khoản `admin`, `giaovu` |
| `03_SinhVienMau.sql` | 6 sinh viên mẫu |
| `04_TaiKhoanSinhVienMau.sql` | Tài khoản của 6 sinh viên mẫu |
| `05_HocPhanHocKyMau.sql` | 23 học phần, chương trình học của 10 ngành, 10 học kỳ |
| `06_HamViewThuTuc.sql` | Ràng buộc CHECK/DEFAULT/UNIQUE, hàm, view, stored procedure, trigger |
| `07_DangKyDiemMau.sql` | Đăng ký học và điểm tái hiện ví dụ tính tay trong báo cáo |
| `08_ThongKe.sql` | View phục vụ thống kê |
| `09_DuLieuMauLon.sql` | 144 sinh viên giả lập kèm giấy tờ, tài khoản, đăng ký học và điểm nhiều học kỳ |

Các script đều chạy lại được. Muốn làm lại từ đầu thì chạy lại từ `01`.

> Nếu SQL Server không dùng instance `SQLEXPRESS`, sửa chuỗi kết nối trong `src/QLHSSV/ThaotacCSDL.cs`:
> `Data Source=localhost\SQLEXPRESS; Database=QLHSSV; Integrated Security=True; TrustServerCertificate=True`

### 3. Chạy chương trình

1. Mở `src/QLHSSV/QLHSSV.slnx` bằng Visual Studio.
2. Build (Visual Studio tự tải các gói NuGet ở lần build đầu).
3. Chạy (F5), đăng nhập bằng một trong các tài khoản:

| Vai trò | Tên đăng nhập | Mật khẩu | Quyền |
|---|---|---|---|
| Quản trị | `admin` | `Admin@123` | Tài khoản, toàn bộ danh mục |
| Cán bộ giáo vụ | `giaovu` | `Giaovu@123` | Hồ sơ sinh viên, đăng ký học, nhập điểm, bảng điểm, in ấn, thống kê |
| Sinh viên | mã sinh viên, ví dụ `110124001` | mã sinh viên | Chỉ xem hồ sơ, đăng ký học và bảng điểm của mình |

Đăng xuất (menu *Hệ thống*) sẽ quay về form đăng nhập để đổi tài khoản.

## Tiến độ

| Tuần | Thời gian | Nội dung chính | Trạng thái |
|---|---|---|---|
| 1 | 12/10 – 18/10/2026 | Khảo sát, phân tích yêu cầu, thiết kế CSDL, tạo repository | Hoàn thành |
| 2 | 02/11 – 08/11/2026 | Hoàn thiện CSDL, đăng nhập – phân quyền, các form danh mục | Hoàn thành |
| 3 | 23/11 – 29/11/2026 | Sinh viên, học phần – chương trình học, đăng ký học, điểm | Hoàn thành |
| 4 | 14/12 – 20/12/2026 | In ấn, thống kê, xuất Excel, kiểm thử, hoàn thiện báo cáo | Hoàn thành |
| | 28/12/2026 | Nộp quyển báo cáo và link GitHub | |

Báo cáo tiến độ từng tuần nằm trong thư mục [`progress-report`](progress-report).

## Tài liệu

| Tài liệu | File |
|---|---|
| Đề cương chi tiết | [`thesis/doc/dcct-csn-da24ttc-110124242-nguyenhoangmy-xdudqlhssv.docx`](thesis/doc/dcct-csn-da24ttc-110124242-nguyenhoangmy-xdudqlhssv.docx) |
| Báo cáo tiến độ | [`thesis/doc/2026_CSN_BCTD_110124242_Nguyen_Hoang_My.doc`](thesis/doc/2026_CSN_BCTD_110124242_Nguyen_Hoang_My.doc) |
| Quyển báo cáo (Word) | [`thesis/doc/2026_CSN_BC_110124242_Nguyen_Hoang_My.docx`](thesis/doc/2026_CSN_BC_110124242_Nguyen_Hoang_My.docx) |
| Quyển báo cáo (PDF) | [`thesis/pdf/2026_CSN_BC_110124242_Nguyen_Hoang_My.pdf`](thesis/pdf/2026_CSN_BC_110124242_Nguyen_Hoang_My.pdf) |
| Slide thuyết trình | [`thesis/abs/2026_CSN_SLIDE_110124242_Nguyen_Hoang_My.pptx`](thesis/abs/2026_CSN_SLIDE_110124242_Nguyen_Hoang_My.pptx) |
| Kịch bản thuyết trình | [`thesis/abs/2026_CSN_KICHBAN_110124242_Nguyen_Hoang_My.docx`](thesis/abs/2026_CSN_KICHBAN_110124242_Nguyen_Hoang_My.docx) |
| Poster | [`thesis/abs/2026_CSN_POSTER_110124242_Nguyen_Hoang_My.pdf`](thesis/abs/2026_CSN_POSTER_110124242_Nguyen_Hoang_My.pdf) |
