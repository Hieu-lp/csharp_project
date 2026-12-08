<div align="center">

**TRƯỜNG ĐẠI HỌC SÀI GÒN**  
**KHOA CÔNG NGHỆ THÔNG TIN**

---

**ĐỒ ÁN HỌC PHẦN LẬP TRÌNH C#**

**ĐỀ TÀI:**  
# XÂY DỰNG ỨNG DỤNG QUẢN LÝ BÁN VÉ MÁY BAY

</div>

**Nhóm sinh viên thực hiện (Lớp DCT124C7):**

| STT | Họ và tên sinh viên | MSSV | Vai trò phụ trách chính | Đóng góp |
| :-: | :--- | :---: | :--- | :---: |
| 1 | [Họ và tên – Hiếu] | [MSSV] | Thiết kế CSDL và ERD; `MyConnection`; Sân bay, Chuyến bay, Hạng vé; Tìm kiếm `ArrayList` | 25% |
| 2 | [Họ và tên – Phú] | [MSSV] | Giao diện `MainForm`; Quản lý Khách hàng, Nhân viên, Mã giảm giá; Tìm kiếm `ArrayList` | 25% |
| 3 | [Họ và tên – Quân] | [MSSV] | Quản lý Vé, Hóa đơn Master–Detail, Thanh toán; Thống kê và biểu đồ GDI+; Xuất PDF và Excel `.xls` | 25% |
| 4 | [Họ và tên – Thịnh] | [MSSV] | Khung Solution; Đặt/Hủy vé (Transaction); Booking Web (Razor Pages); Đặt vé tại quầy và bộ lọc | 25% |

**Giảng viên hướng dẫn:** Phùng Thái Thiên Trang

<div align="center">

**Tháng 12/2026**

</div>

---

# I. Giới thiệu đề tài

## 1. Mục tiêu và phạm vi hệ thống

Hoạt động bán vé máy bay đòi hỏi sự đồng bộ chặt chẽ giữa lịch bay, số ghế còn trống theo từng hạng vé, quy trình phát hành vé – lập hóa đơn và kênh đặt vé trực tuyến. Đồ án **Xây dựng ứng dụng quản lý bán vé máy bay (FlightBooking)** được phát triển trên nền tảng **.NET 10** và **SQL Server**, gồm hai phân hệ dùng chung một cơ sở dữ liệu 12 bảng:
- **Desktop WinForms (`FlightBooking.WinForms`):** Phục vụ nhân viên tại quầy và bộ phận quản trị thực hiện CRUD danh mục nền, đặt vé tại quầy, đổi ghế hoặc sửa hành khách, quản lý hóa đơn Master–Detail, xác nhận thanh toán, xuất hóa đơn PDF, nhập/xuất Excel (`.xls`) và thống kê doanh thu.
- **Booking Web (`FlightBooking.Web` – ASP.NET Core Razor Pages):** Phân hệ đặt vé trực tuyến chính thức của đồ án, hỗ trợ tìm chuyến một chiều/khứ hồi, chọn hạng vé và ghế dự kiến, áp dụng mã giảm giá, đặt vé chống gửi lặp, tra cứu và hủy hành trình qua khóa bí mật. *(Ghi chú: Các trang web cá nhân +1đ mà từng thành viên khác làm thêm trên thực thể sẵn có được tách riêng, không đưa vào báo cáo chung.)*

## 2. Công nghệ và đối chiếu tiêu chí đồ án

Hệ thống tuân thủ **mô hình 3 lớp (`GUI → BUS → DAO`)** kết hợp lớp **`DTO`** và **`MyConnection`** dùng chung; sử dụng SQL Server (`Microsoft.Data.SqlClient 7.1.2`), `NPOI 2.7.6` (`.xls` BIFF8) và GDI+ (`PrintDocument` / `Control`).

| Tiêu chí theo yêu cầu học phần | Hiện thực trong FlightBooking |
| :--- | :--- |
| **CSDL quan hệ và 3-Layer ver2** | 12 bảng SQL Server; tách lớp `DTO`, `DAO` (`MyConnection`), `BUS`, `WinForms` / `Web`. |
| **CRUD và Tìm kiếm (`ArrayList`)** | Đủ Xem/Thêm/Sửa/Xóa/Tìm kiếm trên `ArrayList` trong BUS; lọc `AND/OR/NOT` và 7 phép so sánh. |
| **Main–Sub 1–n và Control hỗ trợ** | `MainForm` menu trái gắn form con; 2 `ListView` liên kết (Chuyến bay ↔ Hạng vé; Hóa đơn ↔ Chi tiết); nút `Chọn...` dùng `HopThoaiChon.GiaTriDaChon` (`static`). |
| **Thống kê, PDF và Excel** | Thống kê theo khoảng ngày, tháng/quý/năm, ma trận `Q1–Q4`, biểu đồ GDI+; xuất hóa đơn PDF; nhập/xuất `.xls`. |
| **Sáng tạo** | Booking Web Razor Pages đồng bộ transaction với WinForms, cấp ghế `A–F`, chống gửi lặp và bảo mật SHA-256. |

---

# II. Thiết kế mô hình CSDL

Cơ sở dữ liệu **`FlightBooking_Final`** gồm **12 bảng** (11 bảng nghiệp vụ gốc và `BOOKING_WEB_REQUEST` phục vụ chống gửi lặp và tra cứu Web).

