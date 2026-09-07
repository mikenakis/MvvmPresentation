namespace Palindrome.Wpf;

using TextHelpers;
using ViewModelHelpers;

public class MainViewModel : BaseViewModel
{
	public string Phrase { get; set => SetProperty( ref field, value ); } = "";
	public string Result { get; set => SetProperty( ref field, value ); } = "";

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
			Result = Phrase.IsPalindrome() ? "Palindrome!" : "";
		}
	}
}
