using System;

namespace Task_2_1
{
    /// <summary>
    /// Перечислимый тип для выбора действия.
    /// </summary>
    enum ActionType
    {
        /// <summary> Значение по умолчанию. </summary>
        None = 0,

        /// <summary> Периметр и площадь треугольника. </summary>
        Triangle,

        /// <summary> Длина отрезка. </summary>
        Segment,
    }

    /// <summary>
    /// Коды ошибок.
    /// </summary>
    enum ErrorCode
    {
        /// <summary> Значение по умолчанию. </summary>
        None,

        /// <summary> Неправильное преобразование к типу Enum. </summary>
        ConvertEnum,

        /// <summary> Неправильное преобразование к вещественному числу. </summary>
        ConvertToDouble,

        /// <summary> Невозможно построить треугольник. </summary>
        DomainTriangle,

        /// <summary> Неправильный выбор действия. </summary>
        ActionType,
    }

    internal class Program
    {
        /// <summary>
        /// Основная функция.
        /// </summary>
        /// <param name="args"> Список аргументов. </param>
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите действие: Triangle или Segment");
            ActionType actionType = GetActionType();
            switch (actionType)
            {
                case ActionType.Triangle:
                    {
                        double x1 = GetDouble("x1 = ");
                        double y1 = GetDouble("y1 = ");
                        double x2 = GetDouble("x2 = ");
                        double y2 = GetDouble("y2 = ");
                        double x3 = GetDouble("x3 = ");
                        double y3 = GetDouble("y3 = ");

                        double a = Length(x1, y1, x2, y2);
                        double b = Length(x2, y2, x3, y3);
                        double c = Length(x3, y3, x1, y1);

                        if (a + b <= c || a + c <= b || b + c <= a)
                        {
                            Exit("Такого треугольника не существует", ErrorCode.DomainTriangle);
                        }

                        double perimeter = Perimeter(a, b, c);
                        double area = Area(x1, y1, x2, y2, x3, y3);
                        Console.WriteLine($"Периметр = {perimeter}");
                        Console.WriteLine($"Площадь = {area}");
                        break;
                    }
                case ActionType.Segment:
                    {
                        double x1 = GetDouble("x1 = ");
                        double y1 = GetDouble("y1 = ");
                        double x2 = GetDouble("x2 = ");
                        double y2 = GetDouble("y2 = ");

                        Console.WriteLine($"Длина отрезка = {Length(x1, y1, x2, y2)}");
                        break;
                    }
                default:
                    {
                        Exit("Неправильный выбор действия", ErrorCode.ActionType);
                        break;
                    }
            }
        }

        /// <summary>
        /// Получает действие от пользователя.
        /// </summary>
        /// <returns> Действие. </returns>
        private static ActionType GetActionType()
        {
            Console.Write("Ваш выбор: ");
            string? input = Console.ReadLine();
            if (!Enum.TryParse(input, ignoreCase: true, out ActionType result))
            {
                Exit("Неправильный выбор", ErrorCode.ConvertEnum);
            }

            return result;
        }

        /// <summary>
        /// Получает вещественное число.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Вещественное число. </returns>
        private static double GetDouble(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (!double.TryParse(input, out double result))
            {
                Exit("Введено не вещественное число", ErrorCode.ConvertToDouble);
            }

            return result;
        }

        /// <summary>
        /// Аварийно завершает программу с заданным кодом ошибки.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <param name="errorCode"> Код ошибки. </param>
        private static void Exit(string message, ErrorCode errorCode)
        {
            Console.WriteLine(message);
            Environment.Exit((int)errorCode);
        }

        /// <summary>
        /// Считает длину отрезка между двумя точками.
        /// </summary>
        /// <param name="x1"> Абсцисса первой точки. </param>
        /// <param name="y1"> Ордината первой точки. </param>
        /// <param name="x2"> Абсцисса второй точки. </param>
        /// <param name="y2"> Ордината второй точки. </param>
        /// <returns> Длина отрезка. </returns>
        private static double Length(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
        }

        /// <summary>
        /// Считает периметр треугольника как сумму трёх сторон.
        /// </summary>
        /// <param name="a"> Длина первой стороны. </param>
        /// <param name="b"> Длина второй стороны. </param>
        /// <param name="c"> Длина третьей стороны. </param>
        /// <returns> Периметр треугольника. </returns>
        private static double Perimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        /// <summary>
        /// Считает площадь треугольника по координатам вершин.
        /// </summary>
        /// <param name="x1"> Абсцисса первой вершины. </param>
        /// <param name="y1"> Ордината первой вершины. </param>
        /// <param name="x2"> Абсцисса второй вершины. </param>
        /// <param name="y2"> Ордината второй вершины. </param>
        /// <param name="x3"> Абсцисса третьей вершины. </param>
        /// <param name="y3"> Ордината третьей вершины. </param>
        /// <returns> Площадь треугольника. </returns>
        private static double Area(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            return Math.Abs((x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)) / 2;
        }
    }
}