namespace Mauimazing.Payments.Tests;

public sealed class PaymentFlowSlotTests
{
	[Fact]
	public void Open_WhileAnotherPaymentSheetIsOpen_ThrowsInvalidOperationException()
	{
		var slot = new PaymentFlowSlot();
		slot.Open((_, _) => Task.FromResult(true), CancellationToken.None);

		Assert.Throws<InvalidOperationException>(() => slot.Open((_, _) => Task.FromResult(true), CancellationToken.None));
	}

	[Fact]
	public void Open_AfterTheFirstPaymentSheetClosed_OpensANewFlow()
	{
		var slot = new PaymentFlowSlot();
		var first = slot.Open((_, _) => Task.FromResult(true), CancellationToken.None);
		first.Close();

		var second = slot.Open((_, _) => Task.FromResult(true), CancellationToken.None);

		Assert.NotSame(first, second);
		Assert.False(second.Completion.IsCompleted);
	}

	[Fact]
	public void Open_AfterARejectedRequest_KeepsTheFirstFlowOpen()
	{
		var slot = new PaymentFlowSlot();
		var first = slot.Open((_, _) => Task.FromResult(true), CancellationToken.None);

		Assert.Throws<InvalidOperationException>(() => slot.Open((_, _) => Task.FromResult(true), CancellationToken.None));

		Assert.False(first.Completion.IsCompleted);
	}
}
