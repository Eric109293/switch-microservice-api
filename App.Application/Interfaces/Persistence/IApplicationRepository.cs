using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Interfaces.Persistence;

public interface IApplicationRepository
{
    Task Add(AppEntity application);
    Task Update(AppEntity application);
    Task Delete(int id);
    Task<AppEntity?> GetById(int id);
    Task<IEnumerable<AppEntity>> GetAll();
}
