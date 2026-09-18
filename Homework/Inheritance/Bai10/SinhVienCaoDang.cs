using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai10
{
    public class SinhVienCaoDang : SinhVien
    {
        public double DiemThucHanh { get; set; }

        public SinhVienCaoDang(string maSV, string hoTen, double diemTB, double diemThucHanh)
            : base(maSV, hoTen, diemTB)
        {
            DiemThucHanh = diemThucHanh;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Hệ: Cao đẳng       | Điểm thực hành: {DiemThucHanh:F1}";
        }
    }
}
