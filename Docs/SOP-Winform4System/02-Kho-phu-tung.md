# Kho phụ tùng — 機邊庫

> Ảnh lấy từ giao diện Winform4System chạy cục bộ ở chế độ xem mẫu. Danh sách có thể trống và màn hình chính dùng tài khoản minh họa. Dữ liệu, quyền, tên nhóm và vị trí menu thực tế phụ thuộc cấu hình FHS. Các mã A–D dẫn tới bước, thời gian chuẩn, KPI và ma trận RACI trong [SOP tổng](../SOP_FHS-W4S-001_Van-hanh-Winform4System.md).

![Điều hướng module kho phụ tùng, gồm các mục quản lý](images/SparePartForm.png)

<a id="chuc-nang-03"></a>

## 03 · Danh mục phụ tùng — 備品資料

**Khi dùng.** Nhân viên kho cần tra cứu, thêm vật tư hoặc đối chiếu tồn. Đầu vào là bộ phận, mã vật tư, khu vực và dữ liệu danh mục đã duyệt. Bước **B1–B3**.

![Danh mục phụ tùng — 備品資料](images/SparePartMaterialView.png)

1. Chọn **單位** (bộ phận) và **區域** khi cần xem riêng một khu. Tìm theo **材料編號** hoặc **品名規格** ở hàng lọc. Đọc riêng tồn **課庫數量** và **機邊庫數量**. Khi lọc khu vực, tiêu đề hai cột tồn hiển thị theo khu.
2. Để tạo mới, chọn **新增**, nhập mã, tên/quy cách, bộ phận, đơn vị tính và các trường bắt buộc trên biểu mẫu, chọn **確認** rồi tìm lại mã sau khi làm mới.
3. Để kiểm tra một mã đã có, nhấp phải → **查看資訊**. Kiểm tra dữ liệu rồi dùng **編輯** khi có quyền và yêu cầu đã duyệt. Với mã cần ngừng sử dụng hoặc khôi phục, dùng **停用** hoặc **啟用** theo trạng thái.
4. Mở chi tiết dòng để đối chiếu lịch sử giao dịch, giá và thiết bị liên kết. Khi cần báo cáo, chọn **導出表單** và kiểu **依據物料材編**, **依據設備種類** hoặc **低於安全庫存** theo yêu cầu.

**Kết quả và xử lý lỗi.** Mã, bộ phận, tồn theo kho/khu và dữ liệu hiển thị phù hợp. Nếu mã vắng mặt, kiểm tra bộ lọc, trạng thái và việc mã đang xuất hiện trong đợt kiểm kê.

![Biểu mẫu liên quan đến danh mục phụ tùng (1)](images/SparePartMaterialForm.png)

<a id="chuc-nang-04"></a>

## 04 · Quản lý khu vực — 區域管理

**Khi dùng.** Quản lý kho duy trì khu lưu phụ tùng. Cần xác định bộ phận và khu vực từ danh mục đã duyệt. Bước **B1**.

![Quản lý khu vực — 區域管理](images/SparePartAreaView.png)

1. Chọn **部門**. Đối chiếu khu vực hiện có và tên khu với kho thực tế.
2. Chọn **新增區域** để lập khu mới. Với khu đã có, nhấp phải → **編輯區域**, nhập tên khu và xác nhận.
3. Muốn xóa, nhấp phải → **刪除區域**, đối chiếu lại kho/khu đang sử dụng và chỉ xác nhận khi đủ điều kiện. Tải lại danh mục.
4. Qua **備品資料** và chọn bộ phận vừa sửa. Mở bộ lọc **區域** và kiểm tra tên khu cùng số dư của từng kho.

**Kết quả và xử lý lỗi.** Khu mới hoặc tên mới xuất hiện đúng bộ phận. Nếu hệ thống từ chối xóa khu đang được tham chiếu, ghi lại thông báo và kiểm tra các giao dịch hoặc số dư gắn với khu.

