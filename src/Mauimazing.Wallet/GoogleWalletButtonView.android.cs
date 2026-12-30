using Android.Content;
using Android.Graphics.Drawables;
using Android.Views.Accessibility;
using Microsoft.Maui.Platform;

namespace Mauimazing.Wallet;

internal sealed class GoogleWalletButtonView : Android.Widget.ImageButton
{
	private readonly Drawable _fullButton;

	private readonly Drawable _condensedButton;

	private readonly string _text;

	private bool? _isCondensed;

	public GoogleWalletButtonView(Context context)
		: base(context, null, 0)
	{
		_fullButton = context.GetDrawable(Resource.Drawable.mauimazing_wallet_add_button)!;
		_condensedButton = context.GetDrawable(Resource.Drawable.mauimazing_wallet_add_button_condensed)!;
		_text = context.GetString(Resource.String.mauimazing_wallet_add_button_text);

		ButtonLayout = new GoogleWalletButtonLayout(GetSize(context, _fullButton), GetSize(context, _condensedButton));

		SetScaleType(ScaleType.FitCenter);
	}

	public GoogleWalletButtonLayout ButtonLayout { get; }

	public void ShowButton(bool isCondensed)
	{
		if (isCondensed == _isCondensed)
		{
			return;
		}

		_isCondensed = isCondensed;

		SetImageDrawable(isCondensed ? _condensedButton : _fullButton);
	}

	public override void OnInitializeAccessibilityNodeInfo(AccessibilityNodeInfo? info)
	{
		base.OnInitializeAccessibilityNodeInfo(info);

		if (info is not null && string.IsNullOrEmpty(info.Text))
		{
			info.Text = _text;
		}
	}

	private static Size GetSize(Context context, Drawable button) =>
		new(context.FromPixels(button.IntrinsicWidth), context.FromPixels(button.IntrinsicHeight));
}
