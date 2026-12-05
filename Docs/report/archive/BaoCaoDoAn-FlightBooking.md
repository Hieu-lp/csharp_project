**TRƯỜNG ĐẠI HỌC SÀI GÒN**
**KHOA CÔNG NGHỆ THÔNG TIN**

HỌC PHẦN: NGÔN NGỮ LẬP TRÌNH C#

BÁO CÁO ĐỒ ÁN

ĐỀ TÀI

# HỆ THỐNG ĐẶT VÉ MÁY BAY

**Sinh viên thực hiện:**

- Nguyễn Văn A (…)
- Nguyễn Văn B (…)
- Nguyễn Văn C (…)
- Nguyễn Văn D (…)

**Lớp:** DCT124C7
**Giảng viên:** …
**Học kỳ:** I, năm học 2026–2027

Thành phố Hồ Chí Minh, tháng 12 năm 2026

Phạm vi báo cáo: phiên bản mã nguồn trên nhánh develop được kéo về ngày 26/11/2026. Báo cáo trình bày ứng dụng WinForms quản trị, ba màn hình khách hàng – nhân viên – mã giảm giá, quản lý sân bay/chuyến bay/hạng vé và các luồng đặt vé trên website.

Kết luận kiểm tra: solution build Release thành công; các bộ kiểm tra offline và kiểm tra giao diện chỉ đọc đã đạt theo số liệu ghi ở mục 8. Các thao tác ghi CRUD trên database thật không được chạy trong lượt lập báo cáo. Ảnh ba form quản trị dùng DTO minh họa để chụp bố cục, không đại diện dữ liệu trong SQL Server.

## 0.1. Thông tin phiên bản

| **Thuộc tính**       | **Giá trị**                                                            |
|----------------------|------------------------------------------------------------------------|
| **Tên hệ thống**     | FlightBooking – Quản lý bán vé máy bay                                 |
| **Nền tảng**         | C# / .NET 10; WinForms; ASP.NET Core Razor Pages; SQL Server           |
| **Kiến trúc**        | Giao diện → BUS → DAO → SQL Server; DTO/record trao đổi dữ liệu        |
| **Ngày lập báo cáo** | 26/11/2026                                                             |
| **Cơ sở đối chiếu**  | Source code, README, test suites và ảnh chụp giao diện trong workspace |

## 0.2. Cách đọc trạng thái kiểm tra

| **Nhãn**            | **Ý nghĩa**                                                                     |
|---------------------|---------------------------------------------------------------------------------|
| Đã build            | Biên dịch Release thành công trong môi trường được cấp quyền.                   |
| Đã kiểm tra offline | Kiểm tra luật/logic không ghi database.                                         |
| Đã kiểm tra chỉ đọc | Ứng dụng đọc dữ liệu hiện có để kiểm tra giao diện; không INSERT/UPDATE/DELETE. |
| Ảnh minh họa        | 26/11/2026                                                                      |
| Chưa chạy DB write  | Không xác nhận thêm/sửa/xóa thực tế trên SQL Server trong lượt báo cáo này.     |

# 1. Tổng quan hệ thống

FlightBooking có hai phần giao diện. WinForms phục vụ nhân viên quản trị danh mục và dữ liệu; website Razor Pages hỗ trợ khách tra chuyến, chọn hạng vé, nhập thông tin, đặt vé, tra cứu và yêu cầu hủy. Các màn hình quản trị Phú phụ trách là khách hàng, nhân viên và mã giảm giá.

## 1.1. Các lớp và trách nhiệm

| **Thành phần** | **Vai trò trong đồ án**                                                                                     | **Mã nguồn tiêu biểu**                                                                             |
|----------------|-------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------|
| DTO            | Đối tượng mang dữ liệu giữa các lớp; chứa thuộc tính theo thực thể. IDENTITY được SQL Server sinh khi thêm. | FlightBooking.DTO/KhachHangDTO.cs; NhanVienDTO.cs; MaGiamGiaQuanLyDTO.cs                           |
| DAO            | Đọc/ghi SQL Server bằng tham số; map kết quả truy vấn thành DTO.                                            | FlightBooking.DAO/KhachHangDAO.cs; NhanVienDAO.cs; MaGiamGiaDAO.cs                                 |
| BUS            | Kiểm tra dữ liệu, trùng lặp, quy tắc nghiệp vụ; dùng ArrayList cho tìm kiếm nâng cao theo yêu cầu.          | FlightBooking.BUS/KhachHangBUS.cs; NhanVienBUS.cs; MaGiamGiaBUS.cs; TimKiemArrayList.cs            |
| WinForms       | Nhận thao tác, gọi BUS, hiển thị danh sách và thông báo.                                                    | MainForm.cs; QuanLyKhachHangForm.cs; QuanLyNhanVienForm.cs; QuanLyMaGiamGiaForm.cs; TrangQuanLy.cs |
| Website        | Tra chuyến, báo giá, đặt/tra cứu/hủy hành trình.                                                            | FlightBooking.Web/Pages và FlightBooking.Web/Pages/Booking                                         |

