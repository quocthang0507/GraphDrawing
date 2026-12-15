using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using GraphLibrary;

namespace GraphDrawing;

public enum GraphMode
{
	Rectangular,
	Polar
}

public partial class ExpressionPlotter : Control
{
	#region MemberVariables

	private int iLengthScale; // pixels per half-axis
	private int iOriginX, iOriginY;

	private double dScaleX = 10, dScaleY = 10;
	private double dForwardX = 0, dForwardY = 0;

	private int iDivisionsX = 5, iDivisionsY = 5;
	private int iLengthBox;
	private int iPrintStepX = 1;
	private int iPrintStepY = 1;
	private int iControlSize = 0;
	private int iPenWidth = 2;
	private bool bGrids = false;
	private bool bDisplayText = true;
	private bool bShowCrosshair = true;
	private int iPolarSensitivity = 100;
	private GraphMode graphMode = GraphMode.Rectangular;
	private AngleMode angleMode = AngleMode.Radian;
	private PrintDocument? printDoc;

	private readonly List<IEvaluatable> expressions = [];
	private readonly List<Color> expColors = [];
	private readonly List<bool> expVisible = [];

	private bool isPanning;
	private Point lastMousePos;
	private Point currentMousePos;
	private bool isMouseInside;

	#endregion

	#region Control specific functions

	public ExpressionPlotter()
	{
		InitializeComponent();
		SetStyle(
			ControlStyles.OptimizedDoubleBuffer |
			ControlStyles.AllPaintingInWmPaint |
			ControlStyles.UserPaint |
			ControlStyles.ResizeRedraw,
			true);
		DoubleBuffered = true;
	}

