using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap03
{
    internal class PhepTinh
    {
        public int GiaiThua(int n)
        {
            if (n < 0)
                throw new ArgumentException("Khong the tinh giai thua cua so am");
            if (n == 0 || n == 1)
                return 1;
            int giaiThua = 1;
            for (int i = 2; i <= n; i++)
                giaiThua *= i;
            return giaiThua;
        }

        public int Tong1n(int n)
        {
            if (n < 1)
                throw new ArgumentException("n phai lon hon hoac bang 1");
            int tong = 0;
            for (int i = 1; i <= n; i++)
                tong += i;
            return tong;
        }
    }
}