## 1.2. Quy trình một thao tác quản trị

Người dùng nhập hoặc chọn dữ liệu trên form → WinForms tạo DTO → BUS xác thực trường bắt buộc, miền giá trị và dữ liệu trùng → DAO chạy truy vấn tham số → SQL Server trả kết quả → BUS/UI cập nhật thông báo và tải lại danh sách. ID khóa chính không do form tự nhập; các ô mã bản ghi chỉ đọc.

## 1.3. Kết nối và an toàn dữ liệu

- Ứng dụng đọc cấu hình kết nối từ biến môi trường theo README; cấu hình riêng không đưa vào báo cáo hay commit.
- Các DAO quản lý dùng câu lệnh tham số. README yêu cầu chỉ chạy thao tác ghi trên database kiểm thử được nhóm duyệt.
- Không có thay đổi cấu trúc database hoặc script Database được thêm trong báo cáo này.

# 2. MainForm và điều hướng WinForms

MainForm giữ một vùng nội dung chung và thanh điều hướng bên trái. Khi chuyển module, chương trình hỏi xác nhận nếu form hiện tại có dữ liệu chưa lưu. Mục Sân bay, Chuyến bay và Hạng vé dùng chung màn hình quản lý theo tab; các mục khách hàng, nhân viên và mã giảm giá mở form tương ứng.

![](media/image2.png)

*Hình 1. MainForm ở trạng thái Tổng quan. Ảnh chạy offline để chụp giao diện; tên thương hiệu bị xuống dòng ở kích thước chụp này.*

| **Nút điều hướng** | **Chức năng**                                                      |
|--------------------|--------------------------------------------------------------------|
| Tổng quan          | Quay về màn hình chào và hướng dẫn bắt đầu.                        |
| Sân bay            | Mở tab quản lý sân bay: xem, tìm, thêm, sửa, xóa.                  |
| Chuyến bay         | Mở tab chuyến bay, hiển thị danh sách chuyến và hạng vé liên quan. |
| Hạng vé            | Mở tab quản lý hạng vé; có thể giới hạn theo chuyến.               |
| Khách hàng         | Mở form CRUD khách hàng.                                           |
| Nhân viên          | Mở form CRUD nhân viên.                                            |
| Mã giảm giá        | Mở form CRUD mã khuyến mãi.                                        |
| Giới thiệu         | Hiện hộp thoại giới thiệu ứng dụng.                                |
| Thoát              | Đóng ứng dụng; nếu đang có dữ liệu chưa lưu, hỏi xác nhận trước.   |

Ghi nhận giao diện: trong ảnh, chữ FLIGHTBOOKING bị tách thành hai dòng ở thanh bên. Đây là nhận xét từ ảnh chụp kích thước cụ thể, không phải kết luận rằng mọi kích thước màn hình đều bị lỗi.

# 3. Quản lý khách hàng

Form khách hàng hiển thị danh sách và biểu mẫu thông tin. Chọn một dòng sẽ nạp dữ liệu vào form để cập nhật hoặc xóa. Tìm kiếm thường hỗ trợ từ khóa trên tên, điện thoại, email và mã khách hàng; nhấn Enter trong ô từ khóa cũng gọi tìm kiếm.

![](media/image5.png)

*Hình 2. Form khách hàng với một dòng DTO minh họa. Dòng trạng thái trên ảnh xác nhận ảnh không ghi database.*

