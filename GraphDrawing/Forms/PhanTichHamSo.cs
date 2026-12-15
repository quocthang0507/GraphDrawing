using System.Text;
using GraphLibrary;

namespace GraphDrawing;

public partial class PhanTichHamSo : Form
{
	public PhanTichHamSo()
	{
		InitializeComponent();
	}

	private void PhanTichHamSo_Load(object? sender, EventArgs e)
	{
		cbxExpr1.Items.Clear();
		cbxExpr2.Items.Clear();
		cbxExpr2.Items.Add("(Không chọn)");

		foreach (string expr in ExpressionHelper.Expressions)
		{
			cbxExpr1.Items.Add(expr);
			cbxExpr2.Items.Add(expr);
		}

		if (cbxExpr1.Items.Count > 0)
		{
			cbxExpr1.SelectedIndex = 0;
		}
		cbxExpr2.SelectedIndex = 0;

		nudFrom.Value = ClampNumeric(nudFrom, (decimal)ExpressionHelper.XStartValue);
		nudTo.Value = ClampNumeric(nudTo, (decimal)ExpressionHelper.XEndValue);
		chkDegree.Checked = ExpressionHelper.AngleMode == AngleMode.Degree;
	}

	private void btnAnalyze_Click(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(cbxExpr1.Text))
		{
			MessageBox.Show("Chưa có biểu thức để phân tích.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		double a = (double)nudFrom.Value;
		double b = (double)nudTo.Value;
		if (a >= b)
		{
			MessageBox.Show("Giá trị 'Khoảng a' phải nhỏ hơn 'đến b'.", "Lỗi khoảng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		var f = new Expression(cbxExpr1.Text);
		if (!f.IsValid)
		{
			MessageBox.Show($"Biểu thức f(x) không hợp lệ: {f.ErrorMessage}", "Lỗi cú pháp", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}

		AngleMode mode = chkDegree.Checked ? AngleMode.Degree : AngleMode.Radian;
		double x0 = (double)nudX0.Value;

		var sb = new StringBuilder();
		sb.AppendLine($"f(x) = {f.ExpressionText}  (Đơn vị góc: {(mode == AngleMode.Degree ? "Độ" : "Radian")})");
		sb.AppendLine(new string('-', 56));

		double fx0 = f.Evaluate(x0, mode);
		double dfx0 = GraphAnalyzer.NumericalDerivative(f, x0, mode);
		sb.AppendLine($"• Tại x₀ = {x0:G6}:");
		sb.AppendLine($"    f(x₀)  = {FormatNumber(fx0)}");
		sb.AppendLine($"    f'(x₀) = {FormatNumber(dfx0)}");

		double integral = GraphAnalyzer.NumericalIntegral(f, a, b, mode);
		sb.AppendLine($"• Tích phân ∫[{a:G4}, {b:G4}] f(x)dx ≈ {FormatNumber(integral)}");

		var roots = GraphAnalyzer.FindRoots(f, a, b, mode);
		sb.AppendLine($"• Nghiệm f(x) = 0 trong [{a:G4}, {b:G4}] ({roots.Count}):");
		if (roots.Count == 0)
		{
			sb.AppendLine("    Không tìm thấy nghiệm.");
		}
		else
		{
			sb.AppendLine("    x ≈ " + string.Join(", ", roots.Select(r => Math.Round(r, 5).ToString("G6"))));
		}

		var extrema = GraphAnalyzer.FindExtrema(f, a, b, mode);
		sb.AppendLine($"• Cực trị địa phương trong ({a:G4}, {b:G4}) ({extrema.Count}):");
		if (extrema.Count == 0)
		{
			sb.AppendLine("    Không tìm thấy cực trị.");
		}
		else
		{
			foreach (var pt in extrema)
			{
				string kindLabel = pt.Kind == ExtremumKind.LocalMaximum ? "Cực đại" : "Cực tiểu";
				sb.AppendLine($"    {kindLabel}: ({Math.Round(pt.X, 5):G6}, {Math.Round(pt.Y, 5):G6})");
			}
		}

		if (cbxExpr2.SelectedIndex > 0 && !string.IsNullOrWhiteSpace(cbxExpr2.Text))
		{
			var g = new Expression(cbxExpr2.Text);
			if (g.IsValid)
			{
				var intersections = GraphAnalyzer.FindIntersections(f, g, a, b, mode);
				sb.AppendLine($"• Giao điểm với g(x) = {g.ExpressionText} ({intersections.Count}):");
				if (intersections.Count == 0)
				{
					sb.AppendLine("    Không tìm thấy giao điểm.");
				}
				else
				{
					foreach (var pt in intersections)
					{
						sb.AppendLine($"    ({Math.Round(pt.X, 5):G6}, {Math.Round(pt.Y, 5):G6})");
					}
				}
			}
		}

		txtResults.Text = sb.ToString();
	}

	private void btnPlotDerivative_Click(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(cbxExpr1.Text))
		{
			return;
		}

		var source = new Expression(cbxExpr1.Text);
		if (!source.IsValid)
		{
			MessageBox.Show($"Biểu thức không hợp lệ: {source.ErrorMessage}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}

		var derivative = new DerivativeExpression(source);
		DoThi.Instance.expPlotter.AddExpression(derivative, Color.DarkCyan, true);
		DoThi.Instance.expPlotter.Refresh();
		MessageBox.Show($"Đã thêm đồ thị đạo hàm {derivative.ExpressionText} lên màn hình.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	private void btnClose_Click(object? sender, EventArgs e) => Close();

	private static string FormatNumber(double value) =>
		double.IsFinite(value) ? Math.Round(value, 6).ToString("G8") : "Không xác định";

	private static decimal ClampNumeric(NumericUpDown nud, decimal value) =>
		Math.Min(nud.Maximum, Math.Max(nud.Minimum, value));
}
