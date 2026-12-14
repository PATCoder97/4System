# Đối chiếu mã nguồn 7system

- `DataAccessLayer/dm_User.cs` chứa DOB, CitizenID, Nationality, Addr, PhoneNum1, PhoneNum2, Sex, RecognizedEducation, EducationName, JobEffectiveDate, ResignPlan, ResignDate, PCName và IPAddress.
- `f401_UserInfo.cs` khai báo đúng 12 lựa chọn trình độ trong mảng `recognizedEducationOptions`. Báo cáo `uc401_UserManage.cs` xác định sáu lựa chọn thuộc nhóm đại học trở lên. Hai script `20260421_add_user_manage_fields.sql` và `20260507_add_user_education_name.sql` thêm hai cột văn bản vào `dm_User`. Không có quan hệ danh mục học vấn hoặc bảng trường trong luồng này.
- `EducationName` là tên trường tự nhập, một giá trị cho mỗi người. Danh mục mới chuẩn hóa 12 lựa chọn và giữ nhãn gốc để đối chiếu. Hai nhãn dùng chữ 専 được hiển thị bằng chữ phồn thể 專.
- `PhoneNum1` là số liên hệ và `PhoneNum2` là số người nhà. Hai cột công ty đã có ở Winform4System.
- 7system cập nhật IP khi đăng nhập. Phạm vi thay đổi này lưu được IP và tên máy trong hồ sơ, không thay đổi luồng xác thực.
