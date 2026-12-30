# Mauimazing.Wallet

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.Wallet)](https://www.nuget.org/packages/Com.Mauimazing.Wallet)
[![CI](https://github.com/mauimazing/Mauimazing.Wallet/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Wallet/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.Wallet/blob/main/LICENSE)

Google Wallet passes for .NET MAUI. `IGoogleWalletPasses` shows Google's sheet for a pass that your server signed, such as a ticket or a loyalty card, and tells you when the pass is in Google Wallet.
Learn more at [mauimazing.com/docs/plugins/wallet](https://mauimazing.com/docs/plugins/wallet).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.Wallet/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Google Wallet on Android.** `AddPassAsync` shows Google's sheet for a signed JWT, and completes when Google Wallet has saved its passes.
- **A closed sheet is a cancellation.** A user who closes the sheet gives an `OperationCanceledException`, like every other canceled operation in your app.
- **A rejected JWT is an error.** When Google can't save the passes, the call throws a `GoogleWalletPassException` with the result code that Google reported.
- **Availability check.** `CanAddPassesAsync` tells you whether Google offers Google Wallet to this user, which depends on the country.
- **No code in your activity.** The package brings its own activity and manifest entry, so the Android project of your app needs no changes.
- **Support detection.** `IsSupported` tells you whether the device can add passes.
- **One API for every platform.** Shared code uses `IAppleWalletPasses` and `IGoogleWalletPasses` and needs no `#if` blocks.
- **Dependency injection or static access.** Register with `UseMauimazingWallet()` and inject `IAppleWalletPasses` and `IGoogleWalletPasses`, or use `AppleWalletPasses.Default` and `GoogleWalletPasses.Default`.
- **No payment library.** The package depends only on .NET MAUI and, on Android, on Microsoft's binding for the Google Wallet API of Google Play services. It is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

Google Wallet works on Android with Google Play services. On iOS, Mac Catalyst and Windows the package builds, and `IGoogleWalletPasses.IsSupported` is `false`. `IAppleWalletPasses.IsSupported` is `false` on all four platforms.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.Wallet/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that adds the passes of a JWT you paste to Google Wallet, and shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.Wallet/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/wallet/installation), the package and the registration
- [Add a pass to Google Wallet](https://mauimazing.com/docs/plugins/wallet/add-to-google-wallet), the JWT from your server, the check for Google Wallet and the result

## Installation

```shell
dotnet add package Com.Mauimazing.Wallet
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Wallet;

builder
    .UseMauiApp<App>()
    .UseMauimazingWallet();
```

The Android manifest and the main activity of your app need no changes.

## Usage

### Add a pass to Google Wallet

Your server creates the pass and signs it as a JWT. Inject `IGoogleWalletPasses` and hand the JWT over:

```csharp
public class TicketViewModel(IGoogleWalletPasses googleWalletPasses, IMyServer server)
{
    public async Task<bool> AddToGoogleWalletAsync(string ticketId)
    {
        string jwt = await server.GetGoogleWalletJwtAsync(ticketId);

        try
        {
            await googleWalletPasses.AddPassAsync(jwt);

            return true;
        }
        catch (OperationCanceledException)
        {
            // The user closed the sheet without adding the pass.
            return false;
        }
    }
}
```

`IMyServer` stands for your own server client. A JWT can hold several passes, and the plugin hands it to Google unchanged.

### Check whether Google Wallet is offered

Google Wallet isn't available in every country. Ask before you offer to add a pass:

```csharp
bool offerGoogleWallet = googleWalletPasses.IsSupported && await googleWalletPasses.CanAddPassesAsync();
```

### Use it without dependency injection

`GoogleWalletPasses.Default` and `AppleWalletPasses.Default` are the same instances that dependency injection resolves:

```csharp
bool isSupported = GoogleWalletPasses.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/wallet](https://mauimazing.com/docs/plugins/wallet) for every member and type, the errors, and what your server has to produce for Google Wallet.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.Wallet.slnx
dotnet test --project tests/Mauimazing.Wallet.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.Wallet/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.Wallet/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.Wallet/blob/main/LICENSE).
