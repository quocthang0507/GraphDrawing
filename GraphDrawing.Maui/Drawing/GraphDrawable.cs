using GraphDrawing.Maui.Models;
using GraphLibrary;

namespace GraphDrawing.Maui.Drawing;

public sealed class GraphDrawable : IDrawable
{
	public IList<PlottedExpressionItem> Items { get; set; } = [];

	public double ScaleX { get; set; } = 8;
	public double ScaleY { get; set; } = 8;
	public double ForwardX { get; set; }
	public double ForwardY { get; set; }
	public int Divisions { get; set; } = 8;

	public bool ShowGrid { get; set; } = true;
	public bool ShowLegend { get; set; } = true;
	public bool ShowCrosshair { get; set; } = true;
	public float PenWidth { get; set; } = 2f;

	public bool IsPolar { get; set; }
	public AngleMode AngleMode { get; set; } = AngleMode.Radian;
	public int PolarSensitivity { get; set; } = 100;

	public PointF? HoverPoint { get; set; }

	public static RectF GetPlotRect(RectF dirtyRect)
	{
		const float marginLeft = 16f;
		const float marginRight = 16f;
		const float marginTop = 14f;
		const float marginBottom = 14f;

		float width = Math.Max(40f, dirtyRect.Width - marginLeft - marginRight);
		float height = Math.Max(40f, dirtyRect.Height - marginTop - marginBottom);
		return new RectF(dirtyRect.Left + marginLeft, dirtyRect.Top + marginTop, width, height);
	}

	public (double X, double Y) ScreenToGraph(PointF pt, RectF rect)
	{
		var plot = GetPlotRect(rect);
		float halfW = plot.Width / 2f;
		float halfH = plot.Height / 2f;
		if (halfW <= 0 || halfH <= 0)
		{
			return (0, 0);
		}

		double gx = (pt.X - plot.Center.X) * (ScaleX / halfW) + ForwardX;
		double gy = (plot.Center.Y - pt.Y) * (ScaleY / halfH) + ForwardY;
		return (gx, gy);
	}

	public PointF GraphToScreen(double x, double y, RectF rect)
	{
		var plot = GetPlotRect(rect);
		float halfW = plot.Width / 2f;
		float halfH = plot.Height / 2f;
		if (halfW <= 0 || halfH <= 0)
		{
			return PointF.Zero;
		}

		float sx = (float)(plot.Center.X + (x - ForwardX) * (halfW / ScaleX));
		float sy = (float)(plot.Center.Y - (y - ForwardY) * (halfH / ScaleY));
		return new PointF(sx, sy);
	}

	public void Zoom(double factorX, double factorY)
	{
		double nextX = ScaleX * factorX;
		double nextY = ScaleY * factorY;
		if (nextX is >= 1e-4 and <= 1e6)
		{
			ScaleX = nextX;
		}
		if (nextY is >= 1e-4 and <= 1e6)
		{
			ScaleY = nextY;
		}
	}

	public void PanByPixels(float dx, float dy, RectF rect)
	{
		var plot = GetPlotRect(rect);
		float halfW = plot.Width / 2f;
		float halfH = plot.Height / 2f;
		if (halfW <= 0 || halfH <= 0)
		{
			return;
		}

		ForwardX -= dx * (ScaleX / halfW);
		ForwardY += dy * (ScaleY / halfH);
	}

	public void MoveByDivisions(int dxDiv, int dyDiv)
	{
		int div = Math.Max(1, Divisions);
		ForwardX += dxDiv * ScaleX / div;
		ForwardY += dyDiv * ScaleY / div;
	}

	public void SetRange(double minX, double maxX, double minY, double maxY)
	{
		if (maxX > minX)
		{
			ScaleX = (maxX - minX) / 2.0;
			ForwardX = (maxX + minX) / 2.0;
		}
		if (maxY > minY)
		{
			ScaleY = (maxY - minY) / 2.0;
			ForwardY = (maxY + minY) / 2.0;
		}
	}

