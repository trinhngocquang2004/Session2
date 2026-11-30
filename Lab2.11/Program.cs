using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

string[] dayOfWeeks = ["Hai, Ba, Tư"];
foreach(string d in dayOfWeeks)
{
    Console.WriteLine(d);
}
for(int i = 0; i < dayOfWeeks.Length; i++)
{
    Console.WriteLine($"{i}: {dayOfWeeks[i]}");
}

Console.WriteLine();
for(int row = 0; row <= 3; row++)
{
    for(int column = 0; column <= 5; column++)
    {
        Console.WriteLine($"{row} x {column} = {row * column,-3} ");
    }
    Console.WriteLine();
}

const int constant = 5;
Console.WriteLine($"\nTam giác vuông");
for(int i = 1; i <= constant; i++)
{
    Console.WriteLine(new string('*', i));
}

Console.WriteLine($"\nTam giác cân");
for(int i = 1; i < constant; i++)
{
    Console.WriteLine(new string(' ', constant - i) + new string('*', 2*i-1));
}

Console.WriteLine($"\nTam giác ngược");
for(int i = 5; i >= 1; i--)
{
    Console.WriteLine(string.Join(" ", Enumerable.Repeat("*", i)));
}