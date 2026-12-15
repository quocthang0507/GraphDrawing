using System.Globalization;

namespace GraphLibrary;

/// <summary>
/// Bộ phân tích và tính giá trị biểu thức toán học sử dụng Tokenizer + Recursive Descent Parser (AST).
/// Hỗ trợ độ ưu tiên toán tử chuẩn, nhân ẩn (2x, 3sin(x)), ký hiệu khoa học, hằng số và chế độ Radian/Độ.
/// </summary>
public class Expression : IEvaluatable
{
	private static readonly Dictionary<string, double> Constants = new(StringComparer.OrdinalIgnoreCase)
	{
		["pi"] = Math.PI,
		["π"] = Math.PI,
		["e"] = Math.E,
		["tau"] = Math.Tau,
		["phi"] = (1.0 + Math.Sqrt(5.0)) / 2.0
	};

	private static readonly Dictionary<string, Func<double, AngleMode, double>> Functions =
		new(StringComparer.OrdinalIgnoreCase)
		{
			["abs"] = (v, _) => Math.Abs(v),
			["sin"] = (v, m) => Math.Sin(ToRadians(v, m)),
			["cos"] = (v, m) => Math.Cos(ToRadians(v, m)),
			["tan"] = (v, m) => Math.Tan(ToRadians(v, m)),
			["sec"] = (v, m) => 1.0 / Math.Cos(ToRadians(v, m)),
			["cosec"] = (v, m) => 1.0 / Math.Sin(ToRadians(v, m)),
			["csc"] = (v, m) => 1.0 / Math.Sin(ToRadians(v, m)),
			["cot"] = (v, m) => 1.0 / Math.Tan(ToRadians(v, m)),
			["arcsin"] = (v, m) => FromRadians(Math.Asin(v), m),
			["asin"] = (v, m) => FromRadians(Math.Asin(v), m),
			["arccos"] = (v, m) => FromRadians(Math.Acos(v), m),
			["acos"] = (v, m) => FromRadians(Math.Acos(v), m),
			["arctan"] = (v, m) => FromRadians(Math.Atan(v), m),
			["atan"] = (v, m) => FromRadians(Math.Atan(v), m),
			["exp"] = (v, _) => Math.Exp(v),
			["ln"] = (v, _) => Math.Log(v),
			["log"] = (v, _) => Math.Log10(v),
			["log10"] = (v, _) => Math.Log10(v),
			["log2"] = (v, _) => Math.Log2(v),
			["antilog"] = (v, _) => Math.Pow(10.0, v),
			["sqrt"] = (v, _) => Math.Sqrt(v),
			["cbrt"] = (v, _) => Math.Cbrt(v),
			["sinh"] = (v, _) => Math.Sinh(v),
			["cosh"] = (v, _) => Math.Cosh(v),
			["tanh"] = (v, _) => Math.Tanh(v),
			["arcsinh"] = (v, _) => Math.Asinh(v),
			["asinh"] = (v, _) => Math.Asinh(v),
			["arccosh"] = (v, _) => Math.Acosh(v),
			["acosh"] = (v, _) => Math.Acosh(v),
			["arctanh"] = (v, _) => Math.Atanh(v),
			["atanh"] = (v, _) => Math.Atanh(v),
			["floor"] = (v, _) => Math.Floor(v),
			["ceil"] = (v, _) => Math.Ceiling(v),
			["ceiling"] = (v, _) => Math.Ceiling(v),
			["round"] = (v, _) => Math.Round(v),
			["sign"] = (v, _) => Math.Sign(v)
		};

	private string _text = string.Empty;
	private ExprNode? _root;
	private bool _isValid;
	private string? _errorMessage;

	public Expression(string expressionText)
	{
		ExpressionText = expressionText;
	}

	public string ExpressionText
	{
		get => _text;
		set
		{
			_text = value ?? string.Empty;
			Compile();
		}
	}

	public bool IsValid => _isValid;

	public string? ErrorMessage => _errorMessage;

	public double Evaluate(double dvalueX) => Evaluate(dvalueX, ExpressionHelper.AngleMode);

