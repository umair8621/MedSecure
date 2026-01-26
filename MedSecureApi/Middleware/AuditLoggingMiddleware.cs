using Domain.Entities;
using Domain.Interfaces;

namespace MedSecureApi.Middleware
{
    public class AuditLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        // Constructor mein RequestDelegate lazmi hai
        public AuditLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // Yeh woh method hai jo har request par chalta hai
        public async Task InvokeAsync(HttpContext context, IAuditLogService auditService)
        {
            
            await _next(context);

            // 2. Jab controller apna kaam kar le, tab hum log save karenge
            // Hum sirf POST, PUT, DELETE ko log kar rahe hain (Error requests ko chor kar)
            if (context.Request.Method != "GET" && context.Response.StatusCode < 400)
            {
                
                var user = context.User.Identity?.Name ?? "Anonymous";

                var log = new AuditLog
                {
                    UserEmail = user,
                    Action = context.Request.Method,
                    EntityName = context.Request.Path,
                    Timestamp = DateTime.UtcNow,
                    Details = $"User {user} performed {context.Request.Method} on {context.Request.Path}",
                    
                };

                // Database mein save karne ke liye service call
                await auditService.LogAsync(log);
            }
        }
    }
}

