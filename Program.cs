
Console.WriteLine(ParseInt("25"));
Console.WriteLine(ParseInt("abc"));
Console.WriteLine(ParseInt(""));


static int ParseInt(string Text)
{
    try
    {
        int Value = int.Parse(Text);
        return Value;
    }
    catch(FormatException exe)
    {
        Console.WriteLine($"Error is {exe.Message}");
        return -1;
    }
    
}