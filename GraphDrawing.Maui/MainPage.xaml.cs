using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using GraphDrawing.Maui.Drawing;
using GraphDrawing.Maui.Models;
using GraphLibrary;

namespace GraphDrawing.Maui;

public partial class MainPage : ContentPage
{
	private const string DefaultHintText = "Kéo để di chuyển • Nhấp đúp để zoom • Chụm để phóng to/thu nhỏ";

	private readonly ObservableCollection<PlottedExpressionItem> _items = [];
	private readonly ObservableCollection<ValueTableDisplayRow> _tableRows = [];
	private readonly GraphDrawable _drawable = new();

	private List<ValueTableRow> _rawTableRows = [];
	private Expression? _lastTableExpression;
	private PlottedExpressionItem? _editingItem;

	private double _lastPanX;
	private double _lastPanY;
	private bool _isInitializing = true;
	private bool _isSidebarCollapsed;
	private bool _isDarkTheme;
	private int _activeSidebarTab;
	private int _toastVersion;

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
		UpdateSidebarTabStyles();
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

	private async void ShowToast(string message)
	{
		int version = ++_toastVersion;
		StatusToastLabel.Text = message;
		StatusToastLabel.TextColor = _isDarkTheme ? Color.FromArgb("#38BDF8") : Color.FromArgb("#0284C7");

		await Task.Delay(3500);
		if (version == _toastVersion)
		{
			StatusToastLabel.Text = DefaultHintText;
			StatusToastLabel.TextColor = _isDarkTheme ? Color.FromArgb("#94A3B8") : Color.FromArgb("#64748B");
		}
	}

	#region Theme & Sidebar Tabs

	private void OnToggleThemeClicked(object? sender, EventArgs e)
	{
		_isDarkTheme = !_isDarkTheme;
		_drawable.IsDarkTheme = _isDarkTheme;

		if (Application.Current is not null)
		{
			Application.Current.UserAppTheme = _isDarkTheme ? AppTheme.Dark : AppTheme.Light;
		}

		ThemeToggleButton.Text = _isDarkTheme ? "☀️ Sáng" : "🌙 Tối";
		UpdateSidebarTabStyles();
		GraphCanvas.Invalidate();
		ShowToast(_isDarkTheme ? "Đã chuyển sang giao diện tối" : "Đã chuyển sang giao diện sáng");
	}

	private void OnToggleSidebarClicked(object? sender, EventArgs e)
	{
		_isSidebarCollapsed = !_isSidebarCollapsed;
		MainGrid.ColumnDefinitions[0].Width = new GridLength(_isSidebarCollapsed ? 0 : 375);
		SidebarBorder.IsVisible = !_isSidebarCollapsed;
		ToggleSidebarBtn.Text = _isSidebarCollapsed ? "▶" : "◀";
		GraphCanvas.Invalidate();
	}

	private void OnTabGraphClicked(object? sender, EventArgs e) => SetActiveSidebarTab(0);
	private void OnTabToolsClicked(object? sender, EventArgs e) => SetActiveSidebarTab(1);
	private void OnTabSettingsClicked(object? sender, EventArgs e) => SetActiveSidebarTab(2);

	private void SetActiveSidebarTab(int index)
	{
		_activeSidebarTab = index;
		GraphTabPanel.IsVisible = index == 0;
		ToolsTabPanel.IsVisible = index == 1;
		SettingsTabPanel.IsVisible = index == 2;
		UpdateSidebarTabStyles();
	}

	private void UpdateSidebarTabStyles()
	{
		Color activeBg = _isDarkTheme ? Color.FromArgb("#334155") : Colors.White;
		Color activeText = _isDarkTheme ? Color.FromArgb("#F8FAFC") : Color.FromArgb("#0F172A");
		Color inactiveText = _isDarkTheme ? Color.FromArgb("#94A3B8") : Color.FromArgb("#475569");

		Button[] tabs = [TabGraphBtn, TabToolsBtn, TabSettingsBtn];
		for (int i = 0; i < tabs.Length; i++)
		{
			bool active = i == _activeSidebarTab;
			tabs[i].BackgroundColor = active ? activeBg : Colors.Transparent;
			tabs[i].TextColor = active ? activeText : inactiveText;
			tabs[i].FontAttributes = active ? FontAttributes.Bold : FontAttributes.None;
		}
	}

	#endregion

	#region Expression Entry, Quick Keypad & List Management

