namespace Mauimazing.Wallet;

internal sealed partial class AddToWalletButtonHandler
{
	private static readonly PropertyMapper<AddToWalletButton, AddToWalletButtonHandler> _mapper = new(ViewMapper)
	{
		[nameof(IView.IsEnabled)] = static (handler, button) =>
		{
			MapIsEnabled(handler, button);
			UpdateAccessibilityState(handler, button);
		},
	};

	public AddToWalletButtonHandler()
		: base(_mapper)
	{
	}

	static partial void UpdateAccessibilityState(AddToWalletButtonHandler handler, AddToWalletButton button);
}
