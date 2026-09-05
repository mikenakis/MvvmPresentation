namespace App2_Polymorphism;

using Wpf = System.Windows;

public partial class MainWindow : Wpf.Window
{
	public MainWindow( MainViewModel viewModel )
	{
		InitializeComponent();
		DataContext = viewModel;
	}
}