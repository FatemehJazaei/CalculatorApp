using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp
{

    enum TokenType
    {
        Number,
        Constant,
        Operator,
        LeftParen,
        RightParen,
        Function,
        Factorial
    }
    internal class Token
    {
        public TokenType Type { get; set; }
        public string Value { get; set; }


        public Token(TokenType type, string value)
        {
            Type = type;
            Value = value;

        }


        public static string Evaluate(List<Token> tokens)
        {
            int openParens = tokens.Count(t => t.Type == TokenType.LeftParen);
            int closeParens = tokens.Count(t => t.Type == TokenType.RightParen);
            if (openParens != closeParens)
            {
                return "";
            }

            while (tokens.Any(t => t.Type == TokenType.LeftParen))
            {

                int open = tokens.FindLastIndex(t => t.Type == TokenType.LeftParen);
                int close = tokens.FindIndex(open, t => t.Type == TokenType.RightParen);

                var subExpr = tokens.GetRange(open + 1, close - open - 1);
                //var resultToken = Evaluate(subExpr)[0];
                var resultToken = new Token(TokenType.Number, EvaluateFlat(subExpr).ToString());

                tokens.RemoveRange(open, close - open + 1);
                tokens.Insert(open, resultToken);
            }

            return EvaluateFlat(tokens);
        }

        static string EvaluateFlat(List<Token> tokens)
        {
            string[] precedence = new string[]
            {"!", "pi", "e", "sin", "cos", "tan", "sinh", "cosh", "tanh", "log", "ln", "^", "sqrt", "*", "/" , "mod", "%", "+", "-" };


            foreach (var ops in precedence)
            {
                int i = tokens.Count - 1;
                while (i > -1)     
                {
                    if (tokens[i].Value == ops)
                    {
                        if (tokens[i].Type == TokenType.Constant)
                        {
                            tokens[i].Value = ApplyConstant(tokens[i].Value);
                            tokens[i].Type = TokenType.Number;
                        }
                        else if (tokens[i].Type == TokenType.Factorial && tokens[i - 1].Type == TokenType.Number)
                        {
                            tokens[i - 1].Value = ApplyFactorial(int.Parse(tokens[i - 1].Value)).ToString(CultureInfo.InvariantCulture);
                            tokens.RemoveAt(i);
                        }
                        else if (tokens[i].Type == TokenType.Function)
                        {
                            double right = double.Parse(tokens[i + 1].Value, CultureInfo.InvariantCulture);
                            double result = ApplyFunction(tokens[i].Value, right);
                            tokens[i + 1].Value = result.ToString(CultureInfo.InvariantCulture);
                            tokens.RemoveAt(i);
                        }
                        else if (tokens[i].Type == TokenType.Operator)
                        {
                            double left = double.Parse(tokens[i - 1].Value, CultureInfo.InvariantCulture);
                            double right = double.Parse(tokens[i + 1].Value, CultureInfo.InvariantCulture);
                            double result = ApplyOperation(left, tokens[i].Value, right);

                            tokens.RemoveAt(i + 1);
                            tokens.RemoveAt(i);
                            tokens[i - 1] = new Token(TokenType.Number, result.ToString(CultureInfo.InvariantCulture));                           
                        }
                    }
                    i--;
                }
            }
            return tokens[0].Value;
        }

        static double ApplyOperation(double left, string op, double right)
        {
            return op switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right != 0
                    ? left / right
                    : throw new DivideByZeroException("Cannot divide by zero."),
                "^" => Math.Pow(left, right),
                "mod" => right != 0
                    ? left % right
                    : throw new DivideByZeroException("Cannot modulo by zero."),
                _ => throw new InvalidOperationException($"Unknown operator: {op}")
            };
        }

        static double ApplyFunction(string func, double num)
        {
            return func switch
            {
                "sqrt" => num >= 0
                    ? Math.Sqrt(num)
                    : throw new ArgumentException("Cannot take square root of a negative number."),

                "%" => 0.01 * num,

                "sin" => Math.Sin(num),
                "cos" => Math.Cos(num),
                "tan" => Math.Abs(Math.Cos(num)) < 1e-10
                    ? throw new ArgumentException("tan is undefined for this input.")
                    : Math.Tan(num),

                "sinh" => Math.Sinh(num),
                "cosh" => Math.Cosh(num),
                "tanh" => Math.Tanh(num),

                "log" => num > 0
                    ? Math.Log10(num)
                    : throw new ArgumentException("logarithm base 10 undefined for non-positive numbers."),

                "ln" => num > 0
                    ? Math.Log(num)
                    : throw new ArgumentException("natural logarithm undefined for non-positive numbers."),

                "EXP" => Math.Exp(num), 

                _ => throw new InvalidOperationException($"Unknown function: {func}")
            };
        }


        static double ApplyFactorial(int num)
        {
            if (num < 0) throw new ArgumentException("Negative number!");
            long result = 1;
            for (int i = 2; i <= num; i++)
                result *= i;
            return result;
        }
        static string ApplyConstant(string cont)
        {
            return cont switch
            {
                "pi" => "3.14159265359",
                "e" => "2.71828183",
                _ => throw new InvalidOperationException($"Unknown constant: {cont}")
            };
        }

    }
}
