using System.ComponentModel.DataAnnotations;

namespace Session1.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(10)]
        [MinLength(3)]
        public string Name { get; set; }
       
        [MinLength(5)]
        public string? Description { get; set; }

        //public string DisplayOrder { get; set; }
    }
}
