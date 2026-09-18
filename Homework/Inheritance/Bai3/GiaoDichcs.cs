using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai3
{
    public abstract class GiaoDich
    {
        public string MaGiaoDich { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public double DonGia { get; set; }
        public int SoLuong { get; set; }

        public GiaoDich(string maGiaoDich, DateTime ngayGiaoDich, double donGia, int soLuong)
        {
            MaGiaoDich = maGiaoDich;
            NgayGiaoDich = ngayGiaoDich;
            DonGia = donGia;
            SoLuong = soLuong;
        }

        // Phương thức trừu tượng để tính Thành Tiền (đa hình)
        public abstract double TinhThanhTien();

        public override string ToString()
        {
            return $"Mã GD: {MaGiaoDich,-6} | Ngày: {NgayGiaoDich.ToString("dd/MM/yyyy"),-10} | Đơn giá: {DonGia,13:N0} | Số lượng: {SoLuong,-5}";
        }

        // So sánh 2 giao dịch dựa trên Mã Giao Dịch
        public override bool Equals(object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
            {
                return false;
            }

            GiaoDich other = (GiaoDich)obj;
            return this.MaGiaoDich == other.MaGiaoDich;
        }

        // Băm dữ liệu dựa trên Mã Giao Dịch
        public override int GetHashCode()
        {
            return MaGiaoDich != null ? MaGiaoDich.GetHashCode() : 0;
        }
    }
}
