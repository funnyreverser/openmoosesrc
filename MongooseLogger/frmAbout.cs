using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace MongooseLogger;

public class frmAbout : Form
{
	private IContainer icontainer_0;

	private TextBox textBox_0;

	private Label label_0;

	public frmAbout()
	{
		method_0();
	}

	private void frmAbout_Load(object sender, EventArgs e)
	{
		textBox_0.SelectionStart = 0;
		textBox_0.SelectionLength = 0;
	}

	private void textBox_0_TextChanged(object sender, EventArgs e)
	{
	}

	private void label_0_Click(object sender, EventArgs e)
	{
		Process.Start("http://www.openmoose.net");
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_0()
	{
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmAbout));
		textBox_0 = new TextBox();
		label_0 = new Label();
		SuspendLayout();
		textBox_0.Location = new Point(6, 1);
		textBox_0.Margin = new Padding(4, 3, 4, 3);
		textBox_0.Multiline = true;
		textBox_0.Name = "textBox1";
		textBox_0.ReadOnly = true;
		textBox_0.ScrollBars = ScrollBars.Vertical;
		textBox_0.Size = new Size(923, 507);
		textBox_0.TabIndex = 0;
		textBox_0.Text = componentResourceManager.GetString("textBox1.Text");
		textBox_0.TextChanged += textBox_0_TextChanged;
		label_0.AutoSize = true;
		label_0.Cursor = Cursors.Hand;
		label_0.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Underline, GraphicsUnit.Point, 0);
		label_0.ForeColor = Color.Blue;
		label_0.Location = new Point(335, 512);
		label_0.Margin = new Padding(4, 0, 4, 0);
		label_0.Name = "label1";
		label_0.Size = new Size(138, 13);
		label_0.TabIndex = 1;
		label_0.Text = "http://www.openmoose.net";
		label_0.Click += label_0_Click;
		base.AutoScaleDimensions = new SizeF(7f, 15f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(933, 533);
		base.Controls.Add(label_0);
		base.Controls.Add(textBox_0);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.Margin = new Padding(4, 3, 4, 3);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmAbout";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "About OpenMoose RENATUS";
		base.Load += frmAbout_Load;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
