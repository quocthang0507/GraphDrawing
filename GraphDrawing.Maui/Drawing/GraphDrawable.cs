using GraphDrawing.Maui.Models;
using GraphLibrary;

namespace GraphDrawing.Maui.Drawing;

public sealed class GraphDrawable : IDrawable
{
	public IList<PlottedExpressionItem> Items { get; set; } = [];
	public IList<SpecialPointMarker> SpecialPoints { get; } = [];
	public IEvaluatable? PreviewExpression { get; set; }

	public double ScaleX { get; set; } = 8;
	public double ScaleY { get; set; } = 8;
	public double ForwardX { get; set; }
	public double ForwardY { get; set; }

	public bool ShowGrid { get; set; } = true;
	public bool ShowMinorGrid { get; set; } = true;
	public bool ShowLegend { get; set; } = true;
	public bool ShowCrosshair { get; set; } = true;
	public bool IsDarkTheme { get; set; }
	public float PenWidth { get; set; } = 2.2f;

	public bool IsPolar { get; set; }
	public AngleMode AngleMode { get; set; } = AngleMode.Radian;
	public int PolarSensitivity { get; set; } = 120;

	public PointF? HoverPoint { get; set; }

	public static RectF GetPlotRect(RectF dirtyRect)
	{
		const float marginLeft = 14f;
		const float marginRight = 14f;
		const float marginTop = 12f;
		const float marginBottom = 12f;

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

	public void ZoomAt(PointF screenPt, RectF rect, double factor)
	{
		var (beforeX, beforeY) = ScreenToGraph(screenPt, rect);
		Zoom(factor, factor);
		var (afterX, afterY) = ScreenToGraph(screenPt, rect);
		ForwardX += beforeX - afterX;
		ForwardY += beforeY - afterY;
	}

	public void EqualizeAspectRatio(RectF rect)
	{
		var plot = GetPlotRect(rect);
		if (plot.Width <= 0 || plot.Height <= 0)
		{
			return;
		}

		double targetScaleY = ScaleX * (plot.Height / plot.Width);
		if (targetScaleY is >= 1e-4 and <= 1e6)
		{
			ScaleY = targetScaleY;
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
		ForwardX += dxDiv * ScaleX / 4.0;
		ForwardY += dyDiv * ScaleY / 4.0;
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
		PolarSensitivity = 120;
	}

	public bool TryGetSnapPoint(PointF hover, RectF rect, out double snapX, out double snapY, out PlottedExpressionItem? snappedItem, out PointF screenPoint)
	{
		snapX = 0;
		snapY = 0;
		snappedItem = null;
		screenPoint = PointF.Zero;

		var plot = GetPlotRect(rect);
		if (IsPolar || !plot.Contains(hover))
		{
			return false;
		}

		var (gx, _) = ScreenToGraph(hover, rect);
		float bestDist = 28f;

		foreach (var item in Items)
		{
			if (!item.IsVisible || !item.Expression.IsValid)
			{
				continue;
			}

			double fy = item.Expression.Evaluate(gx, AngleMode);
			if (!double.IsFinite(fy))
			{
				continue;
			}

			var candidatePt = GraphToScreen(gx, fy, rect);
			if (!plot.Contains(candidatePt))
			{
				continue;
			}

			float dist = Math.Abs(candidatePt.Y - hover.Y);
			if (dist < bestDist)
			{
				bestDist = dist;
				snapX = gx;
				snapY = fy;
				snappedItem = item;
				screenPoint = candidatePt;
			}
		}

		return snappedItem is not null;
	}

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		canvas.SaveState();
		canvas.Antialias = true;

		Color bgColor = IsDarkTheme ? Color.FromArgb("#0F172A") : Colors.White;
		Color borderColor = IsDarkTheme ? Color.FromArgb("#334155") : Color.FromArgb("#D0D7DE");

		canvas.FillColor = bgColor;
		canvas.FillRectangle(dirtyRect);

		var plot = GetPlotRect(dirtyRect);
		if (plot.Width <= 40 || plot.Height <= 40)
		{
			canvas.RestoreState();
			return;
		}

		canvas.StrokeColor = borderColor;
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

			PlotCurve(canvas, dirtyRect, plot, item.Expression, item.Color, dashed: false, PenWidth);

			if (item.ShowDerivative)
			{
				var deriv = new DerivativeExpression(item.Expression);
				PlotCurve(canvas, dirtyRect, plot, deriv, item.Color.WithAlpha(0.75f), dashed: true, Math.Max(1.5f, PenWidth * 0.8f));
			}
		}

		if (PreviewExpression is { IsValid: true })
		{
			Color previewColor = IsDarkTheme ? Color.FromArgb("#A5B4FC").WithAlpha(0.75f) : Color.FromArgb("#4F46E5").WithAlpha(0.55f);
			PlotCurve(canvas, dirtyRect, plot, PreviewExpression, previewColor, dashed: true, 2f);
		}

		DrawSpecialPoints(canvas, dirtyRect, plot);

		if (ShowCrosshair && HoverPoint is PointF hover && plot.Contains(hover))
		{
			canvas.StrokeColor = IsDarkTheme ? Color.FromArgb("#64748B") : Color.FromArgb("#94A3B8");
			canvas.StrokeSize = 1f;
			canvas.StrokeDashPattern = [4f, 4f];
			canvas.DrawLine(plot.Left, hover.Y, plot.Right, hover.Y);
			canvas.DrawLine(hover.X, plot.Top, hover.X, plot.Bottom);
			canvas.StrokeDashPattern = null;

			if (TryGetSnapPoint(hover, dirtyRect, out double sxVal, out double syVal, out var snappedItem, out var snapPt) && snappedItem is not null)
			{
				DrawSnapTooltip(canvas, plot, snapPt, sxVal, syVal, snappedItem.Color);
			}
		}

		if (ShowLegend)
		{
			DrawLegend(canvas, plot);
		}

		canvas.RestoreState();
	}