![](media/hinh_II_csdl.png)

*Hình 1. Sơ đồ CSDL quan hệ 12 bảng (`FlightBooking_Final`) trên SQL Server Management Studio.*

## 1. Cấu trúc 12 bảng dữ liệu

| Bảng | Khóa chính và mô tả vai trò chính |
| :--- | :--- |
| `AIRPORT` | `airport_id` (`IDENTITY`): tên sân bay (`NVARCHAR(150)`), thành phố (`NVARCHAR(100)`). |
| `CUSTOMER` | `customer_id` (`IDENTITY`): họ tên, SĐT, email, ngày sinh, giới tính, số hộ chiếu/CCCD (cho phép `NULL`). |
| `EMPLOYEE` | `employee_id` (`IDENTITY`): thông tin nhân viên quầy (`position`, `hire_date`, `status`: `ACTIVE`/`INACTIVE`). |
| `DISCOUNT_CODE` | `discount_id` (`IDENTITY`): `code` duy nhất, `PERCENT`/`FIXED`, đơn tối thiểu, mức giảm tối đa, hạn dùng, `usage_limit`, `used_count` (không nhập tay). |
| `FLIGHT` | `flight_id` (`IDENTITY`): sân bay đi/đến, ngày giờ bay, `total_seats`; các cột `tickets_sold`, `seats_available`, `total_revenue` tự động cập nhật và chỉ đọc trên giao diện. |
| `FARE_CLASS` | `fare_id` (`IDENTITY`): hạng vé theo `flight_id` (`Economy`, `Premium`, `Business`), giá và hành lý (kg). |
| `TICKET` | `ticket_id` (`IDENTITY`): gắn `(flight_id, fare_id)`, số ghế `seat_number`, trạng thái `ISSUED`/`CANCELLED`. |
| `BOOKING` | `booking_id` (`IDENTITY`): đơn nguồn `WEB` (`employee_id IS NULL`) hoặc `COUNTER` (`employee_id NOT NULL`). |
| `BOOKING_DETAIL` | `booking_detail_id` (`IDENTITY`): hành khách, giấy tờ, giá lịch sử; liên kết `1–1` với `ticket_id`. |
| `BOOKING_WEB_REQUEST` | `request_hash` (`CHAR(64)` PK): lưu SHA-256 khóa truy cập, `payload_hash` và `booking_id` (`UNIQUE`). |
| `INVOICE` | `invoice_id` (`IDENTITY`): gắn `1–1` với `booking_id`, lưu `total`, `discount_amount`, `tax_amount`, `total_amount`, `status` (`UNPAID`/`PAID`/`CANCELLED`). |
| `INVOICE_DETAIL` | `invoice_detail_id` (`IDENTITY`): chi tiết chứng từ gắn `1–1` với `ticket_id` (`unit_price`, `quantity = 1`, `subtotal`). |

## 2. Ràng buộc toàn vẹn và chỉ mục trọng yếu

CSDL cài đặt **77 ràng buộc** và **25 chỉ mục**:
- **`UX_TICKET_ActiveSeat`:** Filtered Unique Index trên `TICKET(flight_id, seat_number) WHERE status = 'ISSUED'` nhằm ngăn hai vé hiệu lực trùng ghế nhưng vẫn giữ lịch sử vé đã hủy.
- **`FK_TICKET_FareFlight`:** Khóa ngoại kép `(fare_id, flight_id)` tham chiếu `UQ_FARE_CLASS_FareFlight` để bảo đảm hạng vé thuộc đúng chuyến bay.
- **Ràng buộc `CHECK`:** `CK_FLIGHT_DifferentAirports`, `CK_FLIGHT_Chronology`, `CK_FLIGHT_SeatCount` (`tickets_sold + seats_available = total_seats`), `CK_BOOKING_SourceEmployee` và `CK_INVOICE_Amounts` (`total_amount = total - discount_amount + tax_amount`).

---

# III. Các chức năng chính

## 1. Điều hướng chính (`MainForm`) và Quản lý Sân bay – Chuyến bay – Hạng vé

### a. Giới thiệu
`MainForm` tổ chức thanh điều hướng trái gắn các form con vào vùng nội dung phải. Ba mục *Sân bay, Chuyến bay, Hạng vé* dùng `Form1` chứa `TabControl` gồm 3 `TrangQuanLy` (Master–Detail và cảnh báo dữ liệu chưa lưu qua `PhienChinhSua`). Nút **`Chọn...`** mở `HopThoaiChon`, truyền kết quả qua thuộc tính `static GiaTriDaChon`.

### b. Giao diện và chú thích thành phần

![](media/hinh_III_1_mainform_chuyenbay.png)

*Hình 2. `MainForm` đang mở tab Chuyến bay (`TrangQuanLy`) trên dữ liệu `FlightBooking_Final`.*

