using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap03
{
    internal class NhanVien
    {
        //MaNV, HoTen, NgaySinh, HeSoLuong, HeSoPhuCap.
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public float HeSoLuong { get; set; }
        public float HeSoPhuCap { get; set; }

        public NhanVien()
        {
            
        }


        public NhanVien(string maNV, string hoTen, DateTime ngaySinh, float heSoLuong, float heSoPhuCap)
        {
            maNV = MaNV;
            hoTen = HoTen;
            ngaySinh = NgaySinh;
            heSoLuong = HeSoLuong;
            heSoPhuCap = HeSoPhuCap;
        }


        public float TinhLuong( float heSoLuong, float heSoPhuCap)
        {
            return (heSoLuong + heSoPhuCap) * 1150000;
        }

        public string HienThiThongTin()
        {
            return $"MaNV: {MaNV}, HoTen: {HoTen}, NgaySinh: {NgaySinh.ToShortDateString()}, HeSoLuong: {HeSoLuong}, HeSoPhuCap: {HeSoPhuCap}, Luong: {TinhLuong(HeSoLuong,HeSoPhuCap)}";
        }
    }
}
