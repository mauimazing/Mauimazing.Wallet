using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Mauimazing.Wallet.Tests;

public sealed class AddToWalletButtonTests
{
	[Fact]
	public void Constructor_SetsDefaults()
	{
		var button = new AddToWalletButton();

		Assert.Null(button.Command);
		Assert.True(button.IsEnabled);
		Assert.True(button.IsVisible);
	}

	[Fact]
	public void SendClicked_RaisesClickedWithTheButtonAsSender()
	{
		var button = new AddToWalletButton();
		object? sender = null;
		button.Clicked += (clickedSender, _) => sender = clickedSender;

		button.SendClicked();

		Assert.Same(button, sender);
	}

	[Fact]
	public void SendClicked_WithCommand_ExecutesItBeforeClicked()
	{
		var command = new TestCommand();
		var button = new AddToWalletButton { Command = command };
		var executionsAtClick = 0;
		button.Clicked += (_, _) => executionsAtClick = command.Executions;

		button.SendClicked();

		Assert.Equal(1, command.Executions);
		Assert.Equal(1, executionsAtClick);
	}

	[Fact]
	public void SendClicked_DisabledButton_RaisesNoClickAndRunsNoCommand()
	{
		var command = new TestCommand();
		var button = new AddToWalletButton { Command = command, IsEnabled = false };
		var clicks = 0;
		button.Clicked += (_, _) => clicks++;

		button.SendClicked();

		Assert.Equal(0, clicks);
		Assert.Equal(0, command.Executions);
	}

	[Fact]
	public void Command_CannotExecute_DisablesTheButton()
	{
		var command = new TestCommand { IsExecutable = false };
		var button = new AddToWalletButton { Command = command };

		button.SendClicked();

		Assert.False(button.IsEnabled);
		Assert.True(button.IsVisible);
		Assert.Equal(0, command.Executions);
	}

	[Fact]
	public void Command_CanExecuteChanges_EnablesTheButtonAgain()
	{
		var command = new TestCommand { IsExecutable = false };
		var button = new AddToWalletButton { Command = command };

		command.IsExecutable = true;
		command.RaiseCanExecuteChanged();
		button.SendClicked();

		Assert.True(button.IsEnabled);
		Assert.Equal(1, command.Executions);
	}

	[Fact]
	public void Command_Replaced_FollowsOnlyTheNewCommand()
	{
		var oldCommand = new TestCommand();
		var newCommand = new TestCommand { IsExecutable = false };
		var button = new AddToWalletButton { Command = oldCommand };

		button.Command = newCommand;

		Assert.False(button.IsEnabled);
		Assert.Equal(0, oldCommand.Subscribers);
	}

	[Fact]
	public void Command_OutlivesTheButton_DoesNotKeepTheButtonAlive()
	{
		var command = new TestCommand();
		var button = CreateButtonWith(command);

		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();

		Assert.False(button.TryGetTarget(out _));
		GC.KeepAlive(command);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static WeakReference<AddToWalletButton> CreateButtonWith(ICommand command) => new(new AddToWalletButton { Command = command });

	private sealed class TestCommand : ICommand
	{
		public event EventHandler? CanExecuteChanged;

		public bool IsExecutable { get; set; } = true;

		public int Executions { get; private set; }

		public int Subscribers => CanExecuteChanged?.GetInvocationList().Length ?? 0;

		public bool CanExecute(object? parameter) => IsExecutable;

		public void Execute(object? parameter) => Executions++;

		public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}
