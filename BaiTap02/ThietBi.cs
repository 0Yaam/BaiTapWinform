using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap02
{
    internal class ThietBi
    {
        //MaThietBi, TenThietBi, NuocSanXuat, DonGia, SoLuong.
        public string MaThietBi { get; set; }
        public string TenThietBi { get; set; }
        public string NuocSanXuat { get; set; }
        public double DonGia { get; set; }
        public int SoLuong { get; set; }

        public ThietBi()
        {
            
        }
        public ThietBi(string maThietBi, string tenThietBi, string nuocSanXuat, double donGia, int soLuong )
        {
            MaThietBi = maThietBi;
            TenThietBi = tenThietBi;
            NuocSanXuat = nuocSanXuat;
            DonGia = donGia;
            SoLuong = soLuong;
        }

        public string HienThi()
        {
            return $"{MaThietBi,-10}{TenThietBi,-20}{NuocSanXuat,-10}{DonGia,10}{SoLuong,15}";
        }

        public double ThanhTien(double dongia, int soluong)
        {
            return dongia * soluong;
        }



    }
}
