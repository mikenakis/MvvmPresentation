namespace App1_Optionality;

using CommonLib;

public class GiftDetailsViewModel : ViewModelBase
{
	public string GiftMessage { get => field; set => SetProperty( ref field, value ); } = "Happy Birthday!";
}

public class MainViewModel : ViewModelBase
{
	public bool HasGiftOptions
	{
		get;
		set
		{
			if( SetProperty( ref field, value ) )
			{
				// When true, instantiate child ViewModel; when false, assign null.
				GiftDetails = value ? new GiftDetailsViewModel() : null;
			}
		}
	}

	public GiftDetailsViewModel? GiftDetails { get; private set => SetProperty( ref field, value ); }
}
