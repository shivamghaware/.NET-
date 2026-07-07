namespace day511
{
    public class Table: Attribute
    {
        public string TableName { get; set; }
    }

    public class Column:Attribute
    {
        public string  Type { get; set; }
        public string Name { get; set; }
    }
}