Chú thích Hình 2: **(1) Sidebar trái:** 12 nút điều hướng từ *Tổng quan* đến *Thoát*. **(2) Thanh tab:** 3 tab *Sân bay / Chuyến bay / Hạng vé*. **(3) Tìm nhanh và Lọc nâng cao:** ô từ khóa, *Tìm kiếm*, *Lọc nâng cao* (`AND/OR/NOT`), *Thêm mới*, *Tải lại*. **(4) ListView cha–con:** bảng *Danh sách* (43/43 chuyến) liên kết bảng con *Hạng vé · Chuyến #43* (`Economy`, `Premium`, `Business`) và nút *Quản lý hạng vé*. **(5) Panel chi tiết:** mã tự sinh chỉ đọc, nút **`Chọn...`** sân bay, lịch bay, nút *Chỉnh sửa / Xóa bản ghi... / Lưu / Hủy thay đổi*.

### c. Công thức tính toán
- **Số ghế còn trống:** `SoGheCon = TongSoGhe - SoVeDaBan` (`TongSoGhe > 0`, `SoVeDaBan >= 0`, `SoGheCon >= 0`).
- **Quy đổi vị trí ghế `A–F` khi giảm tổng ghế (`KiemTraThayDoiChuyenBay`):** Mỗi hàng có 6 ghế (`A–F`). Với vé `ISSUED` có ghế `<hang><kyTu>`, chỉ số ghế là:  
  `viTriGhe = (hang - 1) × 6 + (kyTu - 'A' + 1)`  
  Chỉ cho phép giảm `TongSoGhe` khi mọi vé hiệu lực thỏa `viTriGhe <= TongSoGheMoi` và `TongSoGheMoi >= SoVeDaBan`.
- **Giá và thời gian:** `ThoiDiemDen > ThoiDiemKhoiHanh`, `GiaVe >= 0` (≤ 2 chữ số thập phân), `HanhLyCoBanKg >= 0`.

### d. Đặc tả hàm chính (`QuanLyBUS` và `HopThoaiChon`)

| Hàm / Thành phần | Đầu vào (Input) | Xử lý chính | Đầu ra (Output) |
| :--- | :--- | :--- | :--- |
| `ThemSanBay` / `SuaSanBay` | `SanBayDTO`, `duLieuGoc` (nếu sửa) | Trim, kiểm tra rỗng/độ dài; mở transaction kiểm tra trùng `(ten, thanhPho)` và snapshot trước khi ghi `QuanLyDAO`. | `int` (`MaSanBay`) hoặc `LoiQuanLy` |
| `ThemChuyenBay` / `SuaChuyenBay` | `ThongTinSuaChuyenBay`, `duLieuGoc` | Kiểm tra sân bay đi ≠ đến, lịch bay, ghế; nếu đã có Booking, cấm đổi tuyến/lịch/trạng thái và kiểm tra `viTriGhe <= TongSoGheMoi`. | `int` (`MaChuyenBay`) hoặc `LoiQuanLy` |
| `XoaChuyenBay` / `XoaHangVe` | `duLieuGoc` | Khóa transaction đối chiếu snapshot; từ chối xóa nếu đã có hạng vé, booking hoặc vé tham chiếu. | `void` hoặc `LoiQuanLy` |
| `LuuHangVe` | `HangVeDTO`, `duLieuGoc?` | Kiểm tra giá/hành lý ≥ 0; khóa chuyến theo ID tăng dần chống deadlock; cấm đổi chuyến nếu hạng đã có vé, kiểm tra trùng tên hạng. | `int` (`MaHangVe`) hoặc `LoiQuanLy` |
| `HopThoaiChon` (`Chọn...`) | `List<object>`, hàm nhãn | Lọc nhanh theo từ khóa; khi xác nhận lưu đối tượng vào `public static object? GiaTriDaChon` để form cha đọc. | `DialogResult.OK` và `GiaTriDaChon` |

---

## 2. Quản lý Khách hàng, Nhân viên, Mã giảm giá và Nhập Excel (`.xls`)

### a. Giới thiệu
Phân hệ gộp 3 form danh mục (`QuanLyKhachHangForm`, `QuanLyNhanVienForm`, `QuanLyMaGiamGiaForm`) dùng chung cơ chế chuẩn hóa, chống trùng (SĐT, email, CCCD, mã giảm giá) ở BUS, tìm kiếm trả về `ArrayList` và cảnh báo dữ liệu chưa lưu. Riêng form Khách hàng bổ sung **tạo file mẫu và nhập hàng loạt từ Excel `.xls`** qua `XuatNhapDuLieuBUS` (NPOI).

### b. Giao diện và chú thích thành phần

![](media/hinh_III_2_danhmuc_khachhang_magiam.png)

*Hình 3. Màn hình Quản lý Khách hàng (50 bản ghi từ `FlightBooking_Final`) tích hợp nhập Excel `.xls`.*

Chú thích Hình 3: **(1) Tìm kiếm:** ô *Từ khóa*, nút *Tìm kiếm*, *Tải lại*. **(2) Biểu mẫu 2 cột:** *Mã khách hàng* chỉ đọc, *Họ và tên*, *Điện thoại*, *Email*, *Ngày sinh*, *Giới tính*, *Số hộ chiếu/CCCD*. **(3) Hàng nút:** *Thêm*, *Cập nhật*, *Xóa*, *Làm trống form*, **`Nhập .xls`**, **`Mẫu .xls`**. **(4) Danh sách:** nhãn tổng số dòng và `ListView` 7 cột. *(Form Nhân viên dùng thêm `Chức vụ`, `Ngày vào làm`, `Trạng thái`; form Mã giảm giá dùng `Loại giảm PERCENT/FIXED`, `Đơn tối thiểu`, `Giảm tối đa`, `Thời hạn`, `Giới hạn lượt` và ô `Đã sử dụng` chỉ đọc.)*

