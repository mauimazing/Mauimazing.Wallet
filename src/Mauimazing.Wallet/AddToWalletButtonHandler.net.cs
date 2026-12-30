using Microsoft.Maui.Handlers;

namespace Mauimazing.Wallet;

internal sealed partial class AddToWalletButtonHandler : ViewHandler<AddToWalletButton, object>
{
	protected override object CreatePlatformView() => new();
}