	public void ResetOrigin()
	{
		ForwardX = 0;
		ForwardY = 0;
	}

	public void RestoreDefaults()
	{
		ScaleX = 8;
		ScaleY = 8;
		ForwardX = 0;
		ForwardY = 0;
		Divisions = 8;
		PolarSensitivity = 100;
	}

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		canvas.SaveState();
		canvas.Antialias = true;

		canvas.FillColor = Colors.White;
		canvas.FillRectangle(dirtyRect);

		var plot = GetPlotRect(dirtyRect);
		if (plot.Width <= 40 || plot.Height <= 40)
		{
			canvas.RestoreState();
			return;
		}

		canvas.StrokeColor = Color.FromArgb("#D0D7DE");
		canvas.StrokeSize = 1f;
		canvas.DrawRectangle(plot);

		canvas.ClipRectangle(plot);

		DrawAxesAndGrid(canvas, dirtyRect, plot);

		if (IsPolar)
		{
			DrawPolarOverlay(canvas, dirtyRect, plot);
		}

		foreach (var item in Items)
		{
			if (!item.IsVisible || !item.Expression.IsValid)
			{
				continue;
			}

			PlotCurve(canvas, dirtyRect, plot, item.Expression, item.Color, dashed: false);

			if (item.ShowDerivative)
			{
				var deriv = new DerivativeExpression(item.Expression);
				PlotCurve(canvas, dirtyRect, plot, deriv, item.Color.WithAlpha(0.75f), dashed: true);
			}
		}

		if (ShowCrosshair && HoverPoint is PointF hover && plot.Contains(hover))
		{
			canvas.StrokeColor = Color.FromArgb("#64748B");
			canvas.StrokeSize = 1f;
			canvas.StrokeDashPattern = [4f, 4f];
			canvas.DrawLine(plot.Left, hover.Y, plot.Right, hover.Y);
			canvas.DrawLine(hover.X, plot.Top, hover.X, plot.Bottom);
			canvas.StrokeDashPattern = null;
		}

		if (ShowLegend)
		{
			DrawLegend(canvas, plot);
		}

