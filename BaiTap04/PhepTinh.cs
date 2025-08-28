using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap04
{
    public class PhepTinh
    {
        public string ChaoHoi(string hoten, string gioitinh)
        {
            if (gioitinh == "Nam")
            {
                return "Chào ông " + hoten;
            }
            else
            {
                return "Chào bà " + hoten;
            }
        }
        public int USCLN(int m, int n)
        {
            m = Math.Abs(m);
            n = Math.Abs(n);
            while (n != 0)
            {
                int r = m % n;
                m = n;
                n = r;
            }
            return m;
        }
    }
}
