namespace CommonLib;

using System;
using System.Windows.Input;

public class RelayCommand : ICommand
{
	private readonly Action execute;
	private readonly Func<bool>? canExecute;

	public RelayCommand( Action execute, Func<bool>? canExecute = null )
	{
		this.execute = execute ?? throw new ArgumentNullException( nameof( execute ) );
		this.canExecute = canExecute;
	}

	public event EventHandler? CanExecuteChanged;

	public bool CanExecute( object? parameter ) => canExecute == null || canExecute.Invoke();

	public void Execute( object? parameter ) => execute();
}
