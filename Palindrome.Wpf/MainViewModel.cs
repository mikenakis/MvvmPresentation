namespace Palindrome.Wpf;

using CommonLib;
using TextHelpers;

public class MainViewModel : BaseViewModel
{
	public string Phrase { get; set => SetProperty( ref field, value ); } = string.Empty;
	public string Result { get; set => SetProperty( ref field, value ); } = string.Empty;

	protected override void OnPropertyChanged( string? propertyName = null )
	{
		base.OnPropertyChanged( propertyName );

		switch( propertyName )
		{
			case nameof( Phrase ):
				onPhraseChanged();
				break;
		}

		void onPhraseChanged()
		{
			Result = Phrase.IsPalindrome() ? "Palindrome!" : string.Empty;
		}
	}
}
