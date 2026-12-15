using GraphLibrary;

namespace GraphDrawing;

public partial class BangGiaTri : Form
{
	private List<ValueTableRow> _currentRows = [];
	private Expression? _currentExpression;

	public BangGiaTri()
	{
		InitializeComponent();
	}

	private void BangGiaTri_Load(object? sender, EventArgs e)
	{
		cbxExpressions.Items.Clear();
		foreach (string expr in ExpressionHelper.Expressions)
		{
			cbxExpressions.Items.Add(expr);
		}
		if (cbxExpressions.Items.Count > 0)
		{
			cbxExpressions.SelectedIndex = 0;
		}

		nudStart.Value = ClampNumeric(nudStart, (decimal)ExpressionHelper.XStartValue);
		nudEnd.Value = ClampNumeric(nudEnd, (decimal)ExpressionHelper.XEndValue);
		nudStep.Value = 1m;

		if (ExpressionHelper.AngleMode == AngleMode.Degree)
		{
			rdbDegree.Checked = true;
		}
		else
		{
			rdbRadian.Checked = true;
		}
	}

	private void btnDong_Click(object? sender, EventArgs e) => Close();

	private void btnXem_Click(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(cbxExpressions.Text))
		{
			MessageBox.Show("Chưa có biểu thức để tính bảng giá trị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		double startX = (double)nudStart.Value;
		double endX = (double)nudEnd.Value;
		double step = (double)nudStep.Value;

		if (startX > endX)
		{
			MessageBox.Show("Giá trị 'Từ X' phải nhỏ hơn hoặc bằng 'Đến X'.", "Lỗi khoảng giá trị", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		var expression = new Expression(cbxExpressions.Text);
		if (!expression.IsValid)
		{
			MessageBox.Show($"Biểu thức không hợp lệ: {expression.ErrorMessage}", "Lỗi cú pháp", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}

		AngleMode mode = rdbDegree.Checked ? AngleMode.Degree : AngleMode.Radian;
		_currentExpression = expression;
		_currentRows = GraphAnalyzer.GenerateValueTable(expression, startX, endX, step, mode);

		lstValues.BeginUpdate();
		try
		{
			lstValues.Items.Clear();
			foreach (var row in _currentRows)
			{
				var lvi = new ListViewItem(Math.Round(row.X, 6).ToString("G10"));
				string yText = double.IsFinite(row.Y)
					? Math.Round(row.Y, 6).ToString("G10")
					: "Không xác định";
				lvi.SubItems.Add(yText);
				lstValues.Items.Add(lvi);
			}
		}
		finally
		{
			lstValues.EndUpdate();
		}
	}

	private void btnExportCsv_Click(object? sender, EventArgs e)
	{
		if (_currentExpression is null || _currentRows.Count == 0)
		{
			btnXem_Click(sender, e);
		}

		if (_currentExpression is null || _currentRows.Count == 0)
		{
			return;
		}

		using var dialog = new SaveFileDialog
		{
			Title = "Xuất bảng giá trị ra CSV",
			Filter = "CSV (*.csv)|*.csv",
			DefaultExt = "csv",
			FileName = $"BangGiaTri_{DateTime.Now:ddMMyyHHmmss}.csv"
		};

		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			GraphAnalyzer.ExportValueTableToCsv(dialog.FileName, _currentExpression, _currentRows);
			MessageBox.Show($"Đã xuất bảng giá trị tới {dialog.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}

	private static decimal ClampNumeric(NumericUpDown nud, decimal value) =>
		Math.Min(nud.Maximum, Math.Max(nud.Minimum, value));
}
