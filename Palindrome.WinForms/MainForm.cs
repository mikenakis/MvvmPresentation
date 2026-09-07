namespace Palindrome.WinForms;

using TextHelpers;
using Sys = System;
using SysDraw = System.Drawing;
using WinForms = System.Windows.Forms;

public class MainForm : WinForms.Form
{
	readonly WinForms.TextBox phraseTextBox;
	readonly WinForms.Label resultLabel;

	public MainForm()
	{
		Text = "Palindrome (WinForms)";
		Size = new SysDraw.Size( 400, 180 );
		phraseTextBox = new WinForms.TextBox { Location = new SysDraw.Point( 20, 20 ), Width = 300, BorderStyle = WinForms.BorderStyle.FixedSingle };
		resultLabel = new WinForms.Label { Location = new SysDraw.Point( 20, 75 ), AutoSize = true };
		Controls.AddRange( [phraseTextBox, resultLabel] );
		phraseTextBox.TextChanged += updateResult;
	}

	void updateResult( object? sender, Sys.EventArgs e )
	{
		resultLabel.Text = phraseTextBox.Text.IsPalindrome() ? "Palindrome!" : "";
	}
}
