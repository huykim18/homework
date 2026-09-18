using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai3
{
    public class GiaoDichTienTe : GiaoDich
    {
        public double TiGia { get; set; }
        public string LoaiTienTe { get; set; } // "VN", "USD", "Euro"

        public GiaoDichTienTe(string maGiaoDich, DateTime ngayGiaoDich, double donGia, int soLuong, double tiGia, string loaiTienTe)
            : base(maGiaoDich, ngayGiaoDich, donGia, soLuong)
        {
            TiGia = tiGia;
            LoaiTienTe = loaiTienTe;
        }

        // Ghi đè công thức tính thành tiền cho Tiền tệ
        public override double TinhThanhTien()
        {
            if (LoaiTienTe == "USD" || LoaiTienTe == "Euro")
            {
                return SoLuong * DonGia * TiGia;
            }
            else // Tiền VN
            {
                return SoLuong * DonGia;
            }
        }

        public override string ToString()
        {
            return base.ToString() + $" | Loại: Tiền tệ | Loại tiền: {LoaiTienTe,-6} | Tỉ giá: {TiGia,-5} | Thành tiền: {TinhThanhTien(),15:N0}";
        }
    }
}
