using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Customers;

public static class CustomerErrors
{
    public static readonly Error EmptyCustomerId = Error.Validation(
        "Customer.EmptyId",
        "Customer id is required.");

    public static readonly Error AlreadySuspended = Error.Conflict(
        "Customer.AlreadySuspended",
        "Customer is already suspended.");

    public static readonly Error NotSuspended = Error.Conflict(
        "Customer.NotSuspended",
        "Customer is not suspended.");

    public static readonly Error AlreadyClosed = Error.Conflict(
        "Customer.AlreadyClosed",
        "Customer is already closed.");

    public static readonly Error Closed = Error.Conflict(
        "Customer.Closed",
        "A closed customer cannot be changed.");

    public static readonly Error ReasonRequired = Error.Validation(
        "Customer.ReasonRequired",
        "A reason is required for this operation.");

    public static Error ReasonTooLong(int maxLength) => Error.Validation(
        "Customer.ReasonTooLong",
        $"Reason cannot be longer than {maxLength} characters.");
}
