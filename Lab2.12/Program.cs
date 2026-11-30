using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Console.Write("Các số lẻ không lớn hơn 7: ");
for(int i = 1; i <= 10; i++)
{
    if (i % 2 == 0) continue;
    if (i > 7) break;
    Console.Write($" {i},");
}
Console.WriteLine();

for(int i = 1; i <= 3; i++)
{
    for(int j = 1; j <= 3; j++)
    {
        if (j == 2) break;
        Console.WriteLine($"i={i}, j={j}");
    }
}

Console.WriteLine("\ngoto thoát vòng lặp lồng nhau");
for(int i = 0; i < 3; i++)
{
    for(int j = 0; j < 3; j++)
    {
        if (i * j == 2) goto Done;
        Console.WriteLine($"{i}, {j}");
    }
}
Done: Console.WriteLine("Kết thúc");