	protected override void OnPaint(PaintEventArgs pe)
	{
		UpdateVariables();

		pe.Graphics.Clear(Color.White);
		if (Width > 0 && Height > 0 && iLengthScale > 0)
		{
			pe.Graphics.CompositingQuality = CompositingQuality.HighQuality;
			pe.Graphics.CompositingMode = CompositingMode.SourceOver;
			pe.Graphics.SmoothingMode = SmoothingMode.HighQuality;
			PlotGraph(pe.Graphics);
		}

		base.OnPaint(pe);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		Focus();
		if (e.Button == MouseButtons.Left)
		{
			isPanning = true;
			lastMousePos = e.Location;
			Cursor = Cursors.SizeAll;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		currentMousePos = e.Location;
		isMouseInside = true;

		if (isPanning && e.Button == MouseButtons.Left)
		{
			UpdateVariables();
			if (iLengthScale > 0)
			{
				double dx = (e.X - lastMousePos.X) * (dScaleX / iLengthScale);
				double dy = (e.Y - lastMousePos.Y) * (dScaleY / iLengthScale);
				dForwardX -= dx;
				dForwardY += dy;
				lastMousePos = e.Location;
				Invalidate();
			}
		}
		else if (bShowCrosshair)
		{
			Invalidate();
		}

		base.OnMouseMove(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && isPanning)
		{
			isPanning = false;
			Cursor = Cursors.Default;
		}
		base.OnMouseUp(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		isMouseInside = false;
		if (bShowCrosshair)
		{
			Invalidate();
		}
		base.OnMouseLeave(e);
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (e.Delta == 0)
		{
			return;
		}

		double factor = e.Delta > 0 ? 0.85 : 1.0 / 0.85;
		double nextX = dScaleX * factor;
		double nextY = dScaleY * factor;
		if (Math.Abs(nextX) is >= 1e-4 and <= 1e6 && Math.Abs(nextY) is >= 1e-4 and <= 1e6)
		{
			dScaleX = nextX;
			dScaleY = nextY;
			Invalidate();
		}
	}

	private void UpdateVariables()
	{
		iControlSize = Math.Min(Width, Height);
		iLengthScale = (int)(iControlSize / 2.25);
		iOriginX = Width / 2;
		iOriginY = Height / 2;
		iLengthBox = bGrids ? iLengthScale : Math.Max(4, (int)(iLengthScale * 0.025));
	}

	private static double IncreaseScale(double scale)
	{
		double absScale = Math.Round(Math.Abs(scale), 3);
		double newScale;
		if (absScale >= 100)
		{
			newScale = absScale + 100;
		}
		else if (absScale >= 10)
		{
			newScale = absScale + 10;
		}
		else if (absScale >= 1)
		{
			newScale = absScale + 1;
		}
		else if (absScale >= 0.10)
		{
			newScale = absScale + 0.10;
		}
		else
		{
			newScale = absScale + 0.010;
		}

		int sign = Math.Sign(scale);
		return newScale * (sign == 0 ? 1 : sign);
	}

	private static double DecreaseScale(double scale)
	{
		double absScale = Math.Round(Math.Abs(scale), 3);
		double newScale;
		if (absScale > 100)
		{
			newScale = absScale - 100;
		}
		else if (absScale > 10)
		{
			newScale = absScale - 10;
		}
		else if (absScale > 1)
		{
			newScale = absScale - 1;
		}
		else if (absScale > 0.1)
		{
			newScale = absScale - 0.1;
		}
		else if (absScale > 0.01)
		{
			newScale = absScale - 0.01;
		}
		else
		{
			newScale = absScale;
		}

		int sign = Math.Sign(scale);
		return newScale * (sign == 0 ? 1 : sign);
	}

	#endregion

	#region Properties

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public int DivisionsX
	{
		get => iDivisionsX;
		set
		{
			if (value > 0)
			{
				iDivisionsX = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public int DivisionsY
	{
		get => iDivisionsY;
		set
		{
			if (value > 0)
			{
				iDivisionsY = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public double ScaleX
	{
		get => dScaleX;
		set
		{
			if (value != 0 && double.IsFinite(value))
			{
				dScaleX = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public double ScaleY
	{
		get => dScaleY;
		set
		{
			if (value != 0 && double.IsFinite(value))
			{
				dScaleY = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public double ForwardX
	{
		get => dForwardX;
		set
		{
			if (double.IsFinite(value))
			{
				dForwardX = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public double ForwardY
	{
		get => dForwardY;
		set
		{
			if (double.IsFinite(value))
			{
				dForwardY = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public int PrintStepX
	{
		get => iPrintStepX;
		set
		{
			if (value > 0)
			{
				iPrintStepX = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public int PrintStepY
	{
		get => iPrintStepY;
		set
		{
			if (value > 0)
			{
				iPrintStepY = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public int PolarSensitivity
	{
		get => iPolarSensitivity;
		set
		{
			if (value > 0)
			{
				iPolarSensitivity = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public bool Grids
	{
		get => bGrids;
		set => bGrids = value;
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public bool DisplayText
	{
		get => bDisplayText;
		set => bDisplayText = value;
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public bool ShowCrosshair
	{
		get => bShowCrosshair;
		set => bShowCrosshair = value;
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public GraphMode GraphMode
	{
		get => graphMode;
		set => graphMode = value;
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public AngleMode AngleMode
	{
		get => angleMode;
		set => angleMode = value;
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public int PenWidth
	{
		get => iPenWidth;
		set
		{
			if (value > 0)
			{
				iPenWidth = value;
			}
		}
	}

	[Browsable(false)]
	public int ExpressionCount => expressions.Count;

	#endregion

	#region Plotting Functions

	private void PlotGraph(Graphics g)
	{
		DisplayScale(g);
		if (bDisplayText)
		{
			DisplayExpressionsText(g);
		}

		double dLeastStepX = dScaleX / iLengthScale;
		double dLeastStepY = dScaleY / iLengthScale;

		double dMin, dStep;
		int totalSteps;

		if (graphMode == GraphMode.Polar)
		{
			dMin = 0.0;
			totalSteps = Math.Max(360, iPolarSensitivity * 4);
			dStep = (2.0 * Math.PI) / totalSteps;
		}
		else
		{
			dMin = -dScaleX + dForwardX;
			totalSteps = Math.Max(100, iLengthScale * 2);
			dStep = (2.0 * dScaleX) / totalSteps;
		}

		int minBoundX = iOriginX - iLengthScale;
		int maxBoundX = iOriginX + iLengthScale;
		int minBoundY = iOriginY - iLengthScale;
		int maxBoundY = iOriginY + iLengthScale;

		for (int i = 0; i < expressions.Count; i++)
		{
			if (!expVisible[i] || !expressions[i].IsValid)
			{
				continue;
			}

			using var pen = new Pen(expColors[i], iPenWidth);
			float x1 = 0, y1 = 0;
			double prevYVal = 0;
			bool continuity = false;

			for (int step = 0; step <= totalSteps; step++)
			{
				double xParam = dMin + step * dStep;
				double evalArg = graphMode == GraphMode.Polar && angleMode == AngleMode.Degree
					? xParam * 180.0 / Math.PI
					: xParam;

				double yVal;
				try
				{
					yVal = expressions[i].Evaluate(evalArg, angleMode);
				}
				catch
				{
					continuity = false;
					continue;
				}

				if (!double.IsFinite(yVal))
				{
					continuity = false;
					continue;
				}

				double dPointX, dPointY;
				if (graphMode == GraphMode.Polar)
				{
					dPointX = yVal * Math.Cos(xParam) / dLeastStepX;
					dPointY = yVal * Math.Sin(xParam) / dLeastStepY;
				}
				else
				{
					dPointX = xParam / dLeastStepX;
					dPointY = yVal / dLeastStepY;
				}

				double screenX = iOriginX + dPointX - dForwardX / dLeastStepX;
				double screenY = iOriginY - dPointY + dForwardY / dLeastStepY;

				if (!double.IsFinite(screenX) || !double.IsFinite(screenY) ||
					screenY < minBoundY || screenY > maxBoundY ||
					screenX < minBoundX || screenX > maxBoundX)
				{
					continuity = false;
					continue;
				}

				float x2 = (float)screenX;
				float y2 = (float)screenY;

				if (!continuity)
				{
					x1 = x2;
					y1 = y2;
					prevYVal = yVal;
					continuity = true;
					continue;
				}

				// Ngắt nét tại điểm gián đoạn / tiệm cận đứng (ví dụ tan(x), 1/x)
				bool signFlippedAsymptote = (prevYVal * yVal < 0) && Math.Abs(y2 - y1) > iLengthScale * 0.85f;
				bool hugeJump = Math.Abs(y2 - y1) > iLengthScale * 1.6f;
				if (signFlippedAsymptote || hugeJump)
				{
					x1 = x2;
					y1 = y2;
					prevYVal = yVal;
					continue;
				}

				g.DrawLine(pen, x1, y1, x2, y2);
				x1 = x2;
				y1 = y2;
				prevYVal = yVal;
			}
		}

		if (bShowCrosshair && isMouseInside && !isPanning &&
			currentMousePos.X >= minBoundX && currentMousePos.X <= maxBoundX &&
			currentMousePos.Y >= minBoundY && currentMousePos.Y <= maxBoundY)
		{
			using var crossPen = new Pen(Color.FromArgb(140, Color.SlateGray), 1) { DashStyle = DashStyle.Dash };
			g.DrawLine(crossPen, minBoundX, currentMousePos.Y, maxBoundX, currentMousePos.Y);
			g.DrawLine(crossPen, currentMousePos.X, minBoundY, currentMousePos.X, maxBoundY);
		}
	}

	private void DisplayScale(Graphics g)
	{
		using var axisPen = new Pen(Color.Black, 2);
		using var tickPen = new Pen(bGrids ? Color.LightGray : Color.Gray, 1)
		{
			DashStyle = bGrids ? DashStyle.Dot : DashStyle.Solid
		};
		using var labelFont = new Font("Segoe UI", 8);
		using var axisFont = new Font("Segoe UI", 9, FontStyle.Bold);
		using var blackBrush = new SolidBrush(Color.Black);

		// Đường trục X và Y
		g.DrawLine(axisPen, iOriginX - iLengthScale, iOriginY, iOriginX + iLengthScale, iOriginY);
		g.DrawLine(axisPen, iOriginX, iOriginY - iLengthScale, iOriginX, iOriginY + iLengthScale);

		// Mũi tên và nhãn trục X, Y
		g.DrawLine(axisPen, iOriginX + iLengthScale, iOriginY, iOriginX + iLengthScale - 7, iOriginY - 4);
		g.DrawLine(axisPen, iOriginX + iLengthScale, iOriginY, iOriginX + iLengthScale - 7, iOriginY + 4);
		g.DrawString("X", axisFont, blackBrush, iOriginX + iLengthScale + 4, iOriginY - 8);

		g.DrawLine(axisPen, iOriginX, iOriginY - iLengthScale, iOriginX - 4, iOriginY - iLengthScale + 7);
		g.DrawLine(axisPen, iOriginX, iOriginY - iLengthScale, iOriginX + 4, iOriginY - iLengthScale + 7);
		g.DrawString("Y", axisFont, blackBrush, iOriginX + 6, iOriginY - iLengthScale - 4);

		// Chia vạch trục X
		double dValue = -dScaleX + dForwardX;
		for (int i = -iDivisionsX; i <= iDivisionsX; i++)
		{
			float xPos = (float)(iOriginX + (dValue - dForwardX) * iLengthScale / dScaleX);
			g.DrawLine(tickPen, xPos, iOriginY - iLengthBox, xPos, iOriginY + iLengthBox);
			if (i % iPrintStepX == 0 && (i != 0 || Math.Abs(dValue) > 1e-6))
			{
				string strValue = Math.Round(dValue, 3).ToString();
				float cordX = xPos - 6 - (strValue.Length - 2) * 4;
				float cordY = iOriginY + 8;
				g.DrawString(strValue, labelFont, blackBrush, cordX, cordY);
			}
			dValue += dScaleX / iDivisionsX;
		}

		// Chia vạch trục Y
		dValue = -dScaleY + dForwardY;
		for (int i = -iDivisionsY; i <= iDivisionsY; i++)
		{
			float yPos = (float)(iOriginY - (dValue - dForwardY) * iLengthScale / dScaleY);
			g.DrawLine(tickPen, iOriginX - iLengthBox, yPos, iOriginX + iLengthBox, yPos);
			if (i % iPrintStepY == 0 && (i != 0 || Math.Abs(dValue) > 1e-6))
			{
				string strValue = Math.Round(dValue, 3).ToString();
				float cordX = iOriginX - 18 - strValue.Length * 4;
				float cordY = yPos - 7;
				if (bGrids)
				{
					cordY += 6;
				}
				g.DrawString(strValue, labelFont, blackBrush, cordX, cordY);
			}
			dValue += dScaleY / iDivisionsY;
		}

		if (graphMode == GraphMode.Polar)
		{
			using var polarPen = new Pen(Color.Silver, 1);
			float radiusY = (float)(iLengthScale * Math.Abs(dScaleX / dScaleY));
			g.DrawEllipse(polarPen, iOriginX - iLengthScale, iOriginY - radiusY, iLengthScale * 2, radiusY * 2);
			for (double angle = 0; angle < 2 * Math.PI - 1e-6; angle += Math.PI / 6)
			{
				g.DrawLine(
					polarPen,
					iOriginX,
					iOriginY,
					(float)(iOriginX + iLengthScale * Math.Cos(angle)),
					(float)(iOriginY + iLengthScale * Math.Sin(angle)));
			}
		}
	}

	private void DisplayExpressionsText(Graphics g)
	{
		using var font = new Font("Segoe UI", 10);
		int line = 0;
		for (int i = 0; i < expressions.Count; i++)
		{
			if (!expVisible[i])
			{
				continue;
			}

			using var brush = new SolidBrush(expColors[i]);
			string label = expressions[i].IsValid
				? expressions[i].ExpressionText
				: "LỖI: " + expressions[i].ExpressionText;
			g.DrawString(label, font, brush, 10, 10 + 20 * line);
			line++;
		}
	}

	private void InitializePrintDoc()
	{
		if (printDoc is not null)
		{
			return;
		}

		printDoc = new PrintDocument
		{
			OriginAtMargins = true,
			DocumentName = "GraphDrawing"
		};
		printDoc.DefaultPageSettings.Margins.Left = 200;
		printDoc.DefaultPageSettings.Margins.Top = 100;
		printDoc.PrintPage += (_, e) =>
		{
			if (e.Graphics is not null)
			{
				PlotGraph(e.Graphics);
			}
		};
	}

	public void Print()
	{
		InitializePrintDoc();
		printDoc?.Print();
	}

	#endregion

	#region Coordinate Conversion

	public (double X, double Y) ScreenToGraphDouble(Point pt)
	{
		UpdateVariables();
		if (iLengthScale <= 0)
		{
			return (0, 0);
		}

		double dLeastStepX = dScaleX / iLengthScale;
		double dLeastStepY = dScaleY / iLengthScale;
		double gx = (pt.X - iOriginX) * dLeastStepX + dForwardX;
		double gy = (iOriginY - pt.Y) * dLeastStepY + dForwardY;
		return (gx, gy);
	}

	public PointF ScreenToGraph(Point pt)
	{
		var (gx, gy) = ScreenToGraphDouble(pt);
		return new PointF((float)gx, (float)gy);
	}

	public PointF GraphToScreen(double x, double y)
	{
		UpdateVariables();
		if (iLengthScale <= 0)
		{
			return PointF.Empty;
		}

		double dLeastStepX = dScaleX / iLengthScale;
		double dLeastStepY = dScaleY / iLengthScale;
		float sx = (float)(iOriginX + (x - dForwardX) / dLeastStepX);
		float sy = (float)(iOriginY - (y - dForwardY) / dLeastStepY);
		return new PointF(sx, sy);
	}

	#endregion

	#region Public functions for expression management

	public void AddExpression(IEvaluatable expression, Color color, bool visible)
	{
		expressions.Add(expression);
		expColors.Add(color);
		expVisible.Add(visible);
	}

	public bool RemoveExpression(IEvaluatable expression)
	{
		int index = expressions.IndexOf(expression);
		if (index == -1)
		{
			return false;
		}

		expressions.RemoveAt(index);
		expColors.RemoveAt(index);
		expVisible.RemoveAt(index);
		return true;
	}

	public void RemoveExpressionAt(int index)
	{
		expressions.RemoveAt(index);
		expColors.RemoveAt(index);
		expVisible.RemoveAt(index);
	}

	public void RemoveAllExpressions()
	{
		expressions.Clear();
		expColors.Clear();
		expVisible.Clear();
	}

	public IEvaluatable GetExpression(int index) => expressions[index];

	public Color GetExpressionColor(int index) => expColors[index];

	public bool GetExpressionVisibility(int index) => expVisible[index];

	public void SetExpression(int index, IEvaluatable expression) => expressions[index] = expression;

	public void SetExpressionColor(int index, Color color) => expColors[index] = color;

	public void SetExpressionVisibility(int index, bool visibility) => expVisible[index] = visibility;

	#endregion

	#region Public functions for graph management

	public void SetRangeX(double startX, double endX)
	{
		if (endX <= startX)
		{
			return;
		}
		dScaleX = (endX - startX) / 2.0;
		dForwardX = (endX + startX) / 2.0;
	}

	public void SetRangeY(double startY, double endY)
	{
		if (endY <= startY)
		{
			return;
		}
		dScaleY = (endY - startY) / 2.0;
		dForwardY = (endY + startY) / 2.0;
	}

	public void RestoreDefaults()
	{
		dScaleX = dScaleY = 10;
		dForwardX = dForwardY = 0;
		iDivisionsX = iDivisionsY = 5;
		iPrintStepX = iPrintStepY = 1;
		bGrids = false;
		iPolarSensitivity = 100;
	}

	public void ToggleGrids() => bGrids = !bGrids;

	public double[] GetValues(double x)
	{
		double[] result = new double[expressions.Count];
		for (int i = 0; i < expressions.Count; i++)
		{
			result[i] = expressions[i].IsValid ? expressions[i].Evaluate(x, angleMode) : double.NaN;
		}
		return result;
	}

	public Bitmap GetGraphBitmap()
	{
		int w = Math.Max(1, Width);
		int h = Math.Max(1, Height);
		Bitmap bmpSnap = new(w, h);
		DrawToBitmap(bmpSnap, new Rectangle(0, 0, w, h));
		return bmpSnap;
	}

	public void CopyToClipboard()
	{
		using Bitmap bmp = GetGraphBitmap();
		Clipboard.SetImage(bmp);
	}

	public void MoveLeft(int divisions) => dForwardX -= divisions * dScaleX / iDivisionsX;

	public void MoveRight(int divisions) => dForwardX += divisions * dScaleX / iDivisionsX;

	public void MoveUp(int divisions) => dForwardY += divisions * dScaleY / iDivisionsY;

	public void MoveDown(int divisions) => dForwardY -= divisions * dScaleY / iDivisionsY;

	public void ZoomInX() => dScaleX = DecreaseScale(dScaleX);

	public void ZoomInY() => dScaleY = DecreaseScale(dScaleY);

	public void ZoomOutX() => dScaleX = IncreaseScale(dScaleX);

	public void ZoomOutY() => dScaleY = IncreaseScale(dScaleY);

	public void ZoomIn()
	{
		ZoomInX();
		ZoomInY();
	}

	public void ZoomOut()
	{
		ZoomOutX();
		ZoomOutY();
	}

	#endregion
}
