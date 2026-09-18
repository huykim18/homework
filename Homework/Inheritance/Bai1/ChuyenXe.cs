using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai1
{
    public class ChuyenXe
    {
        public string MaSoChuyen { get; set; }
        public string HoTenTaiXe { get; set; }
        public string SoXe { get; set; }
        public double DoanhThu { get; set; }

        public ChuyenXe(string maSo, string taiXe, string soXe, double doanhThu)
        {
            MaSoChuyen = maSo;
            HoTenTaiXe = taiXe;
            SoXe = soXe;
            DoanhThu = doanhThu;
        }

        // Ghi đè phương thức xuất chuỗi
        public override string ToString()
        {
            return $"Mã số: {MaSoChuyen,-5} | Tài xế: {HoTenTaiXe,-15} | Số xe: {SoXe,-8} | Doanh thu: {DoanhThu,10:N0}";
        }

        // Ghi đè phương thức so sánh dựa trên Mã số chuyến (Mã số là duy nhất)
        public override bool Equals(object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
            {
                return false;
            }

            ChuyenXe other = (ChuyenXe)obj;
            return this.MaSoChuyen == other.MaSoChuyen;
        }
        public override int GetHashCode()
        {
            return MaSoChuyen != null ? MaSoChuyen.GetHashCode() : 0;
        }
    }
}
