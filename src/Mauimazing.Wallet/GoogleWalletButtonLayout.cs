using Microsoft.Maui.Primitives;

namespace Mauimazing.Wallet;

internal sealed record GoogleWalletButtonLayout(Size FullSize, Size CondensedSize)
{
	private const double MinimumHeight = 48;

	private const double RoundingTolerance = 0.5;

	public Size Measure(IView view, double widthConstraint, double heightConstraint)
	{
		var (_, size) = GetButton(
			view,
			Dimension.IsExplicitSet(view.Width) ? view.Width : Math.Min(widthConstraint, view.MaximumWidth),
			Dimension.IsExplicitSet(view.Height) ? view.Height : Math.Min(heightConstraint, view.MaximumHeight));

		return new Size(
			Math.Max(size.Width, GetRequestedWidth(view)),
			Math.Max(size.Height, GetRequestedHeight(view)));
	}

	public (bool IsCondensed, Rect Frame) Arrange(IView view, Rect frame)
	{
		var (isCondensed, size) = GetButton(view, frame.Width, frame.Height);

		return (isCondensed, new Rect(frame.Center - (size / 2), size));
	}

	private static double GetRequestedWidth(IView view) =>
		Dimension.IsExplicitSet(view.Width) ? view.Width : Dimension.ResolveMinimum(view.MinimumWidth);

	private static double GetRequestedHeight(IView view) =>
		Dimension.IsExplicitSet(view.Height) ? view.Height : Dimension.ResolveMinimum(view.MinimumHeight);

	private (bool IsCondensed, Size Size) GetButton(IView view, double availableWidth, double availableHeight)
	{
		var isCondensed = availableWidth + RoundingTolerance < FullSize.Width * MinimumHeight / FullSize.Height;
		var artwork = isCondensed ? CondensedSize : FullSize;

		var scale = Math.Max(1, GetRequestedHeight(view) / artwork.Height);

		if (!isCondensed && !Dimension.IsExplicitSet(view.Height))
		{
			scale = Math.Max(scale, GetRequestedWidth(view) / artwork.Width);
		}

		scale = Math.Min(scale, Math.Min(availableWidth / artwork.Width, availableHeight / artwork.Height));
		scale = Math.Max(scale, MinimumHeight / artwork.Height);

		return (isCondensed, artwork * scale);
	}
}
