using System;

namespace Task_3_1
{
    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Основная функция.
        /// </summary>
        /// <param name="args"> Список аргументов. </param>
        static void Main(string[] args)
        {
            const double a = 1;
            const double b = 2;
            const double c = 3;

            double left = GetDouble("Введите left = ");
            double right = GetDouble("Введите right = ");
            CheckRange(left, right);

            double step = GetPositiveNumber("Введите step = ");

            Iterate(left, right, step, a, b, c);
        }

        /// <summary>
        /// Получает вещественное число с клавиатуры.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Вещественное число, введённое с клавиатуры. </returns>
        private static double GetDouble(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!double.TryParse(input, out double result))
            {
                Console.WriteLine("Ошибка: введено не число.");
                Environment.Exit(1);
            }

            return result;
        }

        /// <summary>
        /// Проверяет, что левая граница отрезка меньше правой.
        /// </summary>
        /// <param name="left"> Левая граница отрезка. </param>
        /// <param name="right"> Правая граница отрезка. </param>
        private static void CheckRange(double left, double right)
        {
            if (left >= right)
            {
                Console.WriteLine("Ошибка: left должно быть меньше right.");
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// Получает положительное вещественное число с клавиатуры.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Положительное вещественное число. </returns>
        private static double GetPositiveNumber(string message)
        {
            double result = GetDouble(message);

            if (result <= 0)
            {
                Console.WriteLine("Ошибка: шаг должен быть больше нуля.");
                Environment.Exit(1);
            }

            return result;
        }

        /// <summary>
        /// Выводит таблицу значений функции на заданном отрезке.
        /// </summary>
        /// <param name="left"> Левая граница отрезка. </param>
        /// <param name="right"> Правая граница отрезка. </param>
        /// <param name="step"> Шаг изменения аргумента. </param>
        /// <param name="a"> Константа a. </param>
        /// <param name="b"> Константа b. </param>
        /// <param name="c"> Константа c. </param>
        private static void Iterate(double left, double right, double step, double a, double b, double c)
        {
            Console.WriteLine("\nx\t\ty");
            Console.WriteLine("------------------------");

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
                    Console.WriteLine($"{Math.Round(x, 3)}\t\tфункция не существует");
                }

                x = x + step;
            }
        }

        /// <summary>
        /// Проверяет, попадает ли переменная x в область допустимых значений (ОДЗ).
        /// </summary>
        /// <param name="c"> Константа c. </param>
        /// <param name="x"> Переменная x. </param>
        /// <returns> true, если функция определена; иначе false. </returns>
        private static bool IsExist(double c, double x)
        {
            return Math.Abs(x) - c >= 0;
        }
        
        /// <summary>
        /// Получает расчёт функции.
        /// </summary>
        /// <param name="a"> Константа a. </param>
        /// <param name="b"> Константа b. </param>
        /// <param name="c"> Константа c. </param>
        /// <param name="x"> Переменная x. </param>
        /// <returns> Значение функции. </returns>
        private static double GetResult(double a, double b, double c, double x)
        {
            return a * Math.Pow(x, 3) * Math.Sin(x) + b * Math.Sqrt(Math.Abs(x) - c) + (2.0 / 5.0) * c * Math.Log(x * x + 1);
        }
    }
}