using Domain.Entities;
using Domain.Interfaces;
using MedSecureApi.Data;
using Microsoft.EntityFrameworkCore;

namespace MedSecureApi.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext context;

        public AuditLogService(AppDbContext context)
        {
            this.context = context;
        }

        // for write in data base
        public async Task LogAsync(AuditLog log)
        {
            context.AuditLogs.Add(log);
            await context.SaveChangesAsync();
        }

        // for read from database 
        public async Task<List<AuditLog>> GetAllLogsAsync()
        {
            return await context.AuditLogs.OrderByDescending(x => x.Timestamp).ToListAsync();
        }
    }
}


