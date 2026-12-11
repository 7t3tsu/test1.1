using System;

namespace Task_2_1
{
    /// <summary>
    /// Что нужно посчитать.
    /// </summary>
    enum ActionType
    {
        /// <summary>
        /// Ничего не выбрано (значение по умолчанию).
        /// </summary>
        None = 0,

        /// <summary>
        /// Периметр и площадь треугольника.
        /// </summary>
        Triangle = 1,

        /// <summary>
        /// Длина отрезка.
        /// </summary>
        Segment = 2
    }

    internal class Program
    {
        /// <summary>
        /// Допуск для сравнения вещественных чисел (см. стандарт IEEE 754).
        /// </summary>
        private const double Epsilon = 1e-9;

        /// <summary>
        /// Пункт меню: периметр и площадь треугольника.
        /// </summary>
        private const string TriangleMenuItem = "1 - периметр и площадь треугольника";

        /// <summary>
        /// Пункт меню: длина отрезка.
        /// </summary>
        private const string SegmentMenuItem = "2 - длина отрезка";

        /// <summary>
        /// Главная функция программы.
        /// </summary>
        static void Main()
        {
            Console.WriteLine(TriangleMenuItem);
            Console.WriteLine(SegmentMenuItem);

            ActionType action = ReadAction();

            if (action == ActionType.Triangle)
            {
                double x1 = ReadNumber("x1 = ");
                double y1 = ReadNumber("y1 = ");
                double x2 = ReadNumber("x2 = ");
                double y2 = ReadNumber("y2 = ");
                double x3 = ReadNumber("x3 = ");
                double y3 = ReadNumber("y3 = ");

                double area = Area(x1, y1, x2, y2, x3, y3);

                if (Math.Abs(area) < Epsilon)
                {
                    Console.WriteLine("Такого треугольника не существует");
                }
                else
                {
                    double perimeter = Perimeter(x1, y1, x2, y2, x3, y3);
                    Console.WriteLine($"Периметр = {perimeter}");
                    Console.WriteLine($"Площадь = {area}");
                }
            }
            else
            {
                double x1 = ReadNumber("x1 = ");
                double y1 = ReadNumber("y1 = ");
                double x2 = ReadNumber("x2 = ");
                double y2 = ReadNumber("y2 = ");

                Console.WriteLine($"Длина отрезка = {Length(x1, y1, x2, y2)}");
            }
        }

        /// <summary>
        /// Спрашивает у пользователя, что считать, пока он не введёт 1 или 2.
        /// </summary>
        /// <returns>Выбранное действие.</returns>
        static ActionType ReadAction()
        {
            int choice;
            Console.Write("Ваш выбор: ");

            while (!int.TryParse(Console.ReadLine(), out choice)
                   || (choice != (int)ActionType.Triangle && choice != (int)ActionType.Segment))
            {
                Console.Write("Ошибка. Введите 1 или 2: ");
            }

            return (ActionType)choice;
        }

        /// <summary>
        /// Спрашивает у пользователя число, пока он не введёт его правильно.
        /// </summary>
        /// <param name="message">Приглашение, которое показывается перед вводом.</param>
        /// <returns>Введённое пользователем число.</returns>
        static double ReadNumber(string message)
        {
            double number;
            Console.Write(message);

            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Ошибка. Введите число ещё раз: ");
            }

            return number;
        }

        /// <summary>
        /// Считает длину отрезка между двумя точками.
        /// </summary>
        /// <param name="x1">Абсцисса первой точки.</param>
        /// <param name="y1">Ордината первой точки.</param>
        /// <param name="x2">Абсцисса второй точки.</param>
        /// <param name="y2">Ордината второй точки.</param>
        /// <returns>Длина отрезка.</returns>
        static double Length(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
        }

        /// <summary>
        /// Считает периметр треугольника как сумму трёх сторон.
        /// </summary>
        /// <param name="x1">Абсцисса первой вершины.</param>
        /// <param name="y1">Ордината первой вершины.</param>
        /// <param name="x2">Абсцисса второй вершины.</param>
        /// <param name="y2">Ордината второй вершины.</param>
        /// <param name="x3">Абсцисса третьей вершины.</param>
        /// <param name="y3">Ордината третьей вершины.</param>
        /// <returns>Периметр треугольника.</returns>
        static double Perimeter(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            double a = Length(x1, y1, x2, y2);
            double b = Length(x2, y2, x3, y3);
            double c = Length(x3, y3, x1, y1);
            return a + b + c;
        }

        /// <summary>
        /// Считает площадь треугольника по координатам вершин.
        /// </summary>
        /// <param name="x1">Абсцисса первой вершины.</param>
        /// <param name="y1">Ордината первой вершины.</param>
        /// <param name="x2">Абсцисса второй вершины.</param>
        /// <param name="y2">Ордината второй вершины.</param>
        /// <param name="x3">Абсцисса третьей вершины.</param>
        /// <param name="y3">Ордината третьей вершины.</param>
        /// <returns>Площадь треугольника.</returns>
        static double Area(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            return Math.Abs((x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)) / 2;
        }
    }
}