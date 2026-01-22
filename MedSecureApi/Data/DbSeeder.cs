using Domain.Entities; 
using Domain.Enums;
using MedSecureApi.Data;
using MedSecureApi.Security;
using Microsoft.EntityFrameworkCore; 

public class DbSeeder
{
    public async static Task Seed(AppDbContext context)
    {
     
        if (await context.Users.AnyAsync())
            return;

        var Users = new List<User>
        {
            new User
            {
                Username = "admin",
                PasswordHash = PasswordHasher.Hash("123"),
                Role = UserRole.Admin
            },
            new User
            {
                Username = "Doctor",
                PasswordHash = PasswordHasher.Hash("123"),
                Role = UserRole.Doctor
            },
            new User
            {
                Username = "Nurse",
                PasswordHash = PasswordHasher.Hash("123"),
                Role = UserRole.Nurse
            }
        };
        
        context.Users.AddRange(Users);

        await context.SaveChangesAsync();
    }
}