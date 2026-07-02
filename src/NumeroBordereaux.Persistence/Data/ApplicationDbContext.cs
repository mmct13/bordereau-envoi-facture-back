using Microsoft.EntityFrameworkCore;
using NumeroBordereaux.Domain.Entities;

namespace NumeroBordereaux.Persistence.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Bordereau> Bordereaux { get; set; }
}
