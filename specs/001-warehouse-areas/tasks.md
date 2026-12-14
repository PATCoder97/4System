# Công việc quản lý kho theo khu vực

## Nền tảng

- [x] T001 Thêm migration và mô hình EF cho Area.DepartmentId, Area.StorageId, Area.Name, Area.IsActive, AreaStock.MaterialId, AreaStock.AreaId, AreaStock.Quantity, Transaction.AreaId, Transaction.AreaAfterQuantity và Transaction.TransferGroupId theo data-model.md trong Database/PostgreSQL và Winform4System.DataAccess.

## P1. Xem theo khu

- [x] T002 [US1] Hiển thị danh mục, bộ lọc và số dư tại Winform4System/Forms/SpareParts/SparePartAreaView.cs.
- [x] T003 [US1] Áp dụng migration và phân khu 53 mã trên Test.

## P2. Vận hành

- [x] T004 [US2] Cập nhật tồn và bảo vệ ràng buộc tại Winform4System.Business/Services/SpareParts/SparePartTransactionService.cs.
- [x] T005 [US2] Nối thao tác nhập, xuất, kiểm và chuyển khu tại Winform4System/Forms/SpareParts/SparePartAreaView.cs.
- [x] T006 [US2] Hiển thị khu vực trong lịch sử tại Winform4System/Forms/SpareParts/SparePartTransactionView.cs.

## Kiểm tra

- [x] T007 Build Winform4System.sln và kiểm tra DB Test theo quickstart.md.

T001 trước T002 và T004. T002 trước T003 và T005. T006 có thể triển khai sau T001 trong khi hoàn thiện tab. T007 chạy sau các tác vụ còn lại.
