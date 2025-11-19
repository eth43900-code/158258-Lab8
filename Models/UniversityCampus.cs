using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UniversityCampus
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        // Navigation property - represents the "many" side of the relationship
        public virtual ICollection<Student> Students { get; set; }

        public UniversityCampus()
        {
            // Initialize the collection to avoid null reference exceptions
            Students = new HashSet<Student>();
        }
    }
}