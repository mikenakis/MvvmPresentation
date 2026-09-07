namespace App4_PolymorphicPlurality;

using ViewModelHelpers;
using WpfInput = System.Windows.Input;

public abstract class WidgetViewModel : BaseViewModel
{
	public abstract string Title { get; }
}

sealed class HeaderWidgetViewModel : WidgetViewModel
{
	public override string Title => "Header Widget";

	public string HeaderText { get; set => SetProperty( ref field, value ); } = "Section Title";
}

sealed class CounterWidgetViewModel : WidgetViewModel
{
	public override string Title => "Counter Widget";

	public int Count { get; set => SetProperty( ref field, value ); }

	public WpfInput.ICommand IncrementCommand { get; }

	public CounterWidgetViewModel()
	{
		IncrementCommand = new RelayCommand( () => Count++ );
	}
}

sealed class CaptionWidgetViewModel : WidgetViewModel
{
	public override string Title => "Caption Widget";

	public string Caption { get; set => SetProperty( ref field, value ); } = "Default Caption";
}
