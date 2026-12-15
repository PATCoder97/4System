# SOP vận hành Winform4System tại FHS

## Tra cứu theo chức năng

Mở từng mục để xem điều kiện bắt đầu, các bước bấm nút, ảnh màn hình và cách kiểm tra kết quả. Ảnh lấy từ giao diện chạy cục bộ với phiên minh họa. Khi triển khai, đối chiếu lại nhóm, quyền và tên menu của FHS.

| Mục | Chức năng | Tên trên giao diện |
|---|---|---|
| 01 | [Đăng nhập](SOP-Winform4System/01-Dang-nhap-va-dieu-huong.md#chuc-nang-01) | 登入 |
| 02 | [Màn hình chính và đăng xuất](SOP-Winform4System/01-Dang-nhap-va-dieu-huong.md#chuc-nang-02) | 主畫面／登出 |
| 03 | [Danh mục phụ tùng](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-03) | 備品資料 |
| 04 | [Quản lý khu vực](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-04) | 區域管理 |
| 05 | [Quản lý thiết bị](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-05) | 設備管理 |
| 06 | [Tra cứu lịch sử nhập xuất](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-06) | 進出庫管理 |
| 07 | [Kiểm kê và xử lý chênh lệch](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-07) | 複盤作業 |
| 08 | [Công việc thu hồi của tôi](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-08) | 我的回收作業 |
| 09 | [Quản lý đợt kiểm kê](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-09) | 盤點批次 |
| 10 | [Tính chi phí theo kỳ](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-10) | 成本計算 |
| 11 | [Quản lý thu hồi và báo phế](SOP-Winform4System/02-Kho-phu-tung.md#chuc-nang-11) | 回收管理 |
| 12 | [Hồ sơ nhân viên và tài khoản](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-12) | 使用者管理 |
| 13 | [Quản lý bộ phận](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-13) | 部門管理 |
| 14 | [Quản lý chức danh](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-14) | 職稱管理 |
| 15 | [Gán và thu hồi quyền nhân viên](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-15) | 人員權限 |
| 16 | [Quản lý nhóm bảo mật](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-16) | 安全性群組管理 |
| 17 | [Quản lý vai trò và ma trận quyền](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-17) | 角色與權限管理 |
| 18 | [Nhật ký kiểm toán](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-18) | 稽核記錄 |
| 19 | [Quản lý card và menu chức năng](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-19) | 功能卡管理 |
| 20 | [Tham số hệ thống](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-20) | 系統參數 |
| 21 | [Trạng thái hệ thống](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-21) | 系統狀態 |
| 22 | [Thiết lập bảo mật đăng nhập](SOP-Winform4System/03-Quan-tri-he-thong.md#chuc-nang-22) | 帳號安全設定 |

## 1. Thông tin kiểm soát tài liệu

| Mục | Giá trị |
|---|---|
| Đơn vị | FHS |
| Mã tài liệu đề xuất | SOP-FHS-W4S-001 |
| Phiên bản và trạng thái | 0.2 · Dự thảo |
| Ngày soạn | 15/12/2026 |
| Ngày ban hành | Chờ phê duyệt |
| Chủ quy trình và người duyệt | FHS xác nhận đầu mối được giao phụ trách ứng dụng và người có thẩm quyền ban hành |
| Rà soát | Mỗi 6 tháng kể từ ngày ban hành và khi thay đổi luồng nghiệp vụ hoặc phân quyền |

## 2. Mục đích

Hướng dẫn nhân viên FHS đăng nhập, ghi nhận và đối chiếu giao dịch phụ tùng, theo dõi kiểm kê và thu hồi, đồng thời giúp quản trị viên cấp quyền, xử lý sự cố và lưu bằng chứng vận hành.

## 3. Phạm vi áp dụng

Áp dụng cho hai module **機邊庫** (kho phụ tùng cạnh máy) và **系統管理** (quản trị hệ thống) trong Winform4System. SOP bao quát thao tác trên ứng dụng và bàn giao giữa người dùng, quản lý kho, nhân sự và quản trị ứng dụng. Các chức danh trong tài liệu là vai trò vận hành đề xuất. FHS xác nhận tên bộ phận và người phụ trách trước khi ban hành.

Quy trình bắt đầu khi phát sinh một trong các sự kiện sau: nhận ca hoặc cần sử dụng ứng dụng, có chứng từ kho, có kế hoạch kiểm kê đến hạn, phát sinh xử lý vật tư cũ, có yêu cầu thay đổi tài khoản/quyền, hoặc phát hiện sự cố hệ thống. Đường dẫn menu dùng tên tiếng Trung phồn thể trong mã nguồn và cấu hình mặc định. Vị trí và tên hiển thị có thể thay đổi theo cấu hình **功能卡管理** tại FHS.

## 4. Định nghĩa và thuật ngữ

| Thuật ngữ | Diễn giải |
|---|---|
| UserId | Mã nhân viên kiêm tài khoản đăng nhập, gồm `VNW` và đúng 7 chữ số. |
| 課庫 / 機邊庫 | Kho bộ phận / kho cạnh máy. Hai kho có số dư riêng. |
| 區域 / 料位 | Khu vực quản lý tồn kho / vị trí để vật tư. Chọn đúng kho và khu vực khi ghi giao dịch. |
| 收料 / 領用 / 轉庫 / 調撥 | Nhận hàng / xuất cấp dùng / chuyển vị trí kho / nhận điều phối. **調撥** ghi tăng số lượng tại nơi nhận trong ứng dụng. |
| 盤點批次 / 複盤作業 | Màn hình quản lý đợt kiểm kê / màn hình thực hiện và cập nhật kết quả kiểm kê. |
| 報廢 / 回收入庫 | Hai phương án xử lý vật tư cũ: báo phế hoặc nhập lại kho. |
| Nhóm bảo mật / vai trò / permission | Người dùng tham gia nhóm. Nhóm nhận vai trò. Vai trò tập hợp các quyền mở màn hình và thao tác nghiệp vụ. |
| Chứng từ | Phiếu, biên bản hoặc yêu cầu có thể truy vết theo quy định FHS. |

## 5. Tài liệu tham chiếu

- [README Winform4System](../README.md) và [Hướng dẫn cấu hình chức năng và quyền hạn](../EMPLOYEE_AUTHORIZATION_GUIDE.md).
- [Đối chiếu kho theo khu vực](../specs/001-warehouse-areas/quickstart.md) và [kiểm tra hồ sơ nhân viên](../specs/002-employee-profile-details/quickstart.md).
- [Danh mục màn hình](../Winform4System.Core/Models/FunctionCatalog.cs), [mã giao diện](../Winform4System/Forms) và [mã xử lý nghiệp vụ](../Winform4System.Business/Services).
- [Skill sop-writer](https://github.com/duong-edu/major-skills/blob/main/sop-writer/SKILL.md).
- Chứng từ kho, kế hoạch kiểm kê, hồ sơ báo phế và phiếu yêu cầu phân quyền của FHS theo biểu mẫu nội bộ được duyệt.

## 6. Quy trình chi tiết

Các mốc thời gian dưới đây là đề xuất để đo thử, tính theo phút (`p`). Thời gian chờ phê duyệt, di chuyển vật tư hoặc thực hiện kiểm kê vật lý được ghi riêng.

### Đăng nhập và kết thúc phiên

| STT | Hành động | Người thực hiện | Đầu vào | Đầu ra | Thời gian | Kiểm soát |
|---|---|---|---|---|---|---|
| A1 | Mở Winform4System, nhập mã nhân viên và mật khẩu domain, chọn **登入**. Kiểm tra tên hiển thị và mở module cần làm. | Người dùng | Tài khoản domain và quyền truy cập ứng dụng | Đúng tài khoản, thấy module được cấp | ≤ 2p | Khi không đăng nhập được, ghi thông báo và chuyển D5. Giữ kín mật khẩu. |
| A2 | Kết thúc ca hoặc trước khi bàn giao máy, chọn **登出**. | Người dùng | Các thay đổi cần giữ đã được lưu | Phiên làm việc kết thúc | ≤ 1p | Xác nhận ứng dụng đã quay về màn hình đăng nhập hoặc kết thúc phiên. |

### Vận hành kho phụ tùng

| STT | Hành động | Người thực hiện | Đầu vào | Đầu ra | Thời gian | Kiểm soát |
|---|---|---|---|---|---|---|
| B1 | Mở **區域管理**, **設備管理** hoặc **備品資料** để tra danh mục. Cập nhật khu vực, thiết bị, vật tư, ảnh, giá hoặc vật tư thay thế khi có yêu cầu và quyền tương ứng. | Nhân viên kho | Mã bộ phận, khu vực, thiết bị, vật tư và thông tin được duyệt | Danh mục đã mở lại và đối chiếu | ≤ 10p/mục | Với vật tư thay thế, kiểm tra hướng liên kết qua **查看替代鏈**. Chọn đúng bộ phận và khu vực trước khi xem số dư. |
| B2 | Vào **備品資料**, lọc bộ phận và khu vực, nhấp phải đúng mã vật tư. Chọn **收料** để nhận hàng, **領用** để xuất cấp dùng, **轉庫** để chuyển kho, hoặc **調撥** để nhận điều phối. Kiểm tra số lượng, kho/khu vực nguồn hoặc đích theo biểu mẫu, sau đó chọn **確認**. | Nhân viên kho | Chứng từ và số lượng thực tế, vật tư hoạt động, kho/khu vực nguồn hoặc đích | Giao dịch đã ghi nhận | ≤ 5p/giao dịch | **領用** dùng nguồn, **收料** và **調撥** dùng đích, **轉庫** dùng cả hai. Kiểm tra tồn nguồn và bảo đảm vị trí nguồn khác đích khi chuyển. |
| B3 | Mở **進出庫管理** để tìm giao dịch theo bộ phận, kỳ và mã vật tư. Đối chiếu số lượng, kho và số dư sau giao dịch với chứng từ. Nếu cần, làm mới bằng **刷新** rồi xuất bằng **出表** khi có quyền. | Nhân viên kho | Giao dịch, chứng từ và bộ lọc | Giao dịch khớp hoặc sai lệch đã được ghi nhận | ≤ 5p/giao dịch | Nếu kết quả lưu chưa rõ, tra lịch sử trước khi nhập lại. Chuyển sai lệch cho quản lý kho xem xét trước khi ghi giao dịch điều chỉnh. |
| B4 | Mở **成本計算**, chọn **檢查**, nhập khoảng ngày trong **選時間** và kiểm tra tổng tiền của các giao dịch xuất trong kỳ. Chọn **出表** nếu cần phát hành báo cáo nội bộ. | Quản lý kho | Kỳ cần báo cáo, giao dịch và đơn giá đã đối chiếu | Báo cáo chi phí hoặc danh sách sai lệch | ≤ 20p/kỳ | Chỉ chuyển báo cáo cho người nhận được phép. Lưu kỳ và bộ lọc cùng báo cáo. |

### Kiểm kê và thu hồi

| STT | Hành động | Người thực hiện | Đầu vào | Đầu ra | Thời gian | Kiểm soát |
|---|---|---|---|---|---|---|
| C1 | Vào **盤點批次** → **新增**, nhập tên đợt và xác nhận. Mở đợt để kiểm tra phạm vi hiển thị. Khi cần, dùng **延時提醒** hoặc **取消批次** trên đúng đợt. | Quản lý kho | Kế hoạch kiểm kê, phạm vi và ngày nhắc | Đợt kiểm kê có tên và ngày nhắc phù hợp | ≤ 10p/đợt | Ngày nhắc mặc định là 15 ngày sau khi tạo. Lệnh tạo chỉ lưu thông tin đợt. Nếu chưa có dòng vật tư, chuyển quản trị ứng dụng kiểm tra nguồn danh sách kiểm kê của FHS trước khi bàn giao. Ghi lý do nếu hủy đợt. |
| C2 | Vào **複盤作業**, chọn đợt đã giao, nhấp phải **下載盤點表**. Đếm thực tế, điền số liệu và giải thích chênh lệch theo mẫu, rồi dùng **上傳盤點表** trên đúng đợt. Tải lại và xác nhận kết quả từng dòng. | Người kiểm kê | Đợt được giao, mẫu tải từ ứng dụng và số đếm thực tế | Các dòng được cập nhật hoặc lỗi được ghi nhận | ≤ 15p/tệp, chưa gồm đếm thực tế | Dùng đúng mẫu và đúng chế độ người được phân công hoặc đại diện khi có quyền. Chuyển dòng lỗi cho quản lý kho. |
| C3 | Mở lại đợt trong **盤點批次**, đối chiếu **原本數量** với **盤點數量**, xem ảnh khi có và kiểm tra trạng thái. Ghi nhận chênh lệch và kết quả xử lý. | Quản lý kho | Kết quả đếm, giải trình và ảnh nếu có | Hồ sơ đối chiếu đợt và danh sách việc còn mở | ≤ 20p/đợt | Đối chiếu cả các dòng vật tư và trạng thái **已完成** trước khi ghi nhận kết thúc. |
| C4 | Khi cấp vật tư mới cần xử lý vật tư cũ, chọn **領用** tại **備品資料**, khai phương án **報廢** hoặc **回收入庫**. Với báo phế, chọn người xử lý và ngày dự kiến. Với nhập lại, chọn kho nhận. Xác nhận và tra phiếu. | Nhân viên kho | Chứng từ cấp dùng và phương án xử lý vật tư cũ được duyệt | Phiếu thu hồi gắn với giao dịch cấp dùng | ≤ 10p/phiếu | Đối chiếu phiếu nhập của nhánh **回收入庫** với giao dịch phát sinh khi lưu. Bàn giao mã phiếu và ngày dự kiến cho người được giao với **報廢**. |
| C5 | Trong **我的回收作業**, mở phiếu báo phế được giao, tra hướng dẫn nếu có và tải chứng minh qua **上傳證明**. Kiểm tra phiếu chuyển sang **待管理確認**. | Người xử lý thu hồi | Phiếu **已安排**, ngày xử lý thực tế và ít nhất một tệp chứng minh hợp lệ | Phiếu chờ xác nhận và bằng chứng đính kèm | ≤ 10p/phiếu | Khớp mã phiếu với tệp và ngày thực tế. Chuyển sự cố tệp theo D5. |
| C6 | Trong **回收管理**, mở đúng phiếu báo phế, dùng **查看證明** để đối chiếu, rồi chọn **確認完成** khi đủ điều kiện. Với nhập lại kho, kiểm tra phiếu và giao dịch nhập tại kho nhận. | Quản lý kho hoặc người lập phiếu có quyền | Phiếu báo phế chờ xác nhận kèm tệp, hoặc phiếu nhập lại kèm giao dịch | Báo phế **已完成** hoặc tồn nhập lại đã được đối chiếu | ≤ 10p/phiếu | Nếu thiếu bằng chứng, yêu cầu bổ sung. Chỉ dùng **取消單** với phiếu báo phế chưa hoàn tất và khi quyền thao tác, trạng thái phiếu, hồ sơ FHS cho phép. |

### Quản trị hệ thống

| STT | Hành động | Người thực hiện | Đầu vào | Đầu ra | Thời gian | Kiểm soát |
|---|---|---|---|---|---|---|
| D1 | Xác minh yêu cầu tạo, đổi hoặc thu hồi quyền. Nếu thiếu danh mục, cập nhật **部門管理** và **職稱管理**. Mở **使用者管理** để đối chiếu hoặc cập nhật hồ sơ và trạng thái đăng nhập. | Quản trị ứng dụng | Yêu cầu được duyệt, UserId, bộ phận, chức danh | Hồ sơ và trạng thái phù hợp với yêu cầu | ≤ 15p/yêu cầu | Xác nhận đúng UserId trước khi sửa, tắt tài khoản hoặc thu hồi phiên. Hạn chế truy cập thông tin cá nhân. |
| D2 | Trong **角色與權限管理** → **權限矩陣**, rà quyền cần cấp và tái sử dụng vai trò phù hợp khi có. Trong **安全性群組管理** → **指派角色**, gán vai trò cho nhóm. | Quản trị ứng dụng | Phạm vi truy cập đã duyệt, các vai trò và nhóm hiện hành | Nhóm liên kết đúng vai trò và quyền | ≤ 20p/yêu cầu | Rà **受影響群組** và **受影響人員** trước khi sửa vai trò dùng chung. Kiểm tra quyền menu, module gốc và thao tác. |
| D3 | Vào **人員權限**, nhấp phải nhân viên → **設定人員權限** → chọn hoặc gỡ nhóm → **儲存群組設定**. Yêu cầu đăng nhập lại và đối chiếu quyền thực tế với yêu cầu. | Quản trị ứng dụng | UserId, nhóm cần thêm/gỡ và thời hạn nếu áp dụng | Quyền đã cập nhật và có kết quả xác minh | ≤ 15p/yêu cầu | Quyền là hợp của các nhóm có hiệu lực. Khi thu hồi, rà mọi nhóm cấp cùng quyền. Nếu nghỉ việc, thực hiện trạng thái tài khoản theo D1. |
| D4 | Khi có yêu cầu cấu hình, dùng **功能卡管理** để quản lý hiển thị menu và **系統參數** để cập nhật tham số được duyệt. Kiểm tra kết quả trên tài khoản đại diện và lưu giá trị trước/sau. | Quản trị ứng dụng | Yêu cầu thay đổi, phạm vi tác động và cấu hình hiện tại | Cấu hình có thể truy vết, kết quả đã đối chiếu | ≤ 30p/thay đổi | Cấu hình hiển thị menu và quyền truy cập được kiểm tra riêng. |
| D5 | Thu thập thời điểm, thông báo, phiên bản ứng dụng và mã bản ghi. Mở **系統狀態** → **重新檢查** và xem **稽核記錄** nếu có quyền. Xử lý hoặc chuyển sự cố cho đơn vị hỗ trợ, rồi kiểm tra lại. | Quản trị ứng dụng | Báo lỗi có thể truy vết, mã yêu cầu nếu có | Biên nhận sự cố, tình trạng xử lý và kết quả kiểm tra lại | ≤ 15p tiếp nhận | Ẩn dữ liệu cá nhân khi gửi ảnh lỗi. Khi lỗi tải lên hoặc lỗi lưu, kiểm tra trạng thái bản ghi trước khi thử lại. |

## 7. Ma trận RACI

R thực hiện. A chịu trách nhiệm cuối cùng. C được tham vấn. I được thông báo. R/A biểu thị cùng một vai trò vừa làm vừa chịu trách nhiệm. Dấu gạch ngang biểu thị vai trò không tham gia. Các vai trò dưới đây là đề xuất của bản dự thảo và cần FHS xác nhận.

| STT | Người dùng | Nhân viên kho | Quản lý kho | Người kiểm kê/thu hồi | Nhân sự | Quản trị ứng dụng | Chủ quy trình |
|---|---|---|---|---|---|---|---|
| A1 | R | – | – | – | – | C | A |
| A2 | R | – | – | – | – | – | A |
| B1 | – | R | A | – | – | C | – |
| B2 | – | R | A | – | – | – | – |
| B3 | – | R | A | – | – | C | – |
| B4 | – | C | R/A | – | – | – | I |
| C1 | – | C | R/A | I | – | – | – |
| C2 | – | C | A | R | – | C | – |
| C3 | – | C | R/A | C | – | – | I |
| C4 | – | R | A | I | – | – | – |
| C5 | – | C | A | R | – | – | – |
| C6 | – | R | A | C | – | – | I |
| D1 | I | – | – | – | C | R | A |
| D2 | – | – | C | – | C | R | A |
| D3 | C | – | – | – | I | R | A |
| D4 | I | – | C | – | – | R | A |
| D5 | C | C | I | – | – | R | A |

Ở C6, quản lý kho cũng có thể trực tiếp thực hiện khi được cấp quyền. Dòng R trong ma trận thể hiện phân công mặc định cho nhân viên kho khi người lập phiếu được phép xác nhận.

## 8. KPI và cách đo

Các ngưỡng dưới đây là đề xuất. Chủ quy trình xác nhận chỉ tiêu, thời điểm bắt đầu áp dụng và nơi lưu số liệu. Kỳ có mẫu số bằng 0 ghi “Không phát sinh”. Khi cần dữ liệu ngoài ứng dụng, lấy từ chứng từ hoặc sổ theo dõi của FHS.

| Chỉ số | Cách tính và nguồn | Kỳ đo | Mục tiêu đề xuất | Người tổng hợp |
|---|---|---|---|---|
| Tỷ lệ giao dịch kho khớp chứng từ | Số giao dịch mẫu khớp mã vật tư, kho/khu vực và số lượng chia cho số mẫu đã kiểm tra × 100. Dùng chứng từ và lịch sử giao dịch. | Tháng | ≥ 99% | Quản lý kho |
| Tỷ lệ đợt kiểm kê đúng hạn | Số đợt đến hạn đạt **已完成** trước hoặc trong ngày hạn chia cho số đợt đến hạn còn hiệu lực × 100. Dùng kế hoạch và kết quả kiểm kê. | Tháng | ≥ 95% | Quản lý kho |
| Tỷ lệ báo phế hoàn thành có chứng minh | Số phiếu báo phế **已完成** có tệp chứng minh hợp lệ chia cho số phiếu báo phế **已完成** được đối chiếu × 100. | Tháng | 100% | Quản lý kho |
| Tỷ lệ yêu cầu quyền có xác minh | Số yêu cầu đã xử lý có phê duyệt và kết quả kiểm quyền chia cho tổng yêu cầu quyền đã xử lý × 100. Dùng phiếu yêu cầu và kết quả đăng nhập lại. | Tháng | 100% | Quản trị ứng dụng |
| Thời gian tiếp nhận sự cố | Trung vị số phút làm việc từ lúc ghi nhận báo lỗi đến lúc xác nhận đã tiếp nhận. Dùng sổ sự cố. | Tháng | ≤ 15 phút | Quản trị ứng dụng |

## 9. Rủi ro và biện pháp kiểm soát

| Tình huống | Cách xử lý và bằng chứng |
|---|---|
| Ghi sai mã, kho hoặc khu vực | Dò lịch sử **進出庫管理** với chứng từ và tồn thực tế. Ghi lại mã giao dịch, sai lệch và xác nhận của quản lý kho trước khi điều chỉnh. |
| Không rõ ứng dụng đã lưu hay chưa | Làm mới và tìm giao dịch/phiếu theo mã, thời điểm, số lượng. Chỉ thử lại sau khi xác minh bản ghi chưa phát sinh. |
| Kết quả kiểm kê lệch tồn | Kiểm tra lại vật tư, vị trí và số đếm. Lưu giải trình, ảnh khi có và quyết định xử lý theo FHS. |
| Phiếu báo phế chưa có tệp hợp lệ | Đối chiếu tại **查看證明**, yêu cầu bổ sung và xác nhận khi phiếu đúng trạng thái. |
| Đã gán nhóm nhưng menu chưa xuất hiện hoặc quyền vẫn còn sau thu hồi | Kiểm tra tài khoản, phiên đăng nhập, hiệu lực liên kết, nhóm/vai trò, quyền riêng của màn hình, điều kiện module gốc và cấu hình hiển thị. Ghi kết quả thử lại. |
| Mất kết nối domain, dữ liệu hoặc dịch vụ tệp | Ghi thời điểm và thông báo. Chuyển đầu mối quản trị ứng dụng theo D5 và đối chiếu nghiệp vụ sau khi khôi phục. |
| Lộ dữ liệu hồ sơ hoặc báo cáo | Rà người nhận, quyền truy cập và nội dung trước khi xuất hoặc gửi. Lưu bằng chứng tại nơi được FHS phân quyền theo quy định lưu hồ sơ. |

## 10. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Phê duyệt |
|---|---|---|---|
| 0.1 | 15/12/2026 | Lập dự thảo SOP cho FHS từ mã nguồn, cấu hình mặc định và tài liệu dự án. | Chờ xác nhận |
| 0.2 | 15/12/2026 | Bổ sung hướng dẫn theo từng chức năng, các lệnh con và ảnh giao diện từ bản ứng dụng chạy cục bộ. | Chờ xác nhận |

Trước khi ban hành, chủ quy trình xác nhận mã tài liệu, phân công, thời gian chuẩn và KPI. Đại diện kho và quản trị ứng dụng chạy thử trên môi trường của FHS theo các bước A1–D5, đối chiếu nhãn và quyền với cấu hình triển khai, rồi ghi ngày duyệt, ngày ban hành và ngày rà soát tiếp theo.
