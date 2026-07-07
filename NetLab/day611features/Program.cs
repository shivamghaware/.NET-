namespace day611features
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region dynamic type
            //for (int i = 1; i <= 2; i++)
            //{
            //    Object obj = ObjectFactory.getObject(i%2);

            //    if (obj is Emp)
            //    {
            //        Emp emp = (Emp)obj;
            //        Console.WriteLine(emp.ToString());
            //    }
            //    else if (obj is Book)
            //    {
            //        Book book = (Book)obj;
            //        Console.WriteLine(book.ToString());
            //    }
            //    else
            //    {
            //        Console.WriteLine("Unknown choice detected");
            //    }

            //}
            #endregion

            for (int i = 1; i <= 2; i++)
            {
                dynamic obj = ObjectFactory.getObject(i%2);
               
                Console.WriteLine(obj.ToString());
                

            }
        }
    }

    public class ObjectFactory
    {
        public static Object getObject(int choice)
        {
            if (choice == 0)
            {
                return new Emp()
                {
                    No = 1,
                    Name = "shivam"
                };
            }
            else
            {
                return new Book()
                {
                    ISBN = 1234567,
                    Title="C"
                };
            }
        }
    }

    public class Emp
    {
        public int No { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"${No} | {Name}";
        }
    }

    public class Book
    {
        public int ISBN { get; set; }
        public string Title { get; set; }

        public override string ToString()
        {
            return $"{ISBN} | {Title}";
        }
    }
}
