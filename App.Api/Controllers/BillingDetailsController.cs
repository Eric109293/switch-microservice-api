using App.Application.BillingDetails.Commands.CreateBillingDetails;
using App.Application.BillingDetails.Commands.UpdateBillingDetails;
using App.Application.BillingDetails.Commands.DeleteBillingDetails;
using App.Application.BillingDetails.Queries.GetBillingDetailsById;
using App.Application.BillingDetails.Queries.GetBillingDetails;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace App.Api.Controllers;

[Route("api/[controller]")]
public class BillingDetailsController : ApiController
{
    private readonly ISender _mediator;

    public BillingDetailsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetBillingDetails()
    {
        var query = new GetBillingDetailsQuery();
        var result = await _mediator.Send(query);

        return result.Match(
            billingDetailsResult => Ok(billingDetailsResult),
            errors => Problem(errors));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBillingDetailsById(int id)
    {
        var query = new GetBillingDetailsByIdQuery(id);
        var result = await _mediator.Send(query);

        return result.Match(
            billingDetailsResult => Ok(billingDetailsResult),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> CreateBillingDetails(CreateBillingDetailsRequest request)
    {
        var command = new CreateBillingDetailsCommand(
            request.AccountNo,
            request.DateInstalled,
            request.FullName,
            request.ContactNumber,
            request.EmailAddress,
            request.Address,
            request.Location,
            request.Plan,
            request.Provider,
            request.AccountBalance,
            request.BalanceUpdateDate,
            request.Username,
            request.ConnectionType,
            request.RouterModemSn,
            request.Ip,
            request.Lcp,
            request.Nap,
            request.Port,
            request.Vlan,
            request.LcpNap,
            request.Status,
            request.Group,
            request.SplynxId,
            request.MikrotikId,
            request.ModifiedBy,
            request.ModifiedDate,
            request.UserEmail,
            request.BillingDay,
            request.BillingStatus,
            request.DeliveryStatus,
            request.RouterModel,
            request.Barangay,
            request.City,
            request.Region,
            request.LcpNapPort,
            request.UsageType,
            request.Renter,
            request.Attachment1,
            request.Attachment2,
            request.Attachment3,
            request.ReferredBy,
            request.SecondContactNumber,
            request.AddressCoordinates,
            request.ReferrersAccountNumber);

        var result = await _mediator.Send(command);

        return result.Match(
            billingDetailsResult => CreatedAtAction(
                nameof(GetBillingDetailsById),
                new { id = billingDetailsResult.Id },
                billingDetailsResult),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBillingDetails(int id, UpdateBillingDetailsRequest request)
    {
        var command = new UpdateBillingDetailsCommand(
            id,
            request.AccountNo,
            request.DateInstalled,
            request.FullName,
            request.ContactNumber,
            request.EmailAddress,
            request.Address,
            request.Location,
            request.Plan,
            request.Provider,
            request.AccountBalance,
            request.BalanceUpdateDate,
            request.Username,
            request.ConnectionType,
            request.RouterModemSn,
            request.Ip,
            request.Lcp,
            request.Nap,
            request.Port,
            request.Vlan,
            request.LcpNap,
            request.Status,
            request.Group,
            request.SplynxId,
            request.MikrotikId,
            request.ModifiedBy,
            request.ModifiedDate,
            request.UserEmail,
            request.BillingDay,
            request.BillingStatus,
            request.DeliveryStatus,
            request.RouterModel,
            request.Barangay,
            request.City,
            request.Region,
            request.LcpNapPort,
            request.UsageType,
            request.Renter,
            request.Attachment1,
            request.Attachment2,
            request.Attachment3,
            request.ReferredBy,
            request.SecondContactNumber,
            request.AddressCoordinates,
            request.ReferrersAccountNumber);

        var result = await _mediator.Send(command);

        return result.Match(
            billingDetailsResult => Ok(billingDetailsResult),
            errors => Problem(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBillingDetails(int id)
    {
        var command = new DeleteBillingDetailsCommand(id);
        var result = await _mediator.Send(command);

        return result.Match(
            deleteResult => NoContent(),
            errors => Problem(errors));
    }
}

public record CreateBillingDetailsRequest(
    long? AccountNo,
    DateTime? DateInstalled,
    string FullName,
    string ContactNumber,
    string EmailAddress,
    string Address,
    string Location,
    string Plan,
    string Provider,
    decimal? AccountBalance,
    DateTime? BalanceUpdateDate,
    string Username,
    string ConnectionType,
    string RouterModemSn,
    string Ip,
    string Lcp,
    string Nap,
    string Port,
    string Vlan,
    string LcpNap,
    string Status,
    string Group,
    long? SplynxId,
    long? MikrotikId,
    string ModifiedBy,
    DateTime? ModifiedDate,
    string UserEmail,
    int? BillingDay,
    string BillingStatus,
    string DeliveryStatus,
    string RouterModel,
    string Barangay,
    string City,
    string Region,
    string LcpNapPort,
    string UsageType,
    string Renter,
    string Attachment1,
    string Attachment2,
    string Attachment3,
    string ReferredBy,
    string SecondContactNumber,
    string AddressCoordinates,
    string ReferrersAccountNumber);

public record UpdateBillingDetailsRequest(
    long? AccountNo,
    DateTime? DateInstalled,
    string FullName,
    string ContactNumber,
    string EmailAddress,
    string Address,
    string Location,
    string Plan,
    string Provider,
    decimal? AccountBalance,
    DateTime? BalanceUpdateDate,
    string Username,
    string ConnectionType,
    string RouterModemSn,
    string Ip,
    string Lcp,
    string Nap,
    string Port,
    string Vlan,
    string LcpNap,
    string Status,
    string Group,
    long? SplynxId,
    long? MikrotikId,
    string ModifiedBy,
    DateTime? ModifiedDate,
    string UserEmail,
    int? BillingDay,
    string BillingStatus,
    string DeliveryStatus,
    string RouterModel,
    string Barangay,
    string City,
    string Region,
    string LcpNapPort,
    string UsageType,
    string Renter,
    string Attachment1,
    string Attachment2,
    string Attachment3,
    string ReferredBy,
    string SecondContactNumber,
    string AddressCoordinates,
    string ReferrersAccountNumber);
