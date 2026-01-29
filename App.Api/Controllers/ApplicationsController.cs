using App.Application.Applications.Commands.CreateApplication;
using App.Application.Applications.Commands.DeleteApplication;
using App.Application.Applications.Commands.UpdateApplication;
using App.Application.Applications.Queries.GetApplicationById;
using App.Application.Applications.Queries.GetApplications;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using AppEntity = App.Domain.Applications.Application;

namespace App.Api.Controllers;

[Route("api/[controller]")]
public class ApplicationsController : ApiController
{
    private readonly ISender _mediator;

    public ApplicationsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetApplications()
    {
        var query = new GetApplicationsQuery();
        var result = await _mediator.Send(query);

        return result.Match(
            applications => Ok(applications),
            errors => Problem(errors));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetApplicationById(int id)
    {
        var query = new GetApplicationByIdQuery(id);
        var result = await _mediator.Send(query);

        return result.Match(
            application => Ok(application),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> CreateApplication(CreateApplicationRequest request)
    {
        var command = new CreateApplicationCommand(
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

        var result = await _mediator.Send(command);

        return result.Match(
            applicationResult => CreatedAtAction(
                nameof(GetApplicationById),
                new { id = applicationResult.Id },
                applicationResult),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateApplication(int id, UpdateApplicationRequest request)
    {
        var command = new UpdateApplicationCommand(
            id,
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

        var result = await _mediator.Send(command);

        return result.Match(
            applicationResult => Ok(applicationResult),
            errors => Problem(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        var command = new DeleteApplicationCommand(id);
        var result = await _mediator.Send(command);

        return result.Match(
            applicationResult => Ok(applicationResult),
            errors => Problem(errors));
    }
}

public record CreateApplicationRequest(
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
    string UserEmail);

public record UpdateApplicationRequest(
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
    string UserEmail);
