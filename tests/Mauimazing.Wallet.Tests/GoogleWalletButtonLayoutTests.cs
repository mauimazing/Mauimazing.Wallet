namespace Mauimazing.Wallet.Tests;

public sealed class GoogleWalletButtonLayoutTests
{
	private const double Unlimited = double.PositiveInfinity;

	private static readonly GoogleWalletButtonLayout _german = new(new Size(354, 50), new Size(199, 55));

	[Theory]
	[InlineData(Unlimited)]
	[InlineData(360)]
	[InlineData(354)]
	public void Measure_EnoughWidth_IsTheSizeOfTheFullArtwork(double width) =>
		AssertSize(354, 50, _german.Measure(new AddToWalletButton(), width, Unlimited));

	[Fact]
	public void Measure_SlightlyLessWidth_ShrinksTheFullButtonInProportion() =>
		AssertSize(345, 48.73, _german.Measure(new AddToWalletButton(), 345, Unlimited));

	[Fact]
	public void Measure_FullButtonWouldBeLowerThan48_IsTheSizeOfTheCondensedArtwork() =>
		AssertSize(199, 55, _german.Measure(new AddToWalletButton(), 320, Unlimited));

	[Fact]
	public void Measure_MaximumWidthRequest_LimitsTheWidth() =>
		AssertSize(199, 55, _german.Measure(new AddToWalletButton { MaximumWidthRequest = 300 }, Unlimited, Unlimited));

	[Fact]
	public void Measure_LittleHeight_StaysAt48() =>
		AssertSize(339.84, 48, _german.Measure(new AddToWalletButton(), Unlimited, 20));

	[Fact]
	public void Measure_HeightRequest_GrowsTheWidthInProportion() =>
		AssertSize(424.8, 60, _german.Measure(new AddToWalletButton { HeightRequest = 60 }, Unlimited, Unlimited));

	[Fact]
	public void Measure_HeightRequestBelow48_Is48High() =>
		AssertSize(339.84, 48, _german.Measure(new AddToWalletButton { HeightRequest = 30 }, Unlimited, Unlimited));

	[Fact]
	public void Measure_HeightRequestWithLittleWidth_KeepsTheHeightAndFillsTheWidth() =>
		AssertSize(380, 60, _german.Measure(new AddToWalletButton { HeightRequest = 60 }, 380, Unlimited));

	[Fact]
	public void Measure_WidthRequest_GrowsTheHeightInProportion() =>
		AssertSize(531, 75, _german.Measure(new AddToWalletButton { WidthRequest = 531 }, 360, Unlimited));

	[Fact]
	public void Measure_WidthRequestTooNarrowForTheFullButton_KeepsTheHeightOfTheCondensedArtwork() =>
		AssertSize(300, 55, _german.Measure(new AddToWalletButton { WidthRequest = 300 }, 360, Unlimited));

	[Fact]
	public void Measure_MinimumHeightRequest_GrowsTheWidthInProportion() =>
		AssertSize(424.8, 60, _german.Measure(new AddToWalletButton { MinimumHeightRequest = 60 }, Unlimited, Unlimited));

	[Fact]
	public void Measure_MinimumHeightRequestBelowTheArtwork_IsTheSizeOfTheArtwork() =>
		AssertSize(354, 50, _german.Measure(new AddToWalletButton { MinimumHeightRequest = 44 }, 360, Unlimited));

	[Fact]
	public void Measure_MinimumWidthRequest_IsNeverNarrower() =>
		AssertSize(250, 55, _german.Measure(new AddToWalletButton { MinimumWidthRequest = 250 }, 320, Unlimited));

	[Fact]
	public void Measure_WidthRequestTooNarrowForAnyButton_IsAsWideAsTheCondensedButtonAt48() =>
		AssertSize(173.67, 48, _german.Measure(new AddToWalletButton { WidthRequest = 100 }, 360, Unlimited));

	[Fact]
	public void Arrange_WideFrame_CentersTheFullButton() =>
		AssertButton(false, 39, 100, 354, 50, _german.Arrange(new AddToWalletButton(), new Rect(16, 100, 400, 50)));

	[Fact]
	public void Arrange_LargeFrame_KeepsTheSizeOfTheArtwork() =>
		AssertButton(false, 177, 75, 354, 50, _german.Arrange(new AddToWalletButton(), new Rect(0, 0, 708, 200)));

	[Fact]
	public void Arrange_HeightRequest_FillsTheHeight() =>
		AssertButton(false, 100, 0, 424.8, 60, _german.Arrange(new AddToWalletButton { HeightRequest = 60 }, new Rect(0, 0, 624.8, 60)));

	[Fact]
	public void Arrange_TooNarrowForTheFullButton_CentersTheCondensedButton() =>
		AssertButton(true, 60.5, 0, 199, 55, _german.Arrange(new AddToWalletButton(), new Rect(0, 0, 320, 55)));

	[Theory]
	[InlineData(339.84)]
	[InlineData(339.6)]
	public void Arrange_WidthOfAFullButtonThatIs48High_ShowsTheFullButtonAlsoAfterRounding(double width)
	{
		var (isCondensed, _) = _german.Arrange(new AddToWalletButton(), new Rect(0, 0, width, 48));

		Assert.False(isCondensed);
	}

	[Fact]
	public void Arrange_FrameLowerThan48_KeepsTheButton48High() =>
		AssertButton(false, 10.08, -4, 339.84, 48, _german.Arrange(new AddToWalletButton(), new Rect(0, 0, 360, 40)));

	[Fact]
	public void Arrange_FrameTooNarrowForAnyButton_KeepsTheButton48High() =>
		AssertButton(true, -4.84, 3.5, 173.67, 48, _german.Arrange(new AddToWalletButton(), new Rect(0, 0, 164, 55)));

	private static void AssertButton(bool isCondensed, double x, double y, double width, double height, (bool IsCondensed, Rect Frame) actual)
	{
		Assert.Equal(isCondensed, actual.IsCondensed);
		Assert.Equal(x, actual.Frame.X, 0.01);
		Assert.Equal(y, actual.Frame.Y, 0.01);
		AssertSize(width, height, actual.Frame.Size);
	}

	private static void AssertSize(double width, double height, Size actual)
	{
		Assert.Equal(width, actual.Width, 0.01);
		Assert.Equal(height, actual.Height, 0.01);
	}
}
