using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage ="Select the Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the phone number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the address")]
        public string Address { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public string MedicalHistory { get; set; } = string.Empty;
    }
}
