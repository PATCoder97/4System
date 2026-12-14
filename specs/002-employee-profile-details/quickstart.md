# Kiểm tra hồ sơ nhân viên

1. Chạy `Database/PostgreSQL/011_employee_profile_details.sql` trên một database thử nghiệm sau migration 010.
2. Mở **使用者管理** bằng tài khoản có quyền quản lý. Thử thêm và sửa một hồ sơ mẫu, điền đủ các tab, chọn học vấn, lưu và mở lại.
3. Kiểm tra hồ sơ cũ chưa có chi tiết, xóa một trường tùy chọn, thử hai cửa sổ sửa cùng một hồ sơ và so sánh dữ liệu sau khi lưu.
4. Kiểm tra danh sách thường và tài khoản chỉ có quyền xem. Các trường cá nhân vừa bổ sung chỉ được đọc qua luồng quản lý hồ sơ.
