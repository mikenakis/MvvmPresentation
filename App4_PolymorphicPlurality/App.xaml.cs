namespace App4_PolymorphicPlurality;

using System.Windows;

public partial class App : Application
{
	protected override void OnStartup( StartupEventArgs e )
	{
		base.OnStartup( e );
		MainWindow window = new MainWindow( new MainViewModel() );
		window.Show();
	}
}