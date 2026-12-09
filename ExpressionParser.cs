using System;
using System.Collections.Generic;
using System.Globalization;

namespace calculator
{
    internal sealed class ExpressionParser
    {
        private readonly string _expression;
        private readonly AngleMode _angleMode;
        private readonly IReadOnlyDictionary<char, IOperation> _operations;
        private readonly List<string> _steps = new List<string>();
        private int _position;

        public IReadOnlyList<string> Steps => _steps.AsReadOnly();

        public ExpressionParser(string expression, AngleMode angleMode, IReadOnlyDictionary<char, IOperation> operations)
        {
            _expression = expression;
            _angleMode = angleMode;
            _operations = operations;
        }

        public double Evaluate()
        {
            if (_expression.Length == 0)
                throw new CalculatorException("Введите выражение.");

            double value = ReadSum(0);
            SkipSpaces();
            if (_position < _expression.Length)
                throw SyntaxError("Ожидался знак операции");

            return value;
        }

        private double ReadSum(int depth)
        {
            double value = ReadProduct(depth);
            while (true)
            {
                if (Match('+'))
                    value = Execute('+', value, ReadProduct(depth));
                else if (Match('-'))
                    value = Execute('-', value, ReadProduct(depth));
                else
                    return value;
            }
        }

        private double ReadProduct(int depth)
        {
            double value = ReadUnary(depth);
            while (true)
            {
                if (Match('*'))
                    value = Execute('*', value, ReadUnary(depth));
                else if (Match('/'))
                    value = Execute('/', value, ReadUnary(depth));
                else if (Match('%') || MatchMod())
                    value = Execute('%', value, ReadUnary(depth));
                else
                    return value;
            }
        }

        // Unary signs are weaker than powers on the left. The right operand can
        // contain a sign or another power, so 2^-3 and 2^3^2 both parse correctly.
        private double ReadUnary(int depth)
        {
            if (depth >= 128)
                throw SyntaxError("Выражение слишком глубоко вложено");

            if (Match('+'))
                return ReadSign('+', depth);
            if (Match('-'))
                return ReadSign('-', depth);

            double value = ReadPostfix(depth);
            if (Match('^'))
                value = Execute('^', value, ReadUnary(depth + 1));

            return value;
        }

        private double ReadSign(char sign, int depth)
        {
            double operand = ReadUnary(depth + 1);
            double result = sign == '-' ? -operand : operand;
            _steps.Add($"{sign}({CalculationNumber.Format(operand)}) = {CalculationNumber.Format(result)}");
            return result;
        }

        private double ReadPostfix(int depth)
        {
            double value = ReadPrimary(depth);
            while (Match('!'))
            {
                double result = ScientificFunctions.Factorial(value);
                _steps.Add($"({CalculationNumber.Format(value)})! = {CalculationNumber.Format(result)}");
                value = result;
            }

            return value;
        }

        private double ReadPrimary(int depth)
        {
            if (Match('('))
                return ReadParenthesized(depth);

            if (IsDigit(Current) || Current == '.' || Current == ',')
                return ReadNumber();

            if (!char.IsLetter(Current))
                throw SyntaxError("Ожидалось число, константа, функция или открывающая скобка");

            int start = _position;
            while (char.IsLetter(Current))
                _position++;

            string name = _expression.Substring(start, _position - start).ToLowerInvariant();
            if (name == "π" || name == "pi")
                return Math.PI;
            if (name == "e")
                return Math.E;

            if (!Match('('))
                throw SyntaxError($"После имени «{name}» ожидалась открывающая скобка");

            double argument = ReadParenthesized(depth);
            double result = CalculationNumber.RequireFinite(ScientificFunctions.Execute(name, argument, _angleMode));
            _steps.Add($"{name}({CalculationNumber.Format(argument)}) = {CalculationNumber.Format(result)}");
            return result;
        }

        private double ReadParenthesized(int depth)
        {
            double value = ReadSum(depth + 1);
            if (!Match(')'))
                throw SyntaxError("Ожидалась закрывающая скобка");

            return value;
        }

        private double ReadNumber()
        {
            int start = _position;
            ReadDigits();
            if (Current == '.' || Current == ',')
            {
                _position++;
                ReadDigits();
            }

            // A literal may use the same scientific notation as a recalled result.
            if (Current == 'e' || Current == 'E')
            {
                _position++;
                if (Current == '+' || Current == '-')
                    _position++;
                ReadDigits();
            }

            string number = _expression.Substring(start, _position - start).Replace(',', '.');
            if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                throw new CalculatorException($"Некорректное или слишком большое число «{number}».");

            return CalculationNumber.RequireFinite(value);
        }

        private void ReadDigits()
        {
            while (IsDigit(Current))
                _position++;
        }

        private static bool IsDigit(char character) => character >= '0' && character <= '9';

        private double Execute(char symbol, double a, double b)
        {
            double value = CalculationNumber.RequireFinite(_operations[symbol].Execute(a, b));
            string operation = symbol == '%' ? "mod" : symbol.ToString();
            _steps.Add($"({CalculationNumber.Format(a)}) {operation} ({CalculationNumber.Format(b)}) = {CalculationNumber.Format(value)}");
            return value;
        }

        private char Current => _position < _expression.Length ? _expression[_position] : '\0';

        private void SkipSpaces()
        {
            while (char.IsWhiteSpace(Current))
                _position++;
        }

        private bool Match(char symbol)
        {
            SkipSpaces();
            if (Current != symbol)
                return false;

            _position++;
            return true;
        }

        private bool MatchMod()
        {
            const string word = "mod";
            if (_expression.Length - _position < word.Length ||
                string.Compare(_expression, _position, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) != 0)
                return false;

            int end = _position + word.Length;
            if (end < _expression.Length && char.IsLetter(_expression[end]))
                return false;

            _position = end;
            return true;
        }

        private CalculatorException SyntaxError(string message)
        {
            return new CalculatorException($"{message}. Позиция {_position + 1}.");
        }
    }
}
