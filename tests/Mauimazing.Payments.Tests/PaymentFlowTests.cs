namespace Mauimazing.Payments.Tests;

public sealed class PaymentFlowTests
{
	private static readonly PaymentToken _token = new(PaymentProvider.GooglePay, "examplePaymentMethodToken");

	[Fact]
	public async Task ConfirmAsync_CallbackReturnsTrue_ReportsSuccessAndCompletesWithTrueOnceTheSheetCloses()
	{
		var flow = new PaymentFlow((_, _) => Task.FromResult(true), CancellationToken.None);

		Assert.True(await flow.ConfirmAsync(_token));
		Assert.False(flow.Completion.IsCompleted);

		flow.Close();

		Assert.True(await flow.Completion);
	}

	[Fact]
	public async Task ConfirmAsync_CallbackReturnsFalse_ReportsFailureAndCompletesWithFalseOnceTheSheetCloses()
	{
		var flow = new PaymentFlow((_, _) => Task.FromResult(false), CancellationToken.None);

		Assert.False(await flow.ConfirmAsync(_token));
		Assert.False(flow.Completion.IsCompleted);

		flow.Close();

		Assert.False(await flow.Completion);
	}

	[Fact]
	public async Task ConfirmAsync_Token_PassesItAndTheCancellationTokenToTheCallback()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		PaymentToken? receivedToken = null;
		CancellationToken receivedCancellationToken = default;
		var flow = new PaymentFlow(
			(token, cancellationToken) =>
			{
				receivedToken = token;
				receivedCancellationToken = cancellationToken;

				return Task.FromResult(true);
			},
			cancellationTokenSource.Token);

		await flow.ConfirmAsync(_token);

