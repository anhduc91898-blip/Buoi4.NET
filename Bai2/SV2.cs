using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    internal class SV2
    {
        public string MaSV { get; set; }
        public Nguoi ThongTinCaNhan { get; set; }

        // Constructor
        public SV2()
        {
            ThongTinCaNhan = new Nguoi();
        }

        // Nhập thông tin
        public void Nhap()
        {
            Console.WriteLine("Nhập thông tin cá nhân:");
            ThongTinCaNhan.Nhap();

            Console.Write("Nhập mã sinh viên: ");
            MaSV = Console.ReadLine();
        }

        // Hiển thị
        public string HienThi()
        {
            return ThongTinCaNhan.ToString() + $", Mã SV: {MaSV}";
        }
    }
}
