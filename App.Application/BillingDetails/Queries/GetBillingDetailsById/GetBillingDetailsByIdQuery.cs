using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Queries.GetBillingDetailsById;

public record GetBillingDetailsByIdQuery(int Id) : IRequest<ErrorOr<GetBillingDetailsByIdResult>>;
