using System;

namespace calculator
{
    internal interface IOperation
    {
        double Execute(double a, double b);
    }

    internal sealed class AddOperation : IOperation
    {
        public double Execute(double a, double b) => a + b;
    }

    internal sealed class SubtractOperation : IOperation
    {
        public double Execute(double a, double b) => a - b;
    }

    internal sealed class MultiplyOperation : IOperation
    {
        public double Execute(double a, double b) => a * b;
    }

    internal sealed class DivideOperation : IOperation
    {
        public double Execute(double a, double b)
        {
            if (b == 0)
                throw new CalculatorException("Деление на ноль невозможно.");

            return a / b;
        }
    }

    internal sealed class PowerOperation : IOperation
    {
        public double Execute(double a, double b)
        {
            if (a == 0 && b < 0)
                throw new CalculatorException("Ноль нельзя возвести в отрицательную степень.");

            double result = Math.Pow(a, b);
            if (double.IsNaN(result))
                throw new CalculatorException("Степень не определена для этих чисел.");

            return result;
        }
    }

    internal sealed class RemainderOperation : IOperation
    {
        public double Execute(double a, double b)
        {
            if (b == 0)
                throw new CalculatorException("Нельзя вычислить остаток от деления на ноль.");

            return a % b;
        }
    }
}
