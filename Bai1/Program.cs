using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // kiểm tra chính tả và lỗi cú pháp
            Console. InputEncoding = Encoding.UTF8;
            Console. OutputEncoding = Encoding.UTF8;

            // Nhập thông tin từ bàn phím
            Console.Write("Nhập họ tên: ");
            string hoTen = Console.ReadLine();

            Console.Write("Nhập CMND: ");
            string cmnd = Console.ReadLine();

            Console.Write("Nhập quê quán: ");
            string queQuan = Console.ReadLine();

            Console.Write("Nhập ghi chú: ");
            string ghiChu = Console.ReadLine();

            // Tạo đối tượng
            Nguoi n = new Nguoi(hoTen, cmnd, queQuan, ghiChu);

            // Xuất thông tin
            Console.WriteLine("\n--- Hiện Thị Thông Tin Người ---");
            Console.WriteLine(n.ToString());

            Console.ReadLine();
        }
    }
}
