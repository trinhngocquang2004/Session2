using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var vn = new CultureInfo("vi-VN");
var us = new CultureInfo("en-US");
double gia = 1234567.891;

DateTime luc = new DateTime(2026, 11, 18, 14, 30, 0);

Console.WriteLine(string.Format(us, "N2 (en-US) : {0:N2}", gia));
Console.WriteLine(string.Format(vn, "N2 (vi-VN) : {0:N2}", gia));
Console.WriteLine(string.Format(vn, "N2 (vi-VN) : {0:C0}", gia));
Console.WriteLine(string.Format(us, "N2 (en-US) : {0:P1}", 0.256));
Console.WriteLine(string.Format(vn, "N2 (vi-VN) : {0:P1}", 0.256));
Console.WriteLine($"{luc:dd/MM/yyyy HH:mm}");

string ten = "An";
int tuoi = 42;
Console.WriteLine($"[{ten,-8}|{tuoi,6}]");

string raw = """
    Dòng 1
    Dòng 2 có "dấu nháy"
    """;
Console.WriteLine(raw);

Console.WriteLine("Kết quả hợp lệ (stdout)");
Console.Error.WriteLine("Có lỗi giả lập (stderr)");