# Báo cáo tiến độ – Tuần 2

**Thời gian:** 02/11/2026 – 08/11/2026
**Sinh viên:** Nguyễn Hoàng Mỹ – 110124242 – DA24TTC

## Công việc đã thực hiện

- Chỉnh sửa mô hình quan niệm dữ liệu (CDM) theo góp ý của GVHD, sinh mô hình vật lý và script `setup/01_TaoCSDL.sql` bằng PowerDesigner.
- Viết script dữ liệu mẫu `02` – `05`: danh mục khoa, bộ môn, ngành, khóa học, tỉnh/thành, xã/phường, giấy tờ, học phần, học kỳ và tài khoản mẫu.
- Dựng khung ứng dụng C# Windows Forms theo 3 lớp: `ThaotacCSDL` (truy cập dữ liệu), mỗi bảng một lớp xử lý, các form `frm*`.
- Làm form đăng nhập (mật khẩu băm SHA-256), form chính và phân quyền menu theo vai trò quản trị, giáo vụ, sinh viên; đổi mật khẩu, quản lý tài khoản.
- Làm các form danh mục khoa, bộ môn, ngành học, khóa học: thêm, xóa, sửa, tìm kiếm, kiểm tra trùng mã, không xóa dữ liệu đang được tham chiếu.

## Kết quả

- Script tạo CSDL và dữ liệu mẫu chạy được trên SQL Server Express.
- Đăng nhập, phân quyền và các form danh mục chạy được.

## Kế hoạch tuần tới

- Form hồ sơ sinh viên (địa chỉ 2 cấp, giấy tờ, ảnh thẻ).
- Học phần, chương trình học, học kỳ; đăng ký học; nhập điểm và tính điểm trung bình.

## Khó khăn, vướng mắc

- Chưa có.
