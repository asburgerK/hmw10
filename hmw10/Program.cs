using System;


using System;

public class Complex
{
    public double Real { get; set; }
    public double Imaginary { get; set; }

    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    // Сложение
    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }

    // Вычитание
    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
    }

    // Умножение: (a+bi)(c+di) = (ac - bd) + (ad + bc)i
    public static Complex operator *(Complex a, Complex b)
    {
        double real = a.Real * b.Real - a.Imaginary * b.Imaginary;
        double imag = a.Real * b.Imaginary + a.Imaginary * b.Real;
        return new Complex(real, imag);
    }

    // Проверка на равенство
    public static bool operator ==(Complex a, Complex b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Real == b.Real && a.Imaginary == b.Imaginary;
    }

    public static bool operator !=(Complex a, Complex b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is Complex other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    
    public override string ToString()
    {
        if (Imaginary == 0) return Real.ToString();
        if (Real == 0) return $"{Imaginary}i";

        string sign = Imaginary > 0 ? "+" : "-";
        return $"{Real} {sign} {Math.Abs(Imaginary)}i";
    }
}

class Program
{
    static void Main()
    {
        Complex z1 = new Complex(3, 2);   // 3 + 2i
        Complex z2 = new Complex(1, -4);  // 1 - 4i

        Console.WriteLine($"z1 = {z1}");
        Console.WriteLine($"z2 = {z2}");

        Console.WriteLine($"z1 + z2 = {z1 + z2}");   // 4 - 2i
        Console.WriteLine($"z1 - z2 = {z1 - z2}");   // 2 + 6i
        Console.WriteLine($"z1 * z2 = {z1 * z2}");   // 11 - 10i

        
        Complex z3 = new Complex(3, 2);
        Console.WriteLine($"z1 == z3: {z1 == z3}");   // True
        Console.WriteLine($"z1 == z2: {z1 == z2}");   // False
        Console.WriteLine($"z1 != z2: {z1 != z2}");   // True
    }
}