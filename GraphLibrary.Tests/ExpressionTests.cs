using System.Globalization;
using GraphLibrary;

namespace GraphLibrary.Tests;

public class ExpressionTests
{
	private const double Tol = 1e-9;

	[Fact]
	public void BasicArithmetic_AndPrecedence_WorkCorrectly()
	{
		var expr = new Expression("2 + 3 * 4 - 6 / 2");
		Assert.True(expr.IsValid);
		Assert.Null(expr.ErrorMessage);
		Assert.Equal(11.0, expr.Evaluate(0), Tol);
	}

	[Fact]
	public void Power_IsRightAssociative()
	{
		var expr = new Expression("2^3^2");
		Assert.True(expr.IsValid);
		Assert.Equal(512.0, expr.Evaluate(0), Tol);
	}

	[Fact]
	public void UnaryMinus_AndExponentPrecedence_WorkCorrectly()
	{
		var negPower = new Expression("-x^2");
		var parenNegPower = new Expression("(-x)^2");
		var negExp = new Expression("2^-3");

		Assert.True(negPower.IsValid);
		Assert.True(parenNegPower.IsValid);
		Assert.True(negExp.IsValid);

		Assert.Equal(-9.0, negPower.Evaluate(3.0), Tol);
		Assert.Equal(9.0, parenNegPower.Evaluate(3.0), Tol);
		Assert.Equal(0.125, negExp.Evaluate(0.0), Tol);
	}

	[Fact]
	public void ImplicitMultiplication_WorksForAllForms()
	{
		Assert.Equal(10.0, new Expression("2x").Evaluate(5), Tol);
		Assert.Equal(3.0, new Expression("3sin(x)").Evaluate(Math.PI / 2, AngleMode.Radian), Tol);
		Assert.Equal(8.0, new Expression("(x+1)(x-1)").Evaluate(3), Tol);
		Assert.Equal(2.0 * Math.PI, new Expression("2pi").Evaluate(0), Tol);
		Assert.Equal(2.0 * Math.E, new Expression("2e").Evaluate(0), Tol);
		Assert.Equal(2.0 * Math.Exp(2.0), new Expression("2e^x").Evaluate(2), Tol);
	}

	[Fact]
	public void Whitespace_AndScientificNotation_AreSupported()
	{
		var expr = new Expression("  1e-3 * x + 2.5E2  ");
		Assert.True(expr.IsValid);
		Assert.Equal(250.005, expr.Evaluate(5.0), Tol);
	}

	[Fact]
	public void Parsing_IsInvariantUnderCommaDecimalCulture()
	{
		var originalCulture = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
			var expr = new Expression("2.5 * x + 1.25");
			Assert.True(expr.IsValid);
			Assert.Equal(6.25, expr.Evaluate(2.0), Tol);
		}
		finally
		{
			CultureInfo.CurrentCulture = originalCulture;
		}
	}

	[Fact]
	public void Constants_AndAliases_EvaluateAccurately()
	{
		Assert.Equal(Math.PI, new Expression("pi").Evaluate(0), Tol);
		Assert.Equal(Math.PI, new Expression("π").Evaluate(0), Tol);
		Assert.Equal(Math.E, new Expression("e").Evaluate(0), Tol);
		Assert.Equal(Math.Tau, new Expression("tau").Evaluate(0), Tol);
		Assert.Equal((1.0 + Math.Sqrt(5.0)) / 2.0, new Expression("phi").Evaluate(0), Tol);
		Assert.Equal(4.0, new Expression("t").Evaluate(4), Tol);
		Assert.Equal(4.0, new Expression("θ").Evaluate(4), Tol);
	}

	[Fact]
	public void TrigFunctions_RespectRadianAndDegreeModes()
	{
		var sinExpr = new Expression("sin(x)");
		var cosExpr = new Expression("cos(x)");
		var tanExpr = new Expression("tan(x)");
		var asinExpr = new Expression("arcsin(x)");
		var acosExpr = new Expression("acos(x)");
		var atanExpr = new Expression("arctan(x)");

		Assert.Equal(1.0, sinExpr.Evaluate(90.0, AngleMode.Degree), Tol);
		Assert.Equal(0.5, cosExpr.Evaluate(60.0, AngleMode.Degree), Tol);
		Assert.Equal(1.0, tanExpr.Evaluate(45.0, AngleMode.Degree), Tol);

		Assert.Equal(90.0, asinExpr.Evaluate(1.0, AngleMode.Degree), Tol);
		Assert.Equal(60.0, acosExpr.Evaluate(0.5, AngleMode.Degree), Tol);
		Assert.Equal(45.0, atanExpr.Evaluate(1.0, AngleMode.Degree), Tol);

		Assert.Equal(1.0, sinExpr.Evaluate(Math.PI / 2.0, AngleMode.Radian), Tol);
		Assert.Equal(Math.PI / 2.0, asinExpr.Evaluate(1.0, AngleMode.Radian), Tol);
	}

	[Fact]
	public void NonTrigFunctions_DoNotScaleByDegreeFactor()
	{
		// Lỗi cũ ở .NET Framework nhân nhầm pi/180 vào ln, sqrt, abs, exp, log...
		Assert.Equal(5.0, new Expression("abs(-5)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(1.0, new Expression("ln(e)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(2.0, new Expression("log(100)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(3.0, new Expression("log2(8)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(100.0, new Expression("antilog(2)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(2.0, new Expression("sqrt(4)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(3.0, new Expression("cbrt(27)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(1.0, new Expression("exp(0)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(0.0, new Expression("sinh(0)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(3.0, new Expression("floor(3.9)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(4.0, new Expression("ceil(3.1)").Evaluate(0, AngleMode.Degree), Tol);
		Assert.Equal(-1.0, new Expression("sign(-42)").Evaluate(0, AngleMode.Degree), Tol);
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("sin(x")]
	[InlineData("(x + 1))")]
	[InlineData("unknownFunc(x)")]
	[InlineData("1 + * 2")]
	[InlineData("sin()")]
	[InlineData("sin")]
	public void InvalidExpressions_AreRejectedWithErrorMessage(string text)
	{
		var expr = new Expression(text);
		Assert.False(expr.IsValid);
		Assert.False(string.IsNullOrWhiteSpace(expr.ErrorMessage));
		Assert.True(double.IsNaN(expr.Evaluate(1.0)));
	}

	[Fact]
	public void GetTheta_AndGetR_HandleOriginAndAllQuadrants()
	{
		Assert.Equal(0.0, Expression.GetTheta(0, 0), Tol);
		Assert.Equal(Math.PI / 2.0, Expression.GetTheta(0, 5), Tol);
		Assert.Equal(3.0 * Math.PI / 2.0, Expression.GetTheta(0, -5), Tol);
		Assert.Equal(Math.PI, Expression.GetTheta(-5, 0), Tol);
		Assert.Equal(7.0 * Math.PI / 4.0, Expression.GetTheta(1, -1), Tol);
		Assert.Equal(5.0, Expression.GetR(3, 4), Tol);
	}

	[Fact]
	public void IsSupportedFunction_RecognizesValidAndAliases()
	{
		Assert.True(Expression.IsSupportedFunction("sin"));
		Assert.True(Expression.IsSupportedFunction("SIN"));
		Assert.True(Expression.IsSupportedFunction("asin"));
		Assert.True(Expression.IsSupportedFunction("log2"));
		Assert.False(Expression.IsSupportedFunction("not_a_func"));
		Assert.False(Expression.IsSupportedFunction(""));
	}
}
