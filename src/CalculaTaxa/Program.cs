public class Program
{
    public static void Main()
    {
        var input = Console.In.ReadToEnd();
        var output = TaxProgram.ReceiveJson(input);
        Console.WriteLine(output);
    }
}
