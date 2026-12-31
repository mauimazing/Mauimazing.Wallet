using Microsoft.Maui.Primitives;

namespace Mauimazing.Wallet;

internal static class AddToWalletButtonSize
{
	public static Size GetAvailableSize(IView view, double widthConstraint, double heightConstraint) =>
		new(
			GetAvailableLength(view.Width, view.MaximumWidth, widthConstraint),
			GetAvailableLength(view.Height, view.MaximumHeight, heightConstraint));

	public static Size RoundUpWidth(Size measured, double availableWidth) =>
		new(Math.Max(measured.Width, Math.Min(Math.Ceiling(measured.Width), availableWidth)), measured.Height);

	private static double GetAvailableLength(double requested, double maximum, double constraint) =>
		Dimension.IsExplicitSet(requested) ? requested : Math.Min(constraint, maximum);
}
