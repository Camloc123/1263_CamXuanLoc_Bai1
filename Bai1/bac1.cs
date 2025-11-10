using System;

namespace Bai1
{
    public class bac1
    {
        protected float b, c;

        public virtual void nhap()
        {
            Console.Write("Nhap b: ");
            b = float.Parse(Console.ReadLine());
            Console.Write("Nhap c: ");
            c = float.Parse(Console.ReadLine());
        }
        public virtual void hien()
        {
            Console.WriteLine("Phuong trinh bac 1: " + b + "x + " + c + " = 0");
        }
        public virtual void giai()
        {
            if (b == 0)
            {
                if (c == 0)
                    Console.WriteLine("Phuong trinh vo so nghiem");
                else
                    Console.WriteLine("Phuong trinh vo nghiem");
            }
            else
            {
                float x = -c / b;
                Console.WriteLine("Nghiem phuong trinh bac 1: " + x);
            }
        }
    }
}
