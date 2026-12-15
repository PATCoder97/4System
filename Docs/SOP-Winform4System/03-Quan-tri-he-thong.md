# Quản trị hệ thống — 系統管理

> Ảnh lấy từ giao diện Winform4System chạy cục bộ ở chế độ xem mẫu. Danh sách có thể trống và màn hình chính dùng tài khoản minh họa. Dữ liệu, quyền, tên nhóm và vị trí menu thực tế phụ thuộc cấu hình FHS. Các mã A–D dẫn tới bước, thời gian chuẩn, KPI và ma trận RACI trong [SOP tổng](../SOP_FHS-W4S-001_Van-hanh-Winform4System.md).

![Điều hướng module quản trị hệ thống](images/SystemSettingsForm.png)

<a id="chuc-nang-12"></a>

## 12 · Hồ sơ nhân viên và tài khoản — 使用者管理

**Khi dùng.** Nhân sự hoặc quản trị ứng dụng có yêu cầu tuyển mới, sửa hồ sơ, chuyển trạng thái hoặc hỗ trợ đăng nhập. Bước **D1, D3**.

![Hồ sơ nhân viên và tài khoản — 使用者管理](images/EmployeeManagementView.png)

1. Tra nhân viên theo UserId. Dùng **新增人員** khi tạo mới, **編輯人員** khi hồ sơ đã có, hoặc **補建人員資料** khi tài khoản cần bổ sung hồ sơ.
2. Trong **工作資料**, kiểm tra mã, bộ phận, tên Trung/Việt, liên hệ công ty, chức vụ biên chế/thực tế, ngày hiệu lực và trạng thái. Trong **個人與補充資料**, chỉ nhập trường cá nhân, học vấn hoặc máy tính theo hồ sơ được phép sử dụng. Chọn **儲存** rồi mở lại hồ sơ.
3. Để đổi quyền truy cập, dùng **設定人員權限** hoặc mục **人員權限**. Để kiểm tra tài khoản, đối chiếu riêng trạng thái nhân sự và trạng thái đăng nhập trước khi dùng lệnh quản trị bên dưới.

**Kết quả và xử lý lỗi.** Hồ sơ khớp UserId và nguồn dữ liệu được duyệt. Nếu thao tác lưu báo xung đột, mở lại hồ sơ mới nhất và đối chiếu trước khi nhập lại.

![Biểu mẫu liên quan đến hồ sơ nhân viên và tài khoản (1)](images/EmployeeEditForm.png)

![Biểu mẫu liên quan đến hồ sơ nhân viên và tài khoản (2)](images/EmployeeEditForm-1.png)

<a id="chuc-nang-13"></a>

## 13 · Quản lý bộ phận — 部門管理

**Khi dùng.** Nhân sự có yêu cầu thay đổi sơ đồ tổ chức hoặc chuyển nhân viên còn làm việc. Bước **D1**.

![Quản lý bộ phận — 部門管理](images/DepartmentManagementView.png)

1. Mở cây bộ phận, kiểm tra mã, tên và nhánh cấp trên. Chọn **新增部門** hoặc nhấp phải **編輯部門**; chọn bộ phận cha phù hợp rồi **儲存**.
2. Khi chuyển người, nhấp phải bộ phận nguồn → **轉移有效人員**. Chọn bộ phận đích, kiểm tra nguồn, đích và phạm vi người bị ảnh hưởng rồi chọn **確認轉移**. Kiểm tra lại danh sách nhân sự ở đích.
3. Dùng **停用部門** hoặc **啟用部門** theo yêu cầu. Khi bị từ chối, kiểm tra nhân sự đang làm việc và bộ phận con còn hiệu lực.

**Kết quả và xử lý lỗi.** Cơ cấu và phân bổ nhân viên hiển thị đúng. Kiểm tra riêng các nhóm quyền nếu chuyển bộ phận kéo theo thay đổi phạm vi công việc.

![Biểu mẫu liên quan đến quản lý bộ phận (1)](images/DepartmentEditForm.png)

![Biểu mẫu liên quan đến quản lý bộ phận (2)](images/EmployeeDepartmentTransferForm.png)

<a id="chuc-nang-14"></a>

## 14 · Quản lý chức danh — 職稱管理

