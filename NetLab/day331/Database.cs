using day330;
namespace day331
{

    public delegate void LogDelegate(string message);
    public abstract class Database
    {
        protected abstract void Insert();

        public void DoInsert(LogDelegate pointer)
        {
            Insert();
            //pointer("Logged:" + DateTime.Now);
            //Console.WriteLine("Logged:" + DateTime.Now);
            ConsoleLogger.getLogger.log("Logged:" + DateTime.Now);

        }
    }

    public class SQL : Database
    {
        protected override void Insert()
        {
            Console.WriteLine("Inserted Into SQL Database");
        }
    }
}
