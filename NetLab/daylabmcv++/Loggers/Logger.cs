namespace daylabmcv__.Loggers
{
    public class Logger
    {
        private static Logger logger = new Logger();
        private Logger()
        {

        }
        public static Logger CurrentLogger { get { return logger; } }

        public void log(string msg)
        {
            string loggfilepath = "C:\\Shivam New\\CDAC\\logfile.txt";

            FileStream fileStream=null;

            if (File.Exists(loggfilepath))
            {
                fileStream = new FileStream(loggfilepath,FileMode.Append,FileAccess.Write);
            }
            else
            {
                fileStream = new FileStream(loggfilepath, FileMode.Create, FileAccess.Write);
            }

            StreamWriter streamWriter = new StreamWriter(fileStream);

            streamWriter.WriteLine(msg);

            streamWriter.Close();
            fileStream.Close();

            streamWriter = null;
            fileStream = null;              
        }
    }
}