		Assert.Same(_token, receivedToken);
		Assert.Equal(cancellationTokenSource.Token, receivedCancellationToken);
	}

	[Fact]
	public async Task ConfirmAsync_CallbackThrows_ReportsFailureAndCompletesWithTheSameException()
	{
		var thrown = new TimeoutException("The server didn't answer.");
		var flow = new PaymentFlow((_, _) => Task.FromException<bool>(thrown), CancellationToken.None);

		Assert.False(await flow.ConfirmAsync(_token));

		Assert.Same(thrown, await Assert.ThrowsAsync<TimeoutException>(() => flow.Completion));
	}

	[Fact]
	public async Task ConfirmAsync_CallbackThrowsBeforeItReturnsATask_CompletesWithTheSameException()
	{
		var thrown = new InvalidOperationException("No basket.");
		var flow = new PaymentFlow((_, _) => throw thrown, CancellationToken.None);

		Assert.False(await flow.ConfirmAsync(_token));

		Assert.Same(thrown, await Assert.ThrowsAsync<InvalidOperationException>(() => flow.Completion));
	}

	[Fact]
	public async Task ConfirmAsync_CallbackThrowsACancellationOfItsOwn_CompletesWithTheSameException()
	{
		var thrown = new TaskCanceledException("The request to the server timed out.");
		var flow = new PaymentFlow((_, _) => Task.FromException<bool>(thrown), CancellationToken.None);

		Assert.False(await flow.ConfirmAsync(_token));

		Assert.Same(thrown, await Assert.ThrowsAsync<TaskCanceledException>(() => flow.Completion));
	}

	[Fact]
	public async Task ConfirmAsync_CallbackReturnsNoTask_CompletesWithInvalidOperationException()
	{
		var flow = new PaymentFlow((_, _) => null!, CancellationToken.None);

		Assert.False(await flow.ConfirmAsync(_token));

		await Assert.ThrowsAsync<InvalidOperationException>(() => flow.Completion);
	}

	[Fact]
	public async Task ConfirmAsync_SecondAttemptAfterAFailedOne_RunsTheCallbackAgainAndCompletesWithItsResult()
	{
		var attempts = 0;
		var flow = new PaymentFlow((_, _) => Task.FromResult(++attempts == 2), CancellationToken.None);

		Assert.False(await flow.ConfirmAsync(_token));
		Assert.True(await flow.ConfirmAsync(_token));
		flow.Close();

		Assert.True(await flow.Completion);
		Assert.Equal(2, attempts);
	}

	[Fact]
	public async Task ConfirmAsync_AfterASuccessfulAttempt_DoesNotRunTheCallbackAgain()
	{
		var attempts = 0;
		var flow = new PaymentFlow(
			(_, _) =>
			{
				attempts++;

				return Task.FromResult(true);
			},
			CancellationToken.None);

		await flow.ConfirmAsync(_token);
		await flow.ConfirmAsync(_token);
		flow.Close();

		Assert.True(await flow.Completion);
		Assert.Equal(1, attempts);
	}

	[Fact]
	public async Task ConfirmAsync_AfterTheCallbackThrew_ReportsFailureWithoutRunningTheCallbackAgain()
	{
		var attempts = 0;
		var flow = new PaymentFlow((_, _) => ++attempts == 1 ? throw new TimeoutException() : Task.FromResult(true), CancellationToken.None);

		await flow.ConfirmAsync(_token);

		Assert.False(await flow.ConfirmAsync(_token));
		Assert.Equal(1, attempts);
		await Assert.ThrowsAsync<TimeoutException>(() => flow.Completion);
	}

	[Fact]
	public async Task Close_BeforeTheUserConfirmed_CompletesAsCanceled()
	{
		var flow = new PaymentFlow((_, _) => Task.FromResult(true), CancellationToken.None);

		flow.Close();

		Assert.True(flow.Completion.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => flow.Completion);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Close_WhileTheCallbackRuns_CompletesWithTheResultOfTheCallback(bool charged)
	{
		var charge = new TaskCompletionSource<bool>();
		var flow = new PaymentFlow((_, _) => charge.Task, CancellationToken.None);
		var attempt = flow.ConfirmAsync(_token);

		flow.Close();

		Assert.False(flow.Completion.IsCompleted);

		charge.SetResult(charged);

		Assert.Equal(charged, await attempt);
		Assert.Equal(charged, await flow.Completion);
	}

	[Fact]
	public async Task Close_ASecondTime_ChangesNothing()
	{
		var flow = new PaymentFlow((_, _) => Task.FromResult(false), CancellationToken.None);
		await flow.ConfirmAsync(_token);

		flow.Close();
		flow.Close();

		Assert.False(await flow.Completion);
	}

	[Fact]
	public async Task Completion_TokenCanceledBeforeTheUserConfirmed_IsCanceledAtOnce()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var flow = new PaymentFlow((_, _) => Task.FromResult(true), cancellationTokenSource.Token);

		await cancellationTokenSource.CancelAsync();

		Assert.True(flow.Completion.IsCanceled);
		var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => flow.Completion);
		Assert.Equal(cancellationTokenSource.Token, exception.CancellationToken);
	}

	[Fact]
	public void Constructor_CanceledToken_CompletesAsCanceled()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();

		var flow = new PaymentFlow((_, _) => Task.FromResult(true), cancellationTokenSource.Token);

		Assert.True(flow.Completion.IsCanceled);
	}

	[Fact]
	public async Task ConfirmAsync_AfterTheTokenWasCanceled_ReportsFailureWithoutRunningTheCallback()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var attempts = 0;
		var flow = new PaymentFlow((_, _) => Task.FromResult(++attempts > 0), cancellationTokenSource.Token);
		await cancellationTokenSource.CancelAsync();

		Assert.False(await flow.ConfirmAsync(_token));
		Assert.Equal(0, attempts);
	}

	[Fact]
	public async Task Completion_TokenCanceledWhileTheCallbackRunsAndTheChargeWorks_IsTrue()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var charge = new TaskCompletionSource<bool>();
		var flow = new PaymentFlow((_, _) => charge.Task, cancellationTokenSource.Token);
		var attempt = flow.ConfirmAsync(_token);

		await cancellationTokenSource.CancelAsync();

		Assert.False(flow.Completion.IsCompleted);

		charge.SetResult(true);
		Assert.True(await attempt);
		flow.Close();

		Assert.True(await flow.Completion);
	}

	[Fact]
	public async Task Completion_TokenCanceledWhileTheCallbackRunsAndTheChargeFails_IsCanceled()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var charge = new TaskCompletionSource<bool>();
		var flow = new PaymentFlow((_, _) => charge.Task, cancellationTokenSource.Token);
		var attempt = flow.ConfirmAsync(_token);

		await cancellationTokenSource.CancelAsync();
		charge.SetResult(false);

		Assert.False(await attempt);
		Assert.True(flow.Completion.IsCanceled);
	}

	[Fact]
	public async Task Completion_TokenCanceledWhileTheCallbackRunsAndTheCallbackThrows_HasTheSameException()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var flow = new PaymentFlow(
			async (_, cancellationToken) =>
			{
				await Task.Delay(Timeout.Infinite, cancellationToken);

				return true;
			},
			cancellationTokenSource.Token);
		var attempt = flow.ConfirmAsync(_token);

		await cancellationTokenSource.CancelAsync();

		Assert.False(await attempt);
		var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => flow.Completion);
		Assert.Equal(cancellationTokenSource.Token, exception.CancellationToken);
	}

	[Fact]
	public async Task Completion_TokenCanceledAfterAFailedAttempt_IsCanceled()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var flow = new PaymentFlow((_, _) => Task.FromResult(false), cancellationTokenSource.Token);
		await flow.ConfirmAsync(_token);

		await cancellationTokenSource.CancelAsync();

		Assert.True(flow.Completion.IsCanceled);
	}

	[Fact]
	public async Task Completion_TokenCanceledAfterASuccessfulAttempt_IsStillTrue()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var flow = new PaymentFlow((_, _) => Task.FromResult(true), cancellationTokenSource.Token);
		await flow.ConfirmAsync(_token);

		await cancellationTokenSource.CancelAsync();

		Assert.False(flow.Completion.IsCompleted);

		flow.Close();

		Assert.True(await flow.Completion);
	}

	[Fact]
	public async Task Fail_ErrorOfTheProvider_CompletesWithIt()
	{
		var error = new PaymentSheetException(PaymentSheetError.InvalidConfiguration, "message");
		var flow = new PaymentFlow((_, _) => Task.FromResult(true), CancellationToken.None);

		flow.Fail(error);

		Assert.Same(error, await Assert.ThrowsAsync<PaymentSheetException>(() => flow.Completion));
	}

	[Fact]
	public async Task Fail_AfterTheCallCompleted_ChangesNothing()
	{
		var flow = new PaymentFlow((_, _) => Task.FromResult(true), CancellationToken.None);
		await flow.ConfirmAsync(_token);
		flow.Close();

		flow.Fail(new PaymentSheetException("message"));

		Assert.True(await flow.Completion);
	}
}
