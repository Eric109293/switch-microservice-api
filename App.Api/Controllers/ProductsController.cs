using App.Application.Products.Commands.CreateProduct;
using App.Application.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace App.Api.Controllers;

[Route("api/[controller]")]
public class ProductsController : ApiController
{
    private readonly ISender _mediator;

    public ProductsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var query = new GetProductsQuery();
        var result = await _mediator.Send(query);

        return result.Match(
            products => Ok(products),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductRequest request)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.InterestRate);

        var result = await _mediator.Send(command);

        return result.Match(
            productResult => CreatedAtAction(
                nameof(GetProducts),
                new { id = productResult.Id },
                productResult),
            errors => Problem(errors));
    }
}

public record CreateProductRequest(string Name, float InterestRate);