	private void OnExprTextChanged(object? sender, TextChangedEventArgs e)
	{
		string text = e.NewTextValue?.Trim() ?? string.Empty;
		if (text.Length == 0)
		{
			ValidationLabel.Text = "Hỗ trợ: 2x, sin(x), x^2, pi, e, sqrt(x)...";
			ValidationLabel.TextColor = _isDarkTheme ? Color.FromArgb("#94A3B8") : Color.FromArgb("#64748B");
			_drawable.PreviewExpression = null;
			if (!_isInitializing)
			{
				GraphCanvas.Invalidate();
			}
			return;
		}

		var expr = new Expression(text);
		if (expr.IsValid)
		{
			ValidationLabel.Text = "✓ Biểu thức hợp lệ";
			ValidationLabel.TextColor = Color.FromArgb("#16A34A");
			bool alreadySame = _items.Any(i => i.IsVisible && i.DisplayText.Equals(text, StringComparison.OrdinalIgnoreCase));
			_drawable.PreviewExpression = PreviewSwitch.IsToggled && !alreadySame ? expr : null;
		}
		else
		{
			ValidationLabel.Text = "✗ " + (expr.ErrorMessage ?? "Biểu thức không hợp lệ");
			ValidationLabel.TextColor = Color.FromArgb("#EF4444");
			_drawable.PreviewExpression = null;
		}

		if (!_isInitializing)
		{
			GraphCanvas.Invalidate();
		}
	}

	private void OnMathChipClicked(object? sender, EventArgs e)
	{
		if (sender is not Button { CommandParameter: string token })
		{
			return;
		}

		string current = ExprEntry.Text ?? string.Empty;
		int pos = Math.Clamp(ExprEntry.CursorPosition, 0, current.Length);
		ExprEntry.Text = current.Insert(pos, token);
		ExprEntry.CursorPosition = pos + token.Length;
		ExprEntry.Focus();
	}

	private async void OnAddExprClicked(object? sender, EventArgs e)
	{
		string text = ExprEntry.Text?.Trim() ?? string.Empty;
		if (text.Length == 0)
		{
			return;
		}

		var expr = new Expression(text);
		if (!expr.IsValid)
		{
			bool addAnyway = await DisplayAlertAsync(
				"Lỗi cú pháp",
				$"Biểu thức không hợp lệ: {expr.ErrorMessage}\nBạn vẫn muốn lưu vào danh sách?",
				"Vẫn lưu",
				"Hủy");
			if (!addAnyway)
			{
				return;
			}
		}

		if (_editingItem is not null)
		{
			_editingItem.Expression = expr;
			CancelEditing();
			RefreshAnalysisPickers();
			GraphCanvas.Invalidate();
			ShowToast("Đã cập nhật biểu thức");
			return;
		}

		if (_items.Any(i => i.DisplayText.Equals(text, StringComparison.OrdinalIgnoreCase)))
		{
			await DisplayAlertAsync("Thông báo", "Biểu thức này đã có trong danh sách.", "OK");
			return;
		}

		var color = PlottedExpressionItem.Palette[_items.Count % PlottedExpressionItem.Palette.Length];
		_items.Add(new PlottedExpressionItem(expr, color));
		ExprEntry.Text = string.Empty;
		_drawable.PreviewExpression = null;
		RefreshAnalysisPickers();
		GraphCanvas.Invalidate();
		ShowToast($"Đã thêm: {text}");
	}

	private void OnEditExpressionTapped(object? sender, TappedEventArgs e)
	{
		if (e.Parameter is not PlottedExpressionItem item)
		{
			return;
		}

		_editingItem = item;
		ExprEntry.Text = item.DisplayText;
		ExprEntry.CursorPosition = item.DisplayText.Length;
		AddExprBtn.Text = "Cập nhật";
		CancelEditBtn.IsVisible = true;
		ExprEntry.Focus();
	}

	private void OnCancelEditClicked(object? sender, EventArgs e) => CancelEditing();

	private void CancelEditing()
	{
		_editingItem = null;
		ExprEntry.Text = string.Empty;
		AddExprBtn.Text = "Thêm";
		CancelEditBtn.IsVisible = false;
		_drawable.PreviewExpression = null;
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
		CancelEditing();
		ExprEntry.Text = exprText;

		if (!_items.Any(i => i.DisplayText.Equals(exprText, StringComparison.OrdinalIgnoreCase)))
		{
			var color = PlottedExpressionItem.Palette[_items.Count % PlottedExpressionItem.Palette.Length];
			_items.Add(new PlottedExpressionItem(new Expression(exprText), color));
			RefreshAnalysisPickers();
		}

		ModePicker.SelectedIndex = isPolar ? 1 : 0;
		_drawable.PreviewExpression = null;
		GraphCanvas.Invalidate();
		ShowToast($"Đã tải mẫu: {exprText}");
	}

