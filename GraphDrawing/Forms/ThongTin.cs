using System.Text.Json;
using GraphLibrary;

namespace GraphDrawing;

public partial class ThongTin : Form
{
	private DoThi? form;
	private bool _isFormatting;

	private readonly Color[] colorLevels =
	[
		Color.Red,
		Color.Green,
		Color.Blue,
		Color.Purple,
		Color.Brown,
		Color.Orange,
		Color.Chocolate,
		Color.Maroon,
		Color.Navy,
		Color.YellowGreen
	];

	private readonly char[] oprsArray = ['+', '-', '*', '/', '^', '%', '(', ')'];

	private static readonly (string Label, string Expr)[] SampleExpressions =
	[
		("Đường thẳng: x", "x"),
		("Parabol: x^2 - 2x - 3", "x^2 - 2x - 3"),
		("Hàm bậc 3: x^3 - 3x", "x^3 - 3x"),
		("Lượng giác: sin(x)", "sin(x)"),
		("Sóng vuông Fourier", "5*(sin(x)+sin(3*x)/3+sin(5*x)/5+sin(7*x)/7+sin(9*x)/9+sin(11*x)/11+sin(13*x)/13)"),
		("Phân thức có tiệm cận: 1/x", "1/x"),
		("Chuông Gauss: exp(-x^2)", "exp(-x^2)"),
		("Polar - Hoa hồng 3 cánh: 4*cos(3*x)", "4*cos(3*x)"),
		("Polar - Cardioid: 2*(1-cos(x))", "2*(1-cos(x))"),
		("Polar - Xoắn ốc: 0.5*x", "0.5*x")
	];

	public ThongTin()
	{
		InitializeComponent();
	}

	#region Events

	private void ThongTin_Load(object? sender, EventArgs e)
	{
		cbxMode.SelectedIndex = 0;
		cbxAngleMode.SelectedIndex = 0;
		nudSensitive.Enabled = false;
		PopulateExps();
		PopulateMenuFuncs();
		PopulateMenuOprs();
		PopulateMenuSamples();
	}

	private void MenuFuncs_DropDownItemClicked(object? sender, ToolStripItemClickedEventArgs e)
	{
		if (e.ClickedItem?.Text is string fn)
		{
			InsertAtCursor(fn + "(");
		}
	}

	private void MenuOprs_DropDownItemClicked(object? sender, ToolStripItemClickedEventArgs e)
	{
		if (e.ClickedItem?.Text is string op)
		{
			InsertAtCursor(op);
		}
	}

	private void MenuSamples_DropDownItemClicked(object? sender, ToolStripItemClickedEventArgs e)
	{
		if (e.ClickedItem?.Tag is string expr)
		{
			txtExpression.Text = expr;
			if (!lstExpressions.Items.Contains(expr))
			{
				lstExpressions.Items.Add(expr);
			}
			if (expr.Contains("4*cos(3*x)") || expr.Contains("2*(1-cos(x))") || expr.Contains("0.5*x"))
			{
				cbxMode.SelectedIndex = 1;
			}
		}
	}

