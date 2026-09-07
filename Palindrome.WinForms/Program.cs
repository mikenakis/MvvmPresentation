namespace Palindrome.WinForms;

using Sys = System;
using WinForms = System.Windows.Forms;

static class Program
{
	[Sys.STAThread]
	static void Main()
	{
		ApplicationConfiguration.Initialize();
		WinForms.Application.Run( new MainForm() );
	}
}
