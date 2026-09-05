namespace CommonLib;

using System.Collections.Generic;
using Sys = System;
using SysCompiler = System.Runtime.CompilerServices;
using SysCompModel = System.ComponentModel;

public abstract class BaseViewModel : SysCompModel.INotifyPropertyChanged
{
	public event SysCompModel.PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged( [SysCompiler.CallerMemberName] string? propertyName = null )
	{
		PropertyChanged?.Invoke( this, new SysCompModel.PropertyChangedEventArgs( propertyName ) );
	}

	protected bool SetProperty<T>( ref T property, T value, [SysCompiler.CallerMemberName] string? propertyName = null )
	{
		if( EqualityComparer<T>.Default.Equals( property, value ) )
			return false;
		property = value;
		OnPropertyChanged( propertyName );
		return true;
	}
}
