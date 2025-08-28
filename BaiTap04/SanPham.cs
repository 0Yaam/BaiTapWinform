using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap04
{
    internal class SanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string LoaiSanPham { get; set; }
        public DateTime NgaySanXuat { get; set; }

        public SanPham()
        {
            
        }
        public SanPham(string maSanPham, string tenSanPham, string loaiSanPham, DateTime ngaySanXuat)
        {
            maSanPham = MaSanPham;
            tenSanPham = TenSanPham;
            loaiSanPham = LoaiSanPham;
            ngaySanXuat = NgaySanXuat;
        }
        public string HienThiThongTin()
        {
            return $"MaSanPham: {MaSanPham}, TenSanPham: {TenSanPham}, LoaiSanPham: {LoaiSanPham}, NgaySanXuat: {NgaySanXuat.ToShortDateString()}";
        }

        public string NamHetHan()
        {
            DateTime ngayHetHan = NgaySanXuat.AddYears(3);
            return ngayHetHan.ToString("dd/MM/yyyy");
        }





    }
}
