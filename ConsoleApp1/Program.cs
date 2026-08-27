using System;
using System.Text;

namespace PhuongTrinhBac2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("GIẢI VÀ BIỆN LUẬN PHƯƠNG TRÌNH BẬC 2 (ax² + bx + c = 0)");

            Console.Write("Nhập hệ số a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập hệ số b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập hệ số c: ");
            double c = Convert.ToDouble(Console.ReadLine());

            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        Console.WriteLine("Phương trình có vô số nghiệm.");
                    }
                    else
                    {
                        Console.WriteLine("Vô nghiệm.");
                    }
                }
                else
                {
                    double x = -c / b;
                    Console.WriteLine($"Phương trình bậc nhất có 1 nghiệm: x = {x:F2}");
                }
            }
            else
            {
                double delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    Console.WriteLine("Vô nghiệm.");
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Nghiệm kép x = {x:F2}");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"x1 = {x1:F2}, x2 = {x2:F2}");
                }
            }

            Console.ReadLine();
        }
    }
}
