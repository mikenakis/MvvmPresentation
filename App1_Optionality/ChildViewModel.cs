namespace App1_Optionality;

using ViewModelHelpers;

public class ChildViewModel : BaseViewModel
{
	public string GiftMessage { get; set => SetProperty( ref field, value ); } = "Happy Birthday!";
}
