using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;
using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Applications.Commands.CreateApplication;

public class CreateApplicationCommandHandler
    : IRequestHandler<CreateApplicationCommand, ErrorOr<CreateApplicationResult>>
{
    private readonly IApplicationRepository _applicationRepository;

    public CreateApplicationCommandHandler(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<ErrorOr<CreateApplicationResult>> Handle(
        CreateApplicationCommand request,
        CancellationToken cancellationToken)
    {
        var application = AppEntity.Create(
            request.Timestamp,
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

        await _applicationRepository.Add(application);

        return new CreateApplicationResult(application.Id);
    }
}
