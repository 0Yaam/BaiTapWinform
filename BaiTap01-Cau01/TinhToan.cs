using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap01_Cau01
{
    internal class TinhToan
    {
       public void CongHaiSo(int a, int b, out int kq)
        {
            kq = a + b;
        }

        public int TinhTongDaySo(int n)
        {
            int s = 0;
            for (int i = 1; i <= n; i++)
            {
                s += i;
            }
            return s;
        }
    }
}
