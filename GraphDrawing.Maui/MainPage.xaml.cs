using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using GraphDrawing.Maui.Drawing;
using GraphDrawing.Maui.Models;
using GraphLibrary;

namespace GraphDrawing.Maui;

public partial class MainPage : ContentPage
{
	private readonly ObservableCollection<PlottedExpressionItem> _items = [];
	private readonly ObservableCollection<ValueTableDisplayRow> _tableRows = [];
	private readonly GraphDrawable _drawable = new();

	private List<ValueTableRow> _rawTableRows = [];
	private Expression? _lastTableExpression;
	private double _lastPanX;
	private double _lastPanY;
	private bool _isInitializing = true;

	private static readonly (string Label, string Expr, bool IsPolar)[] SampleExpressions =
	[
		("Đường thẳng: x", "x", false),
		("Parabol: x^2 - 2x - 3", "x^2 - 2x - 3", false),
		("Hàm bậc 3: x^3 - 3x", "x^3 - 3x", false),
		("Lượng giác: sin(x)", "sin(x)", false),
		("Sóng vuông Fourier", "5*(sin(x)+sin(3*x)/3+sin(5*x)/5+sin(7*x)/7+sin(9*x)/9+sin(11*x)/11+sin(13*x)/13)", false),
		("Phân thức có tiệm cận: 1/x", "1/x", false),
		("Chuông Gauss: exp(-x^2)", "exp(-x^2)", false),
		("Polar - Hoa hồng 3 cánh: 4*cos(3*x)", "4*cos(3*x)", true),
		("Polar - Cardioid: 2*(1-cos(x))", "2*(1-cos(x))", true),
		("Polar - Xoắn ốc: 0.5*x", "0.5*x", true)
	];

