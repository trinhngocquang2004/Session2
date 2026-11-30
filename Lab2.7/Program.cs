Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập thứ từ 2 tới 8: ");
if (!int.TryParse(Console.ReadLine(), out int dayOfWeek)) dayOfWeek = 0;
switch (dayOfWeek)
{
    case 2: case 3: case 4: case 5: case 6:
        Console.WriteLine("Ngày làm việc");
        break;
    case 7: Console.WriteLine("Thứ Bảy");
        break;
    case 8: Console.WriteLine("Chủ Nhật");
        break;
    default: Console.WriteLine("Không hợp lệ");
        break;
}

Console.Write("Nhập một ký tự: ");
string? word = Console.ReadLine();
if (string.IsNullOrEmpty(word))
{
    Console.WriteLine("Bạn chưa nhập ký tự nào");
    return;
}
char ch = word[0];
if (!char.IsLetter(ch))
{
    Console.WriteLine($"'{ch} không phải là chữ cái");
    return;
}
else
{
    switch (char.ToLower(ch))
    {
        case 'a': case 'e': case 'i': case 'o': case 'u':
            Console.WriteLine($"{ch} là nguyên âm");
            break;
        default: Console.WriteLine($"{ch} là phụ âm");
            break;
    }
}
