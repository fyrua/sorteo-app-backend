using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SorteoApp.Models.Dtos
{
    public class InscriptionFormDto
    {
        [Required]
        [StringLength(20)]
        public string DocumentType { get; set; } = default!;

        [Required]
        [RegularExpression(@"^\d{5,20}$", ErrorMessage = "Only numbers between 5 and 20 digits allowed.")]
        public string DocumentNumber { get; set; } = default!;

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "Only letters allowed.")]
        public string FirstName { get; set; } = default!;

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "Only letters allowed.")]
        public string LastName { get; set; } = default!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required]
        [StringLength(100)]
        public string Address { get; set; } = default!;

        [Required]
        [Phone]
        [RegularExpression(@"^\d{7,15}$", ErrorMessage = "Phone must be numeric and 7-15 digits long.")]
        public string Phone { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        public string Status { get; set; } = "Pendiente"; // default

        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; } = default!;
    }
}
