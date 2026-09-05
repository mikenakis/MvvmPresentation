namespace App4_PolymorphicPlurality;

using CommonLib;
using System.Collections.ObjectModel;
using System.Windows.Input;

public abstract class WidgetViewModel : ViewModelBase
{
	public abstract string Title { get; }
}

public class HeaderWidgetViewModel : WidgetViewModel
{
	public override string Title => "Header Widget";

	public string HeaderText
	{
		get;
		set => SetProperty( ref field, value );
	} = "Section Title";
}

public class CounterWidgetViewModel : WidgetViewModel
{
	public override string Title => "Counter Widget";

	public int Count { get; set => SetProperty( ref field, value ); }

	public ICommand IncrementCommand { get; }

	public CounterWidgetViewModel()
	{
		IncrementCommand = new RelayCommand( () => Count++ );
	}
}

public class ImageWidgetViewModel : WidgetViewModel
{
	public override string Title => "Image Widget";

	public string Caption { get; set => SetProperty( ref field, value ); } = "Default Caption";
}

public class MainViewModel : ViewModelBase
{
	public ObservableCollection<WidgetViewModel> Widgets { get; } = new();

	public ICommand AddHeaderCommand { get; }
	public ICommand AddCounterCommand { get; }
	public ICommand AddImageCommand { get; }

	public MainViewModel()
	{
		AddHeaderCommand = new RelayCommand( () => Widgets.Add( new HeaderWidgetViewModel() ) );
		AddCounterCommand = new RelayCommand( () => Widgets.Add( new CounterWidgetViewModel() ) );
		AddImageCommand = new RelayCommand( () => Widgets.Add( new ImageWidgetViewModel() ) );
		Widgets.Add( new HeaderWidgetViewModel() );
		Widgets.Add( new CounterWidgetViewModel() );
		Widgets.Add( new ImageWidgetViewModel() );
	}
}