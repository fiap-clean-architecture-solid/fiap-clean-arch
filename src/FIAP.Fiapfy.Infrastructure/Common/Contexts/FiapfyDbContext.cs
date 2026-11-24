using FIAP.Fiapfy.Application.Common.Interfaces;
using FIAP.Fiapfy.Domain.Assinaturas;
using Microsoft.EntityFrameworkCore;

public class FiapfyDbContext : DbContext, IUnitOfWork
{
    public FiapfyDbContext(DbContextOptions<FiapfyDbContext> options) : base(options)
    {
    }

    public DbSet<Assinatura> Assinaturas { get; set; }


    public async Task CommitAsync()
    {
        await base.SaveChangesAsync();
    }
}