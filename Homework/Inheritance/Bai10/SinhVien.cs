using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai10
{
    public abstract class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public double DiemTB { get; set; }

        public SinhVien(string maSV, string hoTen, double diemTB)
        {
            MaSV = maSV;
            HoTen = hoTen;
            DiemTB = diemTB;
        }

        // Ghi đè hiển thị thông tin chung
        public override string ToString()
        {
            return $"Mã SV: {MaSV,-8} | Họ tên: {HoTen,-15} | Điểm TB: {DiemTB,4:F1}";
        }

        // Định danh sinh viên bằng Mã SV
        public override bool Equals(object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
                return false;

            SinhVien other = (SinhVien)obj;
            return this.MaSV == other.MaSV;
        }

        public override int GetHashCode()
        {
            return MaSV != null ? MaSV.GetHashCode() : 0;
        }
    }
}
