namespace TextMirror.Wpf;

using CommonLib;
using System.Collections.Generic;
using System.Linq;

public class MainViewModel : BaseViewModel
{
	public string Phrase { get; set => SetProperty( ref field, value ); } = string.Empty;
	public bool Reverse { get; set => SetProperty( ref field, value ); }
	public string Result { get; set => SetProperty( ref field, value ); } = string.Empty;

	protected override void OnPropertyChanged( string? propertyName = null )
	{
		base.OnPropertyChanged( propertyName );

		switch( propertyName )
		{
			case nameof( Phrase ):
			case nameof( Reverse ):
				IEnumerable<char> text = Phrase.ToCharArray().Where( char.IsLetter ).Select( char.ToLower );
				Result = new string( [.. Reverse ? text.Reverse() : text] );
				break;
		}
	}
}
