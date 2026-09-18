using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai10
{
    public class Class1
    {
        static void Main(string[] args)
        {
            // Nhập thông tin sinh viên thông qua Constructor (Đa hình)
            List<SinhVien> danhSachSV = new List<SinhVien>
            {
                new SinhVienTrungCap("TC01", "Nguyen Van A", 7.5, "Dien Cong Nghiep"),
                new SinhVienCaoDang("CD01", "Le Thi B", 8.0, 8.5),
                new SinhVienDaiHoc("DH01", "Tran Van C", 8.2, "AI Application", 9.0),
                new SinhVienLienKet("LK01", "Pham Thi D", 7.8, "Australia", 6.5),
                new SinhVienLienKet("LK02", "Hoang Van E", 8.5, "US", 7.0)
            };

            // Hiển thị thông tin sinh viên
            Console.WriteLine(" DANH SACH SINH VIEN TRUONG DAI HOC X ");
            foreach (var sv in danhSachSV)
            {
                // Tự động gọi hàm ToString() tương ứng của từng hệ đào tạo
                Console.WriteLine(sv.ToString());
            }
            Console.ReadLine();
        }
    }
}
