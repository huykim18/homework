using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai1
{
    internal class Class1
    {
        static void Main(string[] args)
        {
            // a. Cài đặt danh sách với chức năng thừa kế
            List<ChuyenXe> danhSach = new List<ChuyenXe>();

            // b. Tạo sẵn mỗi loại 2 chuyến xe
            danhSach.Add(new ChuyenXeNoiThanh("NT01", "Nguyen Van A", "51B-111", 1500000, "Tuyen 01", 45.5));
            danhSach.Add(new ChuyenXeNoiThanh("NT02", "Tran Van B", "51B-222", 1200000, "Tuyen 02", 30.0));
            danhSach.Add(new ChuyenXeNgoaiThanh("NG01", "Le Van C", "51B-333", 5000000, "Vung Tau", 2));
            danhSach.Add(new ChuyenXeNgoaiThanh("NG02", "Pham Van D", "51B-444", 7500000, "Nha Trang", 3));

            // Xuất thông tin các chuyến xe (sử dụng tính đa hình của ToString)
            Console.WriteLine("=============================================== DANH SACH CHUYEN XE ===============================================");
            foreach (var cx in danhSach)
            {
                // Gọi ToString() tự động
                Console.WriteLine(cx);
            }
            Console.WriteLine("===================================================================================================================");

            // Tính toán doanh thu
            double tongDoanhThu = 0;
            double doanhThuNoiThanh = 0;
            double doanhThuNgoaiThanh = 0;

            foreach (var cx in danhSach)
            {
                tongDoanhThu += cx.DoanhThu;

                if (cx is ChuyenXeNoiThanh)
                {
                    doanhThuNoiThanh += cx.DoanhThu;
                }
                else if (cx is ChuyenXeNgoaiThanh)
                {
                    doanhThuNgoaiThanh += cx.DoanhThu;
                }
            }

            // Xuất báo cáo doanh thu
            Console.WriteLine("\n=== THONG KE DOANH THU ===");
            Console.WriteLine($"1. Tong doanh thu Noi thanh:   {doanhThuNoiThanh,12:N0} VND");
            Console.WriteLine($"2. Tong doanh thu Ngoai thanh: {doanhThuNgoaiThanh,12:N0} VND");
            Console.WriteLine($"3. Tong tat ca cac chuyen:     {tongDoanhThu,12:N0} VND");

            Console.ReadLine();
        }
    }
}
