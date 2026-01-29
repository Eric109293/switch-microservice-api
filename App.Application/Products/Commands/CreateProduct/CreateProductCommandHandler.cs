using App.Application.Interfaces.Persistence;
using App.Domain.Products;
using ErrorOr;
using MediatR;

namespace App.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, ErrorOr<CreateProductResult>>
{
    private readonly IProductRepository _productRepository;

    public CreateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ErrorOr<CreateProductResult>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name,
            request.InterestRate);

        await _productRepository.Add(product);

        return new CreateProductResult(product.Id);
    }
}
