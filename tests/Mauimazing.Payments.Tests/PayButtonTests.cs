using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Mauimazing.Payments.Tests;

public sealed class PayButtonTests
{
	[Fact]
	public void Constructor_SetsDefaults()
	{
		var button = new PayButton();

		Assert.Null(button.Merchant);
		Assert.Equal(PayButtonLabel.Plain, button.Label);
		Assert.Equal(PayButtonAppearance.Automatic, button.Appearance);
		Assert.Equal(-1, button.CornerRadius);
		Assert.Null(button.Command);
		Assert.True(button.IsEnabled);
	}

	[Fact]
	public void Label_UndefinedValue_IsIgnored()
	{
		var button = new PayButton { Label = PayButtonLabel.Buy };

		button.Label = (PayButtonLabel)99;

		Assert.Equal(PayButtonLabel.Buy, button.Label);
	}

	[Fact]
	public void Appearance_UndefinedValue_IsIgnored()
	{
		var button = new PayButton { Appearance = PayButtonAppearance.Light };

		button.Appearance = (PayButtonAppearance)99;

		Assert.Equal(PayButtonAppearance.Light, button.Appearance);
	}

	[Fact]
	public void SendClicked_RaisesClickedWithTheButtonAsSender()
	{
		var button = new PayButton();
		object? sender = null;
		button.Clicked += (clickedSender, _) => sender = clickedSender;

		button.SendClicked();

		Assert.Same(button, sender);
	}

	[Fact]
	public void SendClicked_WithCommand_ExecutesIt()
	{
		var command = new TestCommand();
		var button = new PayButton { Command = command };

		button.SendClicked();

		Assert.Equal(1, command.Executions);
	}

	[Fact]
	public void SendClicked_DisabledButton_RaisesNoClickAndRunsNoCommand()
	{
		var command = new TestCommand();
		var button = new PayButton { Command = command, IsEnabled = false };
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
		var button = new PayButton { Command = command };

		button.SendClicked();

		Assert.False(button.IsEnabled);
		Assert.Equal(0, command.Executions);
	}

	[Fact]
	public void Command_CanExecuteChanges_EnablesTheButtonAgain()
	{
		var command = new TestCommand { IsExecutable = false };
		var button = new PayButton { Command = command };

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
		var button = new PayButton { Command = oldCommand };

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
	private static WeakReference<PayButton> CreateButtonWith(ICommand command) => new(new PayButton { Command = command });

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
