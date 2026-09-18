using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai1
{
    internal class ChuyenXeNgoaiThanh : ChuyenXe
    {
        public string NoiDen { get; set; }
        public int SoNgay { get; set; }

        public ChuyenXeNgoaiThanh(string maSo, string taiXe, string soXe, double doanhThu, string noiDen, int soNgay)
            : base(maSo, taiXe, soXe, doanhThu)
        {
            NoiDen = noiDen;
            SoNgay = soNgay;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Loại: Ngoại Thành| Nơi đến: {NoiDen,-9} | Số ngày: {SoNgay}";
        }
    }
}
