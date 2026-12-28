# Mauimazing.Payments

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.Payments)](https://www.nuget.org/packages/Com.Mauimazing.Payments)
[![CI](https://github.com/mauimazing/Mauimazing.Payments/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Payments/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.Payments/blob/main/LICENSE)

Apple Pay and Google Pay for .NET MAUI. `IPaymentSheet` shows the payment sheet, the system UI in which the user confirms a payment, and hands your app the payment token for your payment processor. The `PayButton` view draws Google's own pay button on your page.
Learn more at [mauimazing.com/docs/plugins/payments](https://mauimazing.com/docs/plugins/payments).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.Payments/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Google Pay on Android.** `RequestPaymentAsync` shows the payment sheet of Google Pay for a total in your currency, and returns the payment token for your payment processor.
- **Apple Pay on iOS.** The same call shows the payment sheet of Apple Pay, which stays open while your callback charges the card and then shows the outcome.
- **The pay button of Google Pay.** The `PayButton` view draws Google's own button on a XAML page, with the wording, the appearance and the corner radius you choose.
- **The outcome through a callback.** Your callback receives the payment token, charges the card through your server and returns whether the charge worked.
- **A merchant you describe once.** A `PaymentMerchant` holds the name, the country, the payment networks and the settings for Apple Pay and Google Pay, and every call takes it.
- **Card check.** `CanMakePaymentsAsync` tells you whether the user already has a card in one of your payment networks.
- **A test environment without an account.** Google's test environment needs no registration, so the payment sheet works on the first day.
- **No code in your activity.** The package brings its own activity and manifest entries, so the Android project of your app needs no changes.
- **One API for every platform.** Shared code uses `IPaymentSheet` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether the device can show a payment sheet.
- **Dependency injection or static access.** Register with `UseMauimazingPayments()` and inject `IPaymentSheet`, or use `PaymentSheet.Default`.
- **No payment processor dependency.** The package depends only on .NET MAUI and, on Android, on Microsoft's binding for the Google Pay API of Google Play services. It is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

The pay button and the payment sheet work on Android with Google Play services. The payment sheet works on iOS with Apple Pay, where `PayButton` is an empty view. On Mac Catalyst and Windows the package builds, `PayButton` is an empty view, and `IPaymentSheet.IsSupported` is `false`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.Payments/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows the pay button and the payment sheet of Google Pay in Google's test environment, the payment sheet of Apple Pay in the iOS Simulator, and what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.Payments/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/payments/installation), the package and the registration
- [Describe the merchant](https://mauimazing.com/docs/plugins/payments/describe-the-merchant), the payment networks, the settings for Apple Pay and Google Pay and what each platform needs
- [Show the pay button](https://mauimazing.com/docs/plugins/payments/show-the-pay-button), the `PayButton` view, its wording and its appearance
- [Request a payment](https://mauimazing.com/docs/plugins/payments/request-a-payment), the callback, the payment token and the result

## Installation

```shell
dotnet add package Com.Mauimazing.Payments
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Payments;

builder
    .UseMauiApp<App>()
    .UseMauimazingPayments();
```

The Android manifest and the main activity of your app need no changes. An iOS app lists its merchant identifier in the Apple Pay entitlement, as [Describe the merchant](https://mauimazing.com/docs/plugins/payments/describe-the-merchant#apple-pay-setup) shows. A page with a `PayButton` needs the call too, because it registers the handler of the view.

## Usage

### Describe the merchant

Build one `PaymentMerchant` for your app. Apple Pay takes the merchant identifier that Apple issued to you. Google's test environment and the payment processor `example` need no account:

```csharp
public static class Shop
{
    public static PaymentMerchant Merchant { get; } = new("Example Shop", "DE", [PaymentNetwork.Visa, PaymentNetwork.Mastercard])
    {
        ApplePay = new ApplePaySettings("merchant.com.example.shop"),
        GooglePay = new GooglePaySettings(GooglePayEnvironment.Test, "example")
        {
            GatewayMerchantId = "exampleGatewayMerchantId",
        },
    };
}
```

### Show the pay button

Place a `PayButton` on a XAML page. It draws Google's own pay button and runs your command on a tap. It doesn't start the payment and doesn't hide itself, so bind `IsVisible` to `IsSupported`:

```xml
<payments:PayButton xmlns:payments="clr-namespace:Mauimazing.Payments;assembly=Mauimazing.Payments"
                    Merchant="{x:Static local:Shop.Merchant}"
                    Label="Buy"
                    Command="{Binding PayCommand}"
                    IsVisible="{Binding OfferPaymentSheet}" />
```

`PayCommand` stands for a command of your view model that calls `PayAsync` of the next section. `Label`, `Appearance` and `CornerRadius` set the wording, the dark or light look and the corners of the button. On iOS the view is empty, so a button of your own starts the payment there.

### Request a payment

Inject `IPaymentSheet` and pass a callback that charges the card. It returns `true` when the charge worked, and `RequestPaymentAsync` returns the same value:

```csharp
public class CheckoutViewModel(IPaymentSheet paymentSheet, IMyServer server)
{
    public bool OfferPaymentSheet => paymentSheet.IsSupported;

    public async Task<bool> PayAsync()
    {
        var request = new PaymentRequest(Shop.Merchant, "EUR", 24.99m)
        {
            Items = [new PaymentItem("T-shirt", 19.99m), new PaymentItem("Shipping", 5.00m)],
        };

        try
        {
            return await paymentSheet.RequestPaymentAsync(
                request,
                (token, cancellationToken) => server.ChargeAsync(token.Data, cancellationToken));
        }
        catch (OperationCanceledException)
        {
            // The user closed the payment sheet without confirming.
            return false;
        }
    }
}
```

`IMyServer` stands for your own server client, which hands the payment token to your payment processor.

### Check for a card

`CanMakePaymentsAsync` tells you whether the user already has a card in one of the merchant's payment networks, so you can make the payment sheet the first choice:

```csharp
bool hasCard = await paymentSheet.CanMakePaymentsAsync(Shop.Merchant);
```

### Use it without dependency injection

`PaymentSheet.Default` is the same instance that dependency injection resolves:

```csharp
bool isSupported = PaymentSheet.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/payments](https://mauimazing.com/docs/plugins/payments) for every member and type, the errors, the pay button, the setup of Apple Pay, the Google Pay settings and the way from the test environment to production.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.Payments.slnx
dotnet test --project tests/Mauimazing.Payments.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.Payments/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.Payments/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.Payments/blob/main/LICENSE).
