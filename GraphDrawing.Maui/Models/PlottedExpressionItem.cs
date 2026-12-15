using System.ComponentModel;
using System.Runtime.CompilerServices;
using GraphLibrary;

namespace GraphDrawing.Maui.Models;

public sealed class PlottedExpressionItem : INotifyPropertyChanged
{
	public static readonly Color[] Palette =
	[
		Color.FromArgb("#EF4444"),
		Color.FromArgb("#16A34A"),
		Color.FromArgb("#2563EB"),
		Color.FromArgb("#9333EA"),
		Color.FromArgb("#EA580C"),
		Color.FromArgb("#0D9488"),
		Color.FromArgb("#DB2777"),
		Color.FromArgb("#854D0E"),
		Color.FromArgb("#1E3A8A"),
		Color.FromArgb("#4F46E5")
	];

	private IEvaluatable _expression;
	private Color _color;
	private bool _isVisible;
	private bool _showDerivative;

	public PlottedExpressionItem(IEvaluatable expression, Color color, bool isVisible = true)
	{
		_expression = expression ?? throw new ArgumentNullException(nameof(expression));
		_color = color;
		_isVisible = isVisible;
	}

	public IEvaluatable Expression
	{
		get => _expression;
		set
		{
			_expression = value ?? throw new ArgumentNullException(nameof(value));
			OnPropertyChanged();
			OnPropertyChanged(nameof(DisplayText));
			OnPropertyChanged(nameof(IsValid));
			OnPropertyChanged(nameof(ErrorMessage));
		}
	}

	public string DisplayText => _expression.ExpressionText;

	public bool IsValid => _expression.IsValid;

	public string? ErrorMessage => _expression.ErrorMessage;

	public Color Color
	{
		get => _color;
		set
		{
			if (_color != value)
			{
				_color = value;
				OnPropertyChanged();
			}
		}
	}

	public bool IsVisible
	{
		get => _isVisible;
		set
		{
			if (_isVisible != value)
			{
				_isVisible = value;
				OnPropertyChanged();
			}
		}
	}

	public bool ShowDerivative
	{
		get => _showDerivative;
		set
		{
			if (_showDerivative != value)
			{
				_showDerivative = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(DerivativeButtonBg));
				OnPropertyChanged(nameof(DerivativeButtonText));
			}
		}
	}

	public Color DerivativeButtonBg => _showDerivative ? Color.FromArgb("#4338CA") : Color.FromArgb("#EEF2FF");

	public Color DerivativeButtonText => _showDerivative ? Colors.White : Color.FromArgb("#4338CA");

	public void CycleColor()
	{
		int currentIndex = Array.IndexOf(Palette, _color);
		Color = Palette[(currentIndex + 1 + Palette.Length) % Palette.Length];
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
