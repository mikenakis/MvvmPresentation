namespace App4_PolymorphicPlurality;

using Wpf = System.Windows;

public partial class App : Wpf.Application
{
	protected override void OnStartup( Wpf.StartupEventArgs e )
	{
		base.OnStartup( e );
		MainWindow window = new MainWindow( new MainViewModel() );
		window.Show();
	}
}