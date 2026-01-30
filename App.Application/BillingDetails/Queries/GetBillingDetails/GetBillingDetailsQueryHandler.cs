using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Queries.GetBillingDetails;

public class GetBillingDetailsQueryHandler : IRequestHandler<GetBillingDetailsQuery, ErrorOr<GetBillingDetailsResult>>
{
    private readonly IBillingDetailsRepository _billingDetailsRepository;

    public GetBillingDetailsQueryHandler(IBillingDetailsRepository billingDetailsRepository)
    {
        _billingDetailsRepository = billingDetailsRepository;
    }

    public async Task<ErrorOr<GetBillingDetailsResult>> Handle(GetBillingDetailsQuery query, CancellationToken cancellationToken)
    {
        var billingDetailsList = await _billingDetailsRepository.GetAll();

        var billingDetailsDto = billingDetailsList.Select(b => new BillingDetailsDto(
            b.Id,
            b.AccountNo,
            b.DateInstalled,
            b.FullName,
            b.ContactNumber,
            b.EmailAddress,
            b.Address,
            b.Location,
            b.Plan,
            b.Provider,
            b.AccountBalance,
            b.BalanceUpdateDate,
            b.Username,
            b.ConnectionType,
            b.RouterModemSn,
            b.Ip,
            b.Lcp,
            b.Nap,
            b.Port,
            b.Vlan,
            b.LcpNap,
            b.Status,
            b.Group,
            b.SplynxId,
            b.MikrotikId,
            b.ModifiedBy,
            b.ModifiedDate,
            b.UserEmail,
            b.BillingDay,
            b.BillingStatus,
            b.DeliveryStatus,
            b.RouterModel,
            b.Barangay,
            b.City,
            b.Region,
            b.LcpNapPort,
            b.UsageType,
            b.Renter,
            b.Attachment1,
            b.Attachment2,
            b.Attachment3,
            b.ReferredBy,
            b.SecondContactNumber,
            b.AddressCoordinates,
            b.ReferrersAccountNumber));

        return new GetBillingDetailsResult(billingDetailsDto);
    }
}
