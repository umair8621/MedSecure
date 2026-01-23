using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.DTOs.Patient
{
    public class PatientDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is requierd")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Phone number is requierd")]
        [RegularExpression(@"^([0-9]{11})$", ErrorMessage = "Invalid Mobile Number (must be 10 digits).")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is requierd")]
        public string Address { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