| **Nút / vùng** | **Chức năng và lưu ý**                                                              |
|----------------|-------------------------------------------------------------------------------------|
| Tìm kiếm       | Tìm theo từ khóa qua BUS; kết quả thay danh sách hiện tại.                          |
| Tải lại        | Đọc lại danh sách khách hàng từ DAO/database.                                       |
| Thêm           | Lấy dữ liệu form, gọi BUS xác thực và yêu cầu DAO thêm mới; khóa chính do SQL sinh. |
| Cập nhật       | Yêu cầu chọn khách hàng; kiểm tra dữ liệu và cập nhật bản ghi tương ứng.            |
| Xóa            | Yêu cầu chọn dòng và xác nhận trước khi xóa.                                        |
| Làm trống form | Xóa lựa chọn và khôi phục form nhập về giá trị ban đầu.                             |
| Chọn dòng      | Đưa thông tin khách hàng được chọn lên các trường nhập để xem/sửa.                  |

## 3.1. Trường dữ liệu và kiểm tra

Các trường: mã khách hàng (chỉ đọc), họ tên, điện thoại, email, ngày sinh, giới tính, số hộ chiếu/CCCD. BUS yêu cầu họ tên/điện thoại/email/ngày sinh/giới tính hợp lệ; ngày sinh không ở tương lai; email đúng định dạng; giới hạn độ dài; điện thoại, email và giấy tờ không trùng bản ghi khác. Số giấy tờ có thể bỏ trống theo schema.

# 4. Quản lý nhân viên

Form nhân viên có cùng luồng thao tác danh sách – tìm kiếm – chọn dòng – nhập/sửa. Trạng thái nhân viên dùng ACTIVE hoặc INACTIVE; danh sách hiển thị nhãn tiếng Việt tương ứng.

![](media/image1.png)

*Hình 3. Form nhân viên với DTO giả phục vụ minh họa giao diện, không ghi database.*

| **Nút / vùng** | **Chức năng và lưu ý**                                                                |
|----------------|---------------------------------------------------------------------------------------|
| Tìm kiếm       | Tìm theo từ khóa gồm tên, điện thoại, email, chức vụ hoặc trạng thái; Enter cũng tìm. |
| Tải lại        | Đọc lại danh sách nhân viên.                                                          |
| Thêm           | BUS xác thực dữ liệu và trùng điện thoại/email trước khi thêm.                        |
| Cập nhật       | Chọn một nhân viên trước; sửa dữ liệu và lưu vào bản ghi đã chọn.                     |
| Xóa            | Chọn dòng, xác nhận hộp thoại rồi mới gọi BUS xóa.                                    |
| Làm trống form | Bỏ dòng đang chọn và khôi phục các trường mặc định.                                   |
| Chọn dòng      | Đưa dữ liệu dòng vào form để xem hoặc cập nhật.                                       |

## 4.1. Trường dữ liệu và kiểm tra

Các trường: mã nhân viên (chỉ đọc), họ tên, điện thoại, email, chức vụ, ngày vào làm, trạng thái. BUS kiểm tra tên/điện thoại/email/chức vụ không rỗng, giới hạn độ dài, email hợp lệ và trạng thái thuộc ACTIVE/INACTIVE; điện thoại và email không được trùng với nhân viên khác.

# 5. Quản lý mã giảm giá

Màn hình quản lý mã giảm giá có các trường loại giảm, giá trị, đơn tối thiểu, mức giảm tối đa tùy chọn, thời hạn, giới hạn lượt dùng tùy chọn, lượt đã sử dụng chỉ đọc và trạng thái. Mã và mô tả hỗ trợ tìm kiếm cùng loại giảm/trạng thái.

![](media/image3.png)

*Hình 4. Form mã giảm giá với mã DEMO10 giả để minh họa cột và trường dữ liệu; không ghi database.*

| **Nút / vùng**        | **Chức năng và lưu ý**                                                        |
|-----------------------|-------------------------------------------------------------------------------|
| Tìm kiếm              | Lọc theo từ khóa gồm mã, mô tả, loại giảm, trạng thái; Enter cũng tìm.        |
| Tải lại               | Đọc lại danh sách từ DAO.                                                     |
| Thêm                  | Kiểm tra BUS rồi thêm mã mới; mã giảm phải duy nhất.                          |
| Cập nhật              | Chọn mã hiện có để cập nhật; giữ số lượt đã dùng do nghiệp vụ đặt vé quản lý. |
| Xóa                   | Chọn bản ghi, xác nhận rồi mới yêu cầu xóa.                                   |
| Làm trống form        | Bỏ lựa chọn và đặt lại form; loại PERCENT/trạng thái ACTIVE mặc định.         |
| Có mức giảm tối đa    | Bật/tắt việc nhập giới hạn tiền giảm tối đa.                                  |
| Có giới hạn lượt dùng | Bật/tắt hạn mức sử dụng; số lượt đã dùng không nhập trực tiếp.                |
| Chọn dòng             | Đưa thuộc tính của mã giảm lên form để xem/sửa.                               |

