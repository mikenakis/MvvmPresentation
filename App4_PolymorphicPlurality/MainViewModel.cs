namespace App4_PolymorphicPlurality;

using ViewModelHelpers;
using SysObjModel = System.Collections.ObjectModel;
using WpfInput = System.Windows.Input;

public class MainViewModel : BaseViewModel
{
	public SysObjModel.ObservableCollection<WidgetViewModel> Widgets { get; } = [];

	public WpfInput.ICommand AddHeaderCommand { get; }
	public WpfInput.ICommand AddCounterCommand { get; }
	public WpfInput.ICommand AddCaptionCommand { get; }

	public MainViewModel()
	{
		AddHeaderCommand = new RelayCommand( () => Widgets.Add( new HeaderWidgetViewModel() ) );
		AddCounterCommand = new RelayCommand( () => Widgets.Add( new CounterWidgetViewModel() ) );
		AddCaptionCommand = new RelayCommand( () => Widgets.Add( new CaptionWidgetViewModel() ) );
	}
}