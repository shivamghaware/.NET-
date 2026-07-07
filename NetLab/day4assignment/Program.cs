using System.Reflection;

namespace day4assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TODO: Here we need to call M2 method of class B

            //Conditions : 
            //1. We cannot create object of class B in class A
            //2. We cannot make M2 method of class B as static
            //3. We cannot pass object of class B as parameter in M1 method of class A
            //4. A does not inherit B class
            //5. B does not inherit A class
            //6. No third party library can be used
            //7. A's M1 can accept string as a parameter
            //8. No static, No Abstract, No Interface, No Virtual, No Override
            //9. No Sealed concepts to be used

            //10. One parameter is allowed in M1 Method - but its not B, nor string 

            A a = new A();
            B b = new B();

            MyDelegate pointer= new MyDelegate(b.M2);
            a.M1(pointer);
        }
    }

    public delegate string MyDelegate();

    public class A
    {
        public void M1(MyDelegate pointer)
        {
            Console.WriteLine(pointer());
        }
    }

    public class B
    {
        public string M2()
        {
            return "reply from m2";
        }
    }
}