## 5.1. Quy tắc giá trị và thời hạn

- Loại giảm chỉ nhận PERCENT hoặc FIXED; giá trị phải lớn hơn 0; PERCENT không vượt 100.
- Đơn tối thiểu không âm. Mức giảm tối đa, nếu có, phải là giá trị hợp lệ và dương.
- Ngày kết thúc phải sau ngày bắt đầu.
- Giới hạn lượt dùng không được âm hoặc thấp hơn số lượt đã sử dụng.
- Mã giảm không trùng; trạng thái chỉ ACTIVE/INACTIVE.

# 6. Sân bay, chuyến bay và hạng vé

Ba tab dùng chung TrangQuanLy. Danh sách đặt cạnh vùng xem/chỉnh sửa. Sân bay có tên và thành phố; chuyến bay liên kết sân bay đi/đến, thời gian, số ghế và trạng thái; hạng vé gắn với một chuyến, tên hạng, giá và hành lý. Danh sách hạng vé của chuyến được làm mới theo chuyến đang chọn. Ảnh kiểm tra dưới đây có 23 chuyến trong dữ liệu đọc tại thời điểm chạy; đây không phải số lượng cố định của hệ thống.

![](media/image4.png)

*Hình 5. Giao diện chuyến bay từ lần chạy kiểm tra đọc dữ liệu hiện có. Lượt kiểm tra chỉ đọc; không bấm các lệnh ghi.*

| **Nút**                       | **Tác dụng**                                                          |
|-------------------------------|-----------------------------------------------------------------------|
| Thêm mới                      | Bắt đầu tạo bản ghi mới; kiểm tra rời form khi đang sửa dở.           |
| Tải lại                       | Đọc lại danh mục và danh sách.                                        |
| Tìm kiếm                      | Áp dụng từ khóa nhanh theo nhóm trường phù hợp loại danh mục.         |
| Lọc nâng cao / Thu gọn bộ lọc | Mở hoặc thu gọn bộ lọc nhiều điều kiện.                               |
| Áp dụng                       | Thực hiện lọc nâng cao hai điều kiện; AND/OR, NOT và toán tử so sánh. |
| Xóa lọc                       | Xóa từ khóa/điều kiện và hiện lại danh sách; phạm vi chuyến được giữ. |
| Chỉnh sửa                     | Chuyển bản ghi đã chọn sang chế độ sửa.                               |
| Xóa bản ghi…                  | Yêu cầu xác nhận xóa bản ghi được chọn.                               |
| Lưu                           | Gọi BUS lưu nội dung mới hoặc thay đổi.                               |
| Hủy thay đổi                  | Bỏ nội dung chỉnh sửa và trở về chế độ xem.                           |
| Quản lý hạng vé               | Mở danh sách hạng vé gắn với chuyến bay đang chọn.                    |
| Chọn…                         | Mở hộp thoại chọn sân bay thay cho chọn trực tiếp trong combobox.     |
| Chọn chuyến…                  | Mở hộp thoại chọn chuyến cho bản ghi hạng vé.                         |

# 7. Tìm kiếm và quy tắc nghiệp vụ

## 7.1. Tìm kiếm ArrayList

Các BUS quản lý đọc tập DTO rồi thực hiện lọc trong bộ nhớ và trả về ArrayList theo yêu cầu bài tập. Tìm kiếm thường so khớp từ khóa trên những thuộc tính được hỗ trợ; tìm nâng cao của danh mục dùng tối đa hai điều kiện, toán tử (chứa, bằng, khác, lớn hơn, từ \>=, nhỏ hơn, đến \<=), kết hợp AND/OR và lựa chọn đảo kết quả NOT.

## 7.2. Tính nhất quán đặt vé

- Theo README và cấu trúc nghiệp vụ, đặt/hủy vé ghi nhiều bảng trong transaction để đồng bộ booking, chi tiết, vé và hóa đơn.
- Số ghế được kiểm tra khi xác nhận để không bán vượt ghế; vé hiệu lực không được trùng ghế trên cùng chuyến.
- Booking mới tạo hóa đơn UNPAID; doanh thu quản trị chỉ tính khoản đã thu, không đồng nhất với tổng booking chưa thanh toán.
- Hành trình khứ hồi được xem/hủy theo nhóm; luồng hủy online bị giới hạn theo trạng thái và giờ khởi hành trong nội dung website.

