# Feature Specification: Hồ sơ nhân viên đầy đủ

- **Ngày tạo** · 2026-12-14
- **Trạng thái** · Đã triển khai
- **Yêu cầu** · Bổ sung hồ sơ nhân viên bằng cách đối chiếu với 7system, gồm học vấn và thông tin liên hệ.

## User Scenarios & Testing

### US1 · Bổ sung hồ sơ (P1)

Quản trị viên có thể thêm, mở lại, sửa và xóa giá trị từng trường bổ sung trên hồ sơ mới hoặc đã tồn tại. Email và điện thoại công ty tiếp tục là thông tin riêng.

1. Mở hồ sơ cũ chưa có chi tiết. Các trường bổ sung hiện trống và có thể lưu sau khi điền.
2. Nhập đủ dữ liệu, lưu và mở lại. Mọi trường phải đọc lại đúng, gồm ngày nghỉ thực tế.
3. Xóa giá trị một trường tùy chọn và lưu. Mở lại thấy trường trống.
4. Một quản trị viên khác lưu trước. Hộp thoại cũ không ghi đè thay đổi.

### US2 · Chọn học vấn (P1)

Quản trị viên chọn trình độ được công nhận theo 12 lựa chọn đã xác minh trong 7system và nhập tên trường. Hồ sơ được phép thiếu một hoặc cả hai giá trị.

### US3 · Bảo vệ hồ sơ (P1)

Đọc và sửa chi tiết qua quyền quản lý nhân viên hiện có. Danh sách chung, màn hình kho và nhật ký không chứa giá trị riêng tư mới. Dữ liệu nhân viên hiện có vẫn đăng nhập được và tiếp tục dùng các luồng nghiệp vụ hiện hành.

## Requirements

- **FR-001**: Lưu ngày sinh, giới tính tùy chọn, số giấy tờ, quốc tịch, địa chỉ cư trú, số liên hệ cá nhân và số người nhà riêng với liên hệ công ty.
- **FR-002**: Lưu danh mục 12 trình độ, lựa chọn của nhân viên và tên trường tự do.
- **FR-003**: Lưu ngày hiệu lực chức vụ, ngày dự kiến nghỉ, ngày nghỉ thực tế, tên máy và địa chỉ IP.
- **FR-004**: Lưu chi tiết cùng giao dịch với hồ sơ và tài khoản. Hồ sơ cũ có thể chưa có bản ghi chi tiết.
- **FR-005**: Không sao chép mật khẩu phụ. Thay đổi này chuẩn bị nơi lưu và màn hình nhập, không kết nối tự động tới cơ sở dữ liệu 7system.
- **FR-006**: Bố trí form thành hai tab cho công việc và dữ liệu bổ sung. Các ô nhập chia hai cột theo chiều ngang khả dụng. Địa chỉ cư trú trải hết dòng. Form tự co chiều cao theo nhóm cuối của tab đang mở.

## Success Criteria

- **SC-001**: Đủ các trường FR-001 đến FR-003 trên form thêm/sửa và đọc lại được.
- **SC-002**: Danh mục có đủ 12 lựa chọn, bản ghi cũ và hồ sơ chưa có tài khoản vẫn lưu qua luồng hiện có.
- **SC-003**: Không mở rộng quyền đọc dữ liệu cá nhân tới người chỉ có quyền xem danh sách.
- **SC-004**: Các nhóm và ô nhập không chồng nhau ở kích thước mặc định hoặc tối thiểu của form. Ô chọn bộ phận và chức vụ đủ rộng để thấy nhãn chọn ở các kích thước này. Form không hiện thanh cuộn khi màn hình đủ cao để hiển thị tab đang mở.
