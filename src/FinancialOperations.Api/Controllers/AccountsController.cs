using FinancialOperations.Api.Infrastructure;
using FinancialOperations.Api.Mappings;
using FinancialOperations.Application.Accounts;
using FinancialOperations.Contracts.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

[ApiController]
[Route("api/accounts")]
[Produces("application/json")]
public sealed class AccountsController(AccountService accounts) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Open(
        OpenAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await accounts.OpenAsync(
            request.CustomerId,
            request.AccountNumber,
            request.Currency,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem(HttpContext);
        }

        var response = result.Value.ToResponse();
        return CreatedAtRoute(RouteNames.GetAccountById, new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}", Name = RouteNames.GetAccountById)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await accounts.GetAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return result.ToProblem(HttpContext);
        }

        return Ok(result.Value.ToResponse());
    }

    [HttpGet("/api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType(typeof(IReadOnlyList<AccountResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> ListByCustomer(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var result = await accounts.ListByCustomerAsync(customerId, cancellationToken);
        return Ok(result.Select(account => account.ToResponse()).ToList());
    }

    [HttpPost("{id:guid}/deposit")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Deposit(
        Guid id,
        DepositRequest request,
        CancellationToken cancellationToken)
    {
        var result = await accounts.DepositAsync(id, request.Amount, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }

    [HttpPost("{id:guid}/freeze")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Freeze(
        Guid id,
        FreezeAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await accounts.FreezeAsync(id, request.Reason, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }

    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await accounts.ActivateAsync(id, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }

    [HttpPost("{id:guid}/close")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Close(Guid id, CancellationToken cancellationToken)
    {
        var result = await accounts.CloseAsync(id, cancellationToken);
        return result.IsFailure ? result.ToProblem(HttpContext) : Ok(result.Value.ToResponse());
    }
}
