using System;

namespace calculator
{
    internal static class ScientificFunctions
    {
        public static double Execute(string name, double value, AngleMode mode)
        {
            switch (name)
            {
                case "sin":
                    return Math.Sin(ToRadians(value, mode));
                case "cos":
                    return Math.Cos(ToRadians(value, mode));
                case "tan":
                case "tg":
                    double halfTurn = mode == AngleMode.Degrees ? 180 : Math.PI;
                    if (Math.Abs(Math.IEEERemainder(value, halfTurn)) == halfTurn / 2)
                        throw new CalculatorException("Тангенс этого угла не определён.");

                    return Math.Tan(ToRadians(value, mode));
                case "asin":
                    ValidateInverseArgument(value, "asin");
                    return FromRadians(Math.Asin(value), mode);
                case "acos":
                    ValidateInverseArgument(value, "acos");
                    return FromRadians(Math.Acos(value), mode);
                case "atan":
                case "atg":
                    return FromRadians(Math.Atan(value), mode);
                case "log":
                case "ln":
                    if (value <= 0)
                        throw new CalculatorException("Логарифм определён только для положительных чисел.");

                    return name == "log" ? Math.Log10(value) : Math.Log(value);
                case "sqrt":
                    if (value < 0)
                        throw new CalculatorException("Квадратный корень из отрицательного числа не определён.");

                    return Math.Sqrt(value);
                default:
                    throw new CalculatorException($"Неизвестная функция «{name}».");
            }
        }

        public static double Factorial(double value)
        {
            if (value < 0 || value != Math.Truncate(value))
                throw new CalculatorException("Факториал определён только для неотрицательных целых чисел.");
            if (value > 170)
                throw new CalculatorException("Факториал чисел больше 170 выходит за допустимый диапазон.");

            double result = 1;
            for (int i = 2; i <= value; i++)
                result *= i;

            return result;
        }

        private static void ValidateInverseArgument(double value, string name)
        {
            if (value < -1 || value > 1)
                throw new CalculatorException($"Аргумент {name} должен быть от −1 до 1.");
        }

        private static double ToRadians(double angle, AngleMode mode)
        {
            return mode == AngleMode.Degrees ? (angle % 360) * (Math.PI / 180) : angle;
        }

        private static double FromRadians(double angle, AngleMode mode)
        {
            return mode == AngleMode.Degrees ? angle * (180 / Math.PI) : angle;
        }
    }
}
