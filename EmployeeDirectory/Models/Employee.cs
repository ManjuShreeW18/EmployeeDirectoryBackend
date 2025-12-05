using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeDirectory.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Phone]
        [MaxLength(15)]
        [MinLength(10)]

        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        [MaxLength(100)]
        public string? Location { get; set; }

        [MaxLength(50)]
        public string? Designation { get; set; }

        [Required]
        [MaxLength(50)]
        public string Role { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(255)]
        public string Password { get; set; }

        [DataType(DataType.Date)]
        public DateOnly? DateOfJoining { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; } = "Active";

        [MaxLength(10)]
        public string? Gender { get; set; }

        [MaxLength(255)]
        public string? CurrentAddress { get; set; }

        [MaxLength(50)]
        public string? Nationality { get; set; }

        [MaxLength(20)]
        public string? MaritalStatus { get; set; }

        [MaxLength(50)]
        public string? Department { get; set; }
    }
}
