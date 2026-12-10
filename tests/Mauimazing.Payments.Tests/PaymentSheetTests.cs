namespace Mauimazing.Payments.Tests;

public sealed class PaymentSheetTests : IDisposable
{
	private static readonly PaymentMerchant _merchant = new("Example Shop", "DE", [PaymentNetwork.Visa])
	{
		GooglePay = new GooglePaySettings(GooglePayEnvironment.Test, "example"),
	};

	private static readonly PaymentRequest _request = new(_merchant, "EUR", 24.99m);

	public void Dispose() => PaymentSheet.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = PaymentSheet.Default;
		var second = PaymentSheet.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(PaymentSheet.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakePaymentSheet();

		PaymentSheet.SetDefault(fake);

		Assert.Same(fake, PaymentSheet.Default);
	}

	[Fact]
	public void UseMauimazingPayments_RegistersDefaultAsSingleton()
	{
		var fake = new FakePaymentSheet();
		PaymentSheet.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingPayments();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IPaymentSheet>());
	}

	[Fact]
	public void CanMakePaymentsAsync_NullMerchant_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("merchant", () => { _ = PaymentSheet.Default.CanMakePaymentsAsync(null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void CanMakePaymentsAsync_NullMerchantAndCanceledToken_ThrowsArgumentNullException()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();

		Assert.Throws<ArgumentNullException>("merchant", () => { _ = PaymentSheet.Default.CanMakePaymentsAsync(null!, cancellationTokenSource.Token); });
	}

	[Fact]
	public async Task CanMakePaymentsAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = PaymentSheet.Default.CanMakePaymentsAsync(_merchant, cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task CanMakePaymentsAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			PaymentSheet.Default.CanMakePaymentsAsync(_merchant, TestContext.Current.CancellationToken));

	[Fact]
	public void RequestPaymentAsync_NullRequest_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("request", () => { _ = PaymentSheet.Default.RequestPaymentAsync(null!, Charge, TestContext.Current.CancellationToken); });

	[Fact]
	public void RequestPaymentAsync_NullCallback_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("processPayment", () => { _ = PaymentSheet.Default.RequestPaymentAsync(_request, null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void RequestPaymentAsync_NullRequestAndCanceledToken_ThrowsArgumentNullException()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();

		Assert.Throws<ArgumentNullException>("request", () => { _ = PaymentSheet.Default.RequestPaymentAsync(null!, Charge, cancellationTokenSource.Token); });
	}

	[Fact]
	public async Task RequestPaymentAsync_CanceledToken_ReturnsCanceledTaskWithoutRunningTheCallback()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();
		var hasRun = false;

		var task = PaymentSheet.Default.RequestPaymentAsync(
			_request,
			(_, _) =>
			{
				hasRun = true;

				return Task.FromResult(true);
			},
			cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
		Assert.False(hasRun);
	}

	[Fact]
	public async Task RequestPaymentAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			PaymentSheet.Default.RequestPaymentAsync(_request, Charge, TestContext.Current.CancellationToken));

	[Fact]
	public async Task RequestPaymentAsync_MerchantWithoutProviderSettingsOnPlatformNeutralTarget_ThrowsFeatureNotSupported()
	{
		var request = new PaymentRequest(new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Girocard]), "EUR", 1.234m);

		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			PaymentSheet.Default.RequestPaymentAsync(request, Charge, TestContext.Current.CancellationToken));
	}

	private static Task<bool> Charge(PaymentToken token, CancellationToken cancellationToken) => Task.FromResult(true);

	private sealed class FakePaymentSheet : IPaymentSheet
	{
		public bool IsSupported => true;

		public Task<bool> CanMakePaymentsAsync(PaymentMerchant merchant, CancellationToken cancellationToken = default) =>
			Task.FromResult(true);

		public Task<bool> RequestPaymentAsync(
			PaymentRequest request,
			Func<PaymentToken, CancellationToken, Task<bool>> processPayment,
			CancellationToken cancellationToken = default) =>
			Task.FromResult(true);
	}
}
