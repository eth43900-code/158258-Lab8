using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        // Foreign key for UniversityCampus
        [ForeignKey("Campus")]
        public int CampusID { get; set; }

        // Navigation property - represents the "one" side of the relationship
        public virtual UniversityCampus Campus { get; set; }
    }
}