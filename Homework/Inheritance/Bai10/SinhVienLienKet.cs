using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai10
{
    public class SinhVienLienKet : SinhVien
    {
        public string QuocGia { get; set; } // Australia, US...
        public double DiemIELTS { get; set; }

        public SinhVienLienKet(string maSV, string hoTen, double diemTB, string quocGia, double diemIELTS)
            : base(maSV, hoTen, diemTB)
        {
            QuocGia = quocGia;
            DiemIELTS = diemIELTS;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Hệ: Liên kết       | Quốc gia: {QuocGia,-9} | IELTS: {DiemIELTS:F1}";
        }
    }
}
