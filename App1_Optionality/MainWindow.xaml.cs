namespace App1_Optionality;

using System.Windows;

public partial class MainWindow : Window
{
	public MainWindow( MainViewModel viewModel )
	{
		InitializeComponent();
		DataContext = viewModel;
	}
}