using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai2
{
    public class SachThamKhao : Sach
    {
        public double Thue { get; set; }

        public SachThamKhao() { }

        public SachThamKhao(string maSach, DateTime ngayNhap, double donGia, int soLuong, string nhaXuatBan, double thue)
            : base(maSach, ngayNhap, donGia, soLuong, nhaXuatBan)
        {
            Thue = thue;
        }

        public override double GetThanhTien()
        {
            // Thành tiền = số lượng * đơn giá + thuế
            return (SoLuong * DonGia) + Thue;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Loại: STK | Thuế: {Thue,11:N0} | Thành tiền: {GetThanhTien(),10:N0}";
        }
    }
}
