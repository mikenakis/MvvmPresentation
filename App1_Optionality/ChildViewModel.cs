namespace App1_Optionality;

using CommonLib;

public class ChildViewModel : BaseViewModel
{
	public string Message { get; set => SetProperty( ref field, value ); } = "Happy Birthday!";
}
