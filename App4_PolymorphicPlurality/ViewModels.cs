namespace App4_PolymorphicPlurality;

using CommonLib;
using SysObjModel = System.Collections.ObjectModel;
using WpfInput = System.Windows.Input;

public abstract class WidgetViewModel : BaseViewModel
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

	public WpfInput.ICommand IncrementCommand { get; }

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

public class MainViewModel : BaseViewModel
{
	public SysObjModel.ObservableCollection<WidgetViewModel> Widgets { get; } = [];

	public WpfInput.ICommand AddHeaderCommand { get; }
	public WpfInput.ICommand AddCounterCommand { get; }
	public WpfInput.ICommand AddImageCommand { get; }

	public MainViewModel()
	{
		AddHeaderCommand = new RelayCommand( () => Widgets.Add( new HeaderWidgetViewModel() ) );
		AddCounterCommand = new RelayCommand( () => Widgets.Add( new CounterWidgetViewModel() ) );
		AddImageCommand = new RelayCommand( () => Widgets.Add( new ImageWidgetViewModel() ) );
	}
}