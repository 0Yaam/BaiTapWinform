using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap03
{
    internal class LopMoi
    {
        public void TachChuoi(string hoten, out string s1, out string s2)
        {
            if (string.IsNullOrWhiteSpace(hoten))
            {
                s1 = "";
                s2 = "";
                return;
            }
            string[] parts = hoten.Trim().Split(' ');
            s1 = string.Join(" ", parts, 0, parts.Length - 1);
            s2 = parts[parts.Length - 1];
        }
        public bool ThuTu(int n1, int n2)
        {
            return n2 == n1 + 1;
        }


    }
}
