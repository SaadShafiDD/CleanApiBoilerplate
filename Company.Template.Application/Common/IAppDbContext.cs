using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Company.Template.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<T> Set<T>() where T : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}