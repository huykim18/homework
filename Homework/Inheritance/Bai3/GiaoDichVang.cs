using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai3
{
    public class GiaoDichVang : GiaoDich
    {
        public string LoaiVang { get; set; }

        public GiaoDichVang(string maGiaoDich, DateTime ngayGiaoDich, double donGia, int soLuong, string loaiVang)
            : base(maGiaoDich, ngayGiaoDich, donGia, soLuong)
        {
            LoaiVang = loaiVang;
        }

        // Ghi đè công thức tính thành tiền cho Vàng
        public override double TinhThanhTien()
        {
            return SoLuong * DonGia;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Loại: Vàng    | Loại vàng: {LoaiVang,-6} | Thành tiền: {TinhThanhTien(),15:N0}";
        }
    }
}
