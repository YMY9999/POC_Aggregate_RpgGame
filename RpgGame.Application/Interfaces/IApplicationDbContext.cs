using Microsoft.EntityFrameworkCore;
using RpgGame.Domain.Aggregates;
namespace RpgGame.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Character> Characters { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
