using System.Security.AccessControl;

namespace day311
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Use Normal Getter / Setter
            //Emp emp = new Emp();
            //emp.SetName("Shivam");
            //Console.WriteLine(emp.GetName());
            #endregion

            #region Use region Property
            //Emp emp = new Emp();
            //emp.Name = "Dora";
            ////emp.Name = null;
            //Console.WriteLine(emp.Name);
            #endregion


            #region Use ClassWithProperty
            //Emp e = new Emp();
            //e.No = 215;
            //e.Name = "shivam";
            //e.Address = "Sindhudurg";
            //Console.WriteLine("No: " + e.No);
            //Console.WriteLine("Name: " + e.Name);
            //Console.WriteLine("Address: " + e.Address);

            #endregion

            #region Use ClassWithAutoProperty
            Emp e = new Emp();
            e.No = 215;
            e.Name = "shivam";
            e.Address = "Sindhudurg";
            Console.WriteLine("No: " + e.No);
            Console.WriteLine("Name: " + e.Name);
            Console.WriteLine("Address: " + e.Address);
            #endregion

        }
    }

    #region oldsyntax
    //public class Emp
    //{
    //    private string name;

    //    public void SetName(string name)
    //    {
    //        this.name = name;
    //    }

    //    public string GetName()
    //    {
    //        return this.name;
    //    }
    //}

    #endregion


    #region regionproperty
    //public class Emp
    //{
    //    private string _Name;
    //    public string Name
    //    {
    //        get
    //        {
    //            return "Hello - "+_Name;
    //        }
    //        set
    //        {
    //            if (value != null)
    //            {
    //                _Name = value;
    //            }
    //            else
    //            {
    //                _Name = "Unknown";
    //            }
    //        }
    //    }
    //}
    #endregion


    #region ClassWithPropery
    //public class Emp
    //{
    //    private int _No;
    //    private string _Name;
    //    private string _Address;

    //    public int No
    //    {
    //        get { return _No; }
    //        set { _No = value; }
    //    }

    //    public string Name
    //    {
    //        get { return _Name; }
    //        set { _Name = value; }
    //    }

    //    public string Address
    //    {
    //        get { return _Address; }
    //        set { _Address = value; }
    //    }
    //}
    #endregion

    #region ClassWithAutoProperty
    public class Emp
    {
        public int No { get; set; }
        public string Name { get; set;}
        public string Address { get; set; }
    }

    #endregion
}
