using Microsoft.Maui.Handlers;

namespace Mauimazing.Wallet;

internal sealed partial class AddToWalletButtonHandler : ViewHandler<AddToWalletButton, GoogleWalletButtonView>
{
	public override Size GetDesiredSize(double widthConstraint, double heightConstraint) =>
		PlatformView.ButtonLayout.Measure(VirtualView, widthConstraint, heightConstraint);

	public override void PlatformArrange(Rect frame)
	{
		if (frame.Width <= 0 || frame.Height <= 0)
		{
			base.PlatformArrange(frame);

			return;
		}

		var (isCondensed, buttonFrame) = PlatformView.ButtonLayout.Arrange(VirtualView, frame);

		PlatformView.ShowButton(isCondensed);

		base.PlatformArrange(buttonFrame);

		var arrangedView = ContainerView ?? PlatformView;
		arrangedView.PivotX = (float)(VirtualView.AnchorX * arrangedView.Width);
		arrangedView.PivotY = (float)(VirtualView.AnchorY * arrangedView.Height);
	}

	protected override GoogleWalletButtonView CreatePlatformView() => new(Context);

	protected override void ConnectHandler(GoogleWalletButtonView platformView)
	{
		base.ConnectHandler(platformView);

		platformView.Click += OnClick;
	}

	protected override void DisconnectHandler(GoogleWalletButtonView platformView)
	{
		platformView.Click -= OnClick;

		base.DisconnectHandler(platformView);
	}

	private void OnClick(object? sender, EventArgs e) => VirtualView.SendClicked();
}
