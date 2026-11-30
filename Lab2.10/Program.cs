using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

int sum = 0;
for(int i = 0; i <= 100; i++)
{
    if(i%2==0 && i % 3 != 0)
    {
        sum += i;
    }
}
Console.WriteLine($"Tổng các sô chẵn không chia hết cho 3 là: {sum}");

int number;
do
{
    Console.WriteLine("Nhập số nguyên dương");
} while (!int.TryParse(Console.ReadLine(), out number)||number<=0);

int n = number, count = 0, sumOfDigit = 0;
while (n > 0)
{
    sumOfDigit += n % 10;
    n /= 10;
    count++;
}
Console.WriteLine($"Số {number} có {count} chữ số, tổng chữ số = {sumOfDigit}");

Console.Write("Các số nguyên nhỏ hơn 100");
for (int k = 2; k < 100; k++)
{
    if (IsPrimeNumber(k)) Console.Write($" {k}");
}

static bool IsPrimeNumber(int i)
{
    if (i < 2)
    {
        return false;
    }
    for(int j = 2; j * j < i; j++)
    {
        if (i % j == 0)
        {
            return false;
        }
    }
    return true;
}

