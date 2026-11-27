using FinancialOperations.Domain.Common;
using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.UnitTests.Domain;

public sealed class TransferTests
{
    private static readonly Guid SourceId = Guid.NewGuid();
    private static readonly Guid DestinationId = Guid.NewGuid();

    private static Result<Transfer> CreateTransfer(
        decimal amount = 100m,
        Guid? sourceId = null,
        Guid? destinationId = null,
        string? idempotencyKey = "key-1") =>
        Transfer.Create(
            sourceId ?? SourceId,
            destinationId ?? DestinationId,
            TestData.Irr(amount),
            TestData.Reference(),
            idempotencyKey,
            TestData.Now);

    [Fact]
    public void Create_ValidRequest_CreatesPendingTransferWithoutLedgerEntries()
    {
        var transfer = CreateTransfer();

        Assert.True(transfer.IsSuccess);
        Assert.Equal(TransferStatus.Pending, transfer.Value.Status);
        Assert.Empty(transfer.Value.LedgerEntries);
        Assert.Equal(100m, transfer.Value.Amount.Amount);
        Assert.Equal(TestData.Now, transfer.Value.RequestedAt);
        Assert.Null(transfer.Value.CompletedAt);
    }

    [Fact]
    public void Create_WithSameSourceAndDestination_Fails()
    {
        var transfer = CreateTransfer(sourceId: SourceId, destinationId: SourceId);

        Assert.True(transfer.IsFailure);
        Assert.Equal("Transfer.SameAccount", transfer.Error!.Code);
    }

    [Fact]
    public void Create_WithZeroAmount_Fails()
    {
        var transfer = CreateTransfer(amount: 0m);

        Assert.True(transfer.IsFailure);
        Assert.Equal("Transfer.AmountMustBePositive", transfer.Error!.Code);
    }

    [Fact]
    public void Create_WithEmptySource_Fails()
    {
        var transfer = CreateTransfer(sourceId: Guid.Empty);

        Assert.True(transfer.IsFailure);
        Assert.Equal("Transfer.SourceAccountRequired", transfer.Error!.Code);
    }

