using System.Security.Cryptography.X509Certificates;

namespace genericDelegates
{
    internal class Program
    {

        //public delegate bool Mydelegate(int i);
        public delegate R Mydelegate<R,P>(P i);
        static void Main(string[] args)
        {
            Mydelegate<bool,int> pointer = new Mydelegate<bool,int>(Check);

            //Console.WriteLine(pointer(10));

            Func<int, bool> funcpointer = new Func<int, bool>(Check);
            //Console.WriteLine(funcpointer(10));

            Action writingaction = new Action(writeConsole);
            writingaction();

        }

        public static bool Check(int n)
        {
            return n % 2 == 0;
        }

        public static void writeConsole()
        {
            Console.WriteLine("writing using action delegate by MS");
        }
    }
}