**Khi dùng.** Nhân sự có đề nghị bổ sung, đổi tên hoặc ngừng dùng một chức danh. Bước **D1**.

![Quản lý chức danh — 職稱管理](images/JobTitleManagementView.png)

1. Tra danh mục hiện có. Chọn **新增職稱** để tạo, hoặc nhấp phải **編輯職稱** để sửa. Rà mã, tên, thứ tự và trạng thái, sau đó chọn **儲存**.
2. Dùng **停用職稱** hoặc **啟用職稱** theo yêu cầu. Nếu còn nhân sự hiệu lực đang sử dụng, rà hồ sơ và hoàn tất điều chỉnh được duyệt trước khi thử lại.
3. Mở hồ sơ nhân viên ở **使用者管理** để kiểm tra lựa chọn chức vụ biên chế và thực tế theo danh mục.

**Kết quả và xử lý lỗi.** Chức danh có mã và trạng thái đúng. Quyền ứng dụng được xác minh riêng qua nhóm bảo mật.

![Biểu mẫu liên quan đến quản lý chức danh (1)](images/JobTitleEditForm.png)

<a id="chuc-nang-15"></a>

## 15 · Gán và thu hồi quyền nhân viên — 人員權限

**Khi dùng.** Quản trị ứng dụng có UserId và danh sách nhóm đã được duyệt. Bước **D3**.

![Gán và thu hồi quyền nhân viên — 人員權限](images/EmployeePermissionView.png)

1. Nhấp phải nhân viên → **設定人員權限**. Kiểm tra đúng UserId, các nhóm hiện có và phạm vi quyền hiệu lực.
2. Chọn nhóm cần thêm hoặc bỏ chọn nhóm cần gỡ. Chọn **儲存群組設定**. Khi thu hồi, kiểm tra mọi nhóm còn cấp cùng permission và hiệu lực của các liên kết.
3. Yêu cầu nhân viên đăng nhập lại, xác minh mục cần thấy và thao tác cần được bật hoặc bị chặn. Lưu kết quả vào yêu cầu phân quyền.

**Kết quả và xử lý lỗi.** Nhóm và quyền hiệu lực khớp yêu cầu. Nếu vẫn còn quyền kho sau khi gỡ nhóm, kiểm tra các nhóm khác và quyền bao phủ **ASSET.SPARE_PART.ADMIN**.

![Biểu mẫu liên quan đến gán và thu hồi quyền nhân viên (1)](images/EmployeePermissionForm.png)

<a id="chuc-nang-16"></a>

## 16 · Quản lý nhóm bảo mật — 安全性群組管理

**Khi dùng.** Quản trị ứng dụng cần gom người có cùng nhu cầu quyền và có danh sách vai trò đã duyệt. Bước **D2**.

![Quản lý nhóm bảo mật — 安全性群組管理](images/SecurityGroupManagementView.png)

1. Dùng **新增群組** hoặc nhấp phải **編輯安全性群組**. Rà mã, tên hiển thị, mô tả và trạng thái nhóm.
2. Trong **指派角色**, chọn các vai trò cần thiết. Mở **群組成員** để rà tác động tới người hiện có. Chọn **儲存**.
3. Đưa người mới vào nhóm bằng **人員權限**. Nếu cần **停用安全性群組**, rà thành viên và các quyền họ sẽ mất trước khi xác nhận.

**Kết quả và xử lý lỗi.** Nhóm có các vai trò phù hợp, danh sách thành viên được kiểm tra. Bộ phận và nhóm điều hướng phục vụ các mục đích khác với nhóm bảo mật.

![Biểu mẫu liên quan đến quản lý nhóm bảo mật (1)](images/SecurityGroupEditForm.png)

<a id="chuc-nang-17"></a>

## 17 · Quản lý vai trò và ma trận quyền — 角色與權限管理

**Khi dùng.** Quản trị ứng dụng có phạm vi công việc được duyệt và danh sách quyền tối thiểu cần cấp. Bước **D2**.

![Quản lý vai trò và ma trận quyền — 角色與權限管理](images/RolePermissionManagementView.png)