### c. Công thức tính toán
- **Tính tiền giảm giá (`DatVeBUS.TinhGiamGia` theo quy tắc `MaGiamGiaBUS`):** Mã hợp lệ khi `TrangThai = "ACTIVE"`, `NgayBatDau <= hienTai <= NgayKetThuc`, `tamTinh >= DonToiThieu` và `(GioiHanLuotDung == null || SoLuotDaDung < GioiHanLuotDung)`:
  - `PERCENT` (`0 < GiaTriGiam <= 100`): `giamTam = Round(tamTinh × GiaTriGiam / 100, 2, AwayFromZero)`
  - `FIXED` (`GiaTriGiam > 0`): `giamTam = GiaTriGiam`
  - Áp trần và chặn vượt tạm tính: `soTienGiam = min(min(giamTam, GiamToiDa), tamTinh)`
- **Cập nhật hạn mức (`MaGiamGiaBUS.SuaMaGiamGia`):** Đọc `SoLuotDaDung` thực tế từ CSDL, buộc `GioiHanLuotDung >= SoLuotDaDung`.

### d. Đặc tả hàm chính

| Hàm | Đầu vào (Input) | Xử lý chính | Đầu ra (Output) |
| :--- | :--- | :--- | :--- |
| `ThemKhachHang` / `SuaKhachHang` | `KhachHangDTO` | Trim, kiểm tra email (`MailAddress`), ngày sinh ≤ Today, giới tính; `KhachHangDAO` kiểm tra không trùng SĐT, email, CCCD trước khi ghi. | `string?` (`null` nếu đạt) |
| `ThemNhanVien` / `SuaNhanVien` | `NhanVienDTO` | Kiểm tra tên, SĐT, email, chức vụ, trạng thái `ACTIVE`/`INACTIVE` và chống trùng SĐT, email qua `NhanVienDAO`. | `string?` (`null` nếu đạt) |
| `ThemMaGiamGia` / `SuaMaGiamGia` | `MaGiamGiaQuanLyDTO` | Chuẩn hóa `Ma` chữ hoa; kiểm tra `PERCENT <= 100`, hạn dùng hợp lệ, `GioiHanLuotDung >= SoLuotDaDung` (từ CSDL) và không trùng `Ma`. | `string?` (`null` nếu đạt) |
| `TaoMauKhachHang`, `DocKhachHangTuExcel` | Đường dẫn `.xls` | `HSSFWorkbook` tạo mẫu 6 cột (định dạng chuỗi cho SĐT/CCCD, ngày `dd/mm/yyyy`). Đọc `.xls` cấm công thức/lỗi, kiểm tra từng dòng và chặn trùng trong cùng file. | File `.xls` / `List<KhachHangDTO>` |
| `NhapKhachHang` | `IReadOnlyList<KhachHangDTO>` | Kiểm tra lại ở BUS, rồi `KhachHangDAO` mở `SqlTransaction` thêm cả lô vào `CUSTOMER` (rollback toàn bộ nếu lỗi). | `int` (số dòng nhập) |

---

## 3. Quản lý Vé, Đặt vé tại quầy và Hóa đơn Master–Detail (Thanh toán và Xuất PDF)

### a. Giới thiệu
Vé (`TICKET`) chỉ được sinh đồng bộ cùng `BOOKING`, `BOOKING_DETAIL`, `INVOICE` và `INVOICE_DETAIL` trong `SqlTransaction` khi đặt qua **Quầy (`DatVeTaiQuayForm`)** hoặc **Web**. `QuanLyVeForm` hỗ trợ tra cứu, sửa hành khách, đổi ghế cùng chuyến và hủy toàn bộ đơn `UNPAID` chứa vé. `QuanLyHoaDonForm` sử dụng **2 `ListView` Master–Detail (1–n)** để xem hóa đơn ↔ chi tiết vé, xác nhận thanh toán `PAID`, hủy hóa đơn `UNPAID`, xuất `.xls` và xuất chứng từ `.pdf` (`InHoaDonPDF`).

### b. Giao diện và chú thích thành phần

![](media/hinh_III_3a_ve_datve_taiquay.png)

*Hình 4. Quản lý Vé máy bay (`141 vé`) và hộp thoại Đặt vé tại quầy (`DatVeTaiQuayForm`).*

Chú thích Hình 4: **(1) Bên trái (`QuanLyVeForm`):** lọc từ khóa/trạng thái, nút *Xuất Excel*, *Tìm kiếm nâng cao*, 10 ô thông tin vé chỉ đọc (`Mã vé 124`, `Ghế 1B`, `Economy`, `890.000,00 VNĐ`), hàng nút *Đặt vé tại quầy*, *Sửa hành khách*, *Đổi ghế*, *Hủy đơn chứa vé*, *Bỏ chọn* và danh sách vé. **(2) Bên phải (`DatVeTaiQuayForm`):** chọn *Khách đặt / liên hệ*, *Nhân viên bán*, tuyến/ngày/hạng vé, *Số hành khách*, *Khứ hồi*, *Mã giảm giá*, ô nhập hành khách, hộp kiểm *Tự động chọn ghế* (`1B`, `1C`), dòng *Báo giá* và nút *Tính lại giá / áp mã*, *Xác nhận đặt tại quầy*.

