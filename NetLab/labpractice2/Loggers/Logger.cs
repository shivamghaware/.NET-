namespace labpractice2.Loggers
{
    public class Logger
    {
        private static Logger mylogger = new Logger();

        private Logger()
        {

        }

        public static Logger CurrentLogger { get { return mylogger; } }

        public void log(string msg)
        {
            string path = "C:\\Users\\shiva\\Downloads\\logg.txt";

            FileStream fs = null;

            if (File.Exists(path))
            {
                fs = new FileStream(path, FileMode.Append, FileAccess.Write);

            }
            else
            {
                fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            }

            StreamWriter writer = new StreamWriter(fs);

            writer.WriteLine($"{DateTime.Now.ToString()} : {msg}");

            writer.Close();
            fs.Close();
        }
    }
}
