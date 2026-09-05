namespace TextMirror.Wpf;

using CommonLib;

public class MainViewModel : BaseViewModel
{
	public string Name { get; set => SetProperty( ref field, value ); } = string.Empty;

	public bool IsBold { get; set => SetProperty( ref field, value ); }
}
