# Kế hoạch quản lý kho theo khu vực

## Kỹ thuật

WinForms .NET Framework 4.8, DevExpress, EF6 và PostgreSQL. Giao diện dùng tiếng Trung phồn thể và phân quyền module hiện hành theo AGENTS.md.

## Thiết kế

1. Thêm danh mục khu theo bộ phận và kho, số dư theo mã vật tư và khu, trường khu vực cho giao dịch.
2. Dùng luồng giao dịch tập trung để ghi số dư khu và tổng kho trong cùng transaction. Tồn chưa phân khu được tính từ hiệu giữa tổng kho và tổng đã phân khu.
3. Thêm tab 區域管理 với bộ lọc bộ phận, kho, khu vực, danh mục và nghiệp vụ khu. Lịch sử chung hiển thị tên khu.
4. Tách migration schema khỏi bước nạp dữ liệu test. Đối chiếu dữ liệu trước khi gắn khu cho 53 giao dịch đầu kỳ.

## Kiểm chứng

Build solution và kiểm tra tích hợp PostgreSQL bằng dữ liệu tạm cho nhập, xuất, kiểm, chuyển, chặn vượt tồn, phân quyền và đối soát dữ liệu đã nhập.
