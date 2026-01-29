using App.Application.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;
using AppEntity = App.Domain.Applications.Application;

namespace App.Infrastructure.Persistence.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly AppDbContext _dbContext;

    public ApplicationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(AppEntity application)
    {
        await _dbContext.AddAsync(application);
        await _dbContext.SaveChangesAsync();
    }

    public async Task Update(AppEntity application)
    {
        _dbContext.Applications.Update(application);
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var application = await GetById(id);
        if (application != null)
        {
            _dbContext.Applications.Remove(application);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task<AppEntity?> GetById(int id)
    {
        return await _dbContext.Applications
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<AppEntity>> GetAll()
    {
        return await _dbContext.Applications
            .OrderBy(a => a.LastName)
            .ToListAsync();
    }
}
