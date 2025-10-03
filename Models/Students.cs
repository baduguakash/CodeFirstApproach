using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstApproach.Models
{
    public class Students
    {
        [Key]
        public int Id { get; set; }

        [Column("StudentName", TypeName = "varchar(25)")]
        public string Name { get; set; }

        [Column("Studentgender", TypeName = "varchar(25)")]
        public string Gender { get; set; }

        public int Age { get; set; }
    }
}
