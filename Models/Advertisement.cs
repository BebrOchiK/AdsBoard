using Board.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Board.Models

{

    public class Advertisement
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Advertisement title is required.")]

        [Display(Name = "Advertisement Title")]

        [StringLength(200, ErrorMessage = "Advertisement title cannot exceed 200 characters.")]

        public string Title { get; set; } = string.Empty;

        [Display(Name = "Advertisement Description")]

        public string? Description { get; set; }

        [Required(ErrorMessage = "Advertisement price is required.")]

        [Display(Name = "Advertisement Price")]

        [Range(0.01, double.MaxValue, ErrorMessage = "Advertisement price must be a positive value.")]

        public decimal Price { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]

        [Display(Name = "Phone Number")]

        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]

        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Advertisement Image")]

        public string? ImageUrl { get; set; }

        [Display(Name = "Created At")]

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Status")]

        public bool IsActive { get; set; } = true;

        [Required]

        [Display(Name = "Category")]

        public int CategoryId { get; set; }

        public virtual Category? Category { get; set; }

        [Required]

        [Display(Name = "User")]

        public string UserId { get; set; } = string.Empty;

        public virtual IdentityUser? User { get; set; }

    }

}