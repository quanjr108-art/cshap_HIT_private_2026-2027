using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace cau_2
{
    internal class Program
    {
        static bool IsTriangle(int x, int y, int z)
        {
            if (x > 0 && y > 0 && z > 0)
            {
                if(x+y>z && x+z>y && y + z > x)
                {
                    return true;
                }
            }
            return false;
        }


        static bool IsRightTrangle(int x, int y, int z)
        {
            if (x*x==y*y+z*z||y*y==z*z+x*x||z*z==y*y+x*x)
            {
                return true;
            }
            return false;
        }

        static void Main()
        {
            int a, b, c;
            do
            {
                Console.Write("Nhap a : ");
                a = int.Parse(Console.ReadLine());
                if (a > 100 || a < -100)
                {
                    Console.WriteLine("Khong hop le");
                }
            } while (a > 100 || a < -100);
            do
            {
                Console.Write("Nhap b : ");
                b = int.Parse(Console.ReadLine());
                if (b > 100 || b < -100)
                {
                    Console.WriteLine("Khong hop le");
                }
            } while (b > 100 || b < -100);
            do
            {
                Console.Write("Nhap c : ");
                c = int.Parse(Console.ReadLine());
                if (c > 100 || c < -100)
                {
                    Console.WriteLine("Khong hop le");
                }
            } while (c > 100 || c < -100);
            if (IsTriangle(a, b, c))
            {
                if (IsRightTrangle(a, b, c)){
                    Console.WriteLine("Day la tam giac vuong");
                }
                else
                {
                    Console.WriteLine("Day khong phai la tam giac vuong nhung van la tam giac ");
                }
            }
            else { Console.WriteLine("Day khong phai ba canh tam giac"); }

        }
    }
}
