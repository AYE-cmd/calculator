using System;
using System.Collections.Generic;
using System.Globalization;

namespace calculator
{
    internal enum AngleMode
    {
        Degrees,
        Radians
    }

    internal sealed class CalculatorException : Exception
    {
        public CalculatorException(string message) : base(message) { }
    }

    internal static class CalculationNumber
    {
        public static string Format(double value)
        {
            // Use the short display form when it can be read back without losing precision.
            string text = value.ToString("G15", CultureInfo.InvariantCulture);
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
                && parsed == value)
                return text;

            return value.ToString("G17", CultureInfo.InvariantCulture);
        }

        public static string FormatForDisplay(double value)
        {
            string text = value.ToString("G15", CultureInfo.InvariantCulture);
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
                && !double.IsInfinity(parsed))
                return text;

            return Format(value);
        }

        public static double RequireFinite(double value)
        {
            if (double.IsInfinity(value) || double.IsNaN(value))
                throw new CalculatorException("Результат выходит за допустимый диапазон.");

            return value;
        }
    }

    internal sealed class CalculationResult
    {
        public string Expression { get; }
        public AngleMode AngleMode { get; }
        public double Value { get; }
        public IReadOnlyList<string> Steps { get; }
        public string ValueText => CalculationNumber.FormatForDisplay(Value);

        public CalculationResult(string expression, AngleMode angleMode, double value, IReadOnlyList<string> steps)
        {
            Expression = expression;
            AngleMode = angleMode;
            Value = value;
            Steps = steps;
        }

        public override string ToString() => $"{Expression} = {ValueText}";
    }

    internal sealed class CalculatorCore
    {
        private static readonly IReadOnlyDictionary<char, IOperation> Operations =
            new Dictionary<char, IOperation>
            {
                ['+'] = new AddOperation(),
                ['-'] = new SubtractOperation(),
                ['*'] = new MultiplyOperation(),
                ['/'] = new DivideOperation(),
                ['^'] = new PowerOperation(),
                ['%'] = new RemainderOperation()
            };

        public AngleMode AngleMode { get; set; }
        public double? Memory { get; private set; }

        public CalculationResult Evaluate(string expression)
        {
            string input = expression.Trim();
            var parser = new ExpressionParser(input, AngleMode, Operations);
            double result = parser.Evaluate();
            return new CalculationResult(input, AngleMode, result, parser.Steps);
        }

        public void Store(double value) => Memory = value;

        public void ClearMemory() => Memory = null;

        public void AddToMemory(double value)
        {
            Memory = CalculationNumber.RequireFinite(Memory.GetValueOrDefault() + value);
        }
    }
}
