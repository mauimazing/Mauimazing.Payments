# Mauimazing.Payments

[![NuGet](https://img.shields.io/nuget/v/Mauimazing.Payments)](https://www.nuget.org/packages/Mauimazing.Payments)
[![CI](https://github.com/mauimazing/Mauimazing.Payments/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Payments/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.Payments/blob/main/LICENSE)

Apple Pay and Google Pay for .NET MAUI. `IPaymentSheet` is one API for the payment sheet, the system UI in which the user confirms a payment.
Learn more at [mauimazing.com/docs/plugins/payments](https://mauimazing.com/docs/plugins/payments).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.Payments/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **One API for every platform.** Shared code uses `IPaymentSheet` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether the device can show a payment sheet.
- **Dependency injection or static access.** Register with `UseMauimazingPayments()` and inject `IPaymentSheet`, or use `PaymentSheet.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

The package builds on all four platforms, and `IPaymentSheet.IsSupported` is `false` on each of them.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.Payments/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.Payments/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/payments/installation), the package and the registration

## Installation

```shell
dotnet add package Mauimazing.Payments
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Payments;

builder
    .UseMauiApp<App>()
    .UseMauimazingPayments();
```

## Usage

### Check for support

Inject `IPaymentSheet` and read `IsSupported` before you offer Apple Pay or Google Pay:

```csharp
public class CheckoutViewModel(IPaymentSheet paymentSheet)
{
    public bool OfferPaymentSheet => paymentSheet.IsSupported;
}
```

### Use it without dependency injection

`PaymentSheet.Default` is the same instance that dependency injection resolves:

```csharp
var isSupported = PaymentSheet.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/payments](https://mauimazing.com/docs/plugins/payments) for the members and types, and for the value of `IsSupported` on each platform.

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
