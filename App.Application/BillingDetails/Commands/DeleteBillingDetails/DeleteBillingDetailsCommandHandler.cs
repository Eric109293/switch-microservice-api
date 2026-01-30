using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Commands.DeleteBillingDetails;

public class DeleteBillingDetailsCommandHandler : IRequestHandler<DeleteBillingDetailsCommand, ErrorOr<DeleteBillingDetailsResult>>
{
    private readonly IBillingDetailsRepository _billingDetailsRepository;

    public DeleteBillingDetailsCommandHandler(IBillingDetailsRepository billingDetailsRepository)
    {
        _billingDetailsRepository = billingDetailsRepository;
    }

    public async Task<ErrorOr<DeleteBillingDetailsResult>> Handle(DeleteBillingDetailsCommand command, CancellationToken cancellationToken)
    {
        var billingDetails = await _billingDetailsRepository.GetById(command.Id);

        if (billingDetails is null)
        {
            return Error.NotFound(description: "BillingDetails not found");
        }

        await _billingDetailsRepository.Delete(billingDetails);

        return new DeleteBillingDetailsResult(true);
    }
}
