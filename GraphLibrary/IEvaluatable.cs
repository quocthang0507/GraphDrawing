namespace GraphLibrary;

public interface IEvaluatable
{
	/// <summary>
	/// Chuỗi biểu thức toán học.
	/// </summary>
	string ExpressionText { get; set; }

	/// <summary>
	/// Cho biết biểu thức có hợp lệ về cú pháp và có thể tính toán hay không.
	/// </summary>
	bool IsValid { get; }

	/// <summary>
	/// Thông báo lỗi cú pháp (null nếu biểu thức hợp lệ).
	/// </summary>
	string? ErrorMessage { get; }

	/// <summary>
	/// Tính giá trị biểu thức tại <paramref name="dvalueX"/> theo chế độ góc hiện hành.
	/// Trả về <see cref="double.NaN"/> nếu không xác định.
	/// </summary>
	double Evaluate(double dvalueX);

	/// <summary>
	/// Tính giá trị biểu thức tại <paramref name="dvalueX"/> theo <paramref name="angleMode"/> chỉ định.
	/// </summary>
	double Evaluate(double dvalueX, AngleMode angleMode) => Evaluate(dvalueX);
}
