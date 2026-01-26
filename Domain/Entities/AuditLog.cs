using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; 
        public string UserEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; 
        public string EntityName { get; set; } = string.Empty; 
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Details { get; set; } = string.Empty; 
        
    }
}