![](media/hinh_III_3b_hoadon_pdf.png)

*Hình 5. Màn hình Hóa đơn Master–Detail (`QuanLyHoaDonForm`) và file `HoaDon_39.pdf` đã xuất.*

Chú thích Hình 5: **(1) Cửa sổ Hóa đơn (phải):** thanh tìm kiếm, nút *Xuất DS Excel*; **ListView Master** trên (81 hóa đơn, chọn `#39` nguồn `WEB`); 3 nút *Hủy hóa đơn*, *Xác nhận thanh toán (PAID)*, *Xuất hóa đơn PDF*; **ListView Detail** dưới hiển thị 2 vé (`#77`, `#78`) thuộc `#39`. **(2) File `HoaDon_39.pdf` (trái):** tiêu đề, thông tin đơn, bảng 7 cột chi tiết vé và tổng tiền.

### c. Công thức tính toán
- **Cấp ghế tự động `A–F` (`DatVeBUS.CapGhe`):** Với `n` từ `0` đến `TongSoGhe - 1`: `MaGhe = "{n / 6 + 1}{(char)('A' + n % 6)}"` (`1A..1F, 2A..2F...`), lấy `soLuong` ghế trống đầu tiên chưa có vé `ISSUED`.
- **Tiền chứng từ hóa đơn (`HoaDonBUS.KiemTraChungTu` và `INVOICE`):**  
  `ThanhTien_i = DonGia_i × 1` → `TongTienGoc = Tổng(ThanhTien_i)` → `TongTien = TongTienGoc - TienGiam + TienThue` (`0 <= TienGiam <= TongTienGoc`, `TienThue >= 0`). Với khứ hồi: `TongHanhTrinh = ThanhTienLuotDi + ThanhTienLuotVe`.

### d. Đặc tả hàm chính

| Hàm | Đầu vào (Input) | Xử lý chính | Đầu ra (Output) |
| :--- | :--- | :--- | :--- |
| `TaoDatVeTaiQuay` (`DatVeBUS`) | `YeuCauDatVe`, `maKH`, `maNV`, `khoaChongLap` | Kiểm tra nhân viên `ACTIVE`, đủ ghế từng khách, khóa chuyến tăng dần, tính lại giá khớp `ExpectedTotal`; transaction giữ ghế và ghi đồng thời 5 bảng (`INVOICE` là `UNPAID`). | `int` (`MaDatVe`) |
| `SuaThongTinHanhKhach`, `DoiGheVe` | `maVe`, `ThongTinHanhKhach` / (`gheCu`, `gheMoi`) | Yêu cầu đơn `CONFIRMED`, `UNPAID`, vé `ISSUED`, chuyến bay chưa khởi hành; đồng bộ 2 lượt nếu khứ hồi (chống trùng CCCD) hoặc đối chiếu `gheCu` chống ghi đè khi đổi ghế. | `void` |
| `HuyDonChuaVe` / `HuyHoaDon` | `maVe` / `maHoaDon` | Chặn hủy nếu hóa đơn đã `PAID`; transaction chuyển `BOOKING/INVOICE/TICKET` sang `CANCELLED`, hoàn ghế trống `FLIGHT` và hoàn lượt mã giảm giá. | `string?` (`null` nếu đạt) |
| `ThanhToanHoaDon` (`HoaDonBUS`) | `maHoaDon`, `soTienDaXacNhan?` | Kiểm tra `UNPAID` và `KiemTraChungTu`; transaction đổi `INVOICE.status = 'PAID'` và cộng `total_amount` vào `FLIGHT.total_revenue`. | `string?` (`null` nếu đạt) |
| `XuatPDF`, `XuatExcelHoaDon`/`Ve` | `HoaDonDTO` / danh sách, đường dẫn | `XuatPDF` kiểm tra chứng từ, in qua `Microsoft Print to PDF` ra file tạm rồi đổi tên an toàn. `XuatExcel*` ghi file `.xls` bằng `HSSFWorkbook`. | File `.pdf` / `.xls` |

---

## 4. Thống kê doanh thu, Biểu đồ GDI+ và Tìm kiếm nâng cao `ArrayList`

### a. Giới thiệu
`ThongKeDoanhThuForm` tổng hợp doanh thu thực thu `PAID` theo ngày lập hóa đơn trong transaction `IsolationLevel.Serializable` (đối chiếu `INVOICE ↔ INVOICE_DETAIL ↔ BOOKING` trước khi tính). Hệ thống hỗ trợ lọc *Từ ngày → Đến ngày*, *Năm*, *Tháng*, *Quý*; vẽ 2 biểu đồ **GDI+** (`BieuDoThongKe`: cột theo tháng/quý và tròn theo hạng vé); hiển thị **7 tab bảng** gồm 3 bảng thời gian (Tháng, Quý, Năm) và 4 ma trận `Q1–Q4 + Tổng` (Nhân viên, Khách hàng, Chuyến bay, Hạng vé) kèm xuất `ThongKeHoaDon.xls`. Cơ chế lọc `ArrayList` (`TimKiemArrayList`, `TimKiemQuanLy`, `BoLocNangCao`) chạy trong BUS với `AND`, `OR`, `NOT` và 7 phép so sánh.

