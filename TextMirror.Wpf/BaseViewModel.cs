namespace TextMirror.Wpf;

using System.Collections.Generic;
using SysCompiler = System.Runtime.CompilerServices;
using SysCompModel = System.ComponentModel;

public class BaseViewModel : SysCompModel.INotifyPropertyChanged
{
	public event SysCompModel.PropertyChangedEventHandler? PropertyChanged;

	protected void SetProperty<T>( ref T field, T value, [SysCompiler.CallerMemberName] string? propertyName = null )
	{
		if( !EqualityComparer<T>.Default.Equals( field, value ) )
		{
			field = value;
			PropertyChanged?.Invoke( this, new SysCompModel.PropertyChangedEventArgs( propertyName ) );
		}
	}
}
