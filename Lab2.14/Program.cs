using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Console.WriteLine(Square(7));
int Square(int x) => x * x;

int[] Mark = [8, 5, 9, 4, 7];
Console.WriteLine(Sum(Mark));
Console.WriteLine(CountPass(Mark));
int Sum(int[] a)
{
    int s = 0;
    foreach (int b in a) s += b;
    return s;
}
int CountPass(int[] a)
{
    int count = 0;
    foreach (int b in a) if (b >= 6) count++;
    return count;
}

int multiplier = 10;
Console.WriteLine($"Multiply with multiplier {multiplier}");
int MultiplyWithMultiplier(int x) => x * multiplier;

Console.WriteLine(Exponents(2, 10));
static int Exponents(int x,int y)
{
    int result = 1;
    for (int i = 0; i < y; i++) result *= x;
    return result;
}

Console.WriteLine(Fibonacci(10));
int Fibonacci(int n) => n < 2 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);

Greeting("An");
Greeting("Bình", message: "Chào");
void Greeting(string name, string message = "Xin chào") => Console.WriteLine($"{message} {name}!");