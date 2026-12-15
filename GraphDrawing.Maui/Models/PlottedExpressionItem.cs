using System.ComponentModel;
using System.Runtime.CompilerServices;
using GraphLibrary;

namespace GraphDrawing.Maui.Models;

public sealed class PlottedExpressionItem : INotifyPropertyChanged
{
	public static readonly Color[] Palette =
	[
		Colors.Red,
		Colors.ForestGreen,
		Colors.RoyalBlue,
		Colors.Purple,
		Colors.DarkOrange,
		Colors.Teal,
		Colors.Crimson,
		Colors.SaddleBrown,
		Colors.Navy,
		Colors.Magenta
	];

	private Color _color;
	private bool _isVisible = true;
	private bool _showDerivative;

	public PlottedExpressionItem(IEvaluatable expression, Color color, bool isVisible = true)
	{
		Expression = expression ?? throw new ArgumentNullException(nameof(expression));
		_color = color;
		_isVisible = isVisible;
	}

	public IEvaluatable Expression { get; }

	public string DisplayText => Expression.ExpressionText;

	public bool IsValid => Expression.IsValid;

	public string? ErrorMessage => Expression.ErrorMessage;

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
			}
		}
	}

	public void CycleColor()
	{
		int currentIndex = Array.IndexOf(Palette, _color);
		Color = Palette[(currentIndex + 1 + Palette.Length) % Palette.Length];
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
