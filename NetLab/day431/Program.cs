using System.Globalization;

namespace day431
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Maths1
            //Maths<int> math = new Maths<int>();

            //int a = 10, b = 20;

            //Console.WriteLine($"Before swap: a={a}, b={b}");

            //math.Swap(ref a, ref b);
            //Console.WriteLine($"After swap: a={a}, b={b}");


            //Maths<string> math2 = new Maths<string>();
            //string str1 = "Hello", str2 = "World";
            //Console.WriteLine($"Before swap: str1={str1}, str2={str2}");
            //math2.Swap(ref str1, ref str2);
            //Console.WriteLine($"After swap: str1={str1}, str2={str2}");

            #endregion


            #region Maths2
            //Maths math2 = new Maths();
            //Console.WriteLine(math2.Add(5, 5));

            //int x = 10;
            //int y = 20;
            //Console.WriteLine(x+" "+y);
            //math2.Swap(ref x, ref y);
            //Console.WriteLine(x + " " + y);


            //string x = "hello";
            //string y = "world";
            //Console.WriteLine(x + " " + y);
            //math2.Swap<string>(ref x, ref y);
            //math2.Swap(ref x, ref y);
            //Console.WriteLine(x + " " + y);

            #endregion


            #region Maths3
            //SpecialMaths math = new SpecialMaths();

            //int a = 10, b = 20;

            //Console.WriteLine($"Before swap: a={a}, b={b}");

            //math.Swap(ref a, ref b);
            //Console.WriteLine($"After swap: a={a}, b={b}");

            #endregion

            int? i = 10;
            Console.WriteLine(i.HasValue);

          


        }
    }


    #region Math1
    //public class Maths<T>
    //{
    //    public void Swap(ref T x,ref T y)
    //    {
    //        T temp = x;
    //        x = y;
    //        y = temp;
    //    }
    //}
    #endregion

    #region Math2
    //public class Maths
    //{
    //    public int Add(int x, int y)
    //    {
    //        return x + y;
    //    }

    //    public void Swap<T>(ref T x,ref T y)
    //    {
    //        T z = x;
    //        x = y;
    //        y = z;
    //    }
    //}
    #endregion

    #region Math3
    //public class Maths<T>
    //{
    //    public void Swap(ref T x, ref T y)
    //    {
    //        T z = x;
    //        x = y;
    //        y = z;
    //    }
    //}

    //public class SpecialMaths : Maths<int>
    //{

    //}
    #endregion
}
