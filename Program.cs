using System.Text;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

await using var db = new AppDbContext();

// Nạp dữ liệu mẫu nếu bảng đang trống
if (!await db.SinhVien.AnyAsync())
{
    db.SinhVien.AddRange(
        new SinhVien { MaSo = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateOnly(2005, 3, 12), DiemTrungBinh = 8.2, DaTotNghiep = false },
        new SinhVien { MaSo = "SV002", HoTen = "Trần Thị Bình", NgaySinh = new DateOnly(2005, 7, 25), DiemTrungBinh = 7.1, DaTotNghiep = false },
        new SinhVien { MaSo = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateOnly(2004, 11, 2), DiemTrungBinh = 9.0, DaTotNghiep = true }
    );
    await db.SaveChangesAsync();
}

while (true)
{
    Console.WriteLine("\n=== QUẢN LÝ SINH VIÊN ===");
    Console.WriteLine("1. Xem danh sách (sắp theo họ tên)");
    Console.WriteLine("2. Tìm theo mã số");
    Console.WriteLine("3. Điểm trung bình cả lớp");
    Console.WriteLine("4. Thêm sinh viên");
    Console.WriteLine("5. Sửa sinh viên");
    Console.WriteLine("6. Xoá sinh viên");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            var ds = await db.SinhVien.AsNoTracking().OrderBy(sv => sv.HoTen).ToListAsync();
            foreach (var sv in ds)
                Console.WriteLine($"[{sv.MaSo}] {sv.HoTen,-18} | NS: {sv.NgaySinh:dd/MM/yyyy} | ĐTB: {sv.DiemTrungBinh:F2} | TN: {(sv.DaTotNghiep ? "Có" : "Chưa")}");
            break;

        case "2":
            Console.Write("Nhập mã số: ");
            string maTim = Console.ReadLine()?.Trim() ?? "";
            var svTim = await db.SinhVien.AsNoTracking().FirstOrDefaultAsync(sv => sv.MaSo == maTim);
            Console.WriteLine(svTim is null
                ? $"Không tìm thấy sinh viên '{maTim}'."
                : $"[{svTim.MaSo}] {svTim.HoTen} | NS: {svTim.NgaySinh:dd/MM/yyyy} | ĐTB: {svTim.DiemTrungBinh:F2} | TN: {(svTim.DaTotNghiep ? "Có" : "Chưa")}");
            break;

        case "3":
            Console.WriteLine(await db.SinhVien.AnyAsync()
                ? $"Điểm trung bình cả lớp: {await db.SinhVien.AverageAsync(sv => sv.DiemTrungBinh):F2}"
                : "Lớp chưa có sinh viên.");
            break;

        case "4":
            Console.Write("Mã số: "); string ma = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Họ tên: "); string ten = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Ngày sinh (yyyy-MM-dd): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out var ns)) { Console.WriteLine("Ngày sinh sai định dạng."); break; }
            Console.Write("Điểm TB: ");
            if (!double.TryParse(Console.ReadLine(), out var diem)) { Console.WriteLine("Điểm phải là số."); break; }
            Console.Write("Đã tốt nghiệp? (y/n): ");
            bool tn = Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) ?? false;

            try
            {
                db.SinhVien.Add(new SinhVien { MaSo = ma, HoTen = ten, NgaySinh = ns, DiemTrungBinh = diem, DaTotNghiep = tn });
                await db.SaveChangesAsync();
                Console.WriteLine("Thêm thành công!");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine($"Lỗi: Mã số '{ma}' đã tồn tại!");
                db.ChangeTracker.Clear();
            }
            break;

        case "5":
            Console.Write("Nhập mã số cần sửa: ");
            string maSua = Console.ReadLine()?.Trim() ?? "";
            var canSua = await db.SinhVien.FirstOrDefaultAsync(sv => sv.MaSo == maSua);
            if (canSua is null) { Console.WriteLine($"Không tìm thấy '{maSua}'."); break; }

            Console.Write($"Họ tên mới ({canSua.HoTen}): ");
            var tenMoi = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(tenMoi)) canSua.HoTen = tenMoi;

            Console.Write($"Điểm TB mới ({canSua.DiemTrungBinh}): ");
            if (double.TryParse(Console.ReadLine(), out var diemMoi)) canSua.DiemTrungBinh = diemMoi;

            Console.Write($"Đã tốt nghiệp? y/n ({(canSua.DaTotNghiep ? "y" : "n")}): ");
            var tnMoi = Console.ReadLine()?.Trim().ToLower();
            if (tnMoi == "y") canSua.DaTotNghiep = true;
            else if (tnMoi == "n") canSua.DaTotNghiep = false;

            await db.SaveChangesAsync();
            Console.WriteLine("Cập nhật thành công!");
            break;

        case "6":
            Console.Write("Nhập mã số cần xoá: ");
            string maXoa = Console.ReadLine()?.Trim() ?? "";
            var canXoa = await db.SinhVien.FirstOrDefaultAsync(sv => sv.MaSo == maXoa);
            if (canXoa is null) { Console.WriteLine($"Không tìm thấy '{maXoa}'."); break; }

            db.SinhVien.Remove(canXoa);
            await db.SaveChangesAsync();
            Console.WriteLine("Đã xoá thành công!");
            break;

        case "0":
            return;
    }
}