1. Chọn **新增角色** hoặc nhấp phải **編輯角色與權限**. Rà mã, tên hiển thị và mô tả.
2. Mở **權限矩陣**, chọn quyền xem mục, quyền module gốc và quyền thao tác thực sự cần. Với **盤點批次**, **成本計算** hoặc **回收管理**, đối chiếu thêm điều kiện quyền phê duyệt kho.
3. Trước khi **儲存** hoặc **停用角色**, rà **受影響群組** và **受影響人員**. Gán vai trò cho nhóm rồi kiểm thử trên tài khoản đại diện sau đăng nhập lại.

**Kết quả và xử lý lỗi.** Quyền mở và quyền thực hiện khớp vai trò. Khi thử vai trò chỉ xem, dùng tài khoản có đúng bộ nhóm dự kiến.

![Biểu mẫu liên quan đến quản lý vai trò và ma trận quyền (1)](images/RolePermissionEditForm.png)

<a id="chuc-nang-18"></a>

## 18 · Nhật ký kiểm toán — 稽核記錄

**Khi dùng.** Người được phân quyền cần đối chiếu sự cố hoặc kiểm tra lịch sử thao tác. Bước **D5**.

![Nhật ký kiểm toán — 稽核記錄](images/AuditLogView.png)

1. Chọn khoảng ngày bắt đầu và kết thúc. Thu hẹp theo tài khoản, hành động hoặc điều kiện có trên màn hình rồi truy vấn.
2. Kiểm tra số bản ghi hiển thị. Nếu ứng dụng báo chỉ hiện một phần kết quả, chia nhỏ khoảng ngày hoặc thu hẹp điều kiện.
3. Nhấp phải dòng → **檢視詳細資料** để xem định danh, thời điểm, hành động và nội dung. Chỉ xuất Excel theo phạm vi được duyệt.

**Kết quả và xử lý lỗi.** Xác định được bản ghi hoặc phạm vi đã kiểm. Dùng mã tương quan khi có để đối chiếu các bản ghi liên quan. Hạn chế chia sẻ dữ liệu nhận dạng.

![Biểu mẫu liên quan đến nhật ký kiểm toán (1)](images/AuditLogDetailForm.png)

<a id="chuc-nang-19"></a>

## 19 · Quản lý card và menu chức năng — 功能卡管理

**Khi dùng.** Quản trị ứng dụng có yêu cầu đổi cây menu, tên, icon, trạng thái, thứ tự hoặc đích điều hướng. Bước **D4**.

![Quản lý card và menu chức năng — 功能卡管理](images/FunctionManagementView.png)

1. Kiểm tra vị trí của chức năng trong cây. Chọn **新增功能** hoặc mở bản ghi hiện có để sửa.
2. Điền hoặc kiểm tra **功能代碼**, **顯示名稱**, **所屬群組**, **導覽目標**, **功能圖示**, **排序** và **開發狀態**. Với nút nhóm, dùng lựa chọn nhóm không mở màn hình; với chức năng, chọn đúng đích điều hướng.
3. Kiểm tra **顯示於主畫面或模組選單** và **啟用此功能**, chọn **儲存**. Rà lại ma trận quyền của vai trò và kiểm thử card/mục con bằng tài khoản đại diện.
4. Chỉ chọn **刪除** khi có phê duyệt. Rà cấu trúc con và người dùng bị ảnh hưởng trước khi xác nhận.

**Kết quả và xử lý lỗi.** Card và cây menu đúng cấu hình, tài khoản đại diện mở được đúng màn hình. Trạng thái card giúp nhận biết tiến độ triển khai của chức năng.

![Biểu mẫu liên quan đến quản lý card và menu chức năng (1)](images/FunctionEditForm.png)

<a id="chuc-nang-20"></a>

## 20 · Tham số hệ thống — 系統參數

**Khi dùng.** Quản trị ứng dụng có mã tham số, giá trị mới, căn cứ phê duyệt và giá trị trước thay đổi. Bước **D4**.

![Tham số hệ thống — 系統參數](images/SystemSettingManagementView.png)

1. Tải danh sách bằng **重新載入** rồi tìm đúng tham số. Nhấp phải → **編輯參數** khi lệnh khả dụng.
2. Xác nhận tên/mã và kiểu giá trị. Điền giá trị theo trường ứng dụng cho phép rồi chọn **儲存**.
3. Mở lại tham số và vận hành thử màn hình liên quan. Lưu giá trị trước/sau, thời điểm và kết quả kiểm tra.

