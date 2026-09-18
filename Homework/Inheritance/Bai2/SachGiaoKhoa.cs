using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai2
{
    public class SachGiaoKhoa : Sach
    {
        // true: Sách mới, false: Sách cũ
        public bool TinhTrang { get; set; }

        public SachGiaoKhoa() { }

        public SachGiaoKhoa(string maSach, DateTime ngayNhap, double donGia, int soLuong, string nhaXuatBan, bool tinhTrang)
            : base(maSach, ngayNhap, donGia, soLuong, nhaXuatBan)
        {
            TinhTrang = tinhTrang;
        }

        public override double GetThanhTien()
        {
            // Tình trạng là "mới" thì Thành tiền = số lượng * đơn giá, nếu "cũ" thì * 50%
            if (TinhTrang)
            {
                return SoLuong * DonGia;
            }
            else
            {
                return SoLuong * DonGia * 0.5;
            }
        }

        public override string ToString()
        {
            string chuoiTinhTrang = TinhTrang ? "Mới" : "Cũ";
            return base.ToString() + $" | Loại: SGK | Tình trạng: {chuoiTinhTrang,-5} | Thành tiền: {GetThanhTien(),10:N0}";
        }
    }

}

