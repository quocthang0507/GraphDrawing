# GraphDrawing
 > Draw mathematical graphs in Windows Forms (.NET 11)
 > Based on VietGraph 2.0

## Tính năng chính

- **Vẽ nhiều đồ thị đồng thời** trên hệ tọa độ Descartes (Cartesian) và hệ tọa độ cực (Polar).
- **Bộ phân tích biểu thức toán học hiện đại**:
  - Hỗ trợ đầy đủ độ ưu tiên toán tử (`+`, `-`, `*`, `/`, `%`, lũy thừa `^` kết hợp phải, dấu âm một ngôi `-x^2`).
  - Hỗ trợ **nhân ẩn** (`2x`, `3sin(x)`, `(x+1)(x-1)`, `2pi`), khoảng trắng tự do, ký hiệu khoa học (`1e-5`, `2.5E3`).
  - Hỗ trợ chế độ góc **Radian** và **Độ (°)** chính xác cho hàm lượng giác và lượng giác ngược.
  - Hằng số: `pi` (`π`), `e`, `tau`, `phi`. Biến: `x` (hoặc `t`, `θ`).
  - Hàm số: `abs`, `sin`, `cos`, `tan`, `sec`, `cosec` (`csc`), `cot`, `arcsin` (`asin`), `arccos` (`acos`), `arctan` (`atan`), `exp`, `ln`, `log` (`log10`), `log2`, `antilog`, `sqrt`, `cbrt`, `sinh`, `cosh`, `tanh`, `arcsinh`, `arccosh`, `arctanh`, `floor`, `ceil`, `round`, `sign`.
- **Tương tác đồ thị trực tiếp**:
  - Kéo chuột trái để di chuyển vùng nhìn (Pan), cuộn chuột để phóng to/thu nhỏ (Zoom).
  - Hiển thị tọa độ con trỏ & giá trị $f(x)$ trực tiếp, cùng lưới tọa độ và đường gióng (Crosshair).
  - Phím tắt trên cửa sổ đồ thị: mũi tên (`← ↑ → ↓`) di chuyển, `+`/`-` phóng to/thu nhỏ, `G` bật/tắt lưới, `Home`/`R` khôi phục mặc định, `Ctrl+C` sao chép ảnh, `Ctrl+S` lưu ảnh (PNG/JPG/BMP/GIF/TIFF), `Esc` đóng.
- **Công cụ phân tích & tiện ích**:
  - **Phân tích hàm số**: tính $f(x_0)$, đạo hàm số $f'(x_0)$, tích phân xác định $\int_a^b f(x)\,dx$, tìm nghiệm, cực đại/cực tiểu, giao điểm hai hàm $f(x) = g(x)$, và vẽ trực tiếp đồ thị đạo hàm $f'(x)$.
  - **Bảng giá trị**: tùy chỉnh khoảng $[a, b]$, bước nhảy và **xuất file CSV**.
  - **Thay đổi đồ thị**: bật/tắt, đổi màu từng đường đồ thị hoặc thêm đồ thị đạo hàm.
  - **Quản lý danh sách biểu thức**: kiểm tra cú pháp tức thì, biểu thức mẫu, lưu/mở danh sách dạng JSON.

## Yêu cầu & Build

- **.NET 11 SDK**:
  - `GraphLibrary` (`net11.0`) & `GraphLibrary.Tests` (`net11.0`)
  - `GraphDrawing` (`net11.0-windows`, WinForms cho Windows)
  - `GraphDrawing.Maui` (`net11.0-maccatalyst`, .NET MAUI chạy trực tiếp trên macOS; cần workload `maui-maccatalyst` và Xcode)

```bash
# Build toàn bộ solution
dotnet build GraphDrawing.sln

# Chạy unit test cho GraphLibrary
dotnet test GraphDrawing.sln

# Build & chạy ứng dụng MAUI trên macOS
dotnet build GraphDrawing.Maui/GraphDrawing.Maui.csproj -f net11.0-maccatalyst
open GraphDrawing.Maui/bin/Debug/net11.0-maccatalyst/maccatalyst-arm64/GraphDrawing.app
```

## Hướng dẫn sử dụng

![Ảnh 1](Images/1.png?raw=true "Ảnh 1")
*Ảnh 1*

![Ảnh 2](Images/2.png?raw=true "Ảnh 2")
*Ảnh 2*

![Ảnh 3](Images/3.png?raw=true "Ảnh 3")
*Ảnh 3*

![Ảnh 4](Images/4.png?raw=true "Ảnh 4")
*Ảnh 4*

![Ảnh 5](Images/5.png?raw=true "Ảnh 5")
*Ảnh 5*

![Ảnh 6](Images/6.png?raw=true "Ảnh 6")
*Ảnh 6*

![Ảnh 7](Images/7.png?raw=true "Ảnh 7")
*Ảnh 7*

![Ảnh 8](Images/8.png?raw=true "Ảnh 8")
*Ảnh 8*

## Tham khảo từ

> Phần mềm GraphDrawing có tham khảo và sử dụng mã nguồn phần mềm
GraphPlotter của tác giả Syed Mehroz Alam tại địa chỉ [https://www.codeproject.com/Articles/20567/Expression-Plotter-Control](https://www.codeproject.com/Articles/20567/Expression-Plotter-Control)

> Tác giả chương trình VietGraph 1.2
Lưu Văn Phong - [mailto:phong_robin@yahoo.com](mailto:phong_robin@yahoo.com)

## Tác giả

La Quốc Thắng - quocthang_0507@yahoo.com.vn
