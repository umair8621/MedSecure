using Domain.DTOs.Patient;
using Domain.Entities;
using MedSecure.Api.Services;
using MedSecureApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedSecureApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly AppDbContext context;

        public PatientController(AppDbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        [Authorize(Roles = "Admin, Doctor, Nurse")]
        public IActionResult GetAll()
        {
            return Ok(context.Patients.ToList());
        }



        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Doctor, Nurse")]
        public IActionResult GetById(int id)
        {
            var patient = context.Patients.Find(id);
            if (patient == null) return NotFound();

            return Ok(patient);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Doctor")]
        public IActionResult Create([FromBody] PatientCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed",
                    errors
                });
            }

            if (string.IsNullOrWhiteSpace(dto.FullName))
                return BadRequest("Patient Name cannot be empty!");
            var patient = new Patient
            {
                FullName = dto.FullName,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Phone = dto.Phone,
                Address = dto.Address,
                MedicalHistory = dto.MedicalHistory,

            };
            context.Patients.Add(patient);
            context.SaveChanges();



            return Ok(new
            {
                success = true,
                message = "Patient Created Successfully",
                data = patient
            });
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public IActionResult Update(int id, PatientUpdateDto dto)
        {
            var patient = context.Patients.Find(id);
            if (patient == null) return NotFound();

            patient.FullName = dto.FullName;
            patient.Address = dto.Address;
            patient.Status = dto.Status;
            patient.MedicalHistory = dto.MedicalHistory;

            context.SaveChanges();
            return Ok(patient);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id) 
        {
            var patient = context.Patients.Find(id);
            if (patient == null) return NotFound();

            context.Patients.Remove(patient);
            context.SaveChanges();

            return Ok("Deleted");
        }

    }
}
