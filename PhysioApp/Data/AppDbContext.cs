using Microsoft.EntityFrameworkCore;
using PhysioApp.Models;

namespace PhysioApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Visit> Visits => Set<Visit>();
}
