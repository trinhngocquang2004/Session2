Console.OutputEncoding = System.Text.Encoding.UTF8;

int i1 = 100;
long l1 = i1;
double d1 = l1;
Console.WriteLine($"{i1} -> {l1} -> {d1}");

double d2 = 9.78;
Console.WriteLine($"(int)9.78               ={(int)d2}");
Console.WriteLine($"Convert.ToInt32(9.78)   = {Convert.ToInt32(d2)}");
Console.WriteLine($"Convert.ToInt32(2.5)    = {Convert.ToInt32(2.5)}");
Console.WriteLine($"Convert.ToInt32(3.5)    = {Convert.ToInt32(3.5)}");

int soMax = int.MaxValue;
int quayVong = unchecked(soMax + 1);
Console.WriteLine($"unchecked: {quayVong}");

long soLon = 3_000_000_000;
Console.WriteLine($"(int)3_000_000_000 = {(int)soLon}");

try
{
    checked
    {
        int y = soMax + 1;
        Console.WriteLine(y);
    }
}
catch (OverflowException)
{
    Console.WriteLine($"Tràn số! (khối checked)");
}

try
{
    int z = checked((int)soLon);
    Console.WriteLine(z);
}
catch(OverflowException)
{
    Console.WriteLine("Không thể ép long sang int: tràn số!");
}

object o = 42;
if (o is int k)
    Console.WriteLine($"o là int, k + 1 = {k + 1}");

object p = "chuỗi";
bool laInt = p is int;
Console.WriteLine($"p có phải int? {laInt}");

