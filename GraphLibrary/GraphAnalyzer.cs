using System.Globalization;
using System.Text;

namespace GraphLibrary;

public enum ExtremumKind
{
	LocalMaximum,
	LocalMinimum
}

public readonly record struct ExtremumPoint(double X, double Y, ExtremumKind Kind);

public readonly record struct ValueTableRow(double X, double Y);

/// <summary>
/// Các công cụ giải tích số: đạo hàm, tích phân, tìm nghiệm, tìm cực trị, giao điểm và xuất bảng giá trị.
/// </summary>
public static class GraphAnalyzer
{
	private const double DerivativeStep = 1e-5;
	private const double AsymptoteJumpThreshold = 1e4;

	public static double NumericalDerivative(IEvaluatable expr, double x, AngleMode mode)
	{
		ArgumentNullException.ThrowIfNull(expr);
		if (!expr.IsValid || !double.IsFinite(x))
		{
			return double.NaN;
		}

		double h = DerivativeStep * Math.Max(1.0, Math.Abs(x));
		double fPlus = expr.Evaluate(x + h, mode);
		double fMinus = expr.Evaluate(x - h, mode);
		if (!double.IsFinite(fPlus) || !double.IsFinite(fMinus))
		{
			return double.NaN;
		}

		return (fPlus - fMinus) / (2.0 * h);
	}

	/// <summary>
	/// Tính tích phân xác định trên [a, b] bằng quy tắc Simpson tổng hợp.
	/// </summary>
	public static double NumericalIntegral(IEvaluatable expr, double a, double b, AngleMode mode, int intervals = 1000)
	{
		ArgumentNullException.ThrowIfNull(expr);
		if (!expr.IsValid || !double.IsFinite(a) || !double.IsFinite(b) || intervals <= 0)
		{
			return double.NaN;
		}

		if (Math.Abs(b - a) < 1e-15)
		{
			return 0.0;
		}

		if (intervals % 2 != 0)
		{
			intervals++;
		}

		double h = (b - a) / intervals;
		double fa = expr.Evaluate(a, mode);
		double fb = expr.Evaluate(b, mode);
		if (!double.IsFinite(fa) || !double.IsFinite(fb))
		{
			return double.NaN;
		}

		double sum = fa + fb;
		for (int i = 1; i < intervals; i++)
		{
			double x = a + i * h;
			double fx = expr.Evaluate(x, mode);
			if (!double.IsFinite(fx))
			{
				return double.NaN;
			}

			sum += (i % 2 == 0 ? 2.0 : 4.0) * fx;
		}

		return sum * h / 3.0;
	}

	/// <summary>
	/// Tìm các nghiệm thực của f(x) = 0 trong [a, b] bằng quét khoảng + chia đôi (Bisection).
	/// Lọc bỏ tiệm cận đứng (nhảy dấu vô cực).
	/// </summary>
	public static List<double> FindRoots(IEvaluatable expr, double a, double b, AngleMode mode, int samples = 2000)
	{
		ArgumentNullException.ThrowIfNull(expr);
		var roots = new List<double>();
		if (!expr.IsValid || !double.IsFinite(a) || !double.IsFinite(b) || a >= b || samples < 2)
		{
			return roots;
		}

		double step = (b - a) / samples;
		double prevX = a;
		double prevY = expr.Evaluate(prevX, mode);

		if (double.IsFinite(prevY) && Math.Abs(prevY) < 1e-9)
		{
			AddUniqueRoot(roots, prevX);
		}

		for (int i = 1; i <= samples; i++)
		{
			double currX = i == samples ? b : a + i * step;
			double currY = expr.Evaluate(currX, mode);

			if (double.IsFinite(prevY) && double.IsFinite(currY))
			{
				if (Math.Abs(currY) < 1e-9)
				{
					AddUniqueRoot(roots, currX);
				}
				else if ((prevY < 0 && currY > 0) || (prevY > 0 && currY < 0))
				{
					// Bỏ qua tiệm cận đứng nếu nhảy giá trị quá lớn
					if (Math.Abs(currY - prevY) < AsymptoteJumpThreshold)
					{
						double? refined = BisectRoot(x => expr.Evaluate(x, mode), prevX, currX, prevY, currY);
						if (refined.HasValue)
						{
							AddUniqueRoot(roots, refined.Value);
						}
					}
				}
			}

			prevX = currX;
			prevY = currY;
		}

		return roots;
	}

	/// <summary>
	/// Tìm cực đại và cực tiểu địa phương của f(x) trong (a, b) dựa trên đổi dấu đạo hàm f'(x).
	/// </summary>
	public static List<ExtremumPoint> FindExtrema(IEvaluatable expr, double a, double b, AngleMode mode, int samples = 2000)
	{
		ArgumentNullException.ThrowIfNull(expr);
		var extrema = new List<ExtremumPoint>();
		if (!expr.IsValid || !double.IsFinite(a) || !double.IsFinite(b) || a >= b || samples < 4)
		{
			return extrema;
		}

		double step = (b - a) / samples;
		double prevX = a + step * 0.5;
		double prevD = NumericalDerivative(expr, prevX, mode);

		for (int i = 2; i < samples; i++)
		{
			double currX = a + (i - 0.5) * step;
			double currD = NumericalDerivative(expr, currX, mode);

			if (double.IsFinite(prevD) && double.IsFinite(currD) && Math.Abs(currD - prevD) < AsymptoteJumpThreshold)
			{
				if ((prevD > 0 && currD < 0) || (prevD < 0 && currD > 0))
				{
					var kind = prevD > 0 ? ExtremumKind.LocalMaximum : ExtremumKind.LocalMinimum;
					double? xStar = BisectRoot(x => NumericalDerivative(expr, x, mode), prevX, currX, prevD, currD, residualTolerance: 1e-3);
					if (xStar.HasValue)
					{
						double yStar = expr.Evaluate(xStar.Value, mode);
						if (double.IsFinite(yStar))
						{
							double roundedX = Math.Round(xStar.Value, 6);
							if (extrema.Count == 0 || Math.Abs(extrema[^1].X - roundedX) > 1e-4)
							{
								extrema.Add(new ExtremumPoint(xStar.Value, yStar, kind));
							}
						}
					}
				}
			}

			prevX = currX;
			prevD = currD;
		}

		return extrema;
	}

