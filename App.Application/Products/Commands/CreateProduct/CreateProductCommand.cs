using ErrorOr;
using MediatR;

namespace App.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    float InterestRate) : IRequest<ErrorOr<CreateProductResult>>;
