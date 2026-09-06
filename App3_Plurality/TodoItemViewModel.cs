namespace App3_Plurality;

using CommonLib;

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
