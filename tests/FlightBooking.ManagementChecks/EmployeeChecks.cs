using FlightBooking.BUS;
using FlightBooking.DTO;

namespace FlightBooking.ManagementChecks;

internal static class EmployeeChecks
{
    public static void Run()
    {
        var bus = new NhanVienBUS();

        NhanVienDTO missingPosition = ValidEmployee();
        missingPosition.ChucVu = " ";
        CheckAssert.ErrorContains(bus.ThemNhanVien(missingPosition), "Chức vụ", "Employee rejects a blank position before database access");

        NhanVienDTO badStatus = ValidEmployee();
        badStatus.TrangThai = "PAUSED";
        CheckAssert.ErrorContains(bus.ThemNhanVien(badStatus), "Trạng thái", "Employee rejects an unsupported status before database access");

        var negative = ValidEmployee(); negative.Luong = -0.01m;
        CheckAssert.ErrorContains(bus.ThemNhanVien(negative), "Lương", "Employee rejects negative salary before SQL");
        var precision = ValidEmployee(); precision.Luong = 1.001m;
        CheckAssert.ErrorContains(bus.ThemNhanVien(precision), "thập phân", "Employee rejects salary beyond cents before SQL");
        var address = ValidEmployee(); address.DiaChi = new string('x', 256);
        CheckAssert.ErrorContains(bus.ThemNhanVien(address), "Địa chỉ", "Employee rejects oversized address before SQL");
        var gender = ValidEmployee(); gender.GioiTinh = "???";
        CheckAssert.ErrorContains(bus.ThemNhanVien(gender), "Giới tính", "Employee rejects unknown gender before SQL");
        NhanVienDTO badEmail = ValidEmployee();
        badEmail.Email = "not-an-email";
        CheckAssert.ErrorContains(bus.ThemNhanVien(badEmail), "Email", "Employee rejects an invalid email before database access");
    }

    private static NhanVienDTO ValidEmployee() => new()
    {
        HoTen = "Nhan vien Demo",
        DienThoai = "0900000001",
        Email = "staff@example.test",
        ChucVu = "Nhân viên",
        NgayVaoLam = new DateTime(2024, 1, 1),
        TrangThai = "ACTIVE"
    };
}
