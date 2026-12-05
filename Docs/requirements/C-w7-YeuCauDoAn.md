# Yêu cầu đồ án bổ sung

1. Mô hình 3-Layer ver2 (tạo class `MyConnection`)
2. Tìm kiếm trên ArrayList → viết trong BUS
3. Tạo Form main-sub: các bảng quan hệ 1-n
   - Liên kết 2 ListView: click 1 row hóa đơn → n row chi tiết hóa đơn

   ![Form Receive (phiếu nhận ↔ chi tiết hàng)](media/01-receive.png)

   ![Master Detail View Northwind (Orders ↔ Order Details)](media/02-northwind-master-detail.png)

   ![Advance Payment (danh sách ↔ Payment Schedule)](media/03-advance-payment.png)

   ![Review Orders (Order ↔ Order Details)](media/04-review-orders.png)

4. Tạo nút `...` hỗ trợ tìm kiếm → lấy thông tin → điền form: sử dụng biến `static`

   ![Employee Orders ↔ Order Details](media/05-employee-orders.png)

   ![Add Product To Inventory có nút Product Search](media/06-add-product-inventory.png)

   ![Customers với hộp thoại tìm kiếm](media/07-customers-search.png)

5. Lưu ý tính duy nhất của dữ liệu: vd mã sinh viên
6. Lưu ý các field **bị thay đổi dữ liệu**:
   1. Bán hàng → giảm số lượng có của sản phẩm
   2. Nhập hàng → tăng số lượng có của sản phẩm
7. Lưu ý có field dữ liệu không được nhập
8. **Tìm kiếm nâng cao: dùng các phép toán `and`, `or`, `not`, `>`, `≥`, `<`, `≤`, `<>` để lọc dữ liệu trên 1 field or nhiều field**
9. Table tham số
10. Thống kê: 3 bảng (tiền)
    1. Tổng thu (hóa đơn), tổng chi (phiếu nhập hàng), lợi nhuận
       1. **Từ ngày → đến ngày**
       2. Theo tháng/quý/năm

**Tổng tiền hóa đơn theo nhân viên và quý, năm**

|      | Q1 | Q2 | Q3 | Q4 | TC |
|------|----|----|----|----|----|
| NV 1 |    |    |    |    |    |
| NV 2 |    |    |    |    |    |
| NV 3 |    |    |    |    |    |
| TC   |    |    |    |    |    |

**Tổng tiền hóa đơn theo khách hàng và quý, năm**

|      | Q1 | Q2 | Q3 | Q4 | TC |
|------|----|----|----|----|----|
| KH 1 |    |    |    |    |    |
| KH 2 |    |    |    |    |    |
| KH 3 |    |    |    |    |    |
| TC   |    |    |    |    |    |

**Tổng tiền hóa đơn theo sản phẩm và quý (hóa đơn & CTHD)**

|      | Q1 | Q2 | Q3 | Q4 | TC |
|------|----|----|----|----|----|
| Sp 1 |    |    |    |    |    |
| Sp 2 |    |    |    |    |    |
| Sp 3 |    |    |    |    |    |
| TC   |    |    |    |    |    |

11. **(1đ) Export-import file xls**
12. **(1đ) Report → pdf: hóa đơn, bảng điểm**

    ![Crystal Report "Employee Report"](media/08-crystal-report.png)

13. Mẫu màn hình chính (desktop)
    - **form desktop**

      ![Workflow Management System (kissflow)](media/09-kissflow-desktop.png)

    - **menu left**, **form con**

      ![CarRental: menu trái và form con](media/10-carrental-menu-left.png)

14. Viết báo cáo cuối kỳ
    1. Trang bìa
       1. Đồ án học phần Lập trình C#
       2. Tên đề tài
       3. Thông tin nhóm sinh viên, lớp
       4. GVHD: Phùng Thái Thiên Trang
       5. Dòng cuối: Tháng 12/2026
    2. Nội dung chính

       > I. Giới thiệu đề tài
       >
       > II. Thiết kế mô hình CSDL: chụp màn hình CSDL, lưu ý ảnh phải rõ nét
       >
       > III. Các chức năng chính
       > Liệt kê các chức năng chính 1, 2, 3, …, các chức năng con: a, b, c, …, mỗi chức năng thực hiện:
       > - a. Giới thiệu chức năng
       > - b. Chụp màn hình form, chú thích các thành phần trên form
       > - c. Thuyết minh công thức tính toán: thành tiền, tổng tiền, tổng lương, giảm giá, …
       > - d. Mỗi hàm (chức năng): xác định đầu vào, đầu ra dữ liệu, xử lý tính toán…
       >
       > IV. Hướng dẫn cài đặt đồ án
       > - a. Chụp màn hình cây thư mục chứa source, thấy rõ phân lớp GUI-BUS-DAO
       > - b. Cách kết nối CSDL
       > - c. Cách cài đặt và link download các tool hoặc thư viện sử dụng trong đồ án
       >
       > V. Sản phẩm đồ án: link chứa source code và file báo cáo đồ án DOC/PDF

    - Lưu ý: báo cáo không quá 20 trang, font chữ Times New Roman size 13, không có trang mục lục.

      ![Modules of Sales Management System](media/11-sales-modules.png)

15. Lưu ý nếu CSDL có lưu trữ tiếng Việt: nối thêm text này vào cuối chuỗi kết nối với CSDL: `?useUnicode=yes&characterEncoding=UTF-8`
16. Time line
    1. Tuần 9+10: kiểm tra giấy 10', viết 1-2 hàm
    2. Tuần 11+12: chấm đồ án, bóc thăm thứ tự chấm
