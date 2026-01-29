using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;
using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Applications.Queries.GetApplicationById;

public class GetApplicationByIdQueryHandler
    : IRequestHandler<GetApplicationByIdQuery, ErrorOr<AppEntity>>
{
    private readonly IApplicationRepository _applicationRepository;

    public GetApplicationByIdQueryHandler(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<ErrorOr<AppEntity>> Handle(
        GetApplicationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var application = await _applicationRepository.GetById(request.Id);

        if (application is null)
        {
            return Error.NotFound(description: "Application not found");
        }

        return application;
    }
}
