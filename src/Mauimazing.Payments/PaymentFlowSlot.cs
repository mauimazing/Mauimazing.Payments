namespace Mauimazing.Payments;

internal sealed class PaymentFlowSlot
{
	private readonly Lock _gate = new();

	private PaymentFlow? _flow;

	public PaymentFlow Open(Func<PaymentToken, CancellationToken, Task<bool>> processPayment, CancellationToken cancellationToken)
	{
		lock (_gate)
		{
			if (_flow is { Completion.IsCompleted: false })
			{
				throw new InvalidOperationException("Another payment sheet is still open.");
			}

			return _flow = new PaymentFlow(processPayment, cancellationToken);
		}
	}
}