    [Fact]
    public void Create_WithEmptyDestination_Fails()
    {
        var transfer = CreateTransfer(destinationId: Guid.Empty);

        Assert.True(transfer.IsFailure);
        Assert.Equal("Transfer.DestinationAccountRequired", transfer.Error!.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutIdempotencyKey_Fails(string? key)
    {
        var transfer = CreateTransfer(idempotencyKey: key);

        Assert.True(transfer.IsFailure);
        Assert.Equal("Transfer.IdempotencyKeyRequired", transfer.Error!.Code);
    }

    [Fact]
    public void Create_WithTooLongIdempotencyKey_Fails()
    {
        var transfer = CreateTransfer(idempotencyKey: new string('k', Transfer.MaxIdempotencyKeyLength + 1));

        Assert.True(transfer.IsFailure);
        Assert.Equal("Transfer.IdempotencyKeyTooLong", transfer.Error!.Code);
    }

    [Fact]
    public void Complete_RecordsBalancedDoubleEntryLedger()
    {
        var transfer = CreateTransfer(amount: 250m).Value;

        var result = transfer.Complete(TestData.Irr(750m), TestData.Irr(1250m), TestData.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(TransferStatus.Completed, transfer.Status);
        Assert.Equal(TestData.Now, transfer.CompletedAt);
        Assert.Equal(2, transfer.LedgerEntries.Count);

        var debit = Assert.Single(transfer.LedgerEntries, entry => entry.Direction == LedgerDirection.Debit);
        var credit = Assert.Single(transfer.LedgerEntries, entry => entry.Direction == LedgerDirection.Credit);

        Assert.Equal(SourceId, debit.AccountId);
        Assert.Equal(750m, debit.BalanceAfter.Amount);
        Assert.Equal(DestinationId, credit.AccountId);
        Assert.Equal(1250m, credit.BalanceAfter.Amount);

        // Invariant دفتر دوطرفه: مجموع بدهکار = مجموع بستانکار = مبلغ انتقال.
        Assert.Equal(debit.Amount.Amount, credit.Amount.Amount);
        Assert.Equal(transfer.Amount.Amount, debit.Amount.Amount);
        Assert.All(transfer.LedgerEntries, entry => Assert.Equal(transfer.Id, entry.TransferId));
    }

    [Fact]
    public void Complete_Twice_Fails()
    {
        var transfer = CreateTransfer().Value;
        transfer.Complete(TestData.Irr(0m), TestData.Irr(200m), TestData.Now);

        var result = transfer.Complete(TestData.Irr(0m), TestData.Irr(200m), TestData.Now);

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.NotPending", result.Error!.Code);
        Assert.Equal(2, transfer.LedgerEntries.Count);
    }

    [Fact]
    public void Complete_WithMismatchedBalanceCurrency_Fails()
    {
        var transfer = CreateTransfer().Value;

        var result = transfer.Complete(TestData.Irr(0m), TestData.Usd(100m), TestData.Now);

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.BalanceCurrencyMismatch", result.Error!.Code);
        Assert.Empty(transfer.LedgerEntries);
        Assert.Equal(TransferStatus.Pending, transfer.Status);
    }

    [Fact]
    public void Fail_FromPending_SetsFailureDetails()
    {
        var transfer = CreateTransfer().Value;

        var result = transfer.Fail("  source account frozen  ", TestData.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(TransferStatus.Failed, transfer.Status);
        Assert.Equal("source account frozen", transfer.FailureReason);
        Assert.Equal(TestData.Now, transfer.FailedAt);
        Assert.Empty(transfer.LedgerEntries);
    }

    [Fact]
    public void Fail_WithoutReason_Fails()
    {
        var result = CreateTransfer().Value.Fail("   ", TestData.Now);

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.ReasonRequired", result.Error!.Code);
    }

    [Fact]
    public void Fail_WithTooLongReason_FailsWithTypedError()
    {
        var transfer = CreateTransfer().Value;

        var result = transfer.Fail(new string('r', Transfer.MaxReasonLength + 1), TestData.Now);

        Assert.True(result.IsFailure);
        // خطای inline قبلی از TransferErrors عبور می‌کرد و کد قابل ردیابی نداشت.
        Assert.Equal("Transfer.ReasonTooLong", result.Error!.Code);
        Assert.Equal(TransferStatus.Pending, transfer.Status);
    }

    [Fact]
    public void Fail_CompletedTransfer_Fails()
    {
        var transfer = CreateTransfer().Value;
        transfer.Complete(TestData.Irr(0m), TestData.Irr(100m), TestData.Now);

        var result = transfer.Fail("too late", TestData.Now);

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.NotPending", result.Error!.Code);
        Assert.Equal(TransferStatus.Completed, transfer.Status);
    }

    [Fact]
    public void MarkReversed_OnCompletedTransfer_SetsReversedStatus()
    {
        var transfer = CreateTransfer().Value;
        transfer.Complete(TestData.Irr(0m), TestData.Irr(100m), TestData.Now);
        var compensatingId = Guid.NewGuid();

        var result = transfer.MarkReversed(compensatingId);

        Assert.True(result.IsSuccess);
        Assert.Equal(TransferStatus.Reversed, transfer.Status);
        // پارامتر دیگر بی‌استفاده نیست: ارتباط برگشت در خود Aggregate ثبت می‌شود.
        Assert.Equal(compensatingId, transfer.ReversedByTransferId);
    }

    [Fact]
    public void MarkReversed_WithOwnId_Fails()
    {
        var transfer = CreateTransfer().Value;
        transfer.Complete(TestData.Irr(0m), TestData.Irr(100m), TestData.Now);

        var result = transfer.MarkReversed(transfer.Id);

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.ReversalTransferIdRequired", result.Error!.Code);
        Assert.Equal(TransferStatus.Completed, transfer.Status);
        Assert.Null(transfer.ReversedByTransferId);
    }

    [Fact]
    public void MarkReversed_OnPendingTransfer_Fails()
    {
        var result = CreateTransfer().Value.MarkReversed(Guid.NewGuid());

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.NotCompleted", result.Error!.Code);
    }

    [Fact]
    public void MarkReversed_WithEmptyId_Fails()
    {
        var transfer = CreateTransfer().Value;
        transfer.Complete(TestData.Irr(0m), TestData.Irr(100m), TestData.Now);

        var result = transfer.MarkReversed(Guid.Empty);

        Assert.True(result.IsFailure);
        Assert.Equal("Transfer.ReversalTransferIdRequired", result.Error!.Code);
    }

    [Fact]
    public void CreateReversal_KeepsLinkToOriginalTransfer()
    {
        var originalId = Guid.NewGuid();

        var reversal = Transfer.Create(
            SourceId,
            DestinationId,
            TestData.Irr(100m),
            TestData.Reference("TRF-2026-000124"),
            "key-reversal",
            TestData.Now,
            originalId);

        Assert.True(reversal.IsSuccess);
        Assert.Equal(originalId, reversal.Value.ReversalOfTransferId);
    }
}
