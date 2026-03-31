using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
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

        // Constructor đầy đủ tham số
        public Nguoi(string hoTen, string cmnd, string queQuan, string ghiChu)
        {
            HoTen = hoTen;
            CMND = cmnd;
            QueQuan = queQuan;
            GhiChu = ghiChu;
        }

        // Ghi đè phương thức ToString()
        public override string ToString()
        {
            return $"Họ tên: {HoTen}\n" +
                   $"CMND: {CMND}\n" +
                   $"Quê quán: {QueQuan}\n" +
                   $"Ghi chú: {GhiChu}";
        }
    }
}
