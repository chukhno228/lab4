// Тема: Лабораторна робота №4.
// Програмування циклічних обчислювальних процесів
// Виконала студентка Чухно К. Р.
// Факультет ІТ, курс 2, група 6.04.G20.010.25.1
// Варіант 11
//
// ОПИС ПРОГРАМИ:
// Табулювання функцій на відрізку [xn; xk] з кроком dx:
//   y = 2*sqrt(2) + x/3,   якщо x < -1
//   y = x * e^2,           якщо x >= -1
//   z = (y + x) / (0,5 + x*y)
// Використано цикл з відомим числом повторень (for).
// Вхід:  початок xn, кінець xk і крок dx (за завданням -5, 5, 1)
// Вихід: таблиця значень x, y, z

using System;
using System.Text;

namespace Lab_4_for
{
    class Program
    {
        static void Main(string[] args)
        {
            // щоб українські літери нормально виводились
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            double xn, xk, dx;   // початок, кінець і крок
            double x, y, z;
            int n;               // кількість кроків

            Console.WriteLine("Лабораторна робота №4, варіант 11");
            Console.WriteLine("Виконала: Чухно К. Р., група 6.04.G20.010.25.1");
            Console.WriteLine("Дата і час запуску: " + DateTime.Now);
            Console.WriteLine();
            Console.WriteLine("Введіть вихідні дані для розрахунку");
            Console.WriteLine("(дробову частину пишіть через кому)");
            Console.Write("x_nach = ");
            xn = Convert.ToDouble(Console.ReadLine());
            Console.Write("x_kon = ");
            xk = Convert.ToDouble(Console.ReadLine());
            Console.Write("dx = ");
            dx = Convert.ToDouble(Console.ReadLine());

            if (dx <= 0 || xk < xn)
            {
                Console.WriteLine("Помилка: крок має бути більше 0, а x_kon не менше x_nach");
            }
            else
            {
                // кількість кроків рахуємо заздалегідь, тому підходить цикл for
                n = (int)Math.Round((xk - xn) / dx);

                Console.WriteLine();
                Console.WriteLine("    x    |      y      |      z");
                Console.WriteLine("---------+-------------+-------------");
                for (int i = 0; i <= n; i++)
                {
                    // x рахуємо через номер кроку, щоб не накопичувалась похибка
                    x = xn + i * dx;

                    if (x < -1)
                        y = 2 * Math.Sqrt(2) + x / 3;
                    else
                        y = x * Math.Exp(2);

                    z = (y + x) / (0.5 + x * y);

                    Console.WriteLine("{0,8:F2} | {1,11:F4} | {2,11:F4}", x, y, z);
                }
            }

            Console.WriteLine();
            Console.Write("Для завершення програми натисніть <Enter>");
            Console.ReadLine();
        }
    }
}
