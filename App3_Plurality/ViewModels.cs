namespace App3_Plurality;

using CommonLib;
using SysObjModel = System.Collections.ObjectModel;
using WpfInput = System.Windows.Input;

public class TodoItemViewModel : BaseViewModel
{
	private string title;

	public TodoItemViewModel( string title )
	{
		this.title = title;
	}

	public string Title
	{
		get => title;
		set => SetProperty( ref title, value );
	}

	public bool IsCompleted
	{
		get;
		set => SetProperty( ref field, value );
	}
}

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