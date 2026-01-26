using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTOs
{
    public class AuditLogDto
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Details { get; set; } = string.Empty;
    }
}
