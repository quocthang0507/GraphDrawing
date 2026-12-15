namespace GraphDrawing.Maui.Models;

public enum SpecialPointKind
{
	Root,
	LocalMaximum,
	LocalMinimum,
	Intersection
}

public sealed record SpecialPointMarker(double X, double Y, SpecialPointKind Kind, string Label);
