# Mô hình dữ liệu

| Bảng | Ràng buộc và nội dung |
| --- | --- |
| hr_EmployeeProfile | Giữ WorkEmail, WorkPhone, HireDate và ResignDate. Cho phép đọc/sửa ResignDate qua dialog hiện có. |
| hr_EmployeeDetails | Khóa chính và khóa ngoại EmployeeProfileId, quan hệ 0..1 với hồ sơ. BirthDate, Gender, CitizenId, Nationality, HomeAddress, PersonalPhone, FamilyPhone, EducationLevelCode, SchoolName, JobEffectiveDate, PlannedResignDate, ComputerName, IpAddress đều tùy chọn. Ngày dùng kiểu date. Chuỗi dùng giới hạn theo migration. |
| hr_EducationLevel | EducationLevelCode là khóa chính. DisplayName, LegacyLabel và SortOrder chứa danh mục 12 giá trị từ 7system. EducationLevelCode trong chi tiết là khóa ngoại tùy chọn. |

Không tạo bảng trường vì 7system chỉ nhập một tên trường cho mỗi hồ sơ. Hồ sơ và chi tiết được sửa trong cùng giao dịch, dùng RowVersion của hồ sơ để phát hiện cập nhật đồng thời qua ứng dụng. Giá trị chi tiết không vào audit snapshot hay view tương thích của kho.
