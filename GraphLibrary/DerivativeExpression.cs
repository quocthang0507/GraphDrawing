namespace GraphLibrary;

/// <summary>
/// Biểu diễn đạo hàm số bậc 1 f'(x) của một biểu thức gốc để có thể vẽ trực tiếp trên đồ thị.
/// </summary>
public sealed class DerivativeExpression : IEvaluatable
{
	private readonly IEvaluatable _source;

	public DerivativeExpression(IEvaluatable source)
	{
		_source = source ?? throw new ArgumentNullException(nameof(source));
	}

	public IEvaluatable Source => _source;

	public string ExpressionText
	{
		get => $"d/dx({_source.ExpressionText})";
		set => _source.ExpressionText = value;
	}

	public bool IsValid => _source.IsValid;

	public string? ErrorMessage => _source.ErrorMessage;

	public double Evaluate(double dvalueX) => Evaluate(dvalueX, ExpressionHelper.AngleMode);

	public double Evaluate(double dvalueX, AngleMode angleMode) =>
		GraphAnalyzer.NumericalDerivative(_source, dvalueX, angleMode);
}
