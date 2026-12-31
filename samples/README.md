# Mauimazing.Wallet sample app

A small .NET MAUI app for Android, iOS, Mac Catalyst and Windows that adds passes to Apple Wallet and Google Wallet with Mauimazing.Wallet and shows what the plugin detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Support for passes:** whether the device can add passes to Apple Wallet and to Google Wallet (`IAppleWalletPasses.IsSupported` and `IGoogleWalletPasses.IsSupported`). The value for Apple Wallet is `true` on an iPhone or iPad that can add passes, and the value for Google Wallet on an Android device with Google Play services.
- **Add passes to Apple Wallet:** a button that picks one or more `.pkpass` files, whether Apple Wallet already holds them (`IAppleWalletPasses.ContainsPassAsync`), and Apple's own button (`AddToWalletButton`), which shows Apple's sheet. It calls `AddPassAsync` for one file and `AddPassesAsync` for several. The button is visible on a device that can add passes, and it ignores taps until you have picked a file. When Apple Wallet already holds every picked pass, a note takes the place of the button. The app declares English, German, Spanish, French and Japanese in its `Info.plist`, so Apple draws the button in these languages. The page also shows how the last call ended: completed, canceled or with the error of the plugin.
- **Add a pass to Google Wallet:** a field for a signed JWT, and Google's own button (`AddToWalletButton`), which shows Google's sheet for its passes (`IGoogleWalletPasses.AddPassAsync`). The button is visible where Google offers Google Wallet to this user, and it ignores taps while the field is empty. The page also shows the result of that check (`CanAddPassesAsync`), and how the last call ended: completed, canceled or with the error that Google reported.
- **API:** the calls the app makes and what they return on this device: the injected `IAppleWalletPasses` and `IGoogleWalletPasses`, the static `AppleWalletPasses.Default` and `GoogleWalletPasses.Default`, and a check that both routes return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in three files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.Wallet.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingWallet()` |
| [`MainPage.xaml`](Mauimazing.Wallet.Sample/MainPage.xaml) | Places an `AddToWalletButton` for each provider and binds its command and its visibility |
| [`MainViewModel.cs`](Mauimazing.Wallet.Sample/MainViewModel.cs) | Gets `IAppleWalletPasses` and `IGoogleWalletPasses` injected, adds the picked `.pkpass` files, asks whether Google Wallet is offered, adds the passes of a JWT and handles the results |

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled. Google's sheet comes from Google Play services, so the device needs them and a Google Account that is signed in.
- **A signed JWT:** the sample has none, because a JWT needs a Google Wallet issuer account and the key of a Google service account. [Add a pass to Google Wallet](https://mauimazing.com/docs/plugins/wallet/add-to-google-wallet#what-your-server-produces) describes what goes into it.
- **A signed `.pkpass` file:** the sample has none, because a pass needs the signing certificate of an Apple Developer account. A pass that you received, for example by email, works too. [Add a pass to Apple Wallet](https://mauimazing.com/docs/plugins/wallet/add-to-apple-wallet#what-your-server-produces) describes what goes into it. The picker shows the files of the Files app.
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires
- **Windows:** Windows 10 version 1809 or later

## Run it

Run these commands from the repository root. You can also open `Mauimazing.Wallet.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.Wallet.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.Wallet.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.Wallet.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.Wallet.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.Wallet.Sample -f net10.0-windows10.0.19041.0
```

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.Wallet
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
