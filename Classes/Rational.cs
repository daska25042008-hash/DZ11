using System;
namespace DZ11
{
    [DeveloperInfo("Даша")]
    [DeveloperInfo("Даша", "16.12.2026")]
    public class Rational
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю");
            }
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            int a = Math.Abs(numerator);
            int b = denominator;
            while (b != 0)
            {
                int remainder = a % b;
                a = b;
                b = remainder;
            }
            if (a != 0)
            {
                numerator /= a;
                denominator /= a;
            }
            Numerator = numerator;
            Denominator = denominator;
        }
        public override string ToString()
        {
            return Numerator + "/" + Denominator;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Rational)
            {
                Rational other = (Rational)obj;
                return Numerator == other.Numerator && Denominator == other.Denominator;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }
        public static bool operator ==(Rational a, Rational b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (a is null || b is null)
            {
                return false;
            }
            return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
        }
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }
        public static bool operator <(Rational a, Rational b)
        {
            return (long)a.Numerator * b.Denominator < (long)b.Numerator * a.Denominator;
        }
        public static bool operator >(Rational a, Rational b)
        {
            return b < a;
        }
        public static bool operator <=(Rational a, Rational b)
        {
            return !(a > b);
        }
        public static bool operator >=(Rational a, Rational b)
        {
            return !(a < b);
        }
        public static Rational operator +(Rational a, Rational b)
        {
            return new Rational(
                a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                a.Denominator * b.Denominator);
        }
        public static Rational operator -(Rational a, Rational b)
        {
            return new Rational(
                a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                a.Denominator * b.Denominator);
        }
        public static Rational operator *(Rational a, Rational b)
        {
            return new Rational(
                a.Numerator * b.Numerator,
                a.Denominator * b.Denominator);
        }
        public static Rational operator /(Rational a, Rational b)
        {
            if (b.Numerator == 0)
            {
                throw new DivideByZeroException();
            }
            return new Rational(
                a.Numerator * b.Denominator,
                a.Denominator * b.Numerator);
        }
        public static Rational operator %(Rational a, Rational b)
        {
            Rational result = a / b;
            int wholePart = (int)((float)result);
            return a - new Rational(wholePart, 1) * b;
        }
        public static Rational operator ++(Rational a)
        {
            return a + new Rational(1, 1);
        }
        public static Rational operator --(Rational a)
        {
            return a - new Rational(1, 1);
        }
        public static implicit operator Rational(int number)
        {
            return new Rational(number, 1);
        }
        public static explicit operator Rational(float number)
        {
            int denominator = 10000;
            int numerator = (int)Math.Round(number * denominator);
            return new Rational(numerator, denominator);
        }
        public static explicit operator int(Rational number)
        {
            return number.Numerator / number.Denominator;
        }
        public static implicit operator float(Rational number)
        {
            return (float)number.Numerator / number.Denominator;
        }
    }
}
