using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

while (true)
{
    Console.WriteLine("=====Mini calculator=====");
    Console.WriteLine("1. Cộng    2. Trừ    3. Nhân    4. Chia    0. Thoát");
    Console.WriteLine("Chọn chức năng");
    string? choice = Console.ReadLine();
    if (choice == "0") break;
    if (choice is not ("1" or "2" or "3" or "4"))
    {
        Console.WriteLine("Lựa chọn không hợp lệ");
        continue;
    }

    double x = ReadNumber("Nhập số thứ nhất: ");
    double y = ReadNumber("Nhập số thứ hai: ");

    switch (choice)
    {
        case "1":
            Console.WriteLine($"{x}+{y}={x + y}");
            break;
        case "2":
            Console.WriteLine($"{x}-{y}={x - y}");
            break;
        case "3":
            Console.WriteLine($"{x}*{y}={x * y}");
            break;
        case "4":
            Console.WriteLine(Divide(x, y) == null ? "" : $"{x}/{y}={Divide(x, y):F2}");
            break;

    }
}

double? Divide(double a, double b)
{
    if (b == 0)
    {
        Console.WriteLine("Không thể chia cho 0");
        return null;
    }
    return a / b;
}
double ReadNumber(string message)
{
    Console.Write(message);
    double v;
    while (!double.TryParse(Console.ReadLine(), out v))
    {
        Console.WriteLine("Giá trị không hợp lệ, vui lòng nhập lại");
    }
    return v;
}