<a id="chuc-nang-05"></a>

## 05 · Quản lý thiết bị — 設備管理

**Khi dùng.** Nhân viên kho hoặc người quản lý thiết bị cần tra thiết bị và phụ tùng gắn với thiết bị. Bước **B1**.

![Quản lý thiết bị — 設備管理](images/SparePartMachineView.png)

1. Chọn **單位**, lọc **設備名稱** hoặc **地點**. Mở chi tiết của dòng thiết bị để xem các phụ tùng liên kết, tồn và chi phí.
2. Dùng **新增** để thêm thiết bị. Điền tên, bộ phận, vị trí và các trường theo biểu mẫu; xác nhận rồi tra lại.
3. Trên dòng đã có, nhấp phải **查看資訊**, kiểm tra đúng thiết bị và dùng **編輯** hoặc **刪除** khi chức năng khả dụng và yêu cầu đã duyệt.
4. Dùng **出表** → **設備清單** hoặc **設備匯總表** khi cần tổng hợp theo thiết bị.

**Kết quả và xử lý lỗi.** Thiết bị xuất hiện đúng bộ phận và vị trí. Kiểm tra chi tiết phụ tùng trước khi kết luận thiết bị chưa có liên kết.

![Biểu mẫu liên quan đến quản lý thiết bị (1)](images/SparePartMachineForm.png)

<a id="chuc-nang-06"></a>

## 06 · Tra cứu lịch sử nhập xuất — 進出庫管理

**Khi dùng.** Nhân viên kho cần xác minh đã ghi giao dịch hoặc đối chiếu số dư sau thao tác. Bước **B3**.

![Tra cứu lịch sử nhập xuất — 進出庫管理](images/SparePartTransactionView.png)

1. Chọn **單位**, tìm **材料編號**. Dùng hàng lọc và cột **時期** để giới hạn ngày nếu cần.
2. Kiểm tra **倉庫**, **事件**, **數量**, **數量後**, **經辦人** và **備註**. Với chuyển kho, kiểm tra phát sinh ở cả nguồn và đích.
3. Dùng **刷新** nếu vừa ghi giao dịch ở tab khác. Chọn **出表** khi cần đối chiếu bằng Excel và có quyền.

**Kết quả và xử lý lỗi.** Có dòng khớp chứng từ hoặc ghi nhận sai lệch. Tra lịch sử trước khi nhập lại giao dịch có kết quả lưu chưa rõ.

<a id="chuc-nang-07"></a>

## 07 · Kiểm kê và xử lý chênh lệch — 複盤作業

**Khi dùng.** Người kiểm kê có đợt đã giao, bộ phận và danh sách vật tư thuộc phạm vi. Bước **C2**.

![Kiểm kê và xử lý chênh lệch — 複盤作業](images/SparePartRecheckView.png)

1. Chọn **單位**, mở đúng đợt và đối chiếu danh sách vật tư. Nhấp phải đợt → **下載盤點表**. Dùng mục **代理** hoặc **管理** chỉ khi được hỗ trợ và được phép làm thay.
2. Đếm thực tế, điền kết quả trong mẫu tải về; giữ cấu trúc mẫu. Nếu đợt chuyển sang xử lý chênh lệch, dùng mẫu **下載異常表**, nhập số đếm và giải trình. Dùng thư mục ảnh đi kèm mẫu khi luồng có yêu cầu ảnh.
3. Nhấp phải đúng đợt → **上傳盤點表** hoặc **上傳異常表** tương ứng. Kiểm tra thông báo nhập, làm mới và đối chiếu **盤點數量**, **完成狀態**, **異常說明**; dùng **查看圖片** trên dòng có ảnh.

**Kết quả và xử lý lỗi.** Kết quả từng vật tư được cập nhật và chênh lệch được giải trình. Đợt đã hủy không tải hoặc nộp mẫu được; nếu thiếu danh sách, kiểm tra đợt, bộ phận, người quản lý vật tư và phạm vi quyền.

