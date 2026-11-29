# Báo cáo tiến độ – Tuần 3

**Thời gian:** 23/11/2026 – 29/11/2026
**Sinh viên:** Nguyễn Hoàng Mỹ – 110124242 – DA24TTC

## Công việc đã thực hiện

- Form hồ sơ sinh viên: thông tin cá nhân, địa chỉ (chọn tỉnh thì lọc xã/phường), thông tin nhập học – xét tuyển, giấy tờ đã nộp, ảnh thẻ; lọc theo ngành, khóa và tìm kiếm.
- Form học phần, chương trình học của ngành, học kỳ.
- Form đăng ký học theo học kỳ: chỉ hiện học phần thuộc chương trình học, chưa đăng ký; trigger trong CSDL chặn đăng ký ngoài chương trình học.
- Form nhập điểm theo học phần (điểm quá trình, thi lần 1, thi lần 2) và form bảng điểm toàn khóa; hàm, view, stored procedure tính điểm học phần, điểm trung bình học kỳ, tích lũy (hệ 10, hệ 4) và xếp loại theo Quyết định 4363/QĐ-ĐHTV.
- Làm trước một phần tuần 4: in hồ sơ và bảng điểm toàn khóa bằng RDLC, form thống kê có biểu đồ và xuất Excel, bộ dữ liệu thử nghiệm 150 sinh viên (`setup/09_DuLieuMauLon.sql`).
- Bổ sung ràng buộc CHECK/DEFAULT/UNIQUE (`setup/06_HamViewThuTuc.sql`), cập nhật README phần cài đặt và chạy chương trình.

## Kết quả

- Demo: thêm sinh viên, đăng ký học, nhập điểm, ra đúng điểm trung bình học kỳ và tích lũy, khớp với phép tính tay trong báo cáo.

## Kế hoạch tuần tới

- Kiểm thử toàn bộ chức năng theo bảng kiểm thử, sửa lỗi.
- Chụp màn hình các form cho chương 4, hoàn thiện quyển báo cáo và slide.

## Khó khăn, vướng mắc

- Cách lấy điểm khi học lại và thi lần 2 khá phức tạp, phải đối chiếu kỹ với quy định đánh giá học phần của Trường.
