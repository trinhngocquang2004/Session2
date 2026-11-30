Console.OutputEncoding = System.Text.Encoding.UTF8;

double lamTron = Math.Round(2.5, MidpointRounding.AwayFromZero);
Console.WriteLine($"Math.Sqrt(16) = {Math.Sqrt(16)}");
Console.WriteLine($"Math.Pow(2,10) = {Math.Pow(2,10)}");
Console.WriteLine($"Math.Abs(-7) = {Math.Abs(-7)}");
Console.WriteLine($"Math.Max(3,9) = {Math.Max(3,9)}");
Console.WriteLine($"Math.Round(2.5) = {Math.Round(2.5)}");
Console.WriteLine($"Math.Round(3.5) = {Math.Round(3.5)}");
Console.WriteLine($"Away from zero = {lamTron}");

Console.Write("\nTung xúc xắc 5 lần: ");
int tong = 0;
for(int i = 0; i < 5; i++)
{
    int mat = Random.Shared.Next(1, 7);
    tong += mat;
    Console.Write($"{mat} ");
}
Console.WriteLine($"Tổng cộng bằng: {tong}");

DateTime today = DateTime.Today;
TimeSpan remain = new DateTime(2027, 1, 1) - today;
DateTime after100 = today.AddDays(100);

Console.WriteLine($"\nHôm nay: {today:dd/MM/yyyy}");
Console.WriteLine($"Còn lại: {remain.TotalDays} là đến 01/01/2027");
Console.WriteLine($"Sau 100 ngày là ngày: {after100:dd/MM/yyyy} {after100.DayOfWeek}");
