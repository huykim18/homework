using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai1
{
    public class ChuyenXeNoiThanh : ChuyenXe
    {
        public string SoTuyen { get; set; }
        public double SoKm { get; set; }

        public ChuyenXeNoiThanh(string maSo, string taiXe, string soXe, double doanhThu, string soTuyen, double soKm)
            : base(maSo, taiXe, soXe, doanhThu)
        {
            SoTuyen = soTuyen;
            SoKm = soKm;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Loại: Nội Thành  | Số tuyến: {SoTuyen,-8} | Số km: {SoKm}";
        }
    }
}
