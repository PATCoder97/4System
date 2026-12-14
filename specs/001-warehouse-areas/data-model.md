# Mô hình dữ liệu

- **Area.DepartmentId**, **Area.StorageId**, **Area.Name** xác định khu vực duy nhất theo bộ phận và kho. **Area.IsActive** điều khiển lựa chọn nhập liệu.
- **AreaStock.MaterialId**, **AreaStock.AreaId** là khóa kép. **AreaStock.Quantity** là số dư không âm.
- **Transaction.AreaId**, **Transaction.AreaAfterQuantity** lưu khu vực và số dư. **Transaction.TransferGroupId** ghép hai vế chuyển kho hoặc chuyển khu mới.
- Tồn chưa phân khu được tính theo tổng của kho trừ các số dư đã phân khu.
