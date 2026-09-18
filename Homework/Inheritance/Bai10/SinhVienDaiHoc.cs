using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai10
{
    public class SinhVienDaiHoc : SinhVien
    {
        public string TenLuanVan { get; set; }
        public double DiemLuanVan { get; set; }

        public SinhVienDaiHoc(string maSV, string hoTen, double diemTB, string tenLuanVan, double diemLuanVan)
            : base(maSV, hoTen, diemTB)
        {
            TenLuanVan = tenLuanVan;
            DiemLuanVan = diemLuanVan;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Hệ: Đại học        | Luận văn: {TenLuanVan} (Điểm: {DiemLuanVan:F1})";
        }
    }
}

