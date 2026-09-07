namespace App1_Optionality;

using ViewModelHelpers;

public class MainViewModel : BaseViewModel
{
	public bool HasChild { get; set => SetProperty( ref field, value ); }

	public ChildViewModel? Child { get; private set => SetProperty( ref field, value ); }

	protected override void OnPropertyChanged( string? propertyName = null )
	{
		base.OnPropertyChanged( propertyName );
		switch( propertyName )
		{
			case nameof( HasChild ):
				Child = HasChild ? new ChildViewModel() : null;
				break;
			default:
				break;
		}
	}
}