<a id="chuc-nang-08"></a>

## 08 · Công việc thu hồi của tôi — 我的回收作業

**Khi dùng.** Người xử lý có phiếu báo phế được giao, ngày thực hiện và tệp chứng minh. Bước **C5**.

![Công việc thu hồi của tôi — 我的回收作業](images/SparePartRecoveryTaskView.png)

1. Lọc **狀態**, khoảng ngày nếu cần, tìm đúng **單號**. Mở **查看領用** để đối chiếu nghiệp vụ xuất liên quan hoặc **下載指引** để lấy tài liệu hướng dẫn.
2. Nếu cần cập nhật lịch ở trạng thái phù hợp, chọn **更新日期**, chỉnh ngày và lưu.
3. Chọn **上傳證明**, nhập ngày thực tế, ghi chú kết quả nếu cần, thêm tệp rồi xác nhận. Mở **查看證明** để kiểm lại tệp của đúng phiếu.

**Kết quả và xử lý lỗi.** Phiếu báo phế chuyển **待管理確認** khi nộp bằng chứng thành công. Nếu phiếu không xuất hiện, đối chiếu người được giao và bộ lọc. Chỉ thử tải lại sau khi kiểm tra trạng thái phiếu.

![Biểu mẫu liên quan đến công việc thu hồi của tôi (1)](images/SparePartRecoveryEvidenceForm.png)

<a id="chuc-nang-09"></a>

## 09 · Quản lý đợt kiểm kê — 盤點批次

**Khi dùng.** Quản lý kho có kế hoạch đợt, phạm vi vật tư và quyền quản lý kho phù hợp. Bước **C1, C3**.

![Quản lý đợt kiểm kê — 盤點批次](images/SparePartInspectionView.png)

1. Chọn **新增**, nhập tên và xác nhận. Mã hiện tại lưu thông tin đợt và đặt ngày nhắc ban đầu sau 15 ngày; kiểm tra các dòng vật tư đã được chuẩn bị trước khi giao cho người kiểm.
2. Nhấp phải đợt → **延時提醒** để đổi ngày nhắc nếu cần. Khi có quyết định hủy và trạng thái cho phép, chọn **取消批次**, khai lý do và xác nhận đúng đợt.
3. Mở chi tiết đợt, so **原本數量** và **盤點數量**, tra ảnh bằng **查看圖片** nếu có. Chọn **出表** để lưu dữ liệu đối chiếu khi cần.

**Kết quả và xử lý lỗi.** Đợt có phạm vi đã xác nhận, số liệu kiểm kê đã đối chiếu và trạng thái phù hợp. Nếu đợt mới chưa có dòng, chuyển đầu mối quản trị kiểm tra nguồn danh sách. Kiểm tra số dòng thực tế trước khi chốt **已完成**.

<a id="chuc-nang-10"></a>

## 10 · Tính chi phí theo kỳ — 成本計算

**Khi dùng.** Quản lý kho có kỳ báo cáo, giao dịch xuất và dữ liệu đơn giá cần đối chiếu. Bước **B4**.

![Tính chi phí theo kỳ — 成本計算](images/SparePartCostView.png)

1. Chọn **檢查**. Tại hộp **選時間**, chọn ngày bắt đầu và kết thúc rồi xác nhận.
2. Kiểm tra **總金額(VNĐ)** và mở chi tiết theo kho, đơn vị hoặc vật tư. Đối chiếu **材料編號**, **總數量** và **出貨次數** với giao dịch xuất trong kỳ.
3. Chọn **出表** khi cần Excel. Ghi lại kỳ báo cáo trong hồ sơ đối chiếu.

**Kết quả và xử lý lỗi.** Số liệu chi phí theo giao dịch xuất trong kỳ. Nếu có chênh lệch, xác minh lại khoảng ngày, giao dịch xuất và đơn giá trước khi dùng kết quả.

