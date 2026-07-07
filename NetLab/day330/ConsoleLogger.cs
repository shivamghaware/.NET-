namespace day330
{
    public class ConsoleLogger
    {
        private static ConsoleLogger logger = new ConsoleLogger();

        private ConsoleLogger(){

        }

        public static ConsoleLogger getLogger{ get { return logger; } }

        public void log(string msg)
        {
             Console.WriteLine(msg);
        }
    }
}
