using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
double[] markList = [9.0, 7.0, 5.3, 3.0];
foreach (double m in markList)
{
    Console.WriteLine($"{m:F1} => {Ranking(m)}");
}

Console.WriteLine();
object?[] example = [null, -5, 12, "", "Xin chào", 3.14];
foreach (object? o in example)
{
    string display = o is null ? "null" : o.ToString();
    Console.WriteLine($"[{display}] -> {Classify(o)}");
}

Console.WriteLine();
Console.WriteLine(Describe([]));
Console.WriteLine(Describe([7]));
Console.WriteLine(Describe([1, 2, 3]));
Console.WriteLine(Describe([5, 6, 9]));
Console.WriteLine(Describe([4, 5, 1]));

int mark = 7;
switch (mark)
{
    case >= 8:
        Console.WriteLine("Giỏi");
        break;
    case int i when i % 2 == 0:
        Console.WriteLine("Điểm chẵn");
        break;
    _: Console.WriteLine("Khác");
        break;
}
static string Ranking(double mark) => mark switch
{
    >= 8 => "Giỏi",
    >= 6.5 => "Khá",
    >= 5 => "Trung bình",
    _ => "Yếu"
};

static string Classify(object? o) => o switch
{
    null => null,
    int n when n < 0 => "số âm",
    int => "số nguyên",
    string { Length: 0 } => "chuỗi rỗng",
    string s =>$"chuỗi có {s.Length} ký tự",
    _ => "khác"
};

static string Describe(int[] a) => a switch
{
    [] => "rỗng",
    [var x] => $"một phần tử {x}",
    [1, ..] => "bắt đầu bằng 1",
    [.., > 2] => "kết thúc bằng số > 2",
    _ => "khác"
};