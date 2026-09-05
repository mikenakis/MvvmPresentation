namespace App3_Plurality;

using System.Windows;

public partial class MainWindow : Window
{
	public MainWindow( MainViewModel viewModel )
	{
		InitializeComponent();
		DataContext = viewModel;
	}
}