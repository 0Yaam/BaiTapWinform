using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap01_Cau01
{
    public class HangHoa
    {
        public string MaHang { get; set; }
        public string TenHang { get; set; }
        public string  DVT { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }

        public HangHoa()
        {
            
        }

        public HangHoa(string maHang, string tenHang, string dvt, int soLuong, int donGia)
        {
            MaHang = maHang;
            TenHang = tenHang;
            DVT = dvt;
            SoLuong = soLuong;
            DonGia = donGia;

        }
        public string HienThi()
        {
            return $"{MaHang,-10}{TenHang,-20}{DVT,-10}{SoLuong,10}{DonGia,15}";
        }


    }

}
