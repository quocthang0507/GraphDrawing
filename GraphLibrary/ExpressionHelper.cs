namespace GraphLibrary;

public static class ExpressionHelper
{
	public static List<string> Expressions { get; } = [];

	public static bool Cartesian { get; set; } = true;

	public static bool Polar { get; set; }

	public static double XStartValue { get; set; } = -8;

	public static double XEndValue { get; set; } = 8;

	public static double YStartValue { get; set; } = -8;

	public static double YEndValue { get; set; } = 8;

	public static AngleMode AngleMode { get; set; } = AngleMode.Radian;

	public static bool BlnDo
	{
		get => AngleMode == AngleMode.Degree;
		set => AngleMode = value ? AngleMode.Degree : AngleMode.Radian;
	}

	public static bool BlnRadian
	{
		get => AngleMode == AngleMode.Radian;
		set => AngleMode = value ? AngleMode.Radian : AngleMode.Degree;
	}
}
