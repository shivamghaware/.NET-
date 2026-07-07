using day511;
using System.Reflection;

namespace day513
{
    internal class ORM
    {
        static void Main(string[] args)
        {
            string path = @"C:\Shivam New\CDAC\MSNET\NetLab\day512\bin\Debug\net10.0\day512.dll";

            Assembly assembly = Assembly.LoadFrom(path);


            string query = "";

            Type[] types = assembly.GetTypes();

            foreach (Type type in types)
            {

                IEnumerable<Attribute> allAtributes = type.GetCustomAttributes();

                foreach (Attribute attribute in allAtributes)
                {
                    if(attribute is Table)
                    {
                        Table table = (Table)attribute;
                        query += "create table " + table.TableName;
                        break;
                    }
                }


                PropertyInfo[] allProperties = type.GetProperties();

                query += "(";
                foreach (PropertyInfo property in allProperties)
                {
                    IEnumerable<Attribute> allAttributes=property.GetCustomAttributes();

                    foreach (Attribute attribute in allAttributes)
                    {
                        if(attribute is Column)
                        {
                            Column column = (Column)attribute;
                            query += column.Name + " " + column.Type+",";
                        }
                    }
                }

                query=query.TrimEnd(',');
                query += " );";
            }
            Console.WriteLine(query);

            string sqlfilepath = @"C:\Shivam New\CDAC\database.sql";
            FileStream filestream = new FileStream(sqlfilepath, FileMode.Create, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(filestream);
            streamWriter.WriteLine(query);
            streamWriter.Close();
            filestream.Close();
        }
    }
}
