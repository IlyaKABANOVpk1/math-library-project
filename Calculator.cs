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
        //cтепень
        public static double Power(double number, double power)
        {
            double n = Math.Pow(number, power);
            Console.WriteLine(n);
            return n;
        }

        public static BigInteger Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Факториал определен только для неотрицательных чисел");

            if (n > 10000)
                throw new ArgumentOutOfRangeException(nameof(n), "Слишком большое значение для вычисления факториала");

            try
            {
                var factorial = new BigInteger(1);
                for (int i = 2; i <= n; i++)
                {
                    factorial *= i;

                    if (factorial < 0)
                        throw new OverflowException("Произошло переполнение при вычислении факториала");
                }

                Console.WriteLine($"Факториал {n} = {factorial}");
                return factorial;
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Ошибка переполнения: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при вычислении факториала: {ex.Message}");
                throw;
            }
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c))
                throw new ArgumentException("Коэффициенты уравнения не могут быть NaN");

            if (double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(c))
                throw new ArgumentException("Коэффициенты уравнения не могут быть бесконечными");

            if (Math.Abs(a) < double.Epsilon)
                throw new ArgumentException("Коэффициент 'a' не может быть равен нулю для квадратного уравнения");

            try
            {
                double discriminant = (b * b) - (4 * a * c);

                if (double.IsInfinity(discriminant))
                    throw new OverflowException("Дискриминант слишком большой для вычисления");

                if (discriminant < -double.Epsilon)
                {
                    Console.WriteLine("Дискриминант отрицательный, действительных корней нет");
                    return false;
                }
                else if (Math.Abs(discriminant) < double.Epsilon)
                {
                    double root = -b / (2 * a);

                    if (double.IsNaN(root) || double.IsInfinity(root))
                        throw new ArithmeticException("Некорректное значение корня уравнения");

                    x1 = root;
                    x2 = root;
                    Console.WriteLine($"Уравнение имеет один корень: x = {root:F6}");
                    return true;
                }
                else
                {
                    double sqrtDiscriminant = Math.Sqrt(discriminant);
                    double denominator = 2 * a;

                    if (b >= 0)
                    {
                        x1 = (-b - sqrtDiscriminant) / denominator;
                        x2 = c / (a * (double)x1);
                    }
                    else
                    {
                        x1 = (-b + sqrtDiscriminant) / denominator;
                        x2 = c / (a * (double)x1);
                    }

                    if (double.IsNaN((double)x1) || double.IsNaN((double)x2) ||
                        double.IsInfinity((double)x1) || double.IsInfinity((double)x2))
                        throw new ArithmeticException("Некорректные значения корней уравнения");

                    Console.WriteLine($"Уравнение имеет два корня: x1 = {x1:F6}, x2 = {x2:F6}");
                    return true;
                }
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Ошибка переполнения при решении уравнения: {ex.Message}");
                return false;
            }
            catch (ArithmeticException ex)
            {
                Console.WriteLine($"Арифметическая ошибка: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при решении квадратного уравнения: {ex.Message}");
                return false;
            }
        }

        public static double CalculateCircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным", nameof(radius));

            if (double.IsNaN(radius) || double.IsInfinity(radius))
                throw new ArgumentException("Некорректное значение радиуса", nameof(radius));

            return Math.PI * radius * radius;
        }

        // Конвертация температур
        public static double CelsiusToFahrenheit(double celsius)
        {
            if (double.IsNaN(celsius) || double.IsInfinity(celsius))
                throw new ArgumentException("Некорректное значение температуры", nameof(celsius));

            return (celsius * 9 / 5) + 32;
        }

        public static double FahrenheitToCelsius(double fahrenheit)
        {
            if (double.IsNaN(fahrenheit) || double.IsInfinity(fahrenheit))
                throw new ArgumentException("Некорректное значение температуры", nameof(fahrenheit));

            return (fahrenheit - 32) * 5 / 9;
        }

        public static double CelsiusToKelvin(double celsius)
        {
            if (double.IsNaN(celsius) || double.IsInfinity(celsius))
                throw new ArgumentException("Некорректное значение температуры", nameof(celsius));

            if (celsius < -273.15)
                throw new ArgumentException("Температура не может быть ниже абсолютного нуля (-273.15°C)", nameof(celsius));

            return celsius + 273.15;
        }

        public static double KelvinToCelsius(double kelvin)
        {
            if (double.IsNaN(kelvin) || double.IsInfinity(kelvin))
                throw new ArgumentException("Некорректное значение температуры", nameof(kelvin));

            if (kelvin < 0)
                throw new ArgumentException("Температура в Кельвинах не может быть отрицательной", nameof(kelvin));

            return kelvin - 273.15;
        }

        // Расчет гипотенузы
        public static double CalculateHypotenuse(double a, double b)
        {
            if (a <= 0 || b <= 0)
                throw new ArgumentException("Длины катетов должны быть положительными", nameof(a));

            if (double.IsNaN(a) || double.IsNaN(b) || double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Некорректные значения длин катетов", nameof(a));

            // Проверка на переполнение
            double sumOfSquares = a * a + b * b;
            if (double.IsInfinity(sumOfSquares))
                throw new OverflowException("Слишком большие значения для вычисления гипотенузы");

            return Math.Sqrt(sumOfSquares);
        }



    }
}
