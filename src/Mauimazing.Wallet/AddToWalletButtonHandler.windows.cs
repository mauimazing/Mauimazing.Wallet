using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml;

namespace Mauimazing.Wallet;

internal sealed partial class AddToWalletButtonHandler : ViewHandler<AddToWalletButton, FrameworkElement>
{
	protected override FrameworkElement CreatePlatformView() => new Microsoft.UI.Xaml.Controls.Border();
}