## 7.3. Luồng nghiệp vụ website

| **Bước / nút**                  | **Chức năng**                                                                          |
|---------------------------------|----------------------------------------------------------------------------------------|
| Tìm chuyến bay                  | Gửi điểm đi/đến, ngày, số khách, một chiều/khứ hồi; hiển thị các lựa chọn còn phù hợp. |
| Đổi chỗ điểm đi và điểm đến     | Đổi hai sân bay trong form tìm kiếm.                                                   |
| Áp dụng / Xóa bộ lọc            | Lọc khoảng giá và hạng vé / bỏ điều kiện lọc.                                          |
| Chọn hạng vé / Chọn lượt về     | Chọn chặng và hạng; ở hành trình khứ hồi chọn tiếp lượt về.                            |
| Tiếp tục đặt vé                 | Đi tới checkout sau khi kiểm tra còn đủ chỗ.                                           |
| Tính lại giá / áp mã            | Yêu cầu server tính báo giá và áp dụng mã giảm giá.                                    |
| Xác nhận đặt vé                 | Gửi yêu cầu đặt; máy chủ kiểm tra giá/số chỗ trước khi ghi.                            |
| Xem đơn đặt →                   | Tra cứu bằng mã đơn và khóa truy cập bí mật.                                           |
| Xác nhận hủy toàn bộ hành trình | Gửi yêu cầu hủy toàn bộ lượt còn hiệu lực nếu đủ điều kiện.                            |
| Tìm chuyến mới                  | Quay lại trang tra chuyến.                                                             |

# 8. Các nút và tương tác bổ sung trên website

| **Trang**       | **Điều khiển**                     | **Kết quả**                                                                               |
|-----------------|------------------------------------|-------------------------------------------------------------------------------------------|
| Trang đặt vé    | Một chiều / Khứ hồi                | Chọn loại hành trình; khi khứ hồi hiện và kiểm tra ngày về.                               |
| Trang đặt vé    | Số hành khách                      | Chọn 1–9 hành khách; ở lựa chọn deal, thay số người sẽ gửi kiểm tra lại số chỗ/tổng tiền. |
| Trang đặt vé    | Đổi hành trình                     | Trở lại tìm/chọn hành trình khác khi đang chọn deal.                                      |
| Trang đặt vé    | Chọn lại lượt đi                   | Quay lại thay lượt đi trong luồng khứ hồi.                                                |
| Trang checkout  | ← Lưu thông tin và chọn lại chuyến | Quay về chọn chuyến, giữ thông tin liên hệ trong luồng nháp.                              |
| Trang checkout  | Cập nhật giá (submit ẩn)           | Submit quote nội bộ; được gọi khi nhấn Enter ở ô mã giảm giá.                             |
| Trang tra cứu   | Xem đơn đặt →                      | Gửi mã đơn và access key để lấy chi tiết.                                                 |
| Trang chi tiết  | Hiện khóa tra cứu riêng            | Mở phần khóa riêng; người có khóa có thể xem/yêu cầu hủy.                                 |
| Thanh đầu trang | Đặt vé / Tra cứu đơn đặt           | Điều hướng đến trang tìm chuyến hoặc tra cứu.                                             |
| Chân trang      | Thông tin & quyền riêng tư         | Mở trang thông tin quyền riêng tư.                                                        |

Lưu ý: các liên kết điều hướng, phần mở rộng details/summary và lựa chọn radio/select không phải tất cả đều là button HTML. Bảng này gom cả nút và điều khiển tương tác để không bỏ sót các thao tác người dùng nhìn thấy trong Razor Pages.

# 9. Dữ liệu và kiểm tra đầu vào

