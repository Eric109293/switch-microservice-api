using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;
using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Applications.Commands.UpdateApplication;

public class UpdateApplicationCommandHandler
    : IRequestHandler<UpdateApplicationCommand, ErrorOr<UpdateApplicationResult>>
{
    private readonly IApplicationRepository _applicationRepository;

    public UpdateApplicationCommandHandler(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<ErrorOr<UpdateApplicationResult>> Handle(
        UpdateApplicationCommand request,
        CancellationToken cancellationToken)
    {
        var application = await _applicationRepository.GetById(request.Id);

        if (application is null)
        {
            return Error.NotFound(description: "Application not found");
        }

        application.Update(
            request.EmailAddress,
            request.Region,
            request.City,
            request.Barangay,
            request.ReferredBy,
            request.FirstName,
            request.MiddleName,
            request.LastName,
            request.MobileNumber,
            request.SecondaryMobileNumber,
            request.InstallationAddress,
            request.Landmark,
            request.DesiredPlan,
            request.ProofOfBilling,
            request.GovernmentValidId,
            request.SecondGovernmentValidId,
            request.HouseFrontPicture,
            request.TermsAndConditionsAgreement,
            request.FirstNearestLandmark,
            request.SecondNearestLandmark,
            request.ApplicablePromo,
            request.DocumentPicture,
            request.ReferrersAccountNumber,
            request.ApplyingFor,
            request.Status,
            request.VisitBy,
            request.VisitWith,
            request.VisitWithOther,
            request.Remarks,
            request.ModifiedBy,
            request.ModifiedDate,
            request.UserEmail);

        await _applicationRepository.Update(application);

        return new UpdateApplicationResult(application.Id);
    }
}
