using App.Application.Interfaces.Persistence;
using App.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _dbContext;

    public CustomerRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Customer customer)
    {
        await _dbContext.AddAsync(customer);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Customer?> GetById(int id)
    {
        return await _dbContext.Customers
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Customer>> GetAll()
    {
        return await _dbContext.Customers
            .OrderBy(c => c.LastName)
            .ToListAsync();
    }
}
