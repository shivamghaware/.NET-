using day511;

namespace day512
{
    [Table(TableName = "employee")]
    public class Emp
    {
        [Column(Name ="id",Type ="int")]
        public int No { get; set; }

        [Column(Name="name",Type ="varchar(40)")]
        public string Name { get; set; }

        [Column(Name = "address", Type = "varchar(40)")]
        public string Address { get; set; }
    }
}
