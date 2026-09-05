namespace CommonLib;

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

public abstract class ViewModelBase : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged( [CallerMemberName] string? propertyName = null )
	{
		PropertyChanged?.Invoke( this, new PropertyChangedEventArgs( propertyName ) );
	}

	protected bool SetProperty<T>( ref T property, T value, [CallerMemberName] string? propertyName = null )
	{
		if( Object.Equals( property, value ) )
		{
			return false;
		}

		property = value;
		OnPropertyChanged( propertyName );
		return true;
	}
}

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