| **Thực thể** | **Thuộc tính chính trên form**                                                                    | **Luật xác thực ở BUS**                                                                                                                                                                   |
|--------------|---------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Khách hàng   | Mã; họ tên; điện thoại; email; ngày sinh; giới tính; số giấy tờ.                                  | Bắt buộc tên, điện thoại, email, ngày sinh hợp lệ, giới tính; email đúng định dạng; giới hạn độ dài; ngày sinh không tương lai; không trùng điện thoại/email/giấy tờ.                     |
| Nhân viên    | Mã; họ tên; điện thoại; email; chức vụ; ngày vào làm; trạng thái.                                 | Tên, điện thoại, email, chức vụ bắt buộc; email hợp lệ; giới hạn độ dài; trạng thái ACTIVE/INACTIVE; không trùng điện thoại/email.                                                        |
| Mã giảm giá  | ID; code; mô tả; loại; value; min order; max discount; thời hạn; usage limit; used count; status. | Code duy nhất; loại PERCENT/FIXED; value \> 0; phần trăm ≤ 100; tiền/đơn tối thiểu hợp lệ; thời gian kết thúc sau bắt đầu; usage limit không thấp hơn used count; status ACTIVE/INACTIVE. |

## 9.1. Khi có dữ liệu chưa lưu

Các form quản trị lưu ảnh chụp trạng thái ban đầu. Khi người dùng chọn dòng khác, chuyển module hoặc đóng cửa sổ, chương trình so sánh dữ liệu hiện tại; nếu khác trạng thái ban đầu, hộp thoại hỏi có bỏ thay đổi chưa lưu hay không.

## 9.2. Lỗi database thường được xử lý

WinForms hiển thị thông báo lỗi và có xử lý riêng cho khóa ngoại/ràng buộc (547), trùng khóa (2601/2627) và deadlock (1205). Lỗi kết nối/cấu hình hiển thị thông tin nguyên nhân để người dùng kiểm tra môi trường. Chưa có kết quả thao tác ghi thực tế trong lượt lập báo cáo.

# 10. Kiểm thử và mức độ xác nhận

Các lệnh dưới đây đã chạy trên source hiện tại; báo cáo giữ riêng kiểm tra logic offline, GUI chỉ đọc và CRUD ghi database. Không gộp chúng thành tuyên bố “đã test toàn bộ CRUD”.

| **Kiểm tra**                                     | **Kết quả đã ghi nhận**                                  | **Phạm vi thực tế**                                                                                 |
|--------------------------------------------------|----------------------------------------------------------|-----------------------------------------------------------------------------------------------------|
| dotnet build FlightBookingSystem.slnx -c Release | Thành công; 0 cảnh báo, 0 lỗi.                           | Biên dịch solution; không chứng minh mọi thao tác runtime.                                          |
| FlightBooking.ManagementChecks                   | 81 kiểm tra đạt.                                         | Logic BUS quản lý và xác thực offline.                                                              |
| FlightBooking.Checks                             | 121 kiểm tra đạt; SQL write checks được skip theo guard. | Logic booking/business offline; phần ghi SQL không chạy.                                            |
| FlightBooking.WinFormsChecks -- --dropdown-only  | 8 kiểm tra đạt.                                          | Lựa chọn/hiển thị dropdown WinForms.                                                                |
| WinFormsChecks -- --interaction --layout         | 103 kiểm tra GUI đạt trên dữ liệu đang có.               | Đọc dữ liệu, bố cục, chọn dòng, lọc/chọn và kiểm tra trạng thái UI; không gọi INSERT/UPDATE/DELETE. |
| Ảnh form khách hàng/nhân viên/mã giảm giá        | Ảnh bố cục đã chụp bằng DTO minh họa.                    | Không kết nối SQL; nút ghi không được bấm trong lần chụp.                                           |

## 10.1. Thao tác chưa xác nhận trong lượt báo cáo

- Chưa chạy thêm, cập nhật, xóa trực tiếp trên database thật.
- Chưa chạy giao dịch đặt vé/hủy vé ghi nhiều bảng trên database kiểm thử đã duyệt.
- Chưa chụp ảnh kết quả sau CRUD thật; các ảnh quản lý có nhãn dữ liệu giả.

Một lần chạy helper tùy chỉnh có thể kích hoạt nút CRUD trong lúc dùng connection string database hiện có đã bị hệ thống tự động phê duyệt chặn, vì helper chưa chứng minh được chỉ đọc và người dùng chưa yêu cầu ghi/xóa dữ liệu đó. Mình không thử lại qua đường khác. Do vậy các kết quả ghi DB được để ở trạng thái chưa kiểm tra; muốn nghiệm thu phần này cần database test riêng đã được người phụ trách cho phép và chạy đúng TestPlan của repo.

# 11. Cách chạy và thử an toàn