	public double Evaluate(double dvalueX, AngleMode angleMode)
	{
		if (!_isValid || _root is null || double.IsNaN(dvalueX))
		{
			return double.NaN;
		}

		try
		{
			return _root.Evaluate(dvalueX, angleMode);
		}
		catch
		{
			return double.NaN;
		}
	}

	public static bool IsSupportedFunction(string? name) =>
		!string.IsNullOrWhiteSpace(name) && Functions.ContainsKey(name.Trim());

	public static double GetR(double x, double y) => Math.Sqrt(x * x + y * y);

	public static double GetTheta(double x, double y)
	{
		if (x == 0 && y == 0)
		{
			return 0;
		}

		double theta = Math.Atan2(y, x);
		if (theta < 0)
		{
			theta += 2 * Math.PI;
		}
		return theta;
	}

	private static double ToRadians(double value, AngleMode mode) =>
		mode == AngleMode.Degree ? value * Math.PI / 180.0 : value;

	private static double FromRadians(double radians, AngleMode mode) =>
		mode == AngleMode.Degree ? radians * 180.0 / Math.PI : radians;

	private void Compile()
	{
		_root = null;
		_isValid = false;
		_errorMessage = null;

		if (string.IsNullOrWhiteSpace(_text))
		{
			_errorMessage = "Biểu thức không được để trống.";
			return;
		}

		try
		{
			var tokens = Tokenize(_text);
			var parser = new Parser(tokens);
			_root = parser.Parse();
			_isValid = true;
		}
		catch (ExpressionSyntaxException ex)
		{
			_errorMessage = ex.Message;
			_root = null;
			_isValid = false;
		}
	}

	private enum TokenType
	{
		Number,
		Identifier,
		Plus,
		Minus,
		Multiply,
		Divide,
		Modulo,
		Power,
		LeftParen,
		RightParen,
		End
	}

	private readonly record struct Token(TokenType Type, string Lexeme, double NumericValue, int Position);

