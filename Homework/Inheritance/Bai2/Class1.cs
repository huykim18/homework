using Homework.Inheritance.Bai2;
using System;
using System.Collections.Generic;
using System.Linq; 

namespace QuanLyThuVien
{
    class Program
    {
        // Các phương thức được xây dựng dựa trên UML lớp Test
        static double TinhTongThanhTienSGK(List<Sach> danhSach)
        {
            double tong = 0;
            foreach (var sach in danhSach)
            {
                if (sach is SachGiaoKhoa)
                    tong += sach.GetThanhTien();
            }
            return tong;
        }

        static double TinhTongThanhTienSTK(List<Sach> danhSach)
        {
            double tong = 0;
            foreach (var sach in danhSach)
            {
                if (sach is SachThamKhao)
                    tong += sach.GetThanhTien();
            }
            return tong;
        }

        static List<Sach> TimSachGiaoKhoaTheoNXB(List<Sach> danhSach, string nxb)
        {
            List<Sach> ketQua = new List<Sach>();
            foreach (var sach in danhSach)
            {
                if (sach is SachGiaoKhoa && sach.NhaXuatBan.Equals(nxb, StringComparison.OrdinalIgnoreCase))
                {
                    ketQua.Add(sach);
                }
            }
            return ketQua;
        }

        static double TimThanhTienCaoNhat(List<Sach> danhSach)
        {
            double max = 0;
            foreach (var sach in danhSach)
            {
                if (sach.GetThanhTien() > max)
                {
                    max = sach.GetThanhTien();
                }
            }
            return max;
        }

        static void Main(string[] args)
        {
            List<Sach> danhSach = new List<Sach>();

            // Tạo sẵn mỗi loại 3 cuốn sách vào danh sách (không cần nhập từ bàn phím)
            danhSach.Add(new SachGiaoKhoa("SGK01", new DateTime(2023, 1, 15), 50000, 10, "Giao Duc", true));
            danhSach.Add(new SachGiaoKhoa("SGK02", new DateTime(2022, 5, 20), 45000, 5, "Tre", false));
            danhSach.Add(new SachGiaoKhoa("SGK03", new DateTime(2023, 8, 10), 60000, 20, "Giao Duc", true));

            danhSach.Add(new SachThamKhao("STK01", new DateTime(2023, 2, 10), 120000, 2, "Thanh Nien", 5000));
            danhSach.Add(new SachThamKhao("STK02", new DateTime(2023, 7, 25), 85000, 3, "Tre", 3000));
            danhSach.Add(new SachThamKhao("STK03", new DateTime(2023, 9, 05), 150000, 5, "Kim Dong", 10000));

            Console.WriteLine("DANH SACH CAC LOAI SACH ");
            foreach (var sach in danhSach)
            {
                Console.WriteLine(sach.ToString());
            }
            Console.WriteLine("\n");

            // Tính tổng thành tiền cho từng loại
            Console.WriteLine($"1. Tổng thành tiền Sách giáo khoa: {TinhTongThanhTienSGK(danhSach):N0} VNĐ");
            Console.WriteLine($"2. Tổng thành tiền Sách tham khảo: {TinhTongThanhTienSTK(danhSach):N0} VNĐ\n");

            // Xuất ra các sách giáo khoa của nhà xuất bản K (yêu cầu nhập K)
            Console.Write("3. Nhập tên Nhà xuất bản (K) cần tìm SGK: ");
            string nxbK = Console.ReadLine();
            List<Sach> dsTimKiem = TimSachGiaoKhoaTheoNXB(danhSach, nxbK);

            if (dsTimKiem.Count > 0)
            {
                Console.WriteLine($"   -> Các SGK của nhà xuất bản '{nxbK}':");
                foreach (var sach in dsTimKiem)
                {
                    Console.WriteLine("      " + sach.ToString());
                }
            }
            else
            {
                Console.WriteLine($"   -> Không tìm thấy SGK nào của NXB '{nxbK}'.");
            }

            // Tìm thành tiền cao nhất
            Console.WriteLine($"\n4. Thành tiền cao nhất trong danh sách là: {TimThanhTienCaoNhat(danhSach):N0} VNĐ");

            Console.ReadLine();
        }
    }
}
