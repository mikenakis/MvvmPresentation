namespace App3_Plurality;

using ViewModelHelpers;
using SysObjModel = System.Collections.ObjectModel;
using WpfInput = System.Windows.Input;

public class MainViewModel : BaseViewModel
{
	private int itemCounter = 1;

	public SysObjModel.ObservableCollection<TodoItemViewModel> Items { get; } = new();

	public WpfInput.ICommand AddItemCommand { get; }

	public MainViewModel()
	{
		AddItemCommand = new RelayCommand( addItem );
		addItem(); // Initial item
	}

	private void addItem()
	{
		Items.Add( new TodoItemViewModel( $"Task Item #{itemCounter++}" ) );
	}
}