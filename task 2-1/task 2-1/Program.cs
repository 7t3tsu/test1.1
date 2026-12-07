namespace Task_2_1
{
    /// <summary>
    /// Что нужно посчитать.
    /// </summary>
    enum ActionType
    {
        Triangle = 1,
        Segment = 2
    }

    internal class Program
    {
        /// <summary>
        /// Главная функция программы.
        /// </summary>
        static void Main(string[] args)
        {
            Console.WriteLine("1 - периметр и площадь треугольника");
            Console.WriteLine("2 - длина отрезка");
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

                if (area == 0)
                {
                    Console.WriteLine("Такого треугольника не существует");
                }
                else
                {
                    double perimeter = Perimeter(x1, y1, x2, y2, x3, y3);
                    Console.WriteLine("Периметр = " + perimeter);
                    Console.WriteLine("Площадь = " + area);
                }
            }
            else
            {
                double x1 = ReadNumber("x1 = ");
                double y1 = ReadNumber("y1 = ");
                double x2 = ReadNumber("x2 = ");
                double y2 = ReadNumber("y2 = ");

                Console.WriteLine("Длина отрезка = " + Length(x1, y1, x2, y2));
            }
        }

        /// <summary>
        /// Спрашивает у пользователя, что считать, пока он не введёт 1 или 2.
        /// </summary>
        static ActionType ReadAction()
        {
            int choice;
            Console.Write("Ваш выбор: ");

            while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
            {
                Console.Write("Ошибка. Введите 1 или 2: ");
            }

            return (ActionType)choice;
        }

        /// <summary>
        /// Спрашивает у пользователя число, пока он не введёт его правильно.
        /// </summary>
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
        static double Length(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
        }

        /// <summary>
        /// Считает периметр треугольника как сумму трёх сторон.
        /// </summary>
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
        static double Area(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            return Math.Abs((x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)) / 2;
        }
    }
}