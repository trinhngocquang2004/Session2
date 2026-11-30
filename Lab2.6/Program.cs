using System.Diagnostics.CodeAnalysis;
using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding= System.Text.Encoding.UTF8;

CultureInfo currentCulture = new CultureInfo("vi-VN");
const decimal price1 = 1_800, price2 = 2_000, price3 = 2_500, price4 = 3_000;
Console.Write("Nhập tên chủ hộ:");
string? name = Console.ReadLine();

Console.Write("Nhập số điện tiêu thụ (kwH): ");
int electricityNumber;
while(!int.TryParse(Console.ReadLine(),out electricityNumber)|| electricityNumber < 0)
{
    Console.Write("Giá trị không hợp lệ, nhập lại :");
}

decimal bill;
switch(electricityNumber)
{
    case <= 50: bill = price1 * electricityNumber;break;
    case <= 100: bill = price2 * (electricityNumber-50)+price1*50;break;
    case <= 200: bill = price3 * (electricityNumber - 100) + 50 * price2 + 50 *price1;break;
    default: bill = price4 * (electricityNumber - 200) + price3 + 100 + price2 * 50 + price1 * 50;break;
}

Console.WriteLine("\n=====THÔNG TIN TIỀN ĐIỆN=====");
Console.WriteLine($"Chủ hộ: {name}");
Console.WriteLine($"Số điện: {electricityNumber} kwH");
Console.WriteLine($"Số tiền: {string.Create(new CultureInfo("vi-VN"), $"{bill:C0}")}");
Console.WriteLine(string.Create(new CultureInfo("vi-VN"), $"Số tiền: {bill:C0}"));
