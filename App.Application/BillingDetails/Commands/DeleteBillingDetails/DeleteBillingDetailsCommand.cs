using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Commands.DeleteBillingDetails;

public record DeleteBillingDetailsCommand(int Id) : IRequest<ErrorOr<DeleteBillingDetailsResult>>;
