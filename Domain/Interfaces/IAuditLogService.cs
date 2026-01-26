using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(AuditLog log);
        Task<List<AuditLog>> GetAllLogsAsync();

    }
}
