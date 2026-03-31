using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    internal class Nguoi
    {
        // Thuộc tính
        public string HoTen { get; set; }
        public string CMND { get; set; }
        public string QueQuan { get; set; }
        public string GhiChu { get; set; }

        // Constructor không tham số
        public Nguoi()
        {
        }

        // Constructor có tham số
        public Nguoi(string hoTen, string cmnd, string queQuan, string ghiChu)
        {
            HoTen = hoTen;
            CMND = cmnd;
            QueQuan = queQuan;
            GhiChu = ghiChu;
        }

        // Nhập thông tin
        public void Nhap()
        {
            Console.Write("Nhập họ tên: ");
            HoTen = Console.ReadLine();

            Console.Write("Nhập CMND: ");
            CMND = Console.ReadLine();

            Console.Write("Nhập quê quán: ");
            QueQuan = Console.ReadLine();

            Console.Write("Nhập ghi chú: ");
            GhiChu = Console.ReadLine();
        }

        // Hiển thị thông tin (override ToString)
        public override string ToString()
        {
            return $"Họ tên: {HoTen}, CMND: {CMND}, Quê quán: {QueQuan}, Ghi chú: {GhiChu}";
        }
    }
}
