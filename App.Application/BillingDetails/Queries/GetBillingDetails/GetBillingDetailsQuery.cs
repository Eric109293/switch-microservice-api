using ErrorOr;
using MediatR;

namespace App.Application.BillingDetails.Queries.GetBillingDetails;

public record GetBillingDetailsQuery() : IRequest<ErrorOr<GetBillingDetailsResult>>;