README yêu cầu Windows, .NET 10 SDK, SQL Server và quyền truy cập database được nhóm cho phép. Trước khi chạy WinForms hoặc Web, mở PowerShell tại thư mục repo và cấu hình connection string trong terminal hiện tại; không ghi giá trị bí mật vào source, ảnh báo cáo hoặc Git.

Tên biến được README dùng: ConnectionStrings\_\_FlightBookingDB. DAO quản lý còn hỗ trợ FLIGHTBOOKING_DB_CONNECTION làm fallback. Với database test, dùng đúng server/database được nhóm phê duyệt; không chạy script seed hoặc test ghi trên DB đang chứa dữ liệu nhóm.

## 11.1. Các bước kiểm tra CRUD trong môi trường được duyệt

1.  Xác nhận với phụ trách database rằng database riêng dùng cho kiểm thử và dữ liệu có thể bị thay đổi.

2.  Đọc Database/TestPlan/README.md; chuẩn bị đủ biến môi trường và chạy preflight bắt buộc.

3.  Khởi động WinForms, kiểm tra đọc danh sách trước; dùng bản ghi test, không dùng thông tin cá nhân thật.

4.  Thêm một bản ghi hợp lệ; tải lại để xác nhận đã lưu; thử trùng dữ liệu để xác nhận BUS từ chối.

5.  Chọn đúng bản ghi test, cập nhật một trường; tải lại và xác nhận giá trị mới.

6.  Xóa đúng bản ghi test sau hộp thoại xác nhận; tải lại và xác nhận bản ghi không còn.

7.  Với mã giảm giá, thử PERCENT 100, trên 100, FIXED, thời hạn đảo, hạn mức thấp hơn số lượt đã dùng.

8.  Ghi lại kết quả và ảnh sau thao tác; không chạy bất kỳ lệnh xóa database/schema nào trên DB dùng chung.

## 11.2. Chạy ứng dụng theo README

WinForms: dotnet run --no-build --project src/FlightBooking.WinForms. Website: dotnet run --no-build --no-launch-profile --project src/FlightBooking.Web -- --urls http://127.0.0.1:5087. Chỉ chạy sau khi terminal có cấu hình kết nối đến DB đã được duyệt.

# 12. Tổng kết và tài liệu đối chiếu

Các chức năng quản trị và luồng website được lập danh mục từ source. Build và các bộ kiểm tra offline/GUI chỉ đọc đã đạt kết quả nêu trên. Bằng chứng hiện có chưa đủ để kết luận thao tác ghi CRUD trên SQL Server hoặc đặt/hủy vé qua transaction đã nghiệm thu trong lượt này. Báo cáo đánh dấu rõ phạm vi đó để người đọc phân biệt mô tả code với kết quả đã chạy.

## 12.1. Điểm cần lưu ý khi trình bày

- Phân biệt mã bản ghi IDENTITY do SQL tạo với các trường dữ liệu người dùng nhập.
- Giải thích vai trò DTO → BUS → DAO và nêu BUS là nơi kiểm tra dữ liệu nghiệp vụ.
- Khi demo CRUD, chọn database riêng được phép và dùng dữ liệu giả.
- Nêu rõ tìm kiếm nâng cao dùng ArrayList theo yêu cầu bài tập.
- Không nói ảnh DTO giả là bằng chứng dữ liệu thật đã lưu.

## 12.2. Nguồn trong repository

| **Nguồn**                                                    | **Được dùng để đối chiếu**                                                  |
|--------------------------------------------------------------|-----------------------------------------------------------------------------|
| README.md                                                    | Cấu trúc hệ thống, môi trường, cách chạy, kết nối và quy tắc test database. |
| Docs/HuongDanHoc_Customer_Employee_DiscountCode.md           | Tài liệu học và nghiệp vụ ba thực thể.                                      |
| src/FlightBooking.DTO, DAO, BUS                              | Thuộc tính DTO, truy vấn DAO, xác thực và tìm kiếm.                         |
| src/FlightBooking.WinForms                                   | Nút, bố cục, event handler, trạng thái chưa lưu và danh sách.               |
| src/FlightBooking.Web/Pages và wwwroot/js                    | Các nút/điều khiển và hành vi giao diện khách đặt vé.                       |
| tests/FlightBooking.ManagementChecks, Checks, WinFormsChecks | Phạm vi và kết quả các bộ kiểm tra.                                         |