	private static List<Token> Tokenize(string input)
	{
		var tokens = new List<Token>();
		int i = 0;
		int len = input.Length;

		while (i < len)
		{
			char ch = input[i];

			if (char.IsWhiteSpace(ch))
			{
				i++;
				continue;
			}

			if (char.IsDigit(ch) || (ch == '.' && i + 1 < len && char.IsDigit(input[i + 1])))
			{
				int start = i;
				bool hasDot = false;
				while (i < len)
				{
					char c = input[i];
					if (char.IsDigit(c))
					{
						i++;
					}
					else if (c == '.' && !hasDot)
					{
						hasDot = true;
						i++;
					}
					else
					{
						break;
					}
				}

				// Ký hiệu khoa học (ví dụ: 1e-5, 2.5E+3). Không ăn 'e' nếu đây là hằng số Euler như '2e' hay '2e^x'.
				if (i < len && (input[i] == 'e' || input[i] == 'E'))
				{
					bool hasExponentDigits =
						(i + 1 < len && char.IsDigit(input[i + 1])) ||
						(i + 2 < len && (input[i + 1] == '+' || input[i + 1] == '-') && char.IsDigit(input[i + 2]));

					if (hasExponentDigits)
					{
						i++; // 'e' / 'E'
						if (input[i] == '+' || input[i] == '-')
						{
							i++;
						}
						while (i < len && char.IsDigit(input[i]))
						{
							i++;
						}
					}
				}

				string numText = input[start..i];
				if (!double.TryParse(numText, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
				{
					throw new ExpressionSyntaxException($"Số không hợp lệ '{numText}' tại vị trí {start + 1}.");
				}

				tokens.Add(new Token(TokenType.Number, numText, value, start));
				continue;
			}

			if (char.IsLetter(ch) || ch == 'π' || ch == 'θ')
			{
				int start = i;
				if (ch == 'π' || ch == 'θ')
				{
					i++;
				}
				else
				{
					while (i < len && char.IsLetter(input[i]))
					{
						i++;
					}

					// Hỗ trợ tên hàm có số ở cuối như log2(...) và log10(...)
					string ident = input[start..i];
					if (ident.Equals("log", StringComparison.OrdinalIgnoreCase))
					{
						if (i + 1 < len && input[i] == '2' && input[i + 1] == '(')
						{
							i++;
						}
						else if (i + 2 < len && input[i] == '1' && input[i + 1] == '0' && input[i + 2] == '(')
						{
							i += 2;
						}
					}
				}

				tokens.Add(new Token(TokenType.Identifier, input[start..i], 0, start));
				continue;
			}

			switch (ch)
			{
				case '+':
					tokens.Add(new Token(TokenType.Plus, "+", 0, i));
					break;
				case '-':
				case '−':
					tokens.Add(new Token(TokenType.Minus, "-", 0, i));
					break;
				case '*':
				case '×':
				case '·':
					tokens.Add(new Token(TokenType.Multiply, "*", 0, i));
					break;
				case '/':
					tokens.Add(new Token(TokenType.Divide, "/", 0, i));
					break;
				case '%':
					tokens.Add(new Token(TokenType.Modulo, "%", 0, i));
					break;
				case '^':
					tokens.Add(new Token(TokenType.Power, "^", 0, i));
					break;
				case '(':
					tokens.Add(new Token(TokenType.LeftParen, "(", 0, i));
					break;
				case ')':
					tokens.Add(new Token(TokenType.RightParen, ")", 0, i));
					break;
				default:
					throw new ExpressionSyntaxException($"Ký tự không hợp lệ '{ch}' tại vị trí {i + 1}.");
			}
			i++;
		}

		tokens.Add(new Token(TokenType.End, string.Empty, 0, len));
		return tokens;
	}

	private sealed class Parser(List<Token> tokens)
	{
		private int _pos;

		private Token Current => tokens[_pos];
		private Token PeekNext => _pos + 1 < tokens.Count ? tokens[_pos + 1] : tokens[^1];

		public ExprNode Parse()
		{
			var node = ParseExpression();
			if (Current.Type != TokenType.End)
			{
				throw new ExpressionSyntaxException(
					$"Ký hiệu không mong đợi '{Current.Lexeme}' tại vị trí {Current.Position + 1}.");
			}
			return node;
		}

		private ExprNode ParseExpression()
		{
			var left = ParseTerm();
			while (Current.Type is TokenType.Plus or TokenType.Minus)
			{
				var op = Current.Type;
				_pos++;
				var right = ParseTerm();
				left = new BinaryNode(op, left, right);
			}
			return left;
		}

		private ExprNode ParseTerm()
		{
			var left = ParseUnary();
			while (true)
			{
				if (Current.Type is TokenType.Multiply or TokenType.Divide or TokenType.Modulo)
				{
					var op = Current.Type;
					_pos++;
					var right = ParseUnary();
					left = new BinaryNode(op, left, right);
				}
				else if (CanStartPrimary(Current.Type))
				{
					// Nhân ẩn: 2x, 3sin(x), (x+1)(x-1), 2(x+1), x sin(x)
					var right = ParseUnary();
					left = new BinaryNode(TokenType.Multiply, left, right);
				}
				else
				{
					break;
				}
			}
			return left;
		}

		private static bool CanStartPrimary(TokenType type) =>
			type is TokenType.Number or TokenType.Identifier or TokenType.LeftParen;

		private ExprNode ParseUnary()
		{
			if (Current.Type == TokenType.Plus)
			{
				_pos++;
				return ParseUnary();
			}
			if (Current.Type == TokenType.Minus)
			{
				_pos++;
				return new NegateNode(ParseUnary());
			}
			return ParsePower();
		}

		private ExprNode ParsePower()
		{
			var baseNode = ParsePrimary();
			if (Current.Type == TokenType.Power)
			{
				_pos++;
				// Kết hợp phải: 2^3^2 = 2^(3^2), đồng thời cho phép số mũ âm 2^-3
				var exponent = ParseUnary();
				return new BinaryNode(TokenType.Power, baseNode, exponent);
			}
			return baseNode;
		}

		private ExprNode ParsePrimary()
		{
			var tok = Current;
			switch (tok.Type)
			{
				case TokenType.Number:
					_pos++;
					return new ConstantNode(tok.NumericValue);

				case TokenType.LeftParen:
				{
					_pos++;
					if (Current.Type == TokenType.RightParen)
					{
						throw new ExpressionSyntaxException($"Ngoặc trống '()' tại vị trí {tok.Position + 1}.");
					}
					var inner = ParseExpression();
					if (Current.Type != TokenType.RightParen)
					{
						throw new ExpressionSyntaxException($"Thiếu dấu đóng ngoặc ')' cho dấu '(' tại vị trí {tok.Position + 1}.");
					}
					_pos++;
					return inner;
				}

				case TokenType.Identifier:
				{
					_pos++;
					string name = tok.Lexeme;
					if (Current.Type == TokenType.LeftParen)
					{
						if (!Functions.TryGetValue(name, out var fn))
						{
							throw new ExpressionSyntaxException($"Hàm không được hỗ trợ '{name}' tại vị trí {tok.Position + 1}.");
						}
						int parenPos = Current.Position;
						_pos++; // '('
						if (Current.Type == TokenType.RightParen)
						{
							throw new ExpressionSyntaxException($"Hàm '{name}()' thiếu đối số tại vị trí {parenPos + 1}.");
						}
						var arg = ParseExpression();
						if (Current.Type != TokenType.RightParen)
						{
							throw new ExpressionSyntaxException($"Thiếu dấu đóng ngoặc ')' của hàm '{name}' tại vị trí {parenPos + 1}.");
						}
						_pos++; // ')'
						return new FunctionNode(fn, arg);
					}

					if (name.Equals("x", StringComparison.OrdinalIgnoreCase) ||
						name.Equals("t", StringComparison.OrdinalIgnoreCase) ||
						name.Equals("θ", StringComparison.OrdinalIgnoreCase))
					{
						return VariableNode.Instance;
					}

					if (Constants.TryGetValue(name, out double constVal))
					{
						return new ConstantNode(constVal);
					}

					if (Functions.ContainsKey(name))
					{
						throw new ExpressionSyntaxException($"Hàm '{name}' cần có cặp ngoặc đơn, ví dụ {name}(x).");
					}

					throw new ExpressionSyntaxException($"Không nhận diện được biến hoặc hằng số '{name}' tại vị trí {tok.Position + 1}.");
				}

				case TokenType.End:
					throw new ExpressionSyntaxException("Biểu thức kết thúc đột ngột, thiếu toán hạng.");

				default:
					throw new ExpressionSyntaxException($"Thiếu toán hạng trước '{tok.Lexeme}' tại vị trí {tok.Position + 1}.");
			}
		}
	}

	private sealed class ExpressionSyntaxException(string message) : Exception(message);

	private abstract class ExprNode
	{
		public abstract double Evaluate(double x, AngleMode mode);
	}

	private sealed class ConstantNode(double value) : ExprNode
	{
		public override double Evaluate(double x, AngleMode mode) => value;
	}

	private sealed class VariableNode : ExprNode
	{
		public static readonly VariableNode Instance = new();
		public override double Evaluate(double x, AngleMode mode) => x;
	}

	private sealed class NegateNode(ExprNode inner) : ExprNode
	{
		public override double Evaluate(double x, AngleMode mode) => -inner.Evaluate(x, mode);
	}

	private sealed class FunctionNode(Func<double, AngleMode, double> fn, ExprNode arg) : ExprNode
	{
		public override double Evaluate(double x, AngleMode mode) => fn(arg.Evaluate(x, mode), mode);
	}

	private sealed class BinaryNode(TokenType op, ExprNode left, ExprNode right) : ExprNode
	{
		public override double Evaluate(double x, AngleMode mode)
		{
			double a = left.Evaluate(x, mode);
			double b = right.Evaluate(x, mode);
			return op switch
			{
				TokenType.Plus => a + b,
				TokenType.Minus => a - b,
				TokenType.Multiply => a * b,
				TokenType.Divide => a / b,
				TokenType.Modulo => a % b,
				TokenType.Power => Math.Pow(a, b),
				_ => double.NaN
			};
		}
	}
}
