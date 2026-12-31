namespace Mauimazing.Wallet.Tests;

public sealed class AddToWalletButtonSizeTests
{
	[Fact]
	public void GetAvailableSize_NoRequest_ReturnsTheConstraints()
	{
		var button = new AddToWalletButton();

		var size = AddToWalletButtonSize.GetAvailableSize(button, 320, double.PositiveInfinity);

		Assert.Equal(new Size(320, double.PositiveInfinity), size);
	}

	[Fact]
	public void GetAvailableSize_RequestedSize_ReplacesTheConstraints()
	{
		var button = new AddToWalletButton { WidthRequest = 150, HeightRequest = 30 };

		var size = AddToWalletButtonSize.GetAvailableSize(button, 320, double.PositiveInfinity);

		Assert.Equal(new Size(150, 30), size);
	}

	[Fact]
	public void GetAvailableSize_RequestedHeightAlone_KeepsTheWidthConstraint()
	{
		var button = new AddToWalletButton { HeightRequest = 30 };

		var size = AddToWalletButtonSize.GetAvailableSize(button, 320, double.PositiveInfinity);

		Assert.Equal(new Size(320, 30), size);
	}

	[Fact]
	public void GetAvailableSize_MaximumSize_LimitsTheConstraints()
	{
		var button = new AddToWalletButton { MaximumWidthRequest = 200, MaximumHeightRequest = 60 };

		var size = AddToWalletButtonSize.GetAvailableSize(button, 320, double.PositiveInfinity);

		Assert.Equal(new Size(200, 60), size);
	}

	[Fact]
	public void RoundUpWidth_FractionalWidth_IsTheNextWholeUnit() =>
		Assert.Equal(new Size(241, 40.5), AddToWalletButtonSize.RoundUpWidth(new Size(240.25, 40.5), 320));

	[Fact]
	public void RoundUpWidth_LessThanAWholeUnitLeft_IsTheAvailableWidth() =>
		Assert.Equal(new Size(240.5, 40), AddToWalletButtonSize.RoundUpWidth(new Size(240.25, 40), 240.5));

	[Fact]
	public void RoundUpWidth_WiderThanTheAvailableWidth_KeepsTheWidth() =>
		Assert.Equal(new Size(140.25, 48), AddToWalletButtonSize.RoundUpWidth(new Size(140.25, 48), 100));
}
