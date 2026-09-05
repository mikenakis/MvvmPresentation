namespace App1_Optionality;

using CommonLib;

public class MainViewModel : BaseViewModel
{
	public bool HasChild
	{
		get;
		set
		{
			if( SetProperty( ref field, value ) )
			{
				// When true, instantiate child ViewModel; when false, assign null.
				Child = value ? new ChildViewModel() : null;
			}
		}
	}

	public ChildViewModel? Child { get; private set => SetProperty( ref field, value ); }
}

public class ChildViewModel : BaseViewModel
{
	public string Message { get; set => SetProperty( ref field, value ); } = "Happy Birthday!";
}
