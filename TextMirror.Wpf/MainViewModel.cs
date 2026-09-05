namespace TextMirror.Wpf;

using System.Collections.Generic;
using SysCompiler = System.Runtime.CompilerServices;
using SysCompModel = System.ComponentModel;

public class MainViewModel : SysCompModel.INotifyPropertyChanged
{
	private string name = string.Empty;
	public string Name { get => name; set => realizePropertyValue( ref name, value ); }

	private bool isBold;
	public bool IsBold { get => isBold; set => realizePropertyValue( ref isBold, value ); }

	public event SysCompModel.PropertyChangedEventHandler? PropertyChanged;

	void realizePropertyValue<T>( ref T field, T value, [SysCompiler.CallerMemberName] string? propertyName = null )
	{
		if( !EqualityComparer<T>.Default.Equals( field, value ) )
		{
			field = value;
			PropertyChanged?.Invoke( this, new SysCompModel.PropertyChangedEventArgs( propertyName ) );
		}
	}
}
