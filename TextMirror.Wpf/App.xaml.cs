namespace TextMirror.Wpf;

using System.Windows;

public partial class App : Application
{
	protected override void OnStartup( StartupEventArgs e )
	{
		base.OnStartup( e );
		MainWindow = new MainWindow();
		MainWindow.DataContext = new MainViewModel();
		MainWindow.Show();
	}
}
