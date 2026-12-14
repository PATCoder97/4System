# Kế hoạch hồ sơ nhân viên

1. Chạy migration PostgreSQL 011 sau 010 để tạo bảng tra cứu học vấn và bảng chi tiết nhân viên.
2. Ánh xạ bảng bằng EF6. Mở chi tiết từ chính hộp thoại quản lý nhân viên, kiểm tra quyền ở tầng Business và lưu cùng giao dịch hiện có.
3. Bố trí form DevExpress thành hai tab. Tab công việc gom thông tin cơ bản, liên hệ công ty và tình trạng làm việc. Tab cá nhân gom thông tin liên hệ, học vấn và máy tính. Dùng hộp chọn ngày và danh mục học vấn từ database.
4. Build solution, kiểm tra round-trip form và xác thực migration trên cơ sở thử nghiệm nếu có cơ sở thử nghiệm độc lập.

Xem [đối chiếu](research.md), [mô hình dữ liệu](data-model.md) và [kiểm tra](quickstart.md).