![Biểu mẫu liên quan đến tính chi phí theo kỳ (1)](images/SparePartDateRangeControl.png)

<a id="chuc-nang-11"></a>

## 11 · Quản lý thu hồi và báo phế — 回收管理

**Khi dùng.** Quản lý kho tra phiếu báo phế/nhập lại; cần mã phiếu, chứng từ xuất và tệp kết quả nếu đã nộp. Bước **C4–C6**.

![Quản lý thu hồi và báo phế — 回收管理](images/SparePartRecoveryView.png)

1. Lọc **單位**, **狀態**, **經辦** và từ ngày **起** đến ngày **迄** khi cần. Kiểm tra **單號**, mã mới, mã cũ, phương án và số lượng.
2. Chọn **查看領用** để đối chiếu phiếu xuất. Dùng **管理指引** để quản lý tệp hướng dẫn của nghiệp vụ khi được phép.
3. Với báo phế **待管理確認**, chọn **查看證明**. Nếu đã đủ tệp hợp lệ, chọn **確認完成** theo quyền quản lý hoặc quyền của người lập phiếu có thể truy cập màn hình. Nếu phiếu báo phế còn được hủy và đã được duyệt, dùng **取消單**.
4. Với **回收入庫**, tra kho nhận và đối chiếu giao dịch nhập phát sinh khi lưu phiếu cấp dùng.

**Kết quả và xử lý lỗi.** Báo phế hoàn thành chuyển **已完成**. Nếu thiếu bằng chứng hoặc chưa đúng trạng thái, hoàn thiện hồ sơ trước khi xác nhận.

![Biểu mẫu liên quan đến quản lý thu hồi và báo phế (1)](images/SparePartRecoveryGuideForm.png)

## Các lệnh theo dòng trong 備品資料

Mỗi giao dịch bật nhóm trường tương ứng với loại nghiệp vụ. Ảnh chụp bên dưới dùng chế độ minh họa với danh sách kho trống và nút xác nhận vô hiệu.

### Nhận hàng — 收料

![Nhận hàng với kho đích, số lượng, đơn giá mới và hạn dùng](images/SparePartTransactionForm-receive.png)

1. Từ **備品資料**, chọn bộ phận/khu vực, nhấp phải đúng mã → **收料**. Hộp thao tác có thể dùng chữ **收貨**.
2. Chọn **收貨倉庫**, nhập **事件數量**, **新單價** và hạn dùng nếu có trên chứng từ. Xác nhận đúng vị trí và chọn **確認**.
3. Kiểm tra giao dịch nhập và số dư kho đích. Đối chiếu lịch sử đơn giá và hạn dùng nếu đã nhập.

### Xuất cấp dùng — 領用

![Xuất cấp dùng với kho nguồn, số lượng, ghi chú và lựa chọn xử lý hàng cũ](images/SparePartTransactionForm-issue.png)

1. Nhấp phải mã vật tư → **領用**. Chọn **出貨倉庫** và khu vực, nhập số lượng, ghi **備註** theo chứng từ.
2. Nếu không phát sinh xử lý vật tư cũ, giữ lựa chọn mặc định. Nếu có, chọn **拆出後送報廢** hoặc **拆出後回收入庫** trong **舊品處理**.
3. Với **報廢**, điền **報廢經辦** và **預計日期**, tham khảo **查看報廢指引**. Với **回收入庫**, chọn **回收倉庫**. Chọn **確認**, tra giao dịch xuất và phiếu thu hồi nếu có.
4. Nếu số lượng vượt tồn của vị trí nguồn, kiểm tra số đếm và kho/khu đã chọn trước khi tiếp tục.

![Nhánh báo phế với người xử lý và ngày dự kiến](images/SparePartTransactionForm-scrap.png)

![Nhánh nhập lại với kho thu hồi](images/SparePartTransactionForm-restock.png)

### Chuyển kho — 轉庫

