using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var vn = new CultureInfo("vi-VN");

Console.Write("Nhập số nguyên: ");
string? s = Console.ReadLine();
if (int.TryParse(s, out int n))
{
    Console.WriteLine($"Bình phương : {n * n}");
}
else
{
    Console.WriteLine($"Giá trị không hợp lệ: {s}");
}
try
{
    int a = int.Parse("12x");
}
catch (FormatException ex)
{
    Console.WriteLine($"Parse ném lỗi: {ex.GetType().Name}");
}

Console.WriteLine(Inv(double.Parse("3,5", vn)));
Console.WriteLine(Inv(double.Parse("3.5", vn)));
Console.WriteLine(Inv(double.Parse("3,5", CultureInfo.InvariantCulture)));
Console.WriteLine(1234567.89.ToString("N2,vn"));
Console.WriteLine(150000.ToString("C0,vn"));

Console.Write("Nhấn một phím để tiếp tục");
ConsoleKeyInfo phim = Console.ReadKey(intercept: true);
Console.WriteLine($"\nBạn nhấn: {phim.Key}");
string Inv(double v) => v.ToString(CultureInfo.InvariantCulture);