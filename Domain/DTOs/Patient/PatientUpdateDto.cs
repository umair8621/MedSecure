using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTOs.Patient
{
    public class PatientUpdateDto
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
    }
}