	private void OnClearAllClicked(object? sender, EventArgs e)
	{
		CancelEditing();
		_items.Clear();
		_drawable.SpecialPoints.Clear();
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
			if (_editingItem == item)
			{
				CancelEditing();
			}
			_items.Remove(item);
			RefreshAnalysisPickers();
			GraphCanvas.Invalidate();
		}
	}

	private void OnSaveJsonClicked(object? sender, EventArgs e)
	{
		string path = GetExpressionsJsonPath();
		var list = _items.Select(i => i.DisplayText).ToList();
		string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
		File.WriteAllText(path, json, Encoding.UTF8);
		ShowToast($"Đã lưu {list.Count} biểu thức → {Path.GetFileName(path)}");
	}

	private async void OnLoadJsonClicked(object? sender, EventArgs e)
	{
		string path = GetExpressionsJsonPath();
		if (!File.Exists(path))
		{
			await DisplayAlertAsync("Chưa có tệp lưu", $"Chưa tìm thấy tệp tại:\n{path}", "OK");
			return;
		}

		try
		{
			string json = await File.ReadAllTextAsync(path);
			var list = JsonSerializer.Deserialize<List<string>>(json);
			if (list is null || list.Count == 0)
			{
				return;
			}

			CancelEditing();
			_items.Clear();
			foreach (string exprText in list)
			{
				if (!string.IsNullOrWhiteSpace(exprText))
				{
					AddInitialExpression(exprText);
				}
			}
			RefreshAnalysisPickers();
			GraphCanvas.Invalidate();
			ShowToast($"Đã mở {_items.Count} biểu thức từ JSON");
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Lỗi đọc JSON", ex.Message, "OK");
		}
	}

	private static string GetExpressionsJsonPath()
	{
		string docsDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		if (string.IsNullOrWhiteSpace(docsDir))
		{
			docsDir = FileSystem.Current.AppDataDirectory;
		}
		return Path.Combine(docsDir, "GraphDrawing_expressions.json");
	}

	#endregion

	#region Settings & Toolbar Controls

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

	private void OnPolarSensChanged(object? sender, ValueChangedEventArgs e)
	{
		int sens = (int)Math.Round(e.NewValue / 10.0) * 10;
		PolarSensLabel.Text = sens.ToString();
		if (!_isInitializing)
		{
			_drawable.PolarSensitivity = sens;
			GraphCanvas.Invalidate();
		}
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
		ShowToast("Đã cập nhật phạm vi trục");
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
		_drawable.ShowMinorGrid = MinorGridSwitch.IsToggled;
		_drawable.ShowLegend = LegendSwitch.IsToggled;
		_drawable.ShowCrosshair = CrosshairSwitch.IsToggled;
		if (!PreviewSwitch.IsToggled)
		{
			_drawable.PreviewExpression = null;
		}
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

	private void OnEqualizeAspectClicked(object? sender, EventArgs e)
	{
		var rect = new RectF(0, 0, (float)GraphCanvas.Width, (float)GraphCanvas.Height);
		_drawable.EqualizeAspectRatio(rect);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
		ShowToast("Đã khóa tỷ lệ trục 1:1");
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
		ShowToast("Đã khôi phục mặc định");
	}

	private void OnToggleGridToolbarClicked(object? sender, EventArgs e)
	{
		GridSwitch.IsToggled = !GridSwitch.IsToggled;
	}

	private async void OnSavePngClicked(object? sender, EventArgs e)
	{
		try
		{
			var screenshot = await GraphCanvas.CaptureAsync();
			if (screenshot is null)
			{
				await DisplayAlertAsync("Không thể chụp đồ thị", "Vùng vẽ chưa sẵn sàng để xuất ảnh.", "OK");
				return;
			}

			string docsDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			if (string.IsNullOrWhiteSpace(docsDir))
			{
				docsDir = FileSystem.Current.AppDataDirectory;
			}
			string filePath = Path.Combine(docsDir, $"GraphDrawing_{DateTime.Now:yyyyMMdd_HHmmss}.png");
			await using var stream = File.Create(filePath);
			await screenshot.CopyToAsync(stream, ScreenshotFormat.Png);
			ShowToast($"Đã lưu ảnh: {Path.GetFileName(filePath)}");
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Lỗi lưu ảnh PNG", ex.Message, "OK");
		}
	}

	#endregion

	#region Canvas Gestures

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
		else if (_drawable.TryGetSnapPoint(pt, rect, out double sxVal, out double syVal, out var snappedItem, out _) && snappedItem is not null)
		{
			StatusCoordLabel.Text = $"[{snappedItem.DisplayText}]  x = {Math.Round(sxVal, 4)}  |  f(x) = {Math.Round(syVal, 5)}";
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
		StatusCoordLabel.Text = "Di chuột lên đồ thị để xem tọa độ & bám đường cong";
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

	private void OnCanvasPinchUpdated(object? sender, PinchGestureUpdatedEventArgs e)
	{
		if (e.Status == GestureStatus.Running && e.Scale > 0)
		{
			double factor = Math.Clamp(1.0 / e.Scale, 0.75, 1.35);
			_drawable.Zoom(factor, factor);
			UpdateRangeEntries();
			GraphCanvas.Invalidate();
		}
	}

	private void OnCanvasDoubleTapped(object? sender, TappedEventArgs e)
	{
		var pos = e.GetPosition(GraphCanvas);
		var rect = new RectF(0, 0, (float)GraphCanvas.Width, (float)GraphCanvas.Height);
		var target = pos.HasValue
			? new PointF((float)pos.Value.X, (float)pos.Value.Y)
			: rect.Center;

		_drawable.ZoomAt(target, rect, 0.6);
		UpdateRangeEntries();
		GraphCanvas.Invalidate();
	}

	#endregion

	#region Analysis & Value Table Tools

	private void OnShowAnalyzeTabClicked(object? sender, EventArgs e)
	{
		AnalyzePanel.IsVisible = true;
		TablePanel.IsVisible = false;
		SubTabAnalyzeBtn.BackgroundColor = Color.FromArgb("#2563EB");
		SubTabAnalyzeBtn.TextColor = Colors.White;
		SubTabTableBtn.BackgroundColor = _isDarkTheme ? Color.FromArgb("#1E293B") : Color.FromArgb("#E2E8F0");
		SubTabTableBtn.TextColor = _isDarkTheme ? Color.FromArgb("#E2E8F0") : Color.FromArgb("#0F172A");
	}

	private void OnShowTableTabClicked(object? sender, EventArgs e)
	{
		AnalyzePanel.IsVisible = false;
		TablePanel.IsVisible = true;
		SubTabTableBtn.BackgroundColor = Color.FromArgb("#2563EB");
		SubTabTableBtn.TextColor = Colors.White;
		SubTabAnalyzeBtn.BackgroundColor = _isDarkTheme ? Color.FromArgb("#1E293B") : Color.FromArgb("#E2E8F0");
		SubTabAnalyzeBtn.TextColor = _isDarkTheme ? Color.FromArgb("#E2E8F0") : Color.FromArgb("#0F172A");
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

		_drawable.SpecialPoints.Clear();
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
		foreach (double r in roots)
		{
			_drawable.SpecialPoints.Add(new SpecialPointMarker(r, 0, SpecialPointKind.Root, $"N({Math.Round(r, 2):G5}, 0)"));
		}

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
				var markerKind = pt.Kind == ExtremumKind.LocalMaximum ? SpecialPointKind.LocalMaximum : SpecialPointKind.LocalMinimum;
				_drawable.SpecialPoints.Add(new SpecialPointMarker(pt.X, pt.Y, markerKind, $"{kind}({Math.Round(pt.X, 2):G4}, {Math.Round(pt.Y, 2):G4})"));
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
				foreach (var pt in inters)
				{
					_drawable.SpecialPoints.Add(new SpecialPointMarker(pt.X, pt.Y, SpecialPointKind.Intersection, $"G({Math.Round(pt.X, 2):G4}, {Math.Round(pt.Y, 2):G4})"));
				}
			}
		}

		AnalysisResultEditor.Text = sb.ToString();
		GraphCanvas.Invalidate();
		ShowToast($"Đã đánh dấu {_drawable.SpecialPoints.Count} điểm đặc biệt lên đồ thị");
	}

	private void OnClearMarkersClicked(object? sender, EventArgs e)
	{
		_drawable.SpecialPoints.Clear();
		GraphCanvas.Invalidate();
		ShowToast("Đã xóa các điểm đánh dấu");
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
		ShowToast($"Đã xuất CSV: {Path.GetFileName(filePath)}");
		await DisplayAlertAsync("Xuất CSV thành công", $"Đã lưu bảng giá trị tại:\n{filePath}", "OK");
	}

	private static bool TryParseDouble(string? text, out double value) =>
		double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);

	private static string FormatVal(double v) =>
		double.IsFinite(v) ? Math.Round(v, 6).ToString("G8") : "Không xác định";

	#endregion
}
