using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    public class bac2 : bac1
    {
        private float a;

        // Constructor hoặc method nhập hệ số
        public void nhap()
        {
            Console.Write("Nhap a: ");
            a = float.Parse(Console.ReadLine());

            // Gọi method nhap() của lớp cha để nhập b, c
            base.nhap();
        }
        public override void hien()
        {
            Console.WriteLine("Phuong trinh bac 2: " + a + "x^2 + " + b + "x + " + c + " = 0");
        }
        public override void giai()
        {
            if (a == 0)
            {
                Console.WriteLine("a = 0, phuong trinh tro thanh bac 1:");
                base.giai(); // gọi phương trình bậc 1
            }
            else
            {
                float delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    Console.WriteLine("Phuong trinh bac 2 vo nghiem");
                }
                else if (delta == 0)
                {
                    float kq = -b / (2 * a);
                    Console.WriteLine("Phuong trinh bac 2 co nghiem kep: " + kq);
                }
                else
                {
                    float kq1 = (-b + (float)Math.Sqrt(delta)) / (2 * a);
                    float kq2 = (-b - (float)Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine("Phuong trinh bac 2 co 2 nghiem phan biet: " + kq1 + " va " + kq2);
                }
            }
        }
    }
}

