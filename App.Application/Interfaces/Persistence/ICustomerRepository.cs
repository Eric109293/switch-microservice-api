using App.Domain.Customers;

namespace App.Application.Interfaces.Persistence;

public interface ICustomerRepository
{
    Task Add(Customer customer);
    Task<Customer?> GetById(int id);
    Task<IEnumerable<Customer>> GetAll();
}
