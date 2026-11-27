using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Transfers;

public static class TransferErrors
{
    public static readonly Error SourceAccountRequired = Error.Validation(
        "Transfer.SourceAccountRequired",
        "Source account is required.");

    public static readonly Error DestinationAccountRequired = Error.Validation(
        "Transfer.DestinationAccountRequired",
        "Destination account is required.");

    public static readonly Error SameAccount = Error.Validation(
        "Transfer.SameAccount",
        "Source and destination accounts must be different.");

    public static readonly Error AmountMustBePositive = Error.Validation(
        "Transfer.AmountMustBePositive",
        "Transfer amount must be greater than zero.");

    public static readonly Error IdempotencyKeyRequired = Error.Validation(
        "Transfer.IdempotencyKeyRequired",
        "Idempotency key is required.");

    public static readonly Error NotPending = Error.Conflict(
        "Transfer.NotPending",
        "Only a pending transfer can be completed or failed.");

    public static readonly Error NotCompleted = Error.Conflict(
        "Transfer.NotCompleted",
        "Only a completed transfer can be reversed.");

    public static readonly Error AlreadyHasLedgerEntries = Error.Conflict(
        "Transfer.AlreadyHasLedgerEntries",
        "This transfer already produced ledger entries.");

    public static readonly Error ReasonRequired = Error.Validation(
        "Transfer.ReasonRequired",
        "A reason is required to fail a transfer.");

    public static Error ReasonTooLong(int maxLength) => Error.Validation(
        "Transfer.ReasonTooLong",
        $"Reason cannot be longer than {maxLength} characters.");

    public static readonly Error ReversalTransferIdRequired = Error.Validation(
        "Transfer.ReversalTransferIdRequired",
        "Compensating transfer id is required.");

    public static Error IdempotencyKeyTooLong(int maxLength) => Error.Validation(
        "Transfer.IdempotencyKeyTooLong",
        $"Idempotency key cannot be longer than {maxLength} characters.");

    public static Error BalanceCurrencyMismatch(Currency expected, Currency actual) => Error.Validation(
        "Transfer.BalanceCurrencyMismatch",
        $"Balance currency '{actual}' does not match transfer currency '{expected}'.");
}
