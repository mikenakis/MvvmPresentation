namespace TextMirror.WinForms;

using Sys = System;
using SysDraw = System.Drawing;
using WinForms = System.Windows.Forms;

public class MainForm : WinForms.Form
{
	private readonly WinForms.TextBox nameTextBox;
	private readonly WinForms.CheckBox boldCheckBox;
	private readonly WinForms.Label previewLabel;

	public MainForm()
	{
		Text = "Text Mirror (WinForms)";
		//ClientSize = new SysDraw.Size( 350, 150 );
		Size = new SysDraw.Size( 400, 200 );
		StartPosition = WinForms.FormStartPosition.CenterScreen;
		var promptLabel = new WinForms.Label { Text = "Enter Name:", Location = new SysDraw.Point( 20, 20 ), AutoSize = true };
		nameTextBox = new WinForms.TextBox { Location = new SysDraw.Point( 110, 18 ), Width = 200 };
		boldCheckBox = new WinForms.CheckBox { Text = "Make Bold", Location = new SysDraw.Point( 110, 50 ), AutoSize = true };
		previewLabel = new WinForms.Label { Text = "Preview: ", Location = new SysDraw.Point( 20, 90 ), AutoSize = true };
		Controls.AddRange( [promptLabel, nameTextBox, boldCheckBox, previewLabel] );
		nameTextBox.TextChanged += updatePreview;
		boldCheckBox.CheckedChanged += updatePreview;
	}

	private void updatePreview( object? sender, Sys.EventArgs e )
	{
		previewLabel.Text = $"Preview: {nameTextBox.Text}";

		SysDraw.FontStyle style = boldCheckBox.Checked ? SysDraw.FontStyle.Bold : SysDraw.FontStyle.Regular;
		previewLabel.Font = new SysDraw.Font( previewLabel.Font, style );
	}
}
