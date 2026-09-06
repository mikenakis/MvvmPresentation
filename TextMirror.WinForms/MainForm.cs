namespace TextMirror.WinForms;

using System.Collections.Generic;
using System.Linq;
using Sys = System;
using SysDraw = System.Drawing;
using WinForms = System.Windows.Forms;

public class MainForm : WinForms.Form
{
	readonly WinForms.TextBox phraseTextBox;
	readonly WinForms.CheckBox reverseCheckBox;
	readonly WinForms.Label resultLabel;

	public MainForm()
	{
		Text = "Text Mirror (WinForms)";
		Size = new SysDraw.Size( 400, 200 );
		var label1 = new WinForms.Label { Text = "Enter phrase:", Location = new SysDraw.Point( 20, 20 ), AutoSize = true };
		phraseTextBox = new WinForms.TextBox { Location = new SysDraw.Point( 110, 18 ), Width = 200 };
		reverseCheckBox = new WinForms.CheckBox { Text = "Reverse", Location = new SysDraw.Point( 110, 50 ), AutoSize = true };
		var label2 = new WinForms.Label { Text = "Result: ", Location = new SysDraw.Point( 20, 90 ), AutoSize = true };
		resultLabel = new WinForms.Label { Location = new SysDraw.Point( 80, 90 ), AutoSize = true };
		Controls.AddRange( [label1, phraseTextBox, reverseCheckBox, label2, resultLabel] );
		phraseTextBox.TextChanged += updateResult;
		reverseCheckBox.CheckedChanged += updateResult;
	}

	void updateResult( object? sender, Sys.EventArgs e )
	{
		IEnumerable<char> text = phraseTextBox.Text.ToCharArray().Where( char.IsLetter ).Select( char.ToLower );
		resultLabel.Text = new string( [.. reverseCheckBox.Checked ? text.Reverse() : text] );
	}
}
