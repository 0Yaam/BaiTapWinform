using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap02
{
    internal class TinhToan
    {
        public float Cong(float a, float b)
        {
            return a + b;
        }
        public float Tru(float a, float b)
        {
            return a - b;
        }
        public float Nhan(float a, float b)
        {
            return a * b;
        }
        public float Chia(float a, float b)
        {
            if (b != 0)
                return a / b;
            else
                throw new DivideByZeroException("Khong the chia cho 0");
        }

        public void NoiChuoi(string str1, string str2, out string result)
        {
            result = str1 +" "+ str2;
        }

        public long TinhGiaiThua(int n)
        {
            if (n < 0)
                throw new ArgumentException("Khong the tinh giai thua cua so am");
            if (n == 0 || n == 1)
                return 1;
            long giaiThua = 1;
            for (int i = 2; i <= n; i++)
            {
                giaiThua *= i;
            }
            return giaiThua;
        }

    }
}
