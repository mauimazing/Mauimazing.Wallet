using Microsoft.Maui.Handlers;
using UIKit;

namespace Mauimazing.Wallet;

internal sealed partial class AddToWalletButtonHandler : ViewHandler<AddToWalletButton, UIView>
{
	protected override UIView CreatePlatformView() => new();
}
