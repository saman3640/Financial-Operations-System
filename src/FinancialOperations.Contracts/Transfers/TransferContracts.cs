using System.ComponentModel.DataAnnotations;

namespace FinancialOperations.Contracts.Transfers;

/// <summary>
/// بدنه‌ی درخواست انتقال. ارز از حساب مبدأ گرفته می‌شود (انتقال تک‌ارزی، فرض A1)؛
/// کلید idempotency در هدر <c>Idempotency-Key</c> فرستاده می‌شود.
/// </summary>
public sealed record CreateTransferRequest(
    [Required] Guid SourceAccountId,
    [Required] Guid DestinationAccountId,
    [Range(typeof(decimal), "0.0001", "999999999999999.9999")] decimal Amount,
    Guid? ReversalOfTransferId);

public sealed record LedgerEntryResponse(
    Guid Id,
    Guid AccountId,
    string Direction,
    decimal Amount,
    decimal BalanceAfter,
    DateTimeOffset OccurredAt);

public sealed record TransferResponse(
    Guid Id,
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string Status,
    string Reference,
    string IdempotencyKey,
    Guid? ReversalOfTransferId,
    Guid? ReversedByTransferId,
    DateTimeOffset RequestedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? FailedAt,
    string? FailureReason,
    IReadOnlyList<LedgerEntryResponse> LedgerEntries);
