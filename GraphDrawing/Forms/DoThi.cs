using System.Drawing.Imaging;
using GraphLibrary;

namespace GraphDrawing;

public partial class DoThi : Form
{
	private static DoThi? instance;

	protected DoThi()
	{
		InitializeComponent();
	}

	public static DoThi Instance
	{
		get
		{
			if (instance is null || instance.IsDisposed)
			{
				instance = new DoThi();
			}

			return instance;
		}
	}

	#region Events

	private void DoThi_Load(object? sender, EventArgs e)
	{
		SyncMenuState();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);

		if (e.Control && e.KeyCode == Keys.C)
		{
			expPlotter.CopyToClipboard();
			lblChuThich.Text = "Đã sao chép đồ thị vào clipboard";
			e.Handled = true;
			return;
		}

		if (e.Control && e.KeyCode == Keys.S)
		{
			btnSave.PerformClick();
			e.Handled = true;
			return;
		}

		switch (e.KeyCode)
		{
			case Keys.Left:
				expPlotter.MoveLeft(1);
				expPlotter.Refresh();
				e.Handled = true;
				break;
			case Keys.Right:
				expPlotter.MoveRight(1);
				expPlotter.Refresh();
				e.Handled = true;
				break;
			case Keys.Up:
				expPlotter.MoveUp(1);
				expPlotter.Refresh();
				e.Handled = true;
				break;
			case Keys.Down:
				expPlotter.MoveDown(1);
				expPlotter.Refresh();
				e.Handled = true;
				break;
			case Keys.Oemplus:
			case Keys.Add:
				expPlotter.ZoomIn();
				expPlotter.Refresh();
				e.Handled = true;
				break;
			case Keys.OemMinus:
			case Keys.Subtract:
				expPlotter.ZoomOut();
				expPlotter.Refresh();
				e.Handled = true;
				break;
			case Keys.G:
				showGridMenu_Click(this, EventArgs.Empty);
				e.Handled = true;
				break;
			case Keys.Home:
			case Keys.R:
				btnDefault_Click(this, EventArgs.Empty);
				e.Handled = true;
				break;
			case Keys.Escape:
				Close();
				e.Handled = true;
				break;
		}
	}

	private void expPlotter_MouseMove(object? sender, MouseEventArgs e)
	{
		var (x, y) = expPlotter.ScreenToGraphDouble(e.Location);

		if (expPlotter.GraphMode == GraphMode.Polar)
		{
			double r = Expression.GetR(x, y);
			double theta = Expression.GetTheta(x, y);
			if (expPlotter.AngleMode == AngleMode.Degree)
			{
				theta = theta * 180.0 / Math.PI;
			}
			lblPosition.Text = $"Vị trí chuột: r = {Math.Round(r, 3)}, θ = {Math.Round(theta, 3)}";
		}
		else
		{
			string fxInfo = string.Empty;
			for (int i = 0; i < expPlotter.ExpressionCount; i++)
			{
				if (expPlotter.GetExpressionVisibility(i) && expPlotter.GetExpression(i).IsValid)
				{
					double fx = expPlotter.GetExpression(i).Evaluate(x, expPlotter.AngleMode);
					fxInfo = double.IsFinite(fx)
						? $" | f(x) = {Math.Round(fx, 4)}"
						: " | f(x) = Không xác định";
					break;
				}
			}
			lblPosition.Text = $"Vị trí chuột: ({Math.Round(x, 3)}, {Math.Round(y, 3)}){fxInfo}";
		}

		lblChuThich.Text = "Kéo để di chuyển • Cuộn để zoom • Chuột phải mở menu";
	}

	private void btnShowOrigin_Click(object? sender, EventArgs e)
	{
		expPlotter.ForwardX = expPlotter.ForwardY = 0;
		expPlotter.Refresh();
	}

	private void btnDefault_Click(object? sender, EventArgs e)
	{
		expPlotter.RestoreDefaults();
		SyncMenuState();
		expPlotter.Refresh();
	}

	private void DoThi_Resize(object? sender, EventArgs e)
	{
		expPlotter.Refresh();
	}

	private void expPlotter_Click(object? sender, EventArgs e)
	{
		expPlotter.Select();
	}

	private void thoátMenu_Click(object? sender, EventArgs e)
	{
		btnExit.PerformClick();
	}

	private void thoátHếtMenu_Click(object? sender, EventArgs e)
	{
		Application.Exit();
	}

	private void btnExit_Click(object? sender, EventArgs e)
	{
		Close();
	}

	private void cartesianModeMenu_Click(object? sender, EventArgs e)
	{
		if (expPlotter.GraphMode != GraphMode.Rectangular)
		{
			expPlotter.GraphMode = GraphMode.Rectangular;
			SyncMenuState();
			expPlotter.Refresh();
		}
	}

	private void polarModeMenu_Click(object? sender, EventArgs e)
	{
		if (expPlotter.GraphMode != GraphMode.Polar)
		{
			expPlotter.GraphMode = GraphMode.Polar;
			SyncMenuState();
			expPlotter.Refresh();
		}
	}

	private void showGridMenu_Click(object? sender, EventArgs e)
	{
		expPlotter.ToggleGrids();
		SyncMenuState();
		expPlotter.Refresh();
	}

	private void showExpMenu_Click(object? sender, EventArgs e)
	{
		expPlotter.DisplayText = !expPlotter.DisplayText;
		SyncMenuState();
		expPlotter.Refresh();
	}

	private void angleDegreeMenu_Click(object? sender, EventArgs e)
	{
		var nextMode = expPlotter.AngleMode == AngleMode.Degree ? AngleMode.Radian : AngleMode.Degree;
		SetAngleMode(nextMode);
		ExpressionHelper.AngleMode = nextMode;
		expPlotter.Refresh();
	}

	private void btnSave_Click(object? sender, EventArgs e)
	{
		using var dialog = new SaveFileDialog
		{
			Title = "Lưu đồ thị thành hình ảnh",
			Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|Bitmap (*.bmp)|*.bmp|GIF (*.gif)|*.gif|TIFF (*.tiff)|*.tiff",
			DefaultExt = "png",
			FileName = $"Graph_{DateTime.Now:ddMMyyHHmmss}.png"
		};

		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			using Bitmap bmp = expPlotter.GetGraphBitmap();
			bmp.Save(dialog.FileName, GetImageFormat(dialog.FileName));
			MessageBox.Show("Đồ thị đã được lưu thành công tại địa chỉ " + dialog.FileName, "Đã lưu", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}

	private void btnCopy_Click(object? sender, EventArgs e)
	{
		expPlotter.CopyToClipboard();
		lblChuThich.Text = "Đã sao chép đồ thị vào clipboard";
	}

	private void btnZoomIn_Click(object? sender, EventArgs e)
	{
		expPlotter.ZoomIn();
		expPlotter.Refresh();
	}

	private void btnOut_Click(object? sender, EventArgs e)
	{
		expPlotter.ZoomOut();
		expPlotter.Refresh();
	}

	private void btnZoomInX_Click(object? sender, EventArgs e)
	{
		expPlotter.ZoomInX();
		expPlotter.Refresh();
	}

	private void btnZoomOutX_Click(object? sender, EventArgs e)
	{
		expPlotter.ZoomOutX();
		expPlotter.Refresh();
	}

	private void btnZoomInY_Click(object? sender, EventArgs e)
	{
		expPlotter.ZoomInY();
		expPlotter.Refresh();
	}

	private void btnZoomOutY_Click(object? sender, EventArgs e)
	{
		expPlotter.ZoomOutY();
		expPlotter.Refresh();
	}

	private void btnUp_Click(object? sender, EventArgs e)
	{
		expPlotter.MoveUp(1);
		expPlotter.Refresh();
	}

	private void btnDown_Click(object? sender, EventArgs e)
	{
		expPlotter.MoveDown(1);
		expPlotter.Refresh();
	}

	private void btnRight_Click(object? sender, EventArgs e)
	{
		expPlotter.MoveRight(1);
		expPlotter.Refresh();
	}

	private void btnLeft_Click(object? sender, EventArgs e)
	{
		expPlotter.MoveLeft(1);
		expPlotter.Refresh();
	}

	private void btnIncPolar_Click(object? sender, EventArgs e)
	{
		if (expPlotter.GraphMode == GraphMode.Polar && expPlotter.PolarSensitivity < 1000)
		{
			expPlotter.PolarSensitivity += 50;
			expPlotter.Refresh();
			SyncMenuState();
		}
	}

	private void btnDecPolar_Click(object? sender, EventArgs e)
	{
		if (expPlotter.GraphMode == GraphMode.Polar && expPlotter.PolarSensitivity > 50)
		{
			expPlotter.PolarSensitivity -= 50;
			expPlotter.Refresh();
			SyncMenuState();
		}
	}

	private void btnSave_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Xuất đồ thị thành hình ảnh (Ctrl+S)";
	private void btnCopy_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Sao chép tới clipboard (Ctrl+C)";
	private void btnZoomIn_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Phóng to (+)";
	private void btnZoomOut_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Thu nhỏ (-)";
	private void btnZoomInX_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Phóng to trục X";
	private void btnZoomOutX_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Thu nhỏ trục X";
	private void btnZoomInY_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Phóng to trục Y";
	private void btnZoomOutY_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Thu nhỏ trục Y";
	private void btnIncPolar_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Tăng độ nhạy polar";
	private void btnDecPolar_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Giảm độ nhạy polar";
	private void btnUp_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Lên trên (↑)";
	private void btnDown_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Xuống dưới (↓)";
	private void btnRight_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Sang phải (→)";
	private void btnLeft_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Sang trái (←)";
	private void btnExit_MouseMove(object? sender, MouseEventArgs e) => lblChuThich.Text = "Đóng cửa sổ đồ thị (Esc)";

	private void ChangeGraphMenu_Click(object? sender, EventArgs e)
	{
		using var frm = new ThayDoiDoThi();
		frm.ShowDialog(this);
	}

	private void ShowValueTableMenu_Click(object? sender, EventArgs e)
	{
		using var frm = new BangGiaTri();
		frm.ShowDialog(this);
	}

	private void AnalyzeFunctionMenu_Click(object? sender, EventArgs e)
	{
		using var frm = new PhanTichHamSo();
		frm.ShowDialog(this);
	}

	#endregion

	#region Private Methods

	private void SyncMenuState()
	{
		menuCartesianMode.Checked = expPlotter.GraphMode == GraphMode.Rectangular;
		menuPolarMode.Checked = expPlotter.GraphMode == GraphMode.Polar;
		menuShowGrid.Checked = expPlotter.Grids;
		menuShowExpression.Checked = expPlotter.DisplayText;
		menuAngleDegree.Checked = expPlotter.AngleMode == AngleMode.Degree;
		lblSensitivity.Text = expPlotter.GraphMode == GraphMode.Polar
			? $"Độ nhạy polar: {expPlotter.PolarSensitivity}"
			: string.Empty;
	}

	private static ImageFormat GetImageFormat(string filename)
	{
		string extension = Path.GetExtension(filename).ToLowerInvariant();
		return extension switch
		{
			".png" => ImageFormat.Png,
			".jpg" or ".jpeg" => ImageFormat.Jpeg,
			".gif" => ImageFormat.Gif,
			".tiff" or ".tif" => ImageFormat.Tiff,
			".bmp" => ImageFormat.Bmp,
			_ => ImageFormat.Png
		};
	}

	#endregion

	#region Public Methods

	public void AddExpression(string text, Color color)
	{
		expPlotter.AddExpression(new Expression(text), color, true);
	}

	public void RemoveAllExpressions()
	{
		expPlotter.RemoveAllExpressions();
	}

	public void SetRange(double startX, double endX, double startY, double endY)
	{
		expPlotter.SetRangeX(startX, endX);
		expPlotter.SetRangeY(startY, endY);
	}

	public void SetDivisions(int divX, int divY)
	{
		expPlotter.DivisionsX = divX;
		expPlotter.DivisionsY = divY;
	}

	public void SetMode(GraphMode mode, int sensitivity)
	{
		expPlotter.GraphMode = mode;
		if (mode == GraphMode.Polar)
		{
			expPlotter.PolarSensitivity = sensitivity;
		}
		SyncMenuState();
	}

	public void SetAngleMode(AngleMode mode)
	{
		expPlotter.AngleMode = mode;
		SyncMenuState();
	}

	public void SetPenWidth(int width)
	{
		expPlotter.PenWidth = width;
	}

	#endregion
}
