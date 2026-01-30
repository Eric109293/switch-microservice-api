using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Queries.GetBillingDetailsById;

public class GetBillingDetailsByIdQueryHandler : IRequestHandler<GetBillingDetailsByIdQuery, ErrorOr<GetBillingDetailsByIdResult>>
{
    private readonly IBillingDetailsRepository _billingDetailsRepository;

    public GetBillingDetailsByIdQueryHandler(IBillingDetailsRepository billingDetailsRepository)
    {
        _billingDetailsRepository = billingDetailsRepository;
    }

    public async Task<ErrorOr<GetBillingDetailsByIdResult>> Handle(GetBillingDetailsByIdQuery query, CancellationToken cancellationToken)
    {
        var billingDetails = await _billingDetailsRepository.GetById(query.Id);

        if (billingDetails is null)
        {
            return Error.NotFound(description: "BillingDetails not found");
        }

        return new GetBillingDetailsByIdResult(
            billingDetails.Id,
            billingDetails.AccountNo,
            billingDetails.DateInstalled,
            billingDetails.FullName,
            billingDetails.ContactNumber,
            billingDetails.EmailAddress,
            billingDetails.Address,
            billingDetails.Location,
            billingDetails.Plan,
            billingDetails.Provider,
            billingDetails.AccountBalance,
            billingDetails.BalanceUpdateDate,
            billingDetails.Username,
            billingDetails.ConnectionType,
            billingDetails.RouterModemSn,
            billingDetails.Ip,
            billingDetails.Lcp,
            billingDetails.Nap,
            billingDetails.Port,
            billingDetails.Vlan,
            billingDetails.LcpNap,
            billingDetails.Status,
            billingDetails.Group,
            billingDetails.SplynxId,
            billingDetails.MikrotikId,
            billingDetails.ModifiedBy,
            billingDetails.ModifiedDate,
            billingDetails.UserEmail,
            billingDetails.BillingDay,
            billingDetails.BillingStatus,
            billingDetails.DeliveryStatus,
            billingDetails.RouterModel,
            billingDetails.Barangay,
            billingDetails.City,
            billingDetails.Region,
            billingDetails.LcpNapPort,
            billingDetails.UsageType,
            billingDetails.Renter,
            billingDetails.Attachment1,
            billingDetails.Attachment2,
            billingDetails.Attachment3,
            billingDetails.ReferredBy,
            billingDetails.SecondContactNumber,
            billingDetails.AddressCoordinates,
            billingDetails.ReferrersAccountNumber);
    }
}
