using ErrorOr;
using MediatR;

namespace App.Application.Applications.Commands.CreateApplication;

public record CreateApplicationCommand(
    string Timestamp,
    string EmailAddress,
    string Region,
    string City,
    string Barangay,
    string ReferredBy,
    string FirstName,
    string MiddleName,
    string LastName,
    string MobileNumber,
    string SecondaryMobileNumber,
    string InstallationAddress,
    string Landmark,
    string DesiredPlan,
    string ProofOfBilling,
    string GovernmentValidId,
    string SecondGovernmentValidId,
    string HouseFrontPicture,
    string TermsAndConditionsAgreement,
    string FirstNearestLandmark,
    string SecondNearestLandmark,
    string ApplicablePromo,
    string DocumentPicture,
    string ReferrersAccountNumber,
    string ApplyingFor,
    string Status,
    string VisitBy,
    string VisitWith,
    string VisitWithOther,
    string Remarks,
    string ModifiedBy,
    string ModifiedDate,
    string UserEmail) : IRequest<ErrorOr<CreateApplicationResult>>;
