using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai10
{
    public class SinhVienTrungCap : SinhVien
    {
        public string NganhDaoTao { get; set; }
        // Hệ trung cấp có thời gian cố định 2 năm theo yêu cầu
        public const int ThoiGianDaoTao = 2;

        public SinhVienTrungCap(string maSV, string hoTen, double diemTB, string nganhDaoTao)
            : base(maSV, hoTen, diemTB)
        {
            NganhDaoTao = nganhDaoTao;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Hệ: Trung cấp ({ThoiGianDaoTao} năm) | Ngành: {NganhDaoTao}";
        }
    }
}
