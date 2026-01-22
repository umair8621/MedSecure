using Domain.DTOs.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPatientService
    {
        Task<List<PatientDto>> GetAllAsync();
        Task<PatientDto?> GetByIdAsync(int id);
        Task Create(PatientCreateDto dto);
        Task<bool> Update(PatientUpdateDto dto);
        Task Delete(int id);
    }
}
