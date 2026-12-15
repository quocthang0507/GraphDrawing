using GraphLibrary;

namespace GraphDrawing;

public partial class ThayDoiDoThi : Form
{
	public ThayDoiDoThi()
	{
		InitializeComponent();
	}

	private void ThayDoiDoThi_Load(object? sender, EventArgs e)
	{
		ReloadList();
	}

	private void ReloadList()
	{
		clbExpressions.Items.Clear();
		var plotter = DoThi.Instance.expPlotter;
		for (int i = 0; i < plotter.ExpressionCount; i++)
		{
			clbExpressions.Items.Add(plotter.GetExpression(i).ExpressionText, plotter.GetExpressionVisibility(i));
		}
	}

	private void btnOK_Click(object? sender, EventArgs e)
	{
		try
		{
			var plotter = DoThi.Instance.expPlotter;
			for (int i = 0; i < clbExpressions.Items.Count && i < plotter.ExpressionCount; i++)
			{
				plotter.SetExpressionVisibility(i, clbExpressions.GetItemChecked(i));
			}
			plotter.Refresh();
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void btnChangeColor_Click(object? sender, EventArgs e)
	{
		int index = clbExpressions.SelectedIndex;
		if (index < 0 || index >= DoThi.Instance.expPlotter.ExpressionCount)
		{
			MessageBox.Show("Hãy chọn một biểu thức trong danh sách để đổi màu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		var plotter = DoThi.Instance.expPlotter;
		using var dialog = new ColorDialog
		{
			Color = plotter.GetExpressionColor(index),
			FullOpen = true
		};

		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			plotter.SetExpressionColor(index, dialog.Color);
			plotter.Refresh();
		}
	}

	private void btnAddDerivative_Click(object? sender, EventArgs e)
	{
		int index = clbExpressions.SelectedIndex;
		if (index < 0 || index >= DoThi.Instance.expPlotter.ExpressionCount)
		{
			MessageBox.Show("Hãy chọn một biểu thức để vẽ đạo hàm f'(x).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		var plotter = DoThi.Instance.expPlotter;
		var source = plotter.GetExpression(index);
		var deriv = new DerivativeExpression(source);
		Color baseColor = plotter.GetExpressionColor(index);
		Color derivColor = Color.FromArgb(255, (baseColor.R + 90) % 256, (baseColor.G + 140) % 256, (baseColor.B + 180) % 256);

		plotter.AddExpression(deriv, derivColor, true);
		plotter.Refresh();
		ReloadList();
	}

	private void btnExit_Click(object? sender, EventArgs e) => Close();
}
