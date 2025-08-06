using System;
using System.ComponentModel.DataAnnotations;
using SorteoApp.Models.Validations;

namespace SorteoApp.Models.Entities
{
    public class Inscription
    {
        public int Id { get; set; }

        [Required]
        public string DocumentType { get; set; } = default!;

        [Required]
        [StringLength(20)]
        public string DocumentNumber { get; set; } = default!;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = default!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = default!;

        [Required]
        [DataType(DataType.Date)]
        [MinAge(18)] // ✅ Validación de mayoría de edad
        public DateTime BirthDate { get; set; }

        [Required]
        public string Address { get; set; } = default!;

        [Required]
        [Phone]
        public string Phone { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string DocumentPath { get; set; } = default!;

        public DateTime RequestDate { get; set; }

        [Required]
        public string Status { get; set; } = default!;
    }
}
