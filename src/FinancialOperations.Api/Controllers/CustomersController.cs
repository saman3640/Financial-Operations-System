using FinancialOperations.Api.Infrastructure;
using FinancialOperations.Api.Mappings;
using FinancialOperations.Application.Customers;
using FinancialOperations.Contracts.Customers;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

/// <summary>کنترلر نازک: پارس/اعتبارسنجی شکل، صدا زدن Use Case، نگاشت نتیجه به HTTP. بدون منطق کسب‌وکار.</summary>
[ApiController]
[Route("api/customers")]
[Produces("application/json")]
public sealed class CustomersController(CustomerService customers) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Register(
        RegisterCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await customers.RegisterAsync(
            request.FirstName,
            request.LastName,
            request.Email,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem(HttpContext);
        }

        var response = result.Value.ToResponse();
        return CreatedAtRoute(RouteNames.GetCustomerById, new { id = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> List(CancellationToken cancellationToken)
    {
        var result = await customers.ListAsync(cancellationToken);
        return Ok(result.Select(customer => customer.ToResponse()).ToList());
    }

    [HttpGet("{id:guid}", Name = RouteNames.GetCustomerById)]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await customers.GetAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return result.ToProblem(HttpContext);
        }

        return Ok(result.Value.ToResponse());
    }

    [HttpPost("{id:guid}/suspend")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Suspend(
        Guid id,
        SuspendCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await customers.SuspendAsync(id, request.Reason, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }

    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await customers.ActivateAsync(id, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }

    [HttpPost("{id:guid}/close")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Close(Guid id, CancellationToken cancellationToken)
    {
        var result = await customers.CloseAsync(id, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }
}