![Chuyển kho với cả nguồn và đích](images/SparePartTransactionForm-transfer.png)

1. Nhấp phải mã vật tư → **轉庫**. Chọn một vị trí nguồn tại **出貨倉庫** và một vị trí đích tại **收貨倉庫**.
2. Xác nhận hai vị trí khác nhau, đủ tồn nguồn và số lượng dương. Nhập ghi chú để đối chiếu rồi chọn **確認**.
3. Trong **進出庫管理**, đối chiếu hai dòng chuyển cùng lượng, một giảm ở nguồn và một tăng ở đích.

### Nhận điều phối — 調撥

![Nhận điều phối với kho đích](images/SparePartTransactionForm-allocate.png)

1. Đối chiếu chứng từ điều phối, nhấp phải mã vật tư → **調撥**.
2. Chọn vị trí nhận, nhập số lượng và ghi chú tham chiếu chứng từ. Chọn **確認**.
3. Đối chiếu giao dịch tăng tồn tại nơi nhận. Xác minh chứng từ phía giao theo quy trình nội bộ FHS.

### Ảnh, đơn giá, vật tư thay thế và in nhãn

| Lệnh | Thao tác | Kết quả cần kiểm |
|---|---|---|
| **上傳圖片** / **查看圖片** | Nhấp phải mã đã đối chiếu, chọn ảnh vật tư, hoàn tất tải lên rồi mở lại bằng **查看圖片**. | Ảnh mở được và đúng mã/vật tư. |
| **更新單價** | Mở lệnh trên mã đang hoạt động. Nhập giá mới bằng VNĐ theo chứng từ và xác nhận. | Lịch sử giá có giá, ngày và người cập nhật phù hợp. |
| **設定替代料** / **查看替代鏈** / **清除替代料** | Chọn dòng mã gốc. Thiết lập mã thay thế và thông tin theo biểu mẫu, xem chuỗi liên kết. Chỉ xóa liên kết theo yêu cầu được duyệt, rồi xem lại chuỗi. | Đúng chiều từ mã gốc tới mã thay thế. |
| **啟用多選** / **執行列印** | Bật chọn nhiều nếu in hàng loạt, đánh dấu đúng vật tư, chạy in rồi chọn **標籤格式** trong hộp thoại. Kiểm tra trước khi in. | Nhãn đúng mã, vị trí và mẫu. |

![Hộp thiết lập vật tư thay thế](images/SparePartReplacementForm.png)

![Màn hình xem chuỗi vật tư thay thế](images/SparePartReplacementChainForm.png)

## Cập nhật lịch và bằng chứng thu hồi

| Thao tác | Nội dung phải chuẩn bị | Kết quả cần kiểm |
|---|---|---|
| **更新日期** | Phiếu báo phế **已安排**, người xử lý và ngày dự kiến mới theo yêu cầu. | Tải lại và đối chiếu ngày/người xử lý của đúng phiếu. |
| **管理指引** | Tài liệu hướng dẫn được duyệt và quyền quản lý hướng dẫn. | Tải thử hướng dẫn và kiểm tra đúng phiên bản. |
| **上傳證明** | Ngày thực tế và tệp phù hợp với phiếu đã chọn. | Tệp xem lại được và phiếu ở **待管理確認** trước khi hoàn tất. |

![Biểu mẫu cập nhật lịch xử lý](images/SparePartRecoveryScheduleForm.png)

## Ví dụ đối chiếu chuyển kho

Mã minh họa `PT-TEST-001` ở khu A có 12 cái tại **課庫** và 4 cái tại **機邊庫**. Khi chuyển 3 cái từ **課庫** sang **機邊庫** trong cùng khu, tồn theo hai kho lần lượt là 9 và 7. Tổng tồn vẫn là 16. Trong **進出庫管理**, tìm hai dòng phát sinh của lần chuyển: nguồn giảm 3 và đích tăng 3.
