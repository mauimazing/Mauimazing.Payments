namespace Mauimazing.Payments;

internal sealed class PaymentFlow
{
	private readonly Lock _gate = new();

	private readonly TaskCompletionSource<bool> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly Func<PaymentToken, CancellationToken, Task<bool>> _processPayment;

	private readonly CancellationToken _cancellationToken;

	private readonly CancellationTokenRegistration _cancellation;

	private bool _isProcessing;

	private bool _isClosed;

	private bool? _lastAttempt;

	public PaymentFlow(Func<PaymentToken, CancellationToken, Task<bool>> processPayment, CancellationToken cancellationToken)
	{
		_processPayment = processPayment;
		_cancellationToken = cancellationToken;
		_cancellation = cancellationToken.Register(Cancel);
	}

	public Task<bool> Completion => _completion.Task;

	public async Task<bool> ConfirmAsync(PaymentToken token)
	{
		lock (_gate)
		{
			if (_lastAttempt == true)
			{
				return true;
			}

			if (_isProcessing || _completion.Task.IsCompleted)
			{
				return false;
			}

			_isProcessing = true;
		}

		bool succeeded;

		try
		{
			var charge = _processPayment(token, _cancellationToken)
				?? throw new InvalidOperationException("The callback that processes the payment returned no task.");

			succeeded = await charge.ConfigureAwait(false);
		}
		catch (Exception exception)
		{
			lock (_gate)
			{
				_isProcessing = false;
				_completion.TrySetException(exception);
			}

			_cancellation.Unregister();

			return false;
		}

		lock (_gate)
		{
			_isProcessing = false;
			_lastAttempt = succeeded;

			if (!succeeded && _cancellationToken.IsCancellationRequested)
			{
				_completion.TrySetCanceled(_cancellationToken);
			}
			else if (_isClosed)
			{
				_completion.TrySetResult(succeeded);
			}
		}

		if (_completion.Task.IsCompleted)
		{
			_cancellation.Unregister();
		}

		return succeeded;
	}

	public void Close()
	{
		lock (_gate)
		{
			_isClosed = true;

			if (_isProcessing)
			{
				return;
			}

			if (_lastAttempt is { } succeeded)
			{
				_completion.TrySetResult(succeeded);
			}
			else
			{
				_completion.TrySetCanceled();
			}
		}

		_cancellation.Unregister();
	}

	public void Fail(Exception exception)
	{
		lock (_gate)
		{
			_completion.TrySetException(exception);
		}

		_cancellation.Unregister();
	}

	private void Cancel()
	{
		lock (_gate)
		{
			if (!_isProcessing && _lastAttempt != true)
			{
				_completion.TrySetCanceled(_cancellationToken);
			}
		}
	}
}
