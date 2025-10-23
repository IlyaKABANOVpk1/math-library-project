using System;
using System.Numerics;


namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }
        
        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }
        ///<summary>
        ///Делитпервоечислонавторое.
        ///</summary>
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }
            else return a / b;
        }
        ///<summary>
        ///Проверяет,являетсяличислопростым.
        ///</summary>
        public static bool IsPrime(int number)
        {
            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        public static double Power(double number, double power)
        {
            double n = Math.Pow(number, power);
            Console.WriteLine(n);
            return n;
        }

        public static BigInteger Factorial(int n)
        {
            var factorial = new BigInteger(1);
            for (int i = 1; i <= n; i++)
                factorial *= i;
            Console.WriteLine(factorial);
            return factorial;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            double Disc;
            bool result;
            x1 = null;
            x2 = null;
            Disc = (b * b) - (4 * a * c);

            if (Disc < 0)
            {
                x2 = null;
                x1 = null;

                result = false;
                Console.WriteLine("Дискриминант отрицательный");
                return result;

            }
            else if (Disc == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                Console.WriteLine($"Решение уравнения {x1}");
                result = true;
                return result;
            }
            else
            {
                x1 = (-b + Math.Sqrt(Disc)) / (2 * a);
                x2 = (-b - Math.Sqrt(Disc)) / (2 * a);
                Console.WriteLine($"Решение уравнения {x1} и {x2}");
                result = true;
                return result;
            }

            
        }



    }
}
