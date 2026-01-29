using App.Application.Interfaces.Persistence;
using ErrorOr;
using MediatR;

namespace App.Application.Products.Queries.GetProducts;

public class GetProductsQueryHandler
    : IRequestHandler<GetProductsQuery, ErrorOr<IEnumerable<ProductDto>>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ErrorOr<IEnumerable<ProductDto>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAll();

        var productDtos = products.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.InterestRate));

        return productDtos.ToList();
    }
}
