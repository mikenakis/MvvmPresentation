namespace App4_PolymorphicPlurality;

using System.Windows;

public partial class MainWindow : Window
{
	public MainWindow( MainViewModel viewModel )
	{
		InitializeComponent();
		DataContext = viewModel;
	}
}
