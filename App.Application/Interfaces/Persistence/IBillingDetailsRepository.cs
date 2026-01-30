using BillingDetailsEntity = App.Domain.BillingDetails.BillingDetails;

namespace App.Application.Interfaces.Persistence;

public interface IBillingDetailsRepository
{
    Task Add(BillingDetailsEntity billingDetails);
    Task<BillingDetailsEntity?> GetById(int id);
    Task<IEnumerable<BillingDetailsEntity>> GetAll();
    Task Update(BillingDetailsEntity billingDetails);
    Task Delete(BillingDetailsEntity billingDetails);
}
