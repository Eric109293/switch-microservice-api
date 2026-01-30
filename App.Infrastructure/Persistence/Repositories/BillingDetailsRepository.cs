using App.Application.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;
using BillingDetailsEntity = App.Domain.BillingDetails.BillingDetails;

namespace App.Infrastructure.Persistence.Repositories;

public class BillingDetailsRepository : IBillingDetailsRepository
{
    private readonly AppDbContext _dbContext;

    public BillingDetailsRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(BillingDetailsEntity billingDetails)
    {
        await _dbContext.AddAsync(billingDetails);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<BillingDetailsEntity?> GetById(int id)
    {
        return await _dbContext.BillingDetails
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<BillingDetailsEntity>> GetAll()
    {
        return await _dbContext.BillingDetails
            .OrderBy(b => b.FullName)
            .ToListAsync();
    }

    public async Task Update(BillingDetailsEntity billingDetails)
    {
        _dbContext.BillingDetails.Update(billingDetails);
        await _dbContext.SaveChangesAsync();
    }

    public async Task Delete(BillingDetailsEntity billingDetails)
    {
        _dbContext.BillingDetails.Remove(billingDetails);
        await _dbContext.SaveChangesAsync();
    }
}
