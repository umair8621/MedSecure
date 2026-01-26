using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MedSecureApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        
        public DbSet<User> Users => Set<User>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<AuditLog> AuditLogs { get; set; }


    }
}
