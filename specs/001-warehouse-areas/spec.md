# Đặc tả quản lý kho theo khu vực

**Ngày** 2026-12-14

**Trạng thái** Đã chốt để triển khai

## Kịch bản người dùng

### P1. Xem tồn theo khu vực

Nhân viên có quyền xem kho chọn bộ phận, kho và khu vực để xem mã vật tư, đơn vị, số lượng và vị trí kệ đã lưu. Cùng một mã có thể có tồn ở nhiều khu. Tồn chưa phân khu hiển thị riêng để đối chiếu với tổng tồn.

**Nghiệm thu** Mở 課庫 của bộ phận 4000. Bốn khu 加熱爐, 低速區, 高速區 và 盤元區 hiển thị số dư của đúng 53 mã đã nhập. Tổng trước và sau phân khu bằng nhau theo từng đơn vị.

### P2. Sắp xếp và giao dịch

Quản trị viên có thể thêm, đổi tên và ngừng sử dụng khu vực trong phạm vi bộ phận và kho. Nhân viên có quyền thao tác có thể nhập, xuất, kiểm và chuyển hàng giữa hai vị trí. Hệ thống lưu khu vực và số dư sau giao dịch.

**Nghiệm thu** Chuyển một phần tồn từ khu A đến khu B cùng kho trong một thao tác. Tồn A giảm, tồn B tăng, tổng kho giữ nguyên. Nếu số dư nguồn thiếu, cả hai vế đều không được lưu.

## Yêu cầu

- **FR-001** Mỗi khu thuộc một bộ phận và một kho. Tên khu duy nhất trong phạm vi này.
- **FR-002** Đơn vị của vật tư lấy từ danh mục. Vị trí kệ 料位 giữ ý nghĩa hiện tại.
- **FR-003** Dữ liệu ngoài phạm vi quyền bộ phận không xuất hiện và không được thao tác.
- **FR-004** Tổng tồn kho bằng tổng tồn có khu cộng tồn chưa phân khu. Không cho xuất hoặc chuyển quá tồn khả dụng của nguồn.
- **FR-005** Giao dịch kiểm toàn kho hiện hữu tiếp tục dùng tổng kho, với ràng buộc tổng mới phải đủ cho các khu đã phân bổ.
- **FR-006** Chuyển kho hoặc chuyển khu lưu hai vế trong cùng transaction và truy vết được.
- **FR-007** Chỉ ngừng sử dụng khu có tồn bằng không. Hồ sơ cũ vẫn truy xuất được.
- **FR-008** Phân bổ dữ liệu thử từ diễn giải nhập đầu kỳ cho bộ phận 4000, ưu tiên PC ở hai mã trùng đã chốt. Dừng khi dữ liệu thực tế lệch nguồn đã đối chiếu.

## Tiêu chí thành công

- **SC-001** Đối chiếu đủ 53 mã và tồn 183 PC, 39 ST, 1.200 KG, 78 M.
- **SC-002** Nhập, xuất, kiểm và chuyển khu làm thay đổi đúng tồn khu và tồn tổng. Thao tác lỗi không để lại số dư hoặc lịch sử dở dang.
- **SC-003** Có thể dùng bộ lọc khu vực và tra lịch sử tại màn hình nghiệp vụ tiếng Trung phồn thể.
