using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // sửa chính tả code
            Console.OutputEncoding = Encoding.UTF8;

            // SV1 (kế thừa)
            Console.WriteLine("=== Nhập SV1 ===");
            SV1 sv1 = new SV1();
            sv1.Nhap();
            Console.WriteLine("Thông tin SV1:");
            Console.WriteLine(sv1.ToString());

            // SV2 (kết tập)
            Console.WriteLine("=== Nhập SV2  ===");
            SV2 sv2 = new SV2();
            sv2.Nhap();
            Console.WriteLine("Thông tin SV2:");
            Console.WriteLine(sv2.HienThi());

            Console.ReadLine();
        }
    }
}
