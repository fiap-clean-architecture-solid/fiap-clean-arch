using FIAP.Fiapfy.Application.Common.Interfaces;
using FIAP.Fiapfy.Domain.Assinaturas;
using Microsoft.EntityFrameworkCore;

public class FiapfyDbContext : DbContext, IUnitOfWork
{
    public FiapfyDbContext(DbContextOptions<FiapfyDbContext> options) : base(options)
    {
    }

    public DbSet<Assinatura> Assinaturas { get; set; }


    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FiapfyDbContext).Assembly);
    }
    
    public async Task CommitAsync()
    {
        await base.SaveChangesAsync();
    }
}