	private static (double Step, int MinorDivisions) CalculateNiceStep(double halfRange, float halfPixels)
	{
		if (halfRange <= 0 || halfPixels <= 1)
		{
			return (1.0, 5);
		}

		double target = halfRange * 68.0 / halfPixels;
		double pow10 = Math.Pow(10.0, Math.Floor(Math.Log10(target)));
		double norm = target / pow10;

		if (norm <= 1.5)
		{
			return (1.0 * pow10, 5);
		}
		if (norm <= 3.0)
		{
			return (2.0 * pow10, 4);
		}
		if (norm <= 7.0)
		{
			return (5.0 * pow10, 5);
		}
		return (10.0 * pow10, 5);
	}

	private void DrawAxesAndGrid(ICanvas canvas, RectF dirtyRect, RectF plot)
	{
		var (stepX, minorX) = CalculateNiceStep(ScaleX, plot.Width / 2f);
		var (stepY, minorY) = CalculateNiceStep(ScaleY, plot.Height / 2f);

		Color majorGridColor = IsDarkTheme ? Color.FromArgb("#334155") : Color.FromArgb("#CBD5E1");
		Color minorGridColor = IsDarkTheme ? Color.FromArgb("#1E293B") : Color.FromArgb("#F1F5F9");
		Color axisColor = IsDarkTheme ? Color.FromArgb("#E2E8F0") : Color.FromArgb("#0F172A");
		Color tickColor = IsDarkTheme ? Color.FromArgb("#94A3B8") : Color.FromArgb("#475569");
		Color labelColor = IsDarkTheme ? Color.FromArgb("#CBD5E1") : Color.FromArgb("#334155");

		var origin = GraphToScreen(0, 0, dirtyRect);
		float axisY = Math.Clamp(origin.Y, plot.Top + 18, plot.Bottom - 22);
		float axisX = Math.Clamp(origin.X, plot.Left + 44, plot.Right - 18);

		double minX = ForwardX - ScaleX;
		double maxX = ForwardX + ScaleX;
		double minY = ForwardY - ScaleY;
		double maxY = ForwardY + ScaleY;

		// Lưới phụ
		if (ShowGrid && ShowMinorGrid)
		{
			canvas.StrokeColor = minorGridColor;
			canvas.StrokeSize = 1f;

			double subStepX = stepX / minorX;
			long minStartX = (long)Math.Floor(minX / subStepX);
			long minEndX = (long)Math.Ceiling(maxX / subStepX);
			for (long i = minStartX; i <= minEndX; i++)
			{
				if (i % minorX == 0)
				{
					continue;
				}
				float sx = GraphToScreen(i * subStepX, 0, dirtyRect).X;
				if (sx >= plot.Left && sx <= plot.Right)
				{
					canvas.DrawLine(sx, plot.Top, sx, plot.Bottom);
				}
			}

			double subStepY = stepY / minorY;
			long minStartY = (long)Math.Floor(minY / subStepY);
			long minEndY = (long)Math.Ceiling(maxY / subStepY);
			for (long i = minStartY; i <= minEndY; i++)
			{
				if (i % minorY == 0)
				{
					continue;
				}
				float sy = GraphToScreen(0, i * subStepY, dirtyRect).Y;
				if (sy >= plot.Top && sy <= plot.Bottom)
				{
					canvas.DrawLine(plot.Left, sy, plot.Right, sy);
				}
			}
		}

		// Lưới chính & nhãn trục X
		canvas.FontColor = labelColor;
		canvas.FontSize = 11f;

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
				canvas.StrokeColor = majorGridColor;
				canvas.StrokeSize = 1f;
				canvas.DrawLine(sx, plot.Top, sx, plot.Bottom);
			}

