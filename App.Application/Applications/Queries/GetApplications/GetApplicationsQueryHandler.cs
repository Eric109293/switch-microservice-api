using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;
using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Applications.Queries.GetApplications;

public class GetApplicationsQueryHandler
    : IRequestHandler<GetApplicationsQuery, ErrorOr<IEnumerable<AppEntity>>>
{
    private readonly IApplicationRepository _applicationRepository;

    public GetApplicationsQueryHandler(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<ErrorOr<IEnumerable<AppEntity>>> Handle(
        GetApplicationsQuery request,
        CancellationToken cancellationToken)
    {
        var applications = await _applicationRepository.GetAll();
        return applications.ToList();
    }
}