**Kết quả và xử lý lỗi.** Giá trị lưu khớp yêu cầu. Với dòng không sửa được hoặc lưu thất bại, kiểm tra quyền và quy định giá trị trước khi thử lại.

![Biểu mẫu liên quan đến tham số hệ thống (1)](images/SystemSettingEditForm.png)

<a id="chuc-nang-21"></a>

## 21 · Trạng thái hệ thống — 系統狀態

**Khi dùng.** Quản trị ứng dụng cần kiểm tra khi có lỗi kết nối hoặc tệp. Bước **D5**.

![Trạng thái hệ thống — 系統狀態](images/SystemHealthView.png)

1. Vào **系統狀態** → **重新檢查**. Đọc từng mục kiểm tra, trạng thái và thông tin lỗi.
2. Ghi thời điểm, môi trường đang chạy, mục lỗi và ảnh đã loại bỏ dữ liệu nhạy cảm. Đối chiếu lỗi ứng dụng với **稽核記錄** hoặc log cục bộ khi có quyền.
3. Sau khi đầu mối hỗ trợ xử lý, chạy **重新檢查**. Xác minh lại chính tác vụ bị lỗi và ghi kết quả vào yêu cầu hỗ trợ.

**Kết quả và xử lý lỗi.** Tình trạng kiểm tra được ghi lại theo từng mục. Khi dấu hiệu vẫn còn, đính kèm thông báo mới và thời điểm tái diễn cho đầu mối xử lý.

<a id="chuc-nang-22"></a>

## 22 · Thiết lập bảo mật đăng nhập — 帳號安全設定

**Khi dùng.** Quản trị ứng dụng có phê duyệt thay đổi chính sách khóa tài khoản ứng dụng. Bước **D1, D4**.

![Thiết lập bảo mật đăng nhập — 帳號安全設定](images/AuthenticationPolicyForm.png)

1. Trong **使用者管理**, chọn **帳號安全設定**.
2. Đối chiếu **登入失敗次數上限** và **帳號鎖定時間（分鐘）** với yêu cầu. Nhập giá trị và chọn **儲存**.
3. Mở lại để kiểm tra hai giá trị. Kiểm thử trên tài khoản thử nghiệm theo quy trình được duyệt, lưu kết quả và ghi thay đổi.

**Kết quả và xử lý lỗi.** Chính sách khóa đăng nhập ứng dụng cập nhật. Mật khẩu domain do hệ thống domain công ty quản lý.

## Các thao tác tài khoản trong 使用者管理

Tìm đúng UserId, nhấp phải dòng nhân viên và đối chiếu người phê duyệt trước khi xác nhận.

| Lệnh | Khi dùng và cách xử lý | Kết quả cần kiểm |
|---|---|---|
| **停用人員** | Khi có yêu cầu ngừng hồ sơ và quyền đăng nhập. Xác nhận tên và mã nhân viên trong hộp thoại. | Hồ sơ và tài khoản đăng nhập đều ở trạng thái ngừng. |
| **停用登入帳號** / **啟用登入帳號** | Khi cần khóa hoặc mở đăng nhập ứng dụng theo yêu cầu. Đối chiếu trạng thái nhân sự trước khi xác nhận. | Quyền đăng nhập thay đổi theo yêu cầu. Kiểm tra riêng trạng thái làm việc. |
| **解除帳號鎖定** | Khi tài khoản bị khóa vì lỗi đăng nhập và đủ điều kiện mở khóa. | Trạng thái khóa và bộ đếm đăng nhập sai được xử lý, kiểm thử lại theo yêu cầu. |
| **撤銷登入工作階段** | Khi cần buộc phiên hiện tại kết thúc, chẳng hạn khi thu hồi truy cập hoặc có sự cố. | Trong chu kỳ kiểm tra phiên của ứng dụng, người dùng được yêu cầu đăng nhập lại. |
| **設定人員權限** / **檢視人員權限** | Khi cần thay đổi nhóm hoặc chỉ xác minh quyền, theo quyền tài khoản quản trị. | Đối chiếu nhóm, quyền và kết quả sau đăng nhập lại theo mục 15. |