### b. Giao diện và chú thích thành phần

![](media/hinh_III_4_thongke_bieudo.png)

*Hình 6. Màn hình Thống kê (`ThongKeDoanhThuForm`) với 2 biểu đồ GDI+ và 7 bảng số liệu từ `FlightBooking_Final`.*

Chú thích Hình 6: **(1) Bộ lọc:** *Khoảng ngày lập*, *Năm*, *Tháng*, *Quý*, nút *Tải số liệu*, *Xuất Excel .xls*. **(2) Thẻ KPI:** `Tổng thu PAID: 85.700.000,00 đ`, `UNPAID: 47.200.000,00 đ`, `81 hóa đơn · 40 PAID · 125 vé hiệu lực`. **(3) Biểu đồ GDI+:** biểu đồ cột *Theo tháng / Theo quý* bên trái (`Q1/2025`–`Q4/2026`) và biểu đồ tròn cơ cấu hạng vé bên phải (`Economy 100,00%`). **(4) `TabControl` 7 bảng:** gồm 3 bảng thời gian và 4 ma trận `Q1–Q4 + Tổng`.

### c. Công thức tính toán
- **Doanh thu thực thu:** `DoanhThuDaThu = Tổng(INVOICE.total_amount)` với `INVOICE.status = 'PAID'` (không gộp `UNPAID`).
- **Phân bổ doanh thu `PAID` theo hạng vé (`ThongKeDAO.DocMaTran`):**  
  - Nếu `INVOICE.total > 0`: `TienLamTron_i = Round(INVOICE.total_amount × (subtotal_i / INVOICE.total), 2)`
  - Nếu `INVOICE.total == 0`: `TienLamTron_i = Round(INVOICE.total_amount / SoDong, 2)`
  - Dòng cuối của hóa đơn nhận phần dư: `Tien_cuoi = INVOICE.total_amount - Tổng(TienLamTron các dòng trước)`.
- **Tỷ lệ biểu đồ tròn và lợi nhuận:** Giữ top 6 hạng vé + nhóm `"Khác"`, `TyLe_i (%) = (GiaTri_i / TongDoanhThu) × 100`. `LoiNhuan = DoanhThuDaThu - TongChi` (hiện để `null` do chưa có bảng chi phí).

### d. Đặc tả hàm chính

| Hàm | Đầu vào (Input) | Xử lý chính | Đầu ra (Output) |
| :--- | :--- | :--- | :--- |
| `ThongKeTongHop` (`ThongKeBUS`) | `BoLocThongKeDTO` | `KiemTraBoLoc` kiểm tra ngày/tháng/quý; DAO truy vấn `Serializable` đối chiếu chứng từ, tổng hợp kỳ và 4 ma trận `Q1–Q4`; BUS gộp thêm `TheoNam`. | `ThongKeDoanhThuDTO` |
| `CotTheoThang` / `CotTheoQuy` | `ThongKeDoanhThuDTO`, `BoLocThongKeDTO` | Lập lưới kỳ liên tục, bù `0` cho kỳ trống, định dạng `MM/yyyy` bằng `CultureInfo.InvariantCulture`. | `List<DiemBieuDoDTO>` |
| `TronTheoHangVe` | `IEnumerable<MaTranDoanhThuDTO>` | Gom nhóm theo hạng vé, giữ top 6, gộp phần dư vào `"Khác"` và tính `%`. | `List<DiemBieuDoDTO>` |
| `LocDanhSach` (`TimKiemArrayList` / `TimKiemQuanLy`) | Danh sách nguồn, danh sách điều kiện lọc | Duyệt tuần tự `AND`, `OR`, `NOT` cùng 7 phép so sánh (`=`, `<>`, `>`, `>=`, `<`, `<=`, `chứa`) trên chuỗi, số tiền VND, `DateOnly`, `DateTime`. | `ArrayList` kết quả |
| `XuatExcelThongKe` | `ThongKeDoanhThuDTO`, đường dẫn `.xls`, bộ lọc | Ghi workbook `.xls` gồm 8 sheet (`TongHop`, `TheoThang`, `TheoQuy`, `TheoNam`, `NhanVien`, `KhachHang`, `ChuyenBay`, `HangVe`). | File `.xls` |

---

## 5. Website Đặt vé trực tuyến (`FlightBooking.Web` — ASP.NET Core Razor Pages)

### a. Giới thiệu
`FlightBooking.Web` là phân hệ Booking Web chung của đồ án (tách biệt với các trang web cá nhân +1đ), cho phép tìm chuyến một chiều/khứ hồi (1–9 người), lọc giá/hạng vé, xem ghế dự kiến, nhập riêng *Người đặt (≥ 18 tuổi)* và *Hành khách*, tính báo giá server-side với mã giảm giá, đặt vé chống gửi lặp và tra cứu/hủy hành trình `UNPAID` qua mã đơn cùng khóa 64 ký tự.

### b. Giao diện và chú thích thành phần

![](media/hinh_III_5_booking_web.png)

*Hình 7. Booking Web (`FlightBooking.Web`): Trang tìm/chọn chuyến `/` (trái) và trang Checkout `/Booking/Checkout` (phải).*

