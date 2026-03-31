using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    internal class SV1 : Nguoi
    {
        public string MaSV { get; set; }

        // Nhập thông tin
        public void Nhap()
        {
            base.Nhap(); // gọi nhập của lớp Người
            Console.Write("Nhập mã sinh viên: ");
            MaSV = Console.ReadLine();
        }

        // Hiển thị
        public override string ToString()
        {
            return base.ToString() + $", Mã SV: {MaSV}";

        }
    }
}