		canvas.RestoreState();
	}

	private void DrawAxesAndGrid(ICanvas canvas, RectF dirtyRect, RectF plot)
	{
		int div = Math.Max(2, Divisions);
		double stepX = ScaleX / div;
		double stepY = ScaleY / div;

		var origin = GraphToScreen(0, 0, dirtyRect);
		float axisY = Math.Clamp(origin.Y, plot.Top + 18, plot.Bottom - 22);
		float axisX = Math.Clamp(origin.X, plot.Left + 34, plot.Right - 18);

		canvas.FontColor = Color.FromArgb("#334155");
		canvas.FontSize = 11f;

		double minX = ForwardX - ScaleX;
		double maxX = ForwardX + ScaleX;
		long startIdxX = (long)Math.Floor(minX / stepX);
		long endIdxX = (long)Math.Ceiling(maxX / stepX);

		for (long i = startIdxX; i <= endIdxX; i++)
		{
			double val = i * stepX;
			float sx = GraphToScreen(val, 0, dirtyRect).X;
			if (sx < plot.Left || sx > plot.Right)
			{
				continue;
			}

			if (ShowGrid)
			{
				canvas.StrokeColor = Color.FromArgb("#E2E8F0");
				canvas.StrokeSize = 1f;
				canvas.StrokeDashPattern = [3f, 3f];
				canvas.DrawLine(sx, plot.Top, sx, plot.Bottom);
				canvas.StrokeDashPattern = null;
			}

			canvas.StrokeColor = Color.FromArgb("#475569");
			canvas.StrokeSize = 1f;
			canvas.DrawLine(sx, axisY - 4, sx, axisY + 4);

			if (i != 0)
			{
				string label = Math.Round(val, 2).ToString("G6");
				canvas.DrawString(label, sx - 24, axisY + 6, 48, 16, HorizontalAlignment.Center, VerticalAlignment.Top);
			}
		}

		double minY = ForwardY - ScaleY;
		double maxY = ForwardY + ScaleY;
		long startIdxY = (long)Math.Floor(minY / stepY);
		long endIdxY = (long)Math.Ceiling(maxY / stepY);

		for (long i = startIdxY; i <= endIdxY; i++)
		{
			double val = i * stepY;
			float sy = GraphToScreen(0, val, dirtyRect).Y;
			if (sy < plot.Top || sy > plot.Bottom)
			{
				continue;
			}

			if (ShowGrid)
			{
				canvas.StrokeColor = Color.FromArgb("#E2E8F0");
				canvas.StrokeSize = 1f;
				canvas.StrokeDashPattern = [3f, 3f];
				canvas.DrawLine(plot.Left, sy, plot.Right, sy);
				canvas.StrokeDashPattern = null;
			}

			canvas.StrokeColor = Color.FromArgb("#475569");
			canvas.StrokeSize = 1f;
			canvas.DrawLine(axisX - 4, sy, axisX + 4, sy);

			if (i != 0)
			{
				string label = Math.Round(val, 2).ToString("G6");
				canvas.DrawString(label, axisX - 52, sy - 8, 46, 16, HorizontalAlignment.Right, VerticalAlignment.Center);
			}
		}

		// Trục X và Y chính
		canvas.StrokeColor = Color.FromArgb("#0F172A");
		canvas.StrokeSize = 1.75f;
		canvas.DrawLine(plot.Left, axisY, plot.Right, axisY);
		canvas.DrawLine(axisX, plot.Top, axisX, plot.Bottom);

		// Mũi tên trục X
		canvas.DrawLine(plot.Right, axisY, plot.Right - 8, axisY - 4);
		canvas.DrawLine(plot.Right, axisY, plot.Right - 8, axisY + 4);
		canvas.DrawString("X", plot.Right - 18, axisY - 20, 14, 16, HorizontalAlignment.Center, VerticalAlignment.Center);

		// Mũi tên trục Y
		canvas.DrawLine(axisX, plot.Top, axisX - 4, plot.Top + 8);
		canvas.DrawLine(axisX, plot.Top, axisX + 4, plot.Top + 8);
		canvas.DrawString("Y", axisX + 8, plot.Top + 4, 14, 16, HorizontalAlignment.Left, VerticalAlignment.Center);

		// Nhãn gốc 0 nếu gốc tọa độ nằm trong vùng hiển thị
		if (origin.X >= plot.Left && origin.X <= plot.Right && origin.Y >= plot.Top && origin.Y <= plot.Bottom)
		{
			canvas.DrawString("0", origin.X - 18, origin.Y + 4, 16, 16, HorizontalAlignment.Right, VerticalAlignment.Top);
		}
	}

	private void DrawPolarOverlay(ICanvas canvas, RectF dirtyRect, RectF plot)
	{
		var center = GraphToScreen(0, 0, dirtyRect);
		float pxPerUnitX = plot.Width / (float)(2.0 * ScaleX);
		float pxPerUnitY = plot.Height / (float)(2.0 * ScaleY);

		canvas.StrokeColor = Color.FromArgb("#CBD5E1");
		canvas.StrokeSize = 1f;

		int div = Math.Max(2, Divisions);
		double ringStep = ScaleX / div;
		for (int i = 1; i <= div; i++)
		{
			double r = i * ringStep;
			float rx = (float)(r * pxPerUnitX);
			float ry = (float)(r * pxPerUnitY);
			canvas.DrawEllipse(center.X - rx, center.Y - ry, rx * 2f, ry * 2f);
		}

		float maxRadius = Math.Max(plot.Width, plot.Height);
		for (int deg = 0; deg < 360; deg += 30)
		{
			double rad = deg * Math.PI / 180.0;
			canvas.DrawLine(
				center.X,
				center.Y,
				center.X + (float)(maxRadius * Math.Cos(rad)),
				center.Y - (float)(maxRadius * Math.Sin(rad)));
		}
	}

	private void PlotCurve(ICanvas canvas, RectF dirtyRect, RectF plot, IEvaluatable expr, Color color, bool dashed)
	{
		int totalSteps = IsPolar
			? Math.Max(480, PolarSensitivity * 4)
			: Math.Max(400, (int)plot.Width * 2);

		double tMin = IsPolar ? 0.0 : ForwardX - ScaleX;
		double tMax = IsPolar ? 2.0 * Math.PI : ForwardX + ScaleX;
		double dt = (tMax - tMin) / totalSteps;

		var path = new PathF();
		bool hasSegment = false;
		bool hasLastPoint = false;
		float prevSy = 0;
		double prevVal = 0;

		for (int step = 0; step <= totalSteps; step++)
		{
			double t = tMin + step * dt;
			double evalArg = IsPolar && AngleMode == AngleMode.Degree
				? t * 180.0 / Math.PI
				: t;

			double yVal = expr.Evaluate(evalArg, AngleMode);
			if (!double.IsFinite(yVal))
			{
				hasLastPoint = false;
				continue;
			}

			double gx = IsPolar ? yVal * Math.Cos(t) : t;
			double gy = IsPolar ? yVal * Math.Sin(t) : yVal;

			var pt = GraphToScreen(gx, gy, dirtyRect);
			if (!float.IsFinite(pt.X) || !float.IsFinite(pt.Y) || Math.Abs(pt.Y - plot.Center.Y) > plot.Height * 4f)
			{
				hasLastPoint = false;
				continue;
			}

			bool asymptoteJump = hasLastPoint &&
				((prevVal * yVal < 0 && Math.Abs(pt.Y - prevSy) > plot.Height * 0.75f) ||
				 Math.Abs(pt.Y - prevSy) > plot.Height * 1.5f);

			if (!hasLastPoint || asymptoteJump)
			{
				path.MoveTo(pt);
				hasLastPoint = true;
			}
			else
			{
				path.LineTo(pt);
				hasSegment = true;
			}

			prevSy = pt.Y;
			prevVal = yVal;
		}

		if (!hasSegment)
		{
			return;
		}

		canvas.StrokeColor = color;
		canvas.StrokeSize = dashed ? Math.Max(1.5f, PenWidth * 0.8f) : PenWidth;
		canvas.StrokeLineCap = LineCap.Round;
		canvas.StrokeLineJoin = LineJoin.Round;
		canvas.StrokeDashPattern = dashed ? [6f, 4f] : null;
		canvas.DrawPath(path);
		canvas.StrokeDashPattern = null;
	}

	private void DrawLegend(ICanvas canvas, RectF plot)
	{
		var visibleItems = Items.Where(x => x.IsVisible).ToList();
		if (visibleItems.Count == 0)
		{
			return;
		}

		float x = plot.Left + 10;
		float y = plot.Top + 10;
		float rowHeight = 20f;
		float boxHeight = visibleItems.Count * rowHeight + 10f;

		canvas.FillColor = Colors.White.WithAlpha(0.88f);
		canvas.FillRoundedRectangle(x, y, 250, boxHeight, 6);
		canvas.StrokeColor = Color.FromArgb("#E2E8F0");
		canvas.StrokeSize = 1f;
		canvas.DrawRoundedRectangle(x, y, 250, boxHeight, 6);

		canvas.FontSize = 12f;
		for (int i = 0; i < visibleItems.Count; i++)
		{
			var item = visibleItems[i];
			float rowY = y + 6 + i * rowHeight;

			canvas.FillColor = item.Color;
			canvas.FillCircle(x + 12, rowY + 8, 4.5f);

			canvas.FontColor = item.IsValid ? Color.FromArgb("#0F172A") : Colors.Crimson;
			string text = item.IsValid
				? (item.ShowDerivative ? $"{item.DisplayText}  (+ f')" : item.DisplayText)
				: $"LỖI: {item.DisplayText}";
			canvas.DrawString(text, x + 24, rowY, 220, rowHeight, HorizontalAlignment.Left, VerticalAlignment.Center);
		}
	}
}
