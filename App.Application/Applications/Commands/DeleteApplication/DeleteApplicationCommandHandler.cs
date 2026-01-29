using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;

namespace App.Application.Applications.Commands.DeleteApplication;

public class DeleteApplicationCommandHandler
    : IRequestHandler<DeleteApplicationCommand, ErrorOr<DeleteApplicationResult>>
{
    private readonly IApplicationRepository _applicationRepository;

    public DeleteApplicationCommandHandler(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<ErrorOr<DeleteApplicationResult>> Handle(
        DeleteApplicationCommand request,
        CancellationToken cancellationToken)
    {
        var application = await _applicationRepository.GetById(request.Id);

        if (application is null)
        {
            return Error.NotFound(description: "Application not found");
        }

        await _applicationRepository.Delete(request.Id);

        return new DeleteApplicationResult(request.Id);
    }
}