			canvas.StrokeColor = tickColor;
			canvas.StrokeSize = 1f;
			canvas.DrawLine(sx, axisY - 4, sx, axisY + 4);

			if (i != 0)
			{
				string label = Math.Round(val, 6).ToString("G6");
				canvas.DrawString(label, sx - 28, axisY + 6, 56, 16, HorizontalAlignment.Center, VerticalAlignment.Top);
			}
		}

		// Lưới chính & nhãn trục Y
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
				canvas.StrokeColor = majorGridColor;
				canvas.StrokeSize = 1f;
				canvas.DrawLine(plot.Left, sy, plot.Right, sy);
			}

			canvas.StrokeColor = tickColor;
			canvas.StrokeSize = 1f;
			canvas.DrawLine(axisX - 4, sy, axisX + 4, sy);

			if (i != 0)
			{
				string label = Math.Round(val, 6).ToString("G6");
				canvas.DrawString(label, axisX - 58, sy - 8, 52, 16, HorizontalAlignment.Right, VerticalAlignment.Center);
			}
		}

		// Trục X và Y
		canvas.StrokeColor = axisColor;
		canvas.StrokeSize = 1.75f;
		canvas.DrawLine(plot.Left, axisY, plot.Right, axisY);
		canvas.DrawLine(axisX, plot.Top, axisX, plot.Bottom);

		canvas.DrawLine(plot.Right, axisY, plot.Right - 8, axisY - 4);
		canvas.DrawLine(plot.Right, axisY, plot.Right - 8, axisY + 4);
		canvas.FontColor = axisColor;
		canvas.DrawString("X", plot.Right - 18, axisY - 20, 14, 16, HorizontalAlignment.Center, VerticalAlignment.Center);

		canvas.DrawLine(axisX, plot.Top, axisX - 4, plot.Top + 8);
		canvas.DrawLine(axisX, plot.Top, axisX + 4, plot.Top + 8);
		canvas.DrawString("Y", axisX + 8, plot.Top + 4, 14, 16, HorizontalAlignment.Left, VerticalAlignment.Center);

		if (origin.X >= plot.Left && origin.X <= plot.Right && origin.Y >= plot.Top && origin.Y <= plot.Bottom)
		{
			canvas.FontColor = labelColor;
			canvas.DrawString("0", origin.X - 18, origin.Y + 4, 16, 16, HorizontalAlignment.Right, VerticalAlignment.Top);
		}
	}

	private void DrawPolarOverlay(ICanvas canvas, RectF dirtyRect, RectF plot)
	{
		var center = GraphToScreen(0, 0, dirtyRect);
		float pxPerUnitX = plot.Width / (float)(2.0 * ScaleX);
		float pxPerUnitY = plot.Height / (float)(2.0 * ScaleY);

		canvas.StrokeColor = IsDarkTheme ? Color.FromArgb("#475569") : Color.FromArgb("#CBD5E1");
		canvas.StrokeSize = 1f;

		var (stepX, _) = CalculateNiceStep(ScaleX, plot.Width / 2f);
		for (double r = stepX; r <= ScaleX * 2.5; r += stepX)
		{
			float rx = (float)(r * pxPerUnitX);
			float ry = (float)(r * pxPerUnitY);
			canvas.DrawEllipse(center.X - rx, center.Y - ry, rx * 2f, ry * 2f);
		}

		float maxRadius = Math.Max(plot.Width, plot.Height) * 1.5f;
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

	private void PlotCurve(ICanvas canvas, RectF dirtyRect, RectF plot, IEvaluatable expr, Color color, bool dashed, float strokeWidth)
	{
		int totalSteps = IsPolar
			? Math.Max(540, PolarSensitivity * 4)
			: Math.Max(450, (int)plot.Width * 2);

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
		canvas.StrokeSize = strokeWidth;
		canvas.StrokeLineCap = LineCap.Round;
		canvas.StrokeLineJoin = LineJoin.Round;
		canvas.StrokeDashPattern = dashed ? [6f, 4f] : null;
		canvas.DrawPath(path);
		canvas.StrokeDashPattern = null;
	}

	private void DrawSpecialPoints(ICanvas canvas, RectF dirtyRect, RectF plot)
	{
		if (SpecialPoints.Count == 0)
		{
			return;
		}

		Color ringColor = IsDarkTheme ? Color.FromArgb("#0F172A") : Colors.White;
		Color pillBg = IsDarkTheme ? Color.FromArgb("#1E293B").WithAlpha(0.92f) : Colors.White.WithAlpha(0.92f);
		Color textColor = IsDarkTheme ? Color.FromArgb("#F1F5F9") : Color.FromArgb("#0F172A");

		canvas.FontSize = 11f;
		foreach (var marker in SpecialPoints)
		{
			var pt = GraphToScreen(marker.X, marker.Y, dirtyRect);
			if (!plot.Contains(pt))
			{
				continue;
			}

			Color fillColor = marker.Kind switch
			{
				SpecialPointKind.Root => Color.FromArgb("#16A34A"),
				SpecialPointKind.LocalMaximum => Color.FromArgb("#EA580C"),
				SpecialPointKind.LocalMinimum => Color.FromArgb("#9333EA"),
				SpecialPointKind.Intersection => Color.FromArgb("#DC2626"),
				_ => Color.FromArgb("#2563EB")
			};

			canvas.FillColor = fillColor;
			canvas.FillCircle(pt, 5.5f);
			canvas.StrokeColor = ringColor;
			canvas.StrokeSize = 1.75f;
			canvas.DrawCircle(pt, 5.5f);

			float labelW = Math.Clamp(marker.Label.Length * 7f + 12f, 64f, 165f);
			float lx = Math.Clamp(pt.X + 8f, plot.Left + 4f, plot.Right - labelW - 4f);
			float ly = Math.Clamp(pt.Y - 24f, plot.Top + 4f, plot.Bottom - 24f);

			canvas.FillColor = pillBg;
			canvas.FillRoundedRectangle(lx, ly, labelW, 20f, 5f);
			canvas.StrokeColor = fillColor;
			canvas.StrokeSize = 1f;
			canvas.DrawRoundedRectangle(lx, ly, labelW, 20f, 5f);

			canvas.FontColor = textColor;
			canvas.DrawString(marker.Label, lx + 4f, ly, labelW - 8f, 20f, HorizontalAlignment.Center, VerticalAlignment.Center);
		}
	}

	private void DrawSnapTooltip(ICanvas canvas, RectF plot, PointF snapPt, double xVal, double yVal, Color curveColor)
	{
		canvas.FillColor = curveColor;
		canvas.FillCircle(snapPt, 6f);
		canvas.StrokeColor = IsDarkTheme ? Color.FromArgb("#0F172A") : Colors.White;
		canvas.StrokeSize = 2f;
		canvas.DrawCircle(snapPt, 6f);

		string text = $"({Math.Round(xVal, 3):G6}, {Math.Round(yVal, 4):G7})";
		float boxW = Math.Max(110f, text.Length * 7.2f + 16f);
		const float boxH = 24f;
		float bx = snapPt.X + 12f + boxW <= plot.Right ? snapPt.X + 12f : snapPt.X - boxW - 12f;
		float by = Math.Clamp(snapPt.Y - 30f, plot.Top + 6f, plot.Bottom - boxH - 6f);

		canvas.FillColor = IsDarkTheme ? Color.FromArgb("#1E293B").WithAlpha(0.95f) : Color.FromArgb("#0F172A").WithAlpha(0.90f);
		canvas.FillRoundedRectangle(bx, by, boxW, boxH, 6f);
		canvas.StrokeColor = curveColor;
		canvas.StrokeSize = 1.25f;
		canvas.DrawRoundedRectangle(bx, by, boxW, boxH, 6f);

		canvas.FontColor = Colors.White;
		canvas.FontSize = 11.5f;
		canvas.DrawString(text, bx + 6f, by, boxW - 12f, boxH, HorizontalAlignment.Center, VerticalAlignment.Center);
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

		canvas.FillColor = IsDarkTheme
			? Color.FromArgb("#1E293B").WithAlpha(0.88f)
			: Colors.White.WithAlpha(0.90f);
		canvas.FillRoundedRectangle(x, y, 250, boxHeight, 6);
		canvas.StrokeColor = IsDarkTheme ? Color.FromArgb("#334155") : Color.FromArgb("#E2E8F0");
		canvas.StrokeSize = 1f;
		canvas.DrawRoundedRectangle(x, y, 250, boxHeight, 6);

		canvas.FontSize = 12f;
		Color normalText = IsDarkTheme ? Color.FromArgb("#F1F5F9") : Color.FromArgb("#0F172A");
		for (int i = 0; i < visibleItems.Count; i++)
		{
			var item = visibleItems[i];
			float rowY = y + 6 + i * rowHeight;

			canvas.FillColor = item.Color;
			canvas.FillCircle(x + 12, rowY + 8, 4.5f);

			canvas.FontColor = item.IsValid ? normalText : Colors.Crimson;
			string text = item.IsValid
				? (item.ShowDerivative ? $"{item.DisplayText}  (+ f')" : item.DisplayText)
				: $"LỖI: {item.DisplayText}";
			canvas.DrawString(text, x + 24, rowY, 220, rowHeight, HorizontalAlignment.Left, VerticalAlignment.Center);
		}
	}
}
