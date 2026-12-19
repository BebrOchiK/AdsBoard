using System.ComponentModel.DataAnnotations;
using Board.Models;

namespace Board.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Category name is required")]
        [Display(Name ="Category name")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        public virtual List<Advertisement> Advertisements { get; set; } = new List<Advertisement>();

    }
}
