using System.Windows.Input;

namespace Mauimazing.Wallet;

/// <summary>
/// A view that shows the Add to Wallet button, the button that the provider draws for adding a pass.
/// </summary>
/// <remarks>
/// <para>
/// On Android the view shows Google's Add to Google Wallet button, and on iOS Apple's Add to Apple Wallet button. On
/// Mac Catalyst and Windows the view is empty, so a page with the button loads on every platform.
/// </para>
/// <para>
/// The system chooses the language of the button. On Android the button is in English where the package has no artwork
/// for the language of the user. On iOS the button uses the languages that the app declares in its
/// <c>Info.plist</c> file.
/// </para>
/// <para>
/// The view asks for the size of the provider's button, and shows the button with the text on two lines where one line
/// doesn't fit. Google's button keeps its proportions, grows with <see cref="VisualElement.HeightRequest"/> and is
/// never lower than 48 units, the minimum height that Google sets. Apple's button fills the view.
/// </para>
/// <para>
/// The view doesn't add a pass and doesn't hide itself. Handle <see cref="Clicked"/> or set <see cref="Command"/>, and
/// call <see cref="IGoogleWalletPasses.AddPassAsync(string, CancellationToken)"/> or
/// <see cref="IAppleWalletPasses.AddPassAsync(Stream, CancellationToken)"/> there. Bind
/// <see cref="VisualElement.IsVisible"/> to a value from <see cref="IAppleWalletPasses.IsSupported"/>,
/// <see cref="IGoogleWalletPasses.IsSupported"/> and
/// <see cref="IGoogleWalletPasses.CanAddPassesAsync(CancellationToken)"/>, so the button shows only where it works.
/// </para>
/// <para>
/// .NET MAUI creates the view through a handler, which
/// <see cref="MauiAppBuilderExtensions.UseMauimazingWallet(MauiAppBuilder)"/> registers.
/// </para>
/// </remarks>
public class AddToWalletButton : View
{
	/// <summary>Bindable property for <see cref="Command"/>.</summary>
	public static readonly BindableProperty CommandProperty =
		BindableProperty.Create(
			nameof(Command),
			typeof(ICommand),
			typeof(AddToWalletButton),
			propertyChanged: static (bindable, _, newValue) => ((AddToWalletButton)bindable).OnCommandChanged((ICommand?)newValue));

	private CommandSubscription? _commandSubscription;

	/// <summary>
	/// Occurs when the user taps the button.
	/// </summary>
	/// <remarks>
	/// A disabled button raises no event. The event comes after <see cref="Command"/> has run.
	/// </remarks>
	public event EventHandler? Clicked;

	/// <summary>
	/// Gets or sets the command that runs when the user taps the button. The default is <see langword="null"/>.
	/// </summary>
	/// <remarks>
	/// The command runs without a parameter. While its <see cref="ICommand.CanExecute(object)"/> method returns
	/// <see langword="false"/>, the button is disabled and ignores taps. A disabled button looks the same,
	/// and screen readers announce it as disabled.
	/// </remarks>
	public ICommand? Command
	{
		get => (ICommand?)GetValue(CommandProperty);
		set => SetValue(CommandProperty, value);
	}

	/// <inheritdoc/>
	protected override bool IsEnabledCore => base.IsEnabledCore && (Command?.CanExecute(null) ?? true);

	internal void SendClicked()
	{
		if (!IsEnabled)
		{
			return;
		}

		Command?.Execute(null);
		Clicked?.Invoke(this, EventArgs.Empty);
	}

	private void OnCommandChanged(ICommand? command)
	{
		_commandSubscription?.Unsubscribe();
		_commandSubscription = command is null ? null : new CommandSubscription(this, command);

		RefreshIsEnabledProperty();
	}

	private sealed class CommandSubscription
	{
		private readonly WeakReference<AddToWalletButton> _button;

		private readonly ICommand _command;

		public CommandSubscription(AddToWalletButton button, ICommand command)
		{
			_button = new WeakReference<AddToWalletButton>(button);
			_command = command;

			command.CanExecuteChanged += OnCanExecuteChanged;
		}

		public void Unsubscribe() => _command.CanExecuteChanged -= OnCanExecuteChanged;

		private void OnCanExecuteChanged(object? sender, EventArgs e)
		{
			if (_button.TryGetTarget(out var button))
			{
				button.RefreshIsEnabledProperty();
			}
			else
			{
				Unsubscribe();
			}
		}
	}
}
