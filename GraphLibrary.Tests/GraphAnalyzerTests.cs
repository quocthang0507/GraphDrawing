using GraphLibrary;

namespace GraphLibrary.Tests;

public class GraphAnalyzerTests
{
	[Fact]
	public void NumericalDerivative_ComputesAccurateSlope()
	{
		var square = new Expression("x^2");
		var sinExpr = new Expression("sin(x)");

		Assert.Equal(6.0, GraphAnalyzer.NumericalDerivative(square, 3.0, AngleMode.Radian), 1e-5);
		Assert.Equal(Math.Cos(1.0), GraphAnalyzer.NumericalDerivative(sinExpr, 1.0, AngleMode.Radian), 1e-5);

		var derivWrapper = new DerivativeExpression(square);
		Assert.Equal("d/dx(x^2)", derivWrapper.ExpressionText);
		Assert.Equal(6.0, derivWrapper.Evaluate(3.0, AngleMode.Radian), 1e-5);
	}

	[Fact]
	public void NumericalIntegral_ComputesDefiniteIntegral()
	{
		var square = new Expression("x^2");
		var sinExpr = new Expression("sin(x)");

		Assert.Equal(9.0, GraphAnalyzer.NumericalIntegral(square, 0.0, 3.0, AngleMode.Radian), 1e-6);
		Assert.Equal(2.0, GraphAnalyzer.NumericalIntegral(sinExpr, 0.0, Math.PI, AngleMode.Radian), 1e-6);
	}

	[Fact]
	public void FindRoots_FindsRealRoots_AndIgnoresVerticalAsymptotes()
	{
		var quadratic = new Expression("x^2 - 4");
		var roots = GraphAnalyzer.FindRoots(quadratic, -5, 5, AngleMode.Radian);

		Assert.Equal(2, roots.Count);
		Assert.Equal(-2.0, roots[0], 1e-4);
		Assert.Equal(2.0, roots[1], 1e-4);

		var reciprocal = new Expression("1/x");
		var asymptoteRoots = GraphAnalyzer.FindRoots(reciprocal, -5, 5, AngleMode.Radian);
		Assert.Empty(asymptoteRoots);
	}

	[Fact]
	public void FindExtrema_LocatesLocalMinimumAndMaximum()
	{
		var cubic = new Expression("x^3 - 3*x");
		var extrema = GraphAnalyzer.FindExtrema(cubic, -3, 3, AngleMode.Radian);

		Assert.Equal(2, extrema.Count);
		Assert.Equal(ExtremumKind.LocalMaximum, extrema[0].Kind);
		Assert.Equal(-1.0, extrema[0].X, 1e-3);
		Assert.Equal(2.0, extrema[0].Y, 1e-3);

		Assert.Equal(ExtremumKind.LocalMinimum, extrema[1].Kind);
		Assert.Equal(1.0, extrema[1].X, 1e-3);
		Assert.Equal(-2.0, extrema[1].Y, 1e-3);
	}

	[Fact]
	public void FindIntersections_FindsCrossingPoints()
	{
		var f = new Expression("x^2");
		var g = new Expression("x");
		var pts = GraphAnalyzer.FindIntersections(f, g, -2, 3, AngleMode.Radian);

		Assert.Equal(2, pts.Count);
		Assert.Equal(0.0, pts[0].X, 1e-4);
		Assert.Equal(0.0, pts[0].Y, 1e-4);
		Assert.Equal(1.0, pts[1].X, 1e-4);
		Assert.Equal(1.0, pts[1].Y, 1e-4);
	}

	[Fact]
	public void GenerateValueTable_AndExportCsv_WorkCorrectly()
	{
		var expr = new Expression("2*x + 1");
		var rows = GraphAnalyzer.GenerateValueTable(expr, 0, 2, 0.5, AngleMode.Radian);

		Assert.Equal(5, rows.Count);
		Assert.Equal(0.0, rows[0].X, 1e-9);
		Assert.Equal(1.0, rows[0].Y, 1e-9);
		Assert.Equal(2.0, rows[4].X, 1e-9);
		Assert.Equal(5.0, rows[4].Y, 1e-9);

		string tempFile = Path.Combine(Path.GetTempPath(), $"graph_test_{Guid.NewGuid():N}.csv");
		try
		{
			GraphAnalyzer.ExportValueTableToCsv(tempFile, expr, rows);
			string[] lines = File.ReadAllLines(tempFile);
			Assert.Equal(6, lines.Length);
			Assert.StartsWith("x,\"f(x) = 2*x + 1\"", lines[0]);
			Assert.Equal("2,5", lines[5]);
		}
		finally
		{
			if (File.Exists(tempFile))
			{
				File.Delete(tempFile);
			}
		}
	}
}
