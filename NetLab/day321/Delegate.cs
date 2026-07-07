using System.Security.Cryptography.X509Certificates;

namespace day321
{
    internal class Delegate
    {

        public delegate bool MyDelegate(int num);
        static void Main(string[] args)
        {
            Console.WriteLine("Delegate Practice");


            MyDelegate pointer = new MyDelegate(IsEven);
            Console.WriteLine("Enter Num:");
            int num = Convert.ToInt32(Console.ReadLine());
            bool result = pointer(num);
            Console.WriteLine(result);

        }

        public static bool IsEven(int num)
        {
            return num % 2 == 0;
        }
    }
}
