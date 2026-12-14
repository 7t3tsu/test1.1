using System;

namespace Task_3_1
{
    internal class Program
    {
        /// <summary>
        /// Основная функция.
        /// </summary>
        static void Main(string[] args)
        {
            const double a = 1;
            const double b = 2;
            const double c = 3;

            double left = GetDouble("Введите left = ");
            double right = GetDouble("Введите right = ");
            CheckRange(left, right);

            double step = GetpositiveNumber("Введите step = ");

            Iterate(left, right, step, a, b, c);
        }

        /// <summary>
        /// Получает вещественное число с клавиатуры.
        /// </summary>
        private static double GetDouble(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double result))
            {
                Console.WriteLine("Ошибка: введено не число.");
                Environment.Exit(0);
            }

            return result;
        }

        /// <summary>
        /// Проверяет, что left меньше right.
        /// </summary>
        private static void CheckRange(double left, double right)
        {
            if (left >= right)
            {
                Console.WriteLine("Ошибка: left должно быть меньше right.");
                Environment.Exit(0);
            }
        }

        /// <summary>
        /// Получает положительное число для шага.
        /// </summary>
        private static double GetpositiveNumber(string message)
        {
            double result = GetDouble(message);

            if (result <= 0)
            {
                Console.WriteLine("Ошибка: шаг должен быть больше нуля.");
                Environment.Exit(0);
            }

            return result;
        }

        /// <summary>
        /// Выводит таблицу значений функции на отрезке.
        /// </summary>
        private static void Iterate(double left, double right, double step, double a, double b, double c)
        {
            Console.WriteLine("\nx\t\ty");
            Console.WriteLine("-------------------------");

            double x = left;
            while (x <= right)
            {
                if (IsExist(c, x))
                {
                    double y = GetResult(a, b, c, x);
                    Console.WriteLine($"{Math.Round(x, 3)}\t\t{Math.Round(y, 4)}");
                }
                else
                {
                    Console.WriteLine($"{Math.Round(x, 3)}\t\tФункция не существует");
                }

                x = x + step;
            }
        }

        /// <summary>
        /// Проверяет, попадает ли x в область допустимых значений (ОДЗ).
        /// </summary>
        private static bool IsExist(double c, double x)
        {
            return Math.Abs(x) - c >= 0;
        }

        /// <summary>
        /// Вычисляет значение функции по формуле.
        /// </summary>
        private static double GetResult(double a, double b, double c, double x)
        {
            return a * Math.Pow(x, 3) * Math.Sin(x) + b * Math.Sqrt(Math.Abs(x) - c) + (2.0 / 5.0) * c * Math.Log(x * x + 1);
        }
    }
}
