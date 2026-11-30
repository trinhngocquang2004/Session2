using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Console.WriteLine("Giải phương trình bậc hai ax^2 + bx + +c");
double a;

do
{
    a = ReadNumber("a (a khác 0) = ");

} while (a == 0);
double b = ReadNumber("b = ");
double c = ReadNumber("c = ");

double delta = b * b - 4 * a * c;
Console.WriteLine($"Delta = {delta:F2}");
if (delta < 0)
{
    Console.WriteLine("Phương trình vô nghiệm");
}
else if(delta==0){
    Console.WriteLine("Phương trình có nghiệm kép");
    Console.WriteLine($"x1=x2={-b / (2 * a):F2}");
}
else
{
    double sqrtDelta = Math.Sqrt(delta);
    double x1 = (-b + sqrtDelta) / (2 * a);
    double x2 = (-b - sqrtDelta) / (2 * a);
    Console.WriteLine("Phương trình có hai nghiệm phân biệt");
    Console.WriteLine($"x1 = {x1:F2}");
    Console.WriteLine($"x2 = {x2:F2}");
}

double ReadNumber(string message)
{
    Console.Write(message);
    double v;
    while (!double.TryParse(Console.ReadLine(), out v)){
        Console.WriteLine("Giá trị không hợp lệ, vui lòng nhập lại");
    }
    return v;
}