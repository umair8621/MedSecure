using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MedSecureApi.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService auditService;

        public AuditLogController(IAuditLogService auditService)
        {
            this.auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var logs = await auditService.GetAllLogsAsync(); ;

            var logDtos = logs.Select(l => new AuditLogDto
            {
                Id = l.Id,
                UserEmail = l.UserEmail,
                Action = l.Action,
                EntityName = l.EntityName,
                Timestamp = l.Timestamp,
                Details = l.Details
            }).ToList();

            return Ok(logDtos);
        }
    }
}
