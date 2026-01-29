using ErrorOr;
using MediatR;

namespace App.Application.Products.Queries.GetProducts;

public record GetProductsQuery() : IRequest<ErrorOr<IEnumerable<ProductDto>>>;
