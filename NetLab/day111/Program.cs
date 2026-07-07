using day112Math;
namespace day111;


internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Math Program");

        Console.WriteLine("Enter Num1 :");
        string value1=Console.ReadLine();
        int num1=Convert.ToInt32(value1);

        Console.WriteLine("Enter Num2 :");
        String value2 = Console.ReadLine();
        int num2 = Convert.ToInt32(value2);

        Maths math = new Maths();
        int sum = math.Add(num1, num2);

        Console.WriteLine("Addidtion is :"+sum);
    }
}
