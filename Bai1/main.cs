using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1

{
    internal class main
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("Giai phuong trinh bac 2:");
                bac2 ptb2 = new bac2();
                ptb2.nhap();
                ptb2.hien();
                ptb2.giai();
                Console.WriteLine("Ban co muon giai phuong trinh khac khong? (y/n): ");
                string choice = Console.ReadLine();
                if (choice.ToLower() != "y")
                {
                    Console.WriteLine("Thoat chuong trinh.");
                    break;
                }
            }
        }
    }
}
