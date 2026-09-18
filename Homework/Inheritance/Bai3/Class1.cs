using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai3
{
    public class Class1
    {
        static void Main(string[] args)
        {
            List<GiaoDich> danhSach = new List<GiaoDich>();

            // 1. Tạo sẵn mỗi loại 3 giao dịch
            // Giao dịch vàng (Cố tình cho 1 mã có đơn giá > 1 tỷ để test)
            danhSach.Add(new GiaoDichVang("GDV01", new DateTime(2023, 10, 01), 6800000, 10, "9999"));
            danhSach.Add(new GiaoDichVang("GDV02", new DateTime(2023, 10, 05), 6900000, 5, "SJC"));
            danhSach.Add(new GiaoDichVang("GDV03", new DateTime(2023, 10, 10), 1200000000, 2, "KimCuong")); // Đơn giá 1.2 tỷ

            // Giao dịch tiền tệ (Cố tình cho 1 mã có đơn giá > 1 tỷ để test)
            danhSach.Add(new GiaoDichTienTe("GDT01", new DateTime(2023, 10, 02), 24500, 1000, 1.0, "USD"));
            danhSach.Add(new GiaoDichTienTe("GDT02", new DateTime(2023, 10, 06), 26000, 500, 1.2, "Euro"));
            danhSach.Add(new GiaoDichTienTe("GDT03", new DateTime(2023, 10, 12), 1500000000, 1, 1.0, "VN")); // Đơn giá 1.5 tỷ

            // In danh sách ban đầu
            Console.WriteLine("========================================================= DANH SACH GIAO DICH =========================================================");
            foreach (var gd in danhSach)
            {
                Console.WriteLine(gd);
            }
            Console.WriteLine("=======================================================================================================================================\n");

            // 2. Tính tổng số lượng cho từng loại
            int tongSoLuongVang = 0;
            int tongSoLuongTienTe = 0;

            // 3. Tính trung bình thành tiền của giao dịch tiền tệ
            double tongTienGDTienTe = 0;
            int demGDTienTe = 0;

            foreach (var gd in danhSach)
            {
                if (gd is GiaoDichVang)
                {
                    tongSoLuongVang += gd.SoLuong;
                }
                else if (gd is GiaoDichTienTe)
                {
                    tongSoLuongTienTe += gd.SoLuong;
                    tongTienGDTienTe += gd.TinhThanhTien();
                    demGDTienTe++;
                }
            }

            Console.WriteLine("THONG KE SO LUONG");
            Console.WriteLine($"- Tổng số lượng Giao dịch Vàng: {tongSoLuongVang}");
            Console.WriteLine($"- Tổng số lượng Giao dịch Tiền tệ: {tongSoLuongTienTe}\n");

            Console.WriteLine("TRUNG BINH THANH TIEN");
            double trungBinhTienTe = demGDTienTe > 0 ? tongTienGDTienTe / demGDTienTe : 0;
            Console.WriteLine($"- Trung bình thành tiền của Giao dịch Tiền tệ: {trungBinhTienTe:N0} VNĐ\n");

            // 4. Xuất ra các giao dịch có đơn giá > 1 tỷ (1,000,000,000)
            Console.WriteLine("CAC GIAO DICH CO DON GIA > 1 TY");
            bool coGiaoDichLon = false;
            foreach (var gd in danhSach)
            {
                if (gd.DonGia > 1000000000)
                {
                    Console.WriteLine(gd);
                    coGiaoDichLon = true;
                }
            }

            if (!coGiaoDichLon)
            {
                Console.WriteLine("Ko co giao dich nao co don gia > 1 ty.");
            }

            Console.ReadLine();
        }
    }
}
