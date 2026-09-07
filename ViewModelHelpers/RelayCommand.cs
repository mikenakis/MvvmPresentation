namespace ViewModelHelpers;

using Sys = System;
using WpfInput = System.Windows.Input;

public class RelayCommand : WpfInput.ICommand
{
	private readonly Sys.Action execute;
	private readonly Sys.Func<bool>? canExecute;

	public RelayCommand( Sys.Action execute, Sys.Func<bool>? canExecute = null )
	{
		this.execute = execute ?? throw new Sys.ArgumentNullException( nameof( execute ) );
		this.canExecute = canExecute;
	}

	public event Sys.EventHandler? CanExecuteChanged;

	public bool CanExecute( object? parameter ) => canExecute == null || canExecute.Invoke();

	public void Execute( object? parameter ) => execute();
}
