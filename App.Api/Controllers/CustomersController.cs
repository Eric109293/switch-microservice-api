using App.Application.Customers.Commands.CreateCustomer;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace App.Api.Controllers;

[Route("api/[controller]")]
public class CustomersController : ApiController
{
    private readonly ISender _mediator;

    public CustomersController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(CreateCustomerRequest request)
    {
        var command = new CreateCustomerCommand(
            request.Term,
            request.Title,
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Mobile,
            request.Email,
            request.AmountRequired);

        var result = await _mediator.Send(command);

        return result.Match(
            customerResult => CreatedAtAction(
                nameof(CreateCustomer),
                new { id = customerResult.Id },
                customerResult),
            errors => Problem(errors));
    }
}

public record CreateCustomerRequest(
    string Term,
    string Title,
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    string Mobile,
    string Email,
    decimal AmountRequired);
