using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai2
{
    public abstract class Sach
    {
        public string MaSach { get; set; }
        public DateTime NgayNhap { get; set; }
        public double DonGia { get; set; }
        public int SoLuong { get; set; }
        public string NhaXuatBan { get; set; }

        public Sach() { }

        public Sach(string maSach, DateTime ngayNhap, double donGia, int soLuong, string nhaXuatBan)
        {
            MaSach = maSach;
            NgayNhap = ngayNhap;
            DonGia = donGia;
            SoLuong = soLuong;
            NhaXuatBan = nhaXuatBan;
        }

        // Phương thức trừu tượng tính thành tiền để các lớp con tự triển khai
        public abstract double GetThanhTien();

        public override string ToString()
        {
            return $"Mã sách: {MaSach,-5} | Ngày nhập: {NgayNhap:dd/MM/yyyy} | Đơn giá: {DonGia,8:N0} | Số lượng: {SoLuong,-3} | NXB: {NhaXuatBan,-12}";
        }

    }
}