Chú thích Hình 7: **(1) Trang chủ `/` (trái):** thanh điều hướng (*Đặt vé*, *Tra cứu đơn đặt*), khung tìm kiếm (*Một chiều/Khứ hồi*, số khách, sân bay đi/đến, ngày đi, bộ lọc giá/hạng) và thẻ kết quả `Chuyến #43` theo 3 hạng vé (`Economy`, `Premium`, `Business`). **(2) Trang Checkout (phải):** khối *Người đặt vé / Liên hệ*, khối *Danh sách hành khách* hiển thị sẵn `Ghế dự kiến lượt đi: 1B`, cùng cột *Hành trình của bạn* bên phải gồm ô *Mã giảm giá*, nút *Tính lại giá / áp mã* và *Xác nhận đặt vé*.

### c. Công thức tính toán
- **Tuổi người đặt (`LoiNgaySinhKhachDat`):** Theo giờ Việt Nam (`SE Asia Standard Time`), yêu cầu `homNay.AddYears(-120) <= ngaySinh` và `ngaySinh.AddYears(18) < homNay` (qua sinh nhật 18 tuổi).
- **Báo giá và băm khóa (`DatVeBUS`):** `TongTien = (GiaVe × SoLuong) - TinhGiamGia(...)`, đối chiếu `ExpectedTotal == HanhTrinh.TongTien`. Khóa lượt về dẫn xuất `SHA256("return:" + khoa.ToUpperInvariant())`; bảng `BOOKING_WEB_REQUEST` lưu `request_hash = SHA256(khoa)` và `payload_hash = SHA256(NoiDungChongGuiLap(yeuCau))`.

### d. Đặc tả hàm chính (`DatVeBUS`)

| Hàm | Đầu vào (Input) | Xử lý chính | Đầu ra (Output) |
| :--- | :--- | :--- | :--- |
| `TimChuyenBay` | `DieuKienTimChuyenBay` | Kiểm tra ngày ≥ hôm nay, 1–9 khách, 2 sân bay khác nhau; lọc chuyến `SCHEDULED`, ghép hạng vé theo khoảng giá và hạng yêu cầu. | `ArrayList` (`LuaChonChuyenBayDTO`) |
| `TinhGiaHanhTrinh` | `YeuCauDatVe` | Chuẩn hóa hành trình; với `RoundTrip` kiểm tra đảo tuyến và `ThoiDiemKhoiHanh_Ve > ThoiDiemDen_Di`; tính báo giá cả 2 lượt. | `BaoGiaHanhTrinhDTO` |
| `TaoDatVe` | `YeuCauDatVe`, `khoaTraCuu` (64 hex) | Kiểm tra tuổi người đặt, trùng CCCD; khóa `BOOKING_WEB_REQUEST` và chuyến bay; kiểm tra idempotency, giữ ghế và ghi transaction 1–2 chặng. | `int` (`MaDatVe`) |
| `TraCuuHanhTrinh`, `HuyHanhTrinh` | `maDatVe`, `khoaTraCuu` | Băm khóa bằng SHA-256 để truy xuất hành trình; `HuyHanhTrinh` kiểm tra tất cả chặng đều `UNPAID` trước giờ bay rồi hủy đồng bộ. | `IReadOnlyList<DatVeDTO>` / `void` |

---

# IV. Hướng dẫn cài đặt đồ án

## a. Cây thư mục chứa source và phân lớp GUI – BUS – DAO

Solution `FlightBookingSystem.slnx` gồm 5 project nguồn phân lớp `DTO – DAO – BUS – GUI (WinForms + Web)` và 3 project kiểm thử (`tests/`):

![](media/hinh_IV_caythumuc_1.png)
![](media/hinh_IV_caythumuc_2.png)

*Hình 8. Solution `FlightBookingSystem` trong Visual Studio thể hiện rõ các lớp `BUS`, `DAO` (`MyConnection.cs`), `DTO`, `Web` và `WinForms`.*

- **`FlightBooking.DTO`:** Chứa các lớp DTO/record dữ liệu cùng ngoại lệ `LoiQuanLy`, `LoiDatVe` (không phụ thuộc project khác).
- **`FlightBooking.DAO`:** Tham chiếu `DTO`; chứa `MyConnection.cs` và các `*DAO.cs` chạy truy vấn SQL Server tham số hóa.
- **`FlightBooking.BUS`:** Tham chiếu `DAO`, `DTO`; chứa logic kiểm tra, `TimKiemArrayList.cs`, `TimKiemQuanLy`, `XuatNhapDuLieuBUS.cs`.
- **`FlightBooking.WinForms` và `FlightBooking.Web`:** Chỉ tham chiếu `BUS`, `DTO`, không gọi trực tiếp `DAO`.

## b. Cách kết nối CSDL

1. **Dựng CSDL `FlightBooking_Final`:** Chạy `01_CreateAndSchema.sql` và `02_SeedDemo.sql` trong `Database/Final/` (thay `YOUR_SERVER` bằng `SELECT @@SERVERNAME`):
   ```powershell
   sqlcmd -S . -E -C -d master -b -i Database/Final/01_CreateAndSchema.sql -v EXPECTED_SERVER="YOUR_SERVER" CREATE_APPROVAL="APPROVE_CREATE_FLIGHTBOOKING_FINAL"
   sqlcmd -S . -E -C -d FlightBooking_Final -b -i Database/Final/02_SeedDemo.sql -v EXPECTED_SERVER="YOUR_SERVER" SEED_APPROVAL="APPROVE_SEED_FLIGHTBOOKING_FINAL_DEMO" SEED_PROFILE="DEMO_15_50_15_15_43_129_81_141" -o tmp/final-demo-lookup.private.txt
   ```
