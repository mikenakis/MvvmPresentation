namespace TextMirror.Wpf;

using Wpf = System.Windows;

public partial class App : Wpf.Application
{
	protected override void OnStartup( Wpf.StartupEventArgs e )
	{
		base.OnStartup( e );
		MainWindow = new MainWindow();
		MainWindow.DataContext = new MainViewModel();
		MainWindow.Show();
	}
}
