# Mauimazing.Wallet

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.Wallet)](https://www.nuget.org/packages/Com.Mauimazing.Wallet)
[![CI](https://github.com/mauimazing/Mauimazing.Wallet/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Wallet/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.Wallet/blob/main/LICENSE)

Apple Wallet and Google Wallet passes for .NET MAUI. `IAppleWalletPasses` and `IGoogleWalletPasses` tell you whether the device can add a pass, such as a ticket or a loyalty card.
Learn more at [mauimazing.com/docs/plugins/wallet](https://mauimazing.com/docs/plugins/wallet).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.Wallet/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Support detection.** `IsSupported` tells you whether the device can add passes to Apple Wallet or Google Wallet.
- **One API for every platform.** Shared code uses `IAppleWalletPasses` and `IGoogleWalletPasses` and needs no `#if` blocks.
- **Dependency injection or static access.** Register with `UseMauimazingWallet()` and inject `IAppleWalletPasses` and `IGoogleWalletPasses`, or use `AppleWalletPasses.Default` and `GoogleWalletPasses.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

The package builds on all four platforms, and `IsSupported` of both services is `false` on each of them.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.Wallet/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.Wallet/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/wallet/installation), the package and the registration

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

## Usage

### Check for support

Inject the service of each provider and read `IsSupported` before you offer to add a pass:

```csharp
public class TicketViewModel(IAppleWalletPasses appleWalletPasses, IGoogleWalletPasses googleWalletPasses)
{
    public bool OfferAppleWallet => appleWalletPasses.IsSupported;

    public bool OfferGoogleWallet => googleWalletPasses.IsSupported;
}
```

### Use it without dependency injection

`AppleWalletPasses.Default` and `GoogleWalletPasses.Default` are the same instances that dependency injection resolves:

```csharp
var offerAppleWallet = AppleWalletPasses.Default.IsSupported;
var offerGoogleWallet = GoogleWalletPasses.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/wallet](https://mauimazing.com/docs/plugins/wallet) for the members and types, and for the value of `IsSupported` on each platform.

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