2. **Cấu hình `MyConnection.cs`:** Ứng dụng ưu tiên đọc `ConnectionStrings__FlightBookingDB` → `FLIGHTBOOKING_DB_CONNECTION` → `connection.local.txt` ở gốc repo (sao chép cạnh tệp thực thi khi build):
   ```powershell
   Set-Content -Encoding utf8 connection.local.txt 'Server=.;Database=FlightBooking_Final;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;'
   ```
3. **Lưu trữ tiếng Việt:** SQL Server dùng kiểu `NVARCHAR` và `Microsoft.Data.SqlClient` đã hỗ trợ sẵn Unicode, không cần nối tham số `?useUnicode=yes&characterEncoding=UTF-8` của MySQL.

## c. Cài đặt, thư viện sử dụng và kết quả kiểm thử

| Công cụ / Thư viện | Vai trò | Link tải chính thức |
| :--- | :--- | :--- |
| **.NET 10 SDK** | Build và chạy toàn bộ solution | https://dotnet.microsoft.com/download/dotnet/10.0 |
| **SQL Server và SSMS** | Quản trị CSDL `FlightBooking_Final` | https://www.microsoft.com/sql-server/sql-server-downloads |
| **Visual Studio 2022/2026** | IDE phát triển C# WinForms và Web | https://visualstudio.microsoft.com/ |
| **`Microsoft.Data.SqlClient` (`7.1.2`)** | Driver SQL Server trong `DAO` (NuGet) | https://www.nuget.org/packages/Microsoft.Data.SqlClient |
| **`NPOI` (`2.7.6`)** | Đọc/ghi Excel `.xls` trong `BUS` (NuGet) | https://www.nuget.org/packages/NPOI |
| **`Microsoft Print to PDF`** | Máy in ảo xuất PDF trên Windows | Tích hợp sẵn trong Windows 10/11 |

Thứ tự build và chạy: `dotnet restore` → `dotnet build FlightBookingSystem.slnx -c Debug`; khởi chạy WinForms (`dotnet run --no-build --project src/FlightBooking.WinForms`) hoặc Web (`dotnet run --no-build --launch-profile http --project src/FlightBooking.Web`, mở `http://localhost:5191`).

**Kết quả kiểm thử thực tế trên nhánh `develop`:**

| Bộ kiểm tra | Kết quả | Phạm vi xác nhận |
| :--- | :--- | :--- |
| `dotnet build FlightBookingSystem.slnx -c Debug` | **Thành công** (0 lỗi; 1 cảnh báo license `ImageSharp 3.2.1` cho Release) | Biên dịch đủ 8 project (`src/` và `tests/`). |
| `FlightBooking.ManagementChecks` | **152 checks passed** | Logic quản lý, `ArrayList`, `.xls`, thống kê, `MyConnection`. |
| `FlightBooking.Checks` | **144 checks passed** *(bỏ qua ghi SQL theo cơ chế bảo vệ)* | Đặt vé, tính giá, giữ ghế `A–F`, JSON (sau khi khắc phục `ThongKeBUS.cs:22`). |
| `FlightBooking.WinFormsChecks` | Offline: **8 + 16 + 3 PASS** · Read-only `Final`: **13 + 31 PASS** | Dropdown, `DatVeTaiQuayForm`, xuất PDF giả lập, đối chiếu giao diện và biểu đồ với `Final`. |
| Python, JS và HTTP Web | `sql_test_plan_checks.py` (**48 + 243 PASS**), JS (**PASS**), `readonly.http.ps1` (**PASS**) | Chính sách SQL, kiểm tra JS client và tra cứu/báo giá Web chỉ đọc. |

---

# V. Sản phẩm đồ án

- **Link Source Code:** `https://github.com/Hieu-lp/csharp_project` (nhánh `develop`)
- **Link Báo cáo đồ án (DOC / PDF):** `[Điền link Google Drive / thư mục nộp DOC và PDF của nhóm]`

**Kết luận và hướng phát triển:** Đồ án hoàn thiện kiến trúc 3 lớp ver2 với `MyConnection`, CSDL 12 bảng chặt chẽ và đồng bộ WinForms – Booking Web (Razor Pages). Hệ thống đáp ứng đầy đủ các tiêu chí trọng tâm: CRUD, `ArrayList` nâng cao, Master–Detail 2 `ListView`, nút chọn dùng biến `static`, thống kê `Q1–Q4`, biểu đồ GDI+, xuất PDF và nhập/xuất `.xls`. Hướng phát triển tiếp theo gồm: áp dụng script đề xuất `05_ProposedFinanceParameters_ApprovalRequired.sql` (`EXPENSE`, `EXPENSE_DETAIL`, `SYSTEM_PARAMETER`) để tính lợi nhuận ròng và tham số động, bổ sung đăng nhập phân quyền nhân viên WinForms và xử lý bản quyền thư viện `ImageSharp`/`NPOI` cho cấu hình `Release`.
