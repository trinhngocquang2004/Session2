using System.Globalization;
using System.Runtime.Intrinsics.Arm;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var vn = new CultureInfo("vi-VN");

Console.Write("Nhập mã số:");
string? id = Console.ReadLine();

Console.Write("Nhập họ tên: ");
string? name = Console.ReadLine();

Console.Write("Nhập ngày sinh(dd/MM/yyyy): ");
DateTime birthday;
while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", vn, DateTimeStyles.None, out birthday)) 
    Console.Write("Ngày sinh không hợp lệ, nhập lại: ");

double mark1 = NhapDiem("Nhập điểm môn 1: ");
double mark2 = NhapDiem("Nhập điểm môn 2: ");
double mark3 = NhapDiem("Nhập điểm môn 3: ");

double average = (mark1 + mark2 + mark3) / 3;

Console.WriteLine("\n ===== THÔNG TIN SINH VIÊN =====");
Console.WriteLine($"Mã số       : {id}");
Console.WriteLine($"Họ và tên   : {name}");
Console.WriteLine($"Ngày sinh   : {birthday}");
Console.WriteLine($"Điểm 1: {Dp(mark1)}, Điểm 2: {Dp(mark2)}, Điểm 3: {Dp(mark3)}");
Console.WriteLine($"Điểm trung bình: {average}");

double NhapDiem(string loiNhac)
{
    Console.Write(loiNhac);
    double d;
    while (!double.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out d) || d < 0 || d > 10)
        Console.Write("Điểm phải là số từ 0 đến 10, nhập lại");
    return d;
}

string Dp(double x) => x.ToString("F2", vn);