	public MainPage()
	{
		InitializeComponent();

		_drawable.Items = _items;
		GraphCanvas.Drawable = _drawable;
		ExpressionsCollection.ItemsSource = _items;
		ValueTableCollection.ItemsSource = _tableRows;

		SamplePicker.ItemsSource = SampleExpressions.Select(s => s.Label).ToList();
		ModePicker.SelectedIndex = 0;
		AngleModePicker.SelectedIndex = 0;

		AddInitialExpression("x");
		AddInitialExpression("sin(x)");
		AddInitialExpression("x^2 - 2x - 3");

		_isInitializing = false;
		RefreshAnalysisPickers();
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void AddInitialExpression(string text)
	{
		var color = PlottedExpressionItem.Palette[_items.Count % PlottedExpressionItem.Palette.Length];
		_items.Add(new PlottedExpressionItem(new Expression(text), color));
	}

	private void RefreshAnalysisPickers()
	{
		var exprTexts = _items.Select(i => i.DisplayText).ToList();

		AnalyzeFunc1Picker.ItemsSource = exprTexts;
		TableFuncPicker.ItemsSource = exprTexts;

		var func2Options = new List<string> { "(Không chọn)" };
		func2Options.AddRange(exprTexts);
		AnalyzeFunc2Picker.ItemsSource = func2Options;

		if (exprTexts.Count > 0)
		{
			AnalyzeFunc1Picker.SelectedIndex = 0;
			TableFuncPicker.SelectedIndex = 0;
		}
		AnalyzeFunc2Picker.SelectedIndex = 0;
	}

	private void UpdateRangeEntries()
	{
		XMinEntry.Text = Math.Round(_drawable.ForwardX - _drawable.ScaleX, 3).ToString(CultureInfo.InvariantCulture);
		XMaxEntry.Text = Math.Round(_drawable.ForwardX + _drawable.ScaleX, 3).ToString(CultureInfo.InvariantCulture);
		YMinEntry.Text = Math.Round(_drawable.ForwardY - _drawable.ScaleY, 3).ToString(CultureInfo.InvariantCulture);
		YMaxEntry.Text = Math.Round(_drawable.ForwardY + _drawable.ScaleY, 3).ToString(CultureInfo.InvariantCulture);
	}

	private void OnExprTextChanged(object? sender, TextChangedEventArgs e)
	{
		string text = e.NewTextValue?.Trim() ?? string.Empty;
		if (text.Length == 0)
		{
			ValidationLabel.Text = "Hỗ trợ: 2x, sin(x), x^2, pi, e, sqrt(x)...";
			ValidationLabel.TextColor = Color.FromArgb("#64748B");
			return;
		}

		var expr = new Expression(text);
		if (expr.IsValid)
		{
			ValidationLabel.Text = "✓ Biểu thức hợp lệ";
			ValidationLabel.TextColor = Color.FromArgb("#15803D");
		}
		else
		{
			ValidationLabel.Text = "✗ " + (expr.ErrorMessage ?? "Biểu thức không hợp lệ");
			ValidationLabel.TextColor = Color.FromArgb("#DC2626");
		}
	}

	private async void OnAddExprClicked(object? sender, EventArgs e)
	{
		string text = ExprEntry.Text?.Trim() ?? string.Empty;
		if (text.Length == 0)
		{
			return;
		}

		if (_items.Any(i => i.DisplayText.Equals(text, StringComparison.OrdinalIgnoreCase)))
		{
			await DisplayAlertAsync("Thông báo", "Biểu thức này đã có trong danh sách.", "OK");
			return;
		}

		var expr = new Expression(text);
		if (!expr.IsValid)
		{
			bool addAnyway = await DisplayAlertAsync(
				"Lỗi cú pháp",
				$"Biểu thức không hợp lệ: {expr.ErrorMessage}\nBạn vẫn muốn thêm vào danh sách?",
				"Vẫn thêm",
				"Hủy");
			if (!addAnyway)
			{
				return;
			}
		}

		var color = PlottedExpressionItem.Palette[_items.Count % PlottedExpressionItem.Palette.Length];
		_items.Add(new PlottedExpressionItem(expr, color));
		ExprEntry.Text = string.Empty;
		RefreshAnalysisPickers();
		GraphCanvas.Invalidate();
	}

	private void OnSampleSelected(object? sender, EventArgs e)
	{
		int idx = SamplePicker.SelectedIndex;
		if (idx < 0 || idx >= SampleExpressions.Length)
		{
			return;
		}

		var (_, exprText, isPolar) = SampleExpressions[idx];
		ExprEntry.Text = exprText;

		if (!_items.Any(i => i.DisplayText.Equals(exprText, StringComparison.OrdinalIgnoreCase)))
		{
			var color = PlottedExpressionItem.Palette[_items.Count % PlottedExpressionItem.Palette.Length];
			_items.Add(new PlottedExpressionItem(new Expression(exprText), color));
			RefreshAnalysisPickers();
		}

		ModePicker.SelectedIndex = isPolar ? 1 : 0;
		GraphCanvas.Invalidate();
	}

	private void OnClearAllClicked(object? sender, EventArgs e)
	{
		_items.Clear();
		RefreshAnalysisPickers();
		GraphCanvas.Invalidate();
	}

	private void OnExpressionVisibilityChanged(object? sender, CheckedChangedEventArgs e)
	{
		if (!_isInitializing)
		{
			GraphCanvas.Invalidate();
		}
	}

	private void OnCycleColorClicked(object? sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: PlottedExpressionItem item })
		{
			item.CycleColor();
			GraphCanvas.Invalidate();
		}
	}

	private void OnToggleDerivativeClicked(object? sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: PlottedExpressionItem item })
		{
			item.ShowDerivative = !item.ShowDerivative;
			GraphCanvas.Invalidate();
		}
	}

	private void OnRemoveExpressionClicked(object? sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: PlottedExpressionItem item })
		{
			_items.Remove(item);
			RefreshAnalysisPickers();
			GraphCanvas.Invalidate();
		}
	}

	private void OnModeChanged(object? sender, EventArgs e)
	{
		if (_isInitializing)
		{
			return;
		}

		_drawable.IsPolar = ModePicker.SelectedIndex == 1;
		GraphCanvas.Invalidate();
	}

	private void OnAngleModeChanged(object? sender, EventArgs e)
	{
		if (_isInitializing)
		{
			return;
		}

		_drawable.AngleMode = AngleModePicker.SelectedIndex == 1 ? AngleMode.Degree : AngleMode.Radian;
		ExpressionHelper.AngleMode = _drawable.AngleMode;
		GraphCanvas.Invalidate();
	}

	private async void OnApplyRangeClicked(object? sender, EventArgs e)
	{
		if (!TryParseDouble(XMinEntry.Text, out double minX) ||
			!TryParseDouble(XMaxEntry.Text, out double maxX) ||
			!TryParseDouble(YMinEntry.Text, out double minY) ||
			!TryParseDouble(YMaxEntry.Text, out double maxY))
		{
			await DisplayAlertAsync("Lỗi nhập liệu", "Vui lòng nhập số hợp lệ cho các giới hạn trục.", "OK");
			return;
		}

		if (minX >= maxX || minY >= maxY)
		{
			await DisplayAlertAsync("Lỗi phạm vi", "Giá trị min phải nhỏ hơn giá trị max trên cả hai trục.", "OK");
			return;
		}

		_drawable.SetRange(minX, maxX, minY, maxY);
		GraphCanvas.Invalidate();
	}

	private void OnPenWidthChanged(object? sender, ValueChangedEventArgs e)
	{
		float width = (float)Math.Round(e.NewValue, 1);
		PenWidthLabel.Text = $"{width:0.#} px";
		if (!_isInitializing)
		{
			_drawable.PenWidth = width;
			GraphCanvas.Invalidate();
		}
	}

	private void OnDisplayOptionToggled(object? sender, ToggledEventArgs e)
	{
		if (_isInitializing)
		{
			return;
		}

		_drawable.ShowGrid = GridSwitch.IsToggled;
		_drawable.ShowLegend = LegendSwitch.IsToggled;
		_drawable.ShowCrosshair = CrosshairSwitch.IsToggled;
		GraphCanvas.Invalidate();
	}

	private void OnZoomInClicked(object? sender, EventArgs e)
	{
		_drawable.Zoom(0.75, 0.75);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnZoomOutClicked(object? sender, EventArgs e)
	{
		_drawable.Zoom(1.0 / 0.75, 1.0 / 0.75);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnZoomInXClicked(object? sender, EventArgs e)
	{
		_drawable.Zoom(0.75, 1.0);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnZoomOutXClicked(object? sender, EventArgs e)
	{
		_drawable.Zoom(1.0 / 0.75, 1.0);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnZoomInYClicked(object? sender, EventArgs e)
	{
		_drawable.Zoom(1.0, 0.75);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnZoomOutYClicked(object? sender, EventArgs e)
	{
		_drawable.Zoom(1.0, 1.0 / 0.75);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnPanLeftClicked(object? sender, EventArgs e)
	{
		_drawable.MoveByDivisions(-1, 0);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnPanRightClicked(object? sender, EventArgs e)
	{
		_drawable.MoveByDivisions(1, 0);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnPanUpClicked(object? sender, EventArgs e)
	{
		_drawable.MoveByDivisions(0, 1);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnPanDownClicked(object? sender, EventArgs e)
	{
		_drawable.MoveByDivisions(0, -1);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnResetOriginClicked(object? sender, EventArgs e)
	{
		_drawable.ResetOrigin();
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnRestoreDefaultsClicked(object? sender, EventArgs e)
	{
		_drawable.RestoreDefaults();
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	private void OnToggleGridToolbarClicked(object? sender, EventArgs e)
	{
		GridSwitch.IsToggled = !GridSwitch.IsToggled;
	}

	private void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
	{
		var pos = e.GetPosition(GraphCanvas);
		if (pos is null)
		{
			return;
		}

		var pt = new PointF((float)pos.Value.X, (float)pos.Value.Y);
		_drawable.HoverPoint = pt;

		var rect = new RectF(0, 0, (float)GraphCanvas.Width, (float)GraphCanvas.Height);
		var (gx, gy) = _drawable.ScreenToGraph(pt, rect);

		if (_drawable.IsPolar)
		{
			double r = GraphLibrary.Expression.GetR(gx, gy);
			double theta = GraphLibrary.Expression.GetTheta(gx, gy);
			if (_drawable.AngleMode == AngleMode.Degree)
			{
				theta = theta * 180.0 / Math.PI;
			}
			StatusCoordLabel.Text = $"r = {Math.Round(r, 3)}, θ = {Math.Round(theta, 3)}";
		}
		else
		{
			var firstVisible = _items.FirstOrDefault(i => i.IsVisible && i.IsValid);
			string fxInfo = string.Empty;
			if (firstVisible is not null)
			{
				double fx = firstVisible.Expression.Evaluate(gx, _drawable.AngleMode);
				fxInfo = double.IsFinite(fx)
					? $" | f(x) = {Math.Round(fx, 4)}"
					: " | f(x) = Không xác định";
			}
			StatusCoordLabel.Text = $"({Math.Round(gx, 3)}, {Math.Round(gy, 3)}){fxInfo}";
		}

		if (_drawable.ShowCrosshair)
		{
			GraphCanvas.Invalidate();
		}
	}

	private void OnCanvasPointerExited(object? sender, PointerEventArgs e)
	{
		_drawable.HoverPoint = null;
		StatusCoordLabel.Text = "Di chuột lên đồ thị để xem tọa độ";
		if (_drawable.ShowCrosshair)
		{
			GraphCanvas.Invalidate();
		}
	}

	private void OnCanvasPanUpdated(object? sender, PanUpdatedEventArgs e)
	{
		switch (e.StatusType)
		{
			case GestureStatus.Started:
				_lastPanX = 0;
				_lastPanY = 0;
				break;
			case GestureStatus.Running:
			{
				float dx = (float)(e.TotalX - _lastPanX);
				float dy = (float)(e.TotalY - _lastPanY);
				_lastPanX = e.TotalX;
				_lastPanY = e.TotalY;

				var rect = new RectF(0, 0, (float)GraphCanvas.Width, (float)GraphCanvas.Height);
				_drawable.PanByPixels(dx, dy, rect);
				UpdateRangeEntries();
				GraphCanvas.Invalidate();
				break;
			}
		}
	}

	private void OnShowAnalyzeTabClicked(object? sender, EventArgs e)
	{
		AnalyzePanel.IsVisible = true;
		TablePanel.IsVisible = false;
		TabAnalyzeButton.BackgroundColor = Color.FromArgb("#2563EB");
		TabAnalyzeButton.TextColor = Colors.White;
		TabTableButton.BackgroundColor = Color.FromArgb("#E2E8F0");
		TabTableButton.TextColor = Color.FromArgb("#0F172A");
	}

	private void OnShowTableTabClicked(object? sender, EventArgs e)
	{
		AnalyzePanel.IsVisible = false;
		TablePanel.IsVisible = true;
		TabTableButton.BackgroundColor = Color.FromArgb("#2563EB");
		TabTableButton.TextColor = Colors.White;
		TabAnalyzeButton.BackgroundColor = Color.FromArgb("#E2E8F0");
		TabAnalyzeButton.TextColor = Color.FromArgb("#0F172A");
	}

	private async void OnRunAnalysisClicked(object? sender, EventArgs e)
	{
		if (AnalyzeFunc1Picker.SelectedItem is not string fText)
		{
			await DisplayAlertAsync("Thông báo", "Chưa có biểu thức để phân tích.", "OK");
			return;
		}

		if (!TryParseDouble(AnalyzeAEntry.Text, out double a) ||
			!TryParseDouble(AnalyzeBEntry.Text, out double b) ||
			!TryParseDouble(AnalyzeX0Entry.Text, out double x0) ||
			a >= b)
		{
			await DisplayAlertAsync("Lỗi khoảng", "Vui lòng nhập a < b và x₀ hợp lệ.", "OK");
			return;
		}

		var f = new Expression(fText);
		if (!f.IsValid)
		{
			await DisplayAlertAsync("Lỗi cú pháp", f.ErrorMessage ?? "Biểu thức f(x) không hợp lệ.", "OK");
			return;
		}

		var mode = _drawable.AngleMode;
		var sb = new StringBuilder();
		sb.AppendLine($"f(x) = {f.ExpressionText}");
		sb.AppendLine($"f({x0:G5}) = {FormatVal(f.Evaluate(x0, mode))}");
		sb.AppendLine($"f'({x0:G5}) = {FormatVal(GraphAnalyzer.NumericalDerivative(f, x0, mode))}");
		sb.AppendLine($"∫[{a:G4}, {b:G4}] ≈ {FormatVal(GraphAnalyzer.NumericalIntegral(f, a, b, mode))}");

		var roots = GraphAnalyzer.FindRoots(f, a, b, mode);
		sb.AppendLine(roots.Count == 0
			? "Nghiệm: Không tìm thấy"
			: "Nghiệm: " + string.Join(", ", roots.Select(r => Math.Round(r, 4).ToString("G6"))));

		var extrema = GraphAnalyzer.FindExtrema(f, a, b, mode);
		if (extrema.Count == 0)
		{
			sb.AppendLine("Cực trị: Không tìm thấy");
		}
		else
		{
			sb.AppendLine("Cực trị:");
			foreach (var pt in extrema)
			{
				string kind = pt.Kind == ExtremumKind.LocalMaximum ? "CĐ" : "CT";
				sb.AppendLine($"  {kind}: ({Math.Round(pt.X, 4):G6}, {Math.Round(pt.Y, 4):G6})");
			}
		}

		if (AnalyzeFunc2Picker.SelectedIndex > 0 && AnalyzeFunc2Picker.SelectedItem is string gText)
		{
			var g = new Expression(gText);
			if (g.IsValid)
			{
				var inters = GraphAnalyzer.FindIntersections(f, g, a, b, mode);
				sb.AppendLine(inters.Count == 0
					? $"Giao với {gText}: Không có"
					: $"Giao với {gText}: " + string.Join("; ", inters.Select(p => $"({Math.Round(p.X, 4):G6}, {Math.Round(p.Y, 4):G6})")));
			}
		}

		AnalysisResultEditor.Text = sb.ToString();
	}

	private async void OnGenerateTableClicked(object? sender, EventArgs e)
	{
		if (TableFuncPicker.SelectedItem is not string fText)
		{
			await DisplayAlertAsync("Thông báo", "Chưa có biểu thức để tạo bảng giá trị.", "OK");
			return;
		}

		if (!TryParseDouble(TableStartEntry.Text, out double startX) ||
			!TryParseDouble(TableEndEntry.Text, out double endX) ||
			!TryParseDouble(TableStepEntry.Text, out double step) ||
			startX > endX || step <= 0)
		{
			await DisplayAlertAsync("Lỗi tham số", "Hãy nhập Từ X <= Đến X và Bước > 0.", "OK");
			return;
		}

		var expr = new Expression(fText);
		if (!expr.IsValid)
		{
			await DisplayAlertAsync("Lỗi cú pháp", expr.ErrorMessage ?? "Biểu thức không hợp lệ.", "OK");
			return;
		}

		_lastTableExpression = expr;
		_rawTableRows = GraphAnalyzer.GenerateValueTable(expr, startX, endX, step, _drawable.AngleMode);

		_tableRows.Clear();
		foreach (var row in _rawTableRows)
		{
			string xText = Math.Round(row.X, 6).ToString("G8");
			string yText = double.IsFinite(row.Y)
				? Math.Round(row.Y, 6).ToString("G8")
				: "Không xác định";
			_tableRows.Add(new ValueTableDisplayRow(xText, yText));
		}
	}

	private async void OnExportCsvClicked(object? sender, EventArgs e)
	{
		if (_lastTableExpression is null || _rawTableRows.Count == 0)
		{
			OnGenerateTableClicked(sender, e);
		}

		if (_lastTableExpression is null || _rawTableRows.Count == 0)
		{
			return;
		}

		string docsDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		if (string.IsNullOrWhiteSpace(docsDir))
		{
			docsDir = FileSystem.Current.AppDataDirectory;
		}
		string filePath = Path.Combine(docsDir, $"GraphDrawing_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
		GraphAnalyzer.ExportValueTableToCsv(filePath, _lastTableExpression, _rawTableRows);
		await DisplayAlertAsync("Xuất CSV thành công", $"Đã lưu bảng giá trị tại:\n{filePath}", "OK");
	}

	private static bool TryParseDouble(string? text, out double value) =>
		double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);

	private static string FormatVal(double v) =>
		double.IsFinite(v) ? Math.Round(v, 6).ToString("G8") : "Không xác định";
}
