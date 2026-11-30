using System.Text;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

string s = "  Xin chào .Net  ";
Console.WriteLine($"{s.Trim()}");
Console.WriteLine(s.Trim().Length);
Console.WriteLine(s.Trim().ToUpper());
Console.WriteLine("Xin chào".Substring(2,3));
string[] t = "An,Bình,Chi".Split(',');
Console.WriteLine(t[1]);
string r = s.Replace("Xin", "Chào");
Console.WriteLine($"{r}");
Console.WriteLine(string.IsNullOrWhiteSpace("  "));
Console.WriteLine(s.Trim()[0]);

var sb = new StringBuilder();
for (int i = 0; i <= 3; i++)
{
    sb.Append(i).Append(',');
}
Console.WriteLine(sb);

string a = "an", b = "AN";
Console.WriteLine(a == b);
Console.WriteLine(string.Equals(a, b, StringComparison.OrdinalIgnoreCase));
Console.WriteLine(string.Compare("a", "b", StringComparison.Ordinal < 0));

Console.Write("\nNhập họ tên: ");
string? raw = Console.ReadLine();
if (string.IsNullOrWhiteSpace(raw))
{
    Console.WriteLine("Họ tên rỗng");
    return;
}

string[] tu = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
var ten = new StringBuilder();
foreach(string w in tu)
{
    ten.Append(char.ToUpper(w[0])).Append(w[1..].ToLower()).Append(' ');
}

string chuan = ten.ToString().TrimEnd();
Console.WriteLine($"Họ và tên chuẩn hóa: {chuan}");
Console.WriteLine($"Số từ: {tu.Length}, độ dài: {chuan.Length}");

