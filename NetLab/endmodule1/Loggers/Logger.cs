namespace endmodule1.Loggers
{
    public class Logger
    {
        private static Logger myLogger = new Logger();

        private Logger()
        {

        }

        public static Logger CurrentLogger { get { return myLogger; } }

        public void log(string message)
        {
            string path = "C:\\Users\\shiva\\Downloads\\log.txt";

            FileStream fs = null;

            if (File.Exists(path))
            {
                fs=new FileStream(path, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            }

            StreamWriter writer = new StreamWriter(fs);

            writer.WriteLine($"Logged at: {DateTime.Now.ToString()} : {message}");

            writer.Close();
            fs.Close();
        }

    }
}