	/// <summary>
	/// Tìm giao điểm (hoành độ x, tung độ y) giữa hai hàm f(x) và g(x) trong [a, b].
	/// </summary>
	public static List<ValueTableRow> FindIntersections(IEvaluatable f, IEvaluatable g, double a, double b, AngleMode mode, int samples = 2000)
	{
		ArgumentNullException.ThrowIfNull(f);
		ArgumentNullException.ThrowIfNull(g);
		var result = new List<ValueTableRow>();
		if (!f.IsValid || !g.IsValid)
		{
			return result;
		}

		var diff = new DifferenceExpression(f, g);
		var xs = FindRoots(diff, a, b, mode, samples);
		foreach (double x in xs)
		{
			double y = f.Evaluate(x, mode);
			if (double.IsFinite(y))
			{
				result.Add(new ValueTableRow(x, y));
			}
		}
		return result;
	}

	/// <summary>
	/// Tạo bảng giá trị (x, f(x)) từ startX đến endX với bước nhảy step.
	/// </summary>
	public static List<ValueTableRow> GenerateValueTable(IEvaluatable expr, double startX, double endX, double step, AngleMode mode, int maxRows = 50000)
	{
		ArgumentNullException.ThrowIfNull(expr);
		var rows = new List<ValueTableRow>();
		if (!expr.IsValid || !double.IsFinite(startX) || !double.IsFinite(endX) || !double.IsFinite(step) || step <= 0 || startX > endX)
		{
			return rows;
		}

		int count = Math.Min((int)Math.Floor((endX - startX) / step + 1e-9) + 1, maxRows);
		for (int i = 0; i < count; i++)
		{
			double x = Math.Round(startX + i * step, 10);
			if (x > endX + 1e-9)
			{
				break;
			}
			double y = expr.Evaluate(x, mode);
			rows.Add(new ValueTableRow(x, y));
		}

		return rows;
	}

	public static void ExportValueTableToCsv(string filePath, IEvaluatable expr, IEnumerable<ValueTableRow> rows)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
		ArgumentNullException.ThrowIfNull(expr);
		ArgumentNullException.ThrowIfNull(rows);

		var sb = new StringBuilder();
		sb.AppendLine($"x,\"f(x) = {expr.ExpressionText.Replace("\"", "\"\"")}\"");
		foreach (var row in rows)
		{
			string xStr = row.X.ToString("G12", CultureInfo.InvariantCulture);
			string yStr = double.IsFinite(row.Y)
				? row.Y.ToString("G12", CultureInfo.InvariantCulture)
				: "NaN";
			sb.AppendLine($"{xStr},{yStr}");
		}

		File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	private static void AddUniqueRoot(List<double> roots, double candidate)
	{
		double clean = Math.Abs(candidate) < 1e-9 ? 0.0 : candidate;
		if (roots.Count == 0 || Math.Abs(roots[^1] - clean) > 1e-4)
		{
			roots.Add(clean);
		}
	}

	private static double? BisectRoot(Func<double, double> fn, double left, double right, double fLeft, double fRight, double residualTolerance = 1e-4)
	{
		double a = left, b = right, fa = fLeft, fb = fRight;
		for (int iter = 0; iter < 60; iter++)
		{
			double mid = 0.5 * (a + b);
			double fMid = fn(mid);
			if (!double.IsFinite(fMid))
			{
				return null;
			}

			if (Math.Abs(fMid) < 1e-12 || (b - a) < 1e-12)
			{
				return Math.Abs(fMid) <= residualTolerance ? mid : null;
			}

			if ((fa < 0 && fMid > 0) || (fa > 0 && fMid < 0))
			{
				b = mid;
				fb = fMid;
			}
			else
			{
				a = mid;
				fa = fMid;
			}
		}

		double finalMid = 0.5 * (a + b);
		double finalVal = fn(finalMid);
		return double.IsFinite(finalVal) && Math.Abs(finalVal) <= residualTolerance ? finalMid : null;
	}

	private sealed class DifferenceExpression(IEvaluatable f, IEvaluatable g) : IEvaluatable
	{
		public string ExpressionText
		{
			get => $"({f.ExpressionText}) - ({g.ExpressionText})";
			set { }
		}

		public bool IsValid => f.IsValid && g.IsValid;

		public string? ErrorMessage => f.ErrorMessage ?? g.ErrorMessage;

		public double Evaluate(double dvalueX) => Evaluate(dvalueX, ExpressionHelper.AngleMode);

		public double Evaluate(double dvalueX, AngleMode angleMode) =>
			f.Evaluate(dvalueX, angleMode) - g.Evaluate(dvalueX, angleMode);
	}
}
