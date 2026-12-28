# Mauimazing.Payments sample app

A small .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows the pay button and the payment sheet of Mauimazing.Payments and what the plugin detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Payment sheet support:** whether the device can show a payment sheet (`IPaymentSheet.IsSupported`). The value is `true` on an Android device with Google Play services and on an iOS device that supports Apple Pay.
- **Pay button:** Google's own pay button (`PayButton`) on Android, with a picker each for its wording, its appearance and its corner radius. On iOS the view is empty, and a plain button starts the payment.
- **Request a payment:** a tap on the button shows the payment sheet with a total and two line items (`IPaymentSheet.RequestPaymentAsync`): Google Pay for a merchant in Google's test environment on Android, Apple Pay on iOS. A switch sets whether the callback reports that the charge worked. The page then shows the payment token that the callback received and what the call returned or threw. On iOS the payment sheet shows a declined charge and then closes. The iOS Simulator pays with a simulated card and returns a payment token without data.
- **API:** the calls the app makes and what they return on this device: the injected `IPaymentSheet`, whether the user already has a card (`CanMakePaymentsAsync`), the static `PaymentSheet.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in three files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.Payments.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingPayments()` |
| [`MainPage.xaml`](Mauimazing.Payments.Sample/MainPage.xaml) | Places the `PayButton` and binds its merchant, its look, its command and its visibility |
| [`MainViewModel.cs`](Mauimazing.Payments.Sample/MainViewModel.cs) | Gets `IPaymentSheet` injected, describes the merchant, requests the payment and handles the payment token in a callback |

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled. The payment sheet comes from Google Play services, so the device needs them and a Google Account that is signed in.
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires. The iOS app has the Apple Pay entitlement with the merchant identifier `merchant.com.mauimazing.payments.sample`, and its simulator build is signed ad hoc, so it needs no certificate. A physical iPhone needs a merchant identifier of your own Apple Developer account, in [`Entitlements.plist`](Mauimazing.Payments.Sample/Platforms/iOS/Entitlements.plist) and in [`MainViewModel.cs`](Mauimazing.Payments.Sample/MainViewModel.cs).
- **Windows:** Windows 10 version 1809 or later

## Run it

Run these commands from the repository root. You can also open `Mauimazing.Payments.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.Payments.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.Payments.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.Payments.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.Payments.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.Payments.Sample -f net10.0-windows10.0.19041.0
```

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS: a change to `Entitlements.plist` has no effect.** Delete the `bin` and `obj` folders of the sample and build again. An incremental build keeps the entitlements of the last full build in the app.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.Payments
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
