namespace Mauimazing.Payments;

/// <summary>
/// Represents the payment sheet of Apple Pay and Google Pay, the system UI in which the user confirms a payment.
/// </summary>
/// <remarks>
/// Use <see cref="PaymentSheet.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingPayments(MauiAppBuilder)"/> and inject
/// <see cref="IPaymentSheet"/>.
/// </remarks>
public interface IPaymentSheet
{
	/// <summary>
	/// Gets a value indicating whether the device can show a payment sheet.
	/// </summary>
	/// <remarks>
	/// <para>
	/// On Android, <see langword="true"/> when Google Play services, which show the payment sheet of Google Pay, are
	/// installed, turned on and up to date. On iOS, <see langword="true"/> when the device supports Apple Pay and
	/// its restrictions allow payments. Always <see langword="false"/> on Mac Catalyst and Windows.
	/// </para>
	/// <para>
	/// The value says nothing about the account or the cards of the user.
	/// <see cref="CanMakePaymentsAsync(PaymentMerchant, CancellationToken)"/> tells you whether the user has a card.
	/// </para>
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Asks the provider whether the user already has a card in one of the payment networks of the merchant.
	/// </summary>
	/// <param name="merchant">The merchant whose payment networks and provider settings the check uses.</param>
	/// <param name="cancellationToken">A token to cancel the check.</param>
	/// <returns>
	/// <see langword="true"/> when the user has such a card. <see langword="false"/> when the user has none, when the
	/// merchant has no settings for the provider of the current platform, when that provider knows none of the
	/// payment networks of the merchant, and when the provider couldn't answer.
	/// </returns>
	/// <remarks>
	/// <para>
	/// A user without a card can still pay, because the payment sheet lets them add one. Use the answer to make the
	/// payment sheet the first choice at your checkout, not to decide whether you offer it.
	/// </para>
	/// <para>
	/// On Android, Google Pay answers the question. On iOS, Apple Pay answers it, and Apple's guidelines ask an app
	/// that uses the answer to make Apple Pay its primary payment option. You can call this method from any thread.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="merchant"/> is <see langword="null"/>.</exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't show a payment sheet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="PaymentSheetException">The check failed for a reason that isn't an answer of the provider.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<bool> CanMakePaymentsAsync(PaymentMerchant merchant, CancellationToken cancellationToken = default);

	/// <summary>
	/// Shows the payment sheet for a payment, hands the payment token to <paramref name="processPayment"/> when the
	/// user confirms, and returns whether the payment succeeded.
	/// </summary>
	/// <param name="request">The merchant, the total, the currency and the line items of the payment.</param>
	/// <param name="processPayment">
	/// The callback that charges the card. It receives the payment token and <paramref name="cancellationToken"/>,
	/// and returns <see langword="true"/> when the charge worked and <see langword="false"/> when it was declined.
	/// </param>
	/// <param name="cancellationToken">A token to cancel the payment.</param>
	/// <returns>
	/// <see langword="true"/> when <paramref name="processPayment"/> returned <see langword="true"/>.
	/// <see langword="false"/> when the last attempt failed and the payment sheet has closed.
	/// </returns>
	/// <remarks>
	/// <para>
	/// The plugin shows the payment sheet and returns the payment token. It never talks to a payment processor. In
	/// <paramref name="processPayment"/>, send <see cref="PaymentToken.Data"/> to your server, which charges the card
	/// through the payment processor of the merchant.
	/// </para>
	/// <para>
	/// The callback runs on the main thread, once for each time the user confirms in the payment sheet, so it can
	/// run more than once in one call. If it throws, the payment has failed and the exception comes out of this
	/// method unchanged, whatever its type.
	/// </para>
	/// <para>
	/// On Android, the payment sheet of Google Pay closes when it hands over the payment token. The callback then
	/// runs once, after the sheet has closed. On a device without a Google Account, Google shows a message in place
	/// of the payment sheet, and the call ends as if the user had closed the sheet.
	/// </para>
	/// <para>
	/// On iOS, the payment sheet of Apple Pay stays open while the callback runs and then shows whether the payment
	/// succeeded. After a failed attempt the user can confirm again, which runs the callback again, or close the
	/// sheet, which makes this method return <see langword="false"/>. If the callback throws, the plugin reports a
	/// failed payment to the sheet and closes it.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one payment sheet can be open at a time. Canceling
	/// <paramref name="cancellationToken"/> closes the payment sheet and ends the call. While the callback runs, the
	/// call waits for it, and a callback that returns <see langword="true"/> still makes this method return
	/// <see langword="true"/>.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="request"/> or <paramref name="processPayment"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// The merchant of <paramref name="request"/> has no settings for the provider of the current platform, or that
	/// provider knows none of its payment networks. On iOS, a payment network that Apple Pay added in a later
	/// version of iOS than the device has counts as unknown. On Android, also when the total or a line item has more
	/// than two decimals, which Google Pay doesn't take.
	/// </exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't show a payment sheet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another payment sheet is still open or still closing, or, on Android, the app has no activity to show the
	/// payment sheet in.
	/// </exception>
	/// <exception cref="PaymentSheetException">
	/// The provider couldn't show its payment sheet or complete the payment in it.
	/// <see cref="PaymentSheetException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the payment sheet without confirming, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task<bool> RequestPaymentAsync(
		PaymentRequest request,
		Func<PaymentToken, CancellationToken, Task<bool>> processPayment,
		CancellationToken cancellationToken = default);
}
