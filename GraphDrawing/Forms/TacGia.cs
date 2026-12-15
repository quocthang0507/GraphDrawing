using System.Diagnostics;

namespace GraphDrawing;

public partial class TacGia : Form
{
	public TacGia()
	{
		InitializeComponent();
	}

	private void linkLabel1_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
	{
		OpenExternal("https://www.codeproject.com/Articles/20567/Expression-Plotter-Control");
	}

	private void label3_Click(object? sender, EventArgs e)
	{
		OpenExternal("mailto:quocthang_0507@yahoo.com.vn");
	}

	private void label4_Click(object? sender, EventArgs e)
	{
		OpenExternal("mailto:phong_robin@yahoo.com");
	}

	private static void OpenExternal(string target)
	{
		try
		{
			Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Không thể mở liên kết: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
	}
}
