# Mô hình dữ liệu

- **Area.DepartmentId** và **Area.Name** xác định khu vực duy nhất theo bộ phận. **Area.IsActive** điều khiển khả năng chọn khu.
- **AreaStock.MaterialId**, **AreaStock.AreaId** và **AreaStock.StorageId** là khóa ghép. **AreaStock.Quantity** là số dư không âm tại một kho trong khu dùng chung.
- **Transaction.AreaId**, **Transaction.AreaAfterQuantity** lưu khu vực và số dư. **Transaction.TransferGroupId** ghép hai vế chuyển kho hoặc chuyển khu mới.
- Tồn chưa phân khu được tính theo tổng của kho trừ các số dư đã phân khu.
