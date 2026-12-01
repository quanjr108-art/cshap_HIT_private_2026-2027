using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cau_1
{
    internal class Program
    {
        static void Main()
        {
            int[] numbers = { 4, 7, 2, 9, 5, 7, 1, 8, 3, 6 };
            int n;
            int dem = 0;
            Console.Write("Nhap n : ");
            n=int.Parse(Console.ReadLine());
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == n) 
                {
                    Console.WriteLine("So da ton tai trong mang ");
                    dem = 1;
                    break;
                }
            }
            if (dem == 0)
            {
                Console.WriteLine("So chua ton tai trong mang");
            }
        }
    }
}
