using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Commands.CreateBillingDetails;

public class CreateBillingDetailsCommandHandler : IRequestHandler<CreateBillingDetailsCommand, ErrorOr<CreateBillingDetailsResult>>
{
    private readonly IBillingDetailsRepository _billingDetailsRepository;

    public CreateBillingDetailsCommandHandler(IBillingDetailsRepository billingDetailsRepository)
    {
        _billingDetailsRepository = billingDetailsRepository;
    }

    public async Task<ErrorOr<CreateBillingDetailsResult>> Handle(CreateBillingDetailsCommand command, CancellationToken cancellationToken)
    {
        var billingDetails = Domain.BillingDetails.BillingDetails.Create(
            command.AccountNo,
            command.DateInstalled,
            command.FullName,
            command.ContactNumber,
            command.EmailAddress,
            command.Address,
            command.Location,
            command.Plan,
            command.Provider,
            command.AccountBalance,
            command.BalanceUpdateDate,
            command.Username,
            command.ConnectionType,
            command.RouterModemSn,
            command.Ip,
            command.Lcp,
            command.Nap,
            command.Port,
            command.Vlan,
            command.LcpNap,
            command.Status,
            command.Group,
            command.SplynxId,
            command.MikrotikId,
            command.ModifiedBy,
            command.ModifiedDate,
            command.UserEmail,
            command.BillingDay,
            command.BillingStatus,
            command.DeliveryStatus,
            command.RouterModel,
            command.Barangay,
            command.City,
            command.Region,
            command.LcpNapPort,
            command.UsageType,
            command.Renter,
            command.Attachment1,
            command.Attachment2,
            command.Attachment3,
            command.ReferredBy,
            command.SecondContactNumber,
            command.AddressCoordinates,
            command.ReferrersAccountNumber);

        await _billingDetailsRepository.Add(billingDetails);

        return new CreateBillingDetailsResult(billingDetails.Id);
    }
}