	private void MenuSaveList_Click(object? sender, EventArgs e)
	{
		if (lstExpressions.Items.Count == 0)
		{
			MessageBox.Show("Danh sách biểu thức đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		using var dialog = new SaveFileDialog
		{
			Title = "Lưu danh sách biểu thức",
			Filter = "JSON (*.json)|*.json",
			DefaultExt = "json",
			FileName = "expressions.json"
		};

		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			var list = lstExpressions.Items.Cast<string>().ToList();
			string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(dialog.FileName, json);
			MessageBox.Show("Đã lưu danh sách biểu thức.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}

	private void MenuLoadList_Click(object? sender, EventArgs e)
	{
		using var dialog = new OpenFileDialog
		{
			Title = "Mở danh sách biểu thức",
			Filter = "JSON (*.json)|*.json"
		};

		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			try
			{
				string json = File.ReadAllText(dialog.FileName);
				var list = JsonSerializer.Deserialize<List<string>>(json);
				if (list is not null)
				{
					lstExpressions.Items.Clear();
					foreach (string item in list)
					{
						if (!string.IsNullOrWhiteSpace(item))
						{
							lstExpressions.Items.Add(item);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Không thể đọc tệp JSON: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}

	private void MenuInfo_Click(object? sender, EventArgs e)
	{
		using var frmTacGia = new TacGia();
		frmTacGia.ShowDialog(this);
	}

	private void txtExpression_TextChanged(object? sender, EventArgs e)
	{
		if (_isFormatting)
		{
			return;
		}

		HighlightParentheses();
		UpdateValidationLabel();
	}

	private void btnAdd_Click(object? sender, EventArgs e)
	{
		CheckDuplication();
	}

	private bool CheckDuplication()
	{
		string candidate = txtExpression.Text.Trim();
		if (candidate.Length > 0 && lstExpressions.Items.Contains(candidate))
		{
			MessageBox.Show("Đã có biểu thức này trong danh sách rồi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return false;
		}

		AddExpression();
		lstExpressions.SelectedIndex = -1;
		lstExpressions.Refresh();
		return true;
	}

	private void btnClear_Click(object? sender, EventArgs e)
	{
		lstExpressions.Items.Clear();
	}

	private void btnRemove_Click(object? sender, EventArgs e)
	{
		int index = lstExpressions.SelectedIndex;
		if (index < 0)
		{
			return;
		}

		lstExpressions.Items.RemoveAt(index);
		if (lstExpressions.Items.Count > 0)
		{
			lstExpressions.SelectedIndex = Math.Min(index, lstExpressions.Items.Count - 1);
		}
	}

	private void btnDraw_Click(object? sender, EventArgs e)
	{
		if (nudStartX.Value >= nudEndX.Value)
		{
			MessageBox.Show("Điểm bắt đầu trục X phải nhỏ hơn điểm kết thúc trục X.", "Lỗi phạm vi trục X", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		if (nudStartY.Value >= nudEndY.Value)
		{
			MessageBox.Show("Điểm bắt đầu trục Y phải nhỏ hơn điểm kết thúc trục Y.", "Lỗi phạm vi trục Y", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		if (lstExpressions.Items.Count == 0)
		{
			MessageBox.Show("Vui lòng thêm ít nhất một biểu thức trước khi vẽ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		bool isPolar = cbxMode.SelectedIndex == 1;
		ExpressionHelper.Cartesian = !isPolar;
		ExpressionHelper.Polar = isPolar;
		ExpressionHelper.AngleMode = cbxAngleMode.SelectedIndex == 1 ? AngleMode.Degree : AngleMode.Radian;
		ExpressionHelper.XStartValue = Convert.ToDouble(nudStartX.Value);
		ExpressionHelper.XEndValue = Convert.ToDouble(nudEndX.Value);
		ExpressionHelper.YStartValue = Convert.ToDouble(nudStartY.Value);
		ExpressionHelper.YEndValue = Convert.ToDouble(nudEndY.Value);

		if (form is null || form.IsDisposed)
		{
			form = DoThi.Instance;
			form.Show();
		}

		form.RemoveAllExpressions();
		form.SetRange((double)nudStartX.Value, (double)nudEndX.Value, (double)nudStartY.Value, (double)nudEndY.Value);
		form.SetDivisions((int)axisRatio.Value, (int)axisRatio.Value);
		form.SetPenWidth((int)nudWidthStroke.Value);
		form.SetAngleMode(ExpressionHelper.AngleMode);
		form.SetMode(isPolar ? GraphMode.Polar : GraphMode.Rectangular, (int)nudSensitive.Value);

		ExpressionHelper.Expressions.Clear();
		for (int i = 0; i < lstExpressions.Items.Count; i++)
		{
			string exprText = lstExpressions.Items[i]?.ToString() ?? string.Empty;
			form.AddExpression(exprText, colorLevels[i % colorLevels.Length]);
			ExpressionHelper.Expressions.Add(exprText);
		}

		form.Refresh();
		form.Activate();
	}

	private void cbxMode_SelectedIndexChanged(object? sender, EventArgs e)
	{
		nudSensitive.Enabled = cbxMode.SelectedIndex != 0;
	}

	private void txtExpression_KeyPress(object? sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == (char)Keys.Enter)
		{
			e.Handled = true;
			if (!string.IsNullOrWhiteSpace(txtExpression.Text))
			{
				CheckDuplication();
			}
			return;
		}

		if (char.IsLetter(e.KeyChar))
		{
			int cursorPos = txtExpression.SelectionStart;
			if (cursorPos > 0)
			{
				string currentText = txtExpression.Text;
				int i = cursorPos - 1;
				while (i >= 0 && char.IsLetter(currentText[i]))
				{
					i--;
				}
				i++;
				if (i < cursorPos)
				{
					string word = currentText.Substring(i, cursorPos - i) + e.KeyChar;
					if (Expression.IsSupportedFunction(word))
					{
						txtExpression.SelectedText = e.KeyChar + "(";
						e.Handled = true;
					}
				}
			}
		}
	}

	private void lstExpressions_SelectedIndexChanged(object? sender, EventArgs e)
	{
		if (lstExpressions.SelectedIndex != -1 && lstExpressions.SelectedItem is string selected)
		{
			txtExpression.Text = selected;
		}
	}

	#endregion

	#region Methods

	private void InsertAtCursor(string text)
	{
		int pos = txtExpression.SelectionStart;
		txtExpression.Text = txtExpression.Text.Insert(pos, text);
		txtExpression.SelectionStart = pos + text.Length;
		txtExpression.Focus();
	}

	private void PopulateMenuOprs()
	{
		foreach (char opr in oprsArray)
		{
			menuOprs.DropDownItems.Add(opr.ToString());
		}
	}

	private void PopulateMenuFuncs()
	{
		foreach (string item in Enum.GetNames<EnumFuncs>())
		{
			menuFuncs.DropDownItems.Add(item);
		}
	}

	private void PopulateMenuSamples()
	{
		foreach (var (label, expr) in SampleExpressions)
		{
			var item = new ToolStripMenuItem(label) { Tag = expr };
			menuSamples.DropDownItems.Add(item);
		}
	}

	private void PopulateExps()
	{
		lstExpressions.Items.Add("x");
		lstExpressions.Items.Add("sin(x)");
		lstExpressions.Items.Add("5*(sin(x)+sin(3*x)/3+sin(5*x)/5+sin(7*x)/7+sin(9*x)/9+sin(11*x)/11+sin(13*x)/13)");
	}

	private void HighlightParentheses()
	{
		_isFormatting = true;
		int savedStart = txtExpression.SelectionStart;
		int savedLength = txtExpression.SelectionLength;

		try
		{
			string text = txtExpression.Text;
			txtExpression.SelectAll();
			txtExpression.SelectionColor = SystemColors.WindowText;

			int colorIndex = 0;
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == '(')
				{
					colorIndex = (colorIndex + 1) % colorLevels.Length;
					txtExpression.Select(i, 1);
					txtExpression.SelectionColor = colorLevels[colorIndex];
				}
				else if (text[i] == ')')
				{
					txtExpression.Select(i, 1);
					txtExpression.SelectionColor = colorLevels[colorIndex];
					colorIndex = (colorIndex - 1 + colorLevels.Length) % colorLevels.Length;
				}
			}

			txtExpression.Select(savedStart, savedLength);
			txtExpression.SelectionColor = SystemColors.WindowText;
		}
		finally
		{
			_isFormatting = false;
		}
	}

	private void UpdateValidationLabel()
	{
		string text = txtExpression.Text.Trim();
		if (text.Length == 0)
		{
			lblValidation.ForeColor = Color.DimGray;
			lblValidation.Text = "Hỗ trợ: 2x, sin(x), x^2, pi, e, sqrt(x)...";
			return;
		}

		var expr = new Expression(text);
		if (expr.IsValid)
		{
			lblValidation.ForeColor = Color.ForestGreen;
			lblValidation.Text = "✓ Biểu thức hợp lệ";
		}
		else
		{
			lblValidation.ForeColor = Color.Crimson;
			lblValidation.Text = "✗ " + (expr.ErrorMessage ?? "Biểu thức không hợp lệ");
		}
	}

	private void AddExpression()
	{
		string rawText = txtExpression.Text.Trim();
		if (rawText.Length == 0)
		{
			MessageBox.Show("Bạn không thể thêm biểu thức trống vào danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}

		string expText = CompleteParenthesis(rawText);
		if (lstExpressions.Items.Contains(expText))
		{
			MessageBox.Show("Đã có biểu thức này trong danh sách rồi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		IEvaluatable exp = new Expression(expText);
		if (!exp.IsValid)
		{
			string details = string.IsNullOrEmpty(exp.ErrorMessage) ? "" : $"\nChi tiết: {exp.ErrorMessage}";
			if (MessageBox.Show($"Biểu thức không hợp lệ!{details}\nBạn vẫn muốn thêm nó vào danh sách?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
			{
				return;
			}
		}

		lstExpressions.Items.Add(expText);
		txtExpression.Text = string.Empty;
	}

	private static string CompleteParenthesis(string exp)
	{
		int p = 0;
		for (int i = 0; i < exp.Length; i++)
		{
			if (exp[i] == '(')
			{
				p++;
			}
			else if (exp[i] == ')')
			{
				p--;
			}
		}

		return p > 0 ? exp.PadRight(exp.Length + p, ')') : exp;
	}

	#endregion
}
