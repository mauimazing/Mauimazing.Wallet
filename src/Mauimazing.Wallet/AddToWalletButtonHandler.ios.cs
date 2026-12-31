using Microsoft.Maui.Handlers;
using PassKit;
using UIKit;

namespace Mauimazing.Wallet;

internal sealed partial class AddToWalletButtonHandler : ViewHandler<AddToWalletButton, PKAddPassButton>
{
	private TapListener? _tapListener;

	public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
	{
		var available = AddToWalletButtonSize.GetAvailableSize(VirtualView, widthConstraint, heightConstraint);

		return AddToWalletButtonSize.RoundUpWidth(base.GetDesiredSize(available.Width, available.Height), available.Width);
	}

	protected override PKAddPassButton CreatePlatformView() => new(PKAddPassButtonStyle.Outline);

	protected override void ConnectHandler(PKAddPassButton platformView)
	{
		base.ConnectHandler(platformView);

		_tapListener = new TapListener(this);
		platformView.TouchUpInside += _tapListener.OnTouchUpInside;
	}

	protected override void DisconnectHandler(PKAddPassButton platformView)
	{
		if (_tapListener is not null)
		{
			platformView.TouchUpInside -= _tapListener.OnTouchUpInside;
			_tapListener = null;
		}

		base.DisconnectHandler(platformView);
	}

	static partial void UpdateAccessibilityState(AddToWalletButtonHandler handler, AddToWalletButton button)
	{
		var traits = handler.PlatformView.AccessibilityTraits & ~UIAccessibilityTrait.NotEnabled;

		handler.PlatformView.AccessibilityTraits = button.IsEnabled ? traits : traits | UIAccessibilityTrait.NotEnabled;
	}

	private sealed class TapListener
	{
		private readonly WeakReference<AddToWalletButtonHandler> _handler;

		public TapListener(AddToWalletButtonHandler handler) =>
			_handler = new WeakReference<AddToWalletButtonHandler>(handler);

		public void OnTouchUpInside(object? sender, EventArgs e)
		{
			if (_handler.TryGetTarget(out var target))
			{
				target.VirtualView.SendClicked();
			}
		}
	}
}
