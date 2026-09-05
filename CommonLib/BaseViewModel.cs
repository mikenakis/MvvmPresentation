namespace CommonLib;

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public abstract class BaseViewModel : INotifyPropertyChanged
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
