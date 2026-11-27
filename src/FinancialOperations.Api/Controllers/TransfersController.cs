using FinancialOperations.Api.Infrastructure;
using FinancialOperations.Api.Mappings;
using FinancialOperations.Application.Transfers;
using FinancialOperations.Contracts.Transfers;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

[ApiController]
[Route("api/transfers")]
[Produces("application/json")]
public sealed class TransfersController(TransferService transfers) : ControllerBase
{
    /// <summary>
    /// انتقال وجه. تکرار درخواست با همان <c>Idempotency-Key</c> پول را دوباره جابه‌جا نمی‌کند و
    /// همان انتقال قبلی را برمی‌گرداند.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransferResponse>> Create(
        CreateTransferRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await transfers.CreateAsync(
            request.SourceAccountId,
            request.DestinationAccountId,
            request.Amount,
            idempotencyKey,
            request.ReversalOfTransferId,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem(HttpContext);
        }

        var response = result.Value.ToResponse();
        return CreatedAtRoute(RouteNames.GetTransferById, new { id = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TransferResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransferResponse>>> List(CancellationToken cancellationToken)
    {
        var result = await transfers.ListAsync(cancellationToken);
        return Ok(result.Select(transfer => transfer.ToResponse()).ToList());
    }

    [HttpGet("{id:guid}", Name = RouteNames.GetTransferById)]
    [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await transfers.GetAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return result.ToProblem(HttpContext);
        }

        return Ok(result.Value.ToResponse());
    }
}
