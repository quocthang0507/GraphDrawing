#nullable enable

namespace GraphDrawing;

partial class PhanTichHamSo
{
	private System.ComponentModel.IContainer? components = null;

	protected override void Dispose(bool disposing)
	{
		if (disposing && components is not null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.lblExpr1 = new System.Windows.Forms.Label();
		this.cbxExpr1 = new System.Windows.Forms.ComboBox();
		this.lblExpr2 = new System.Windows.Forms.Label();
		this.cbxExpr2 = new System.Windows.Forms.ComboBox();
		this.lblFrom = new System.Windows.Forms.Label();
		this.nudFrom = new System.Windows.Forms.NumericUpDown();
		this.lblTo = new System.Windows.Forms.Label();
		this.nudTo = new System.Windows.Forms.NumericUpDown();
		this.lblPointX0 = new System.Windows.Forms.Label();
		this.nudX0 = new System.Windows.Forms.NumericUpDown();
		this.chkDegree = new System.Windows.Forms.CheckBox();
		this.btnAnalyze = new System.Windows.Forms.Button();
		this.btnPlotDerivative = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.txtResults = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.nudFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudX0).BeginInit();
		this.SuspendLayout();

		// lblExpr1
		this.lblExpr1.AutoSize = true;
		this.lblExpr1.Location = new System.Drawing.Point(14, 15);
		this.lblExpr1.Name = "lblExpr1";
		this.lblExpr1.Size = new System.Drawing.Size(76, 16);
		this.lblExpr1.Text = "Hàm f(x):";

		// cbxExpr1
		this.cbxExpr1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbxExpr1.FormattingEnabled = true;
		this.cbxExpr1.Location = new System.Drawing.Point(110, 12);
		this.cbxExpr1.Name = "cbxExpr1";
		this.cbxExpr1.Size = new System.Drawing.Size(420, 24);
		this.cbxExpr1.TabIndex = 0;

		// lblExpr2
		this.lblExpr2.AutoSize = true;
		this.lblExpr2.Location = new System.Drawing.Point(14, 47);
		this.lblExpr2.Name = "lblExpr2";
		this.lblExpr2.Size = new System.Drawing.Size(89, 16);
		this.lblExpr2.Text = "Hàm g(x) (tùy chọn):";

		// cbxExpr2
		this.cbxExpr2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbxExpr2.FormattingEnabled = true;
		this.cbxExpr2.Location = new System.Drawing.Point(150, 44);
		this.cbxExpr2.Name = "cbxExpr2";
		this.cbxExpr2.Size = new System.Drawing.Size(380, 24);
		this.cbxExpr2.TabIndex = 1;

		// lblFrom
		this.lblFrom.AutoSize = true;
		this.lblFrom.Location = new System.Drawing.Point(14, 82);
		this.lblFrom.Name = "lblFrom";
		this.lblFrom.Size = new System.Drawing.Size(55, 16);
		this.lblFrom.Text = "Khoảng a:";

		// nudFrom
		this.nudFrom.DecimalPlaces = 2;
		this.nudFrom.Location = new System.Drawing.Point(85, 79);
		this.nudFrom.Maximum = 10000m;
		this.nudFrom.Minimum = -10000m;
		this.nudFrom.Name = "nudFrom";
		this.nudFrom.Size = new System.Drawing.Size(80, 23);
		this.nudFrom.TabIndex = 2;
		this.nudFrom.Value = -8m;

		// lblTo
		this.lblTo.AutoSize = true;
		this.lblTo.Location = new System.Drawing.Point(175, 82);
		this.lblTo.Name = "lblTo";
		this.lblTo.Size = new System.Drawing.Size(35, 16);
		this.lblTo.Text = "đến b:";

		// nudTo
		this.nudTo.DecimalPlaces = 2;
		this.nudTo.Location = new System.Drawing.Point(225, 79);
		this.nudTo.Maximum = 10000m;
		this.nudTo.Minimum = -10000m;
		this.nudTo.Name = "nudTo";
		this.nudTo.Size = new System.Drawing.Size(80, 23);
		this.nudTo.TabIndex = 3;
		this.nudTo.Value = 8m;

		// lblPointX0
		this.lblPointX0.AutoSize = true;
		this.lblPointX0.Location = new System.Drawing.Point(318, 82);
		this.lblPointX0.Name = "lblPointX0";
		this.lblPointX0.Size = new System.Drawing.Size(50, 16);
		this.lblPointX0.Text = "Tại x₀:";

		// nudX0
		this.nudX0.DecimalPlaces = 3;
		this.nudX0.Increment = 0.5m;
		this.nudX0.Location = new System.Drawing.Point(370, 79);
		this.nudX0.Maximum = 10000m;
		this.nudX0.Minimum = -10000m;
		this.nudX0.Name = "nudX0";
		this.nudX0.Size = new System.Drawing.Size(80, 23);
		this.nudX0.TabIndex = 4;
		this.nudX0.Value = 0m;

		// chkDegree
		this.chkDegree.AutoSize = true;
		this.chkDegree.Location = new System.Drawing.Point(460, 81);
		this.chkDegree.Name = "chkDegree";
		this.chkDegree.Size = new System.Drawing.Size(70, 20);
		this.chkDegree.TabIndex = 5;
		this.chkDegree.Text = "Độ (°)";
		this.chkDegree.UseVisualStyleBackColor = true;

		// btnAnalyze
		this.btnAnalyze.Location = new System.Drawing.Point(16, 114);
		this.btnAnalyze.Name = "btnAnalyze";
		this.btnAnalyze.Size = new System.Drawing.Size(130, 30);
		this.btnAnalyze.TabIndex = 6;
		this.btnAnalyze.Text = "Phân tích";
		this.btnAnalyze.UseVisualStyleBackColor = true;
		this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);

		// btnPlotDerivative
		this.btnPlotDerivative.Location = new System.Drawing.Point(156, 114);
		this.btnPlotDerivative.Name = "btnPlotDerivative";
		this.btnPlotDerivative.Size = new System.Drawing.Size(160, 30);
		this.btnPlotDerivative.TabIndex = 7;
		this.btnPlotDerivative.Text = "Vẽ đạo hàm f'(x)";
		this.btnPlotDerivative.UseVisualStyleBackColor = true;
		this.btnPlotDerivative.Click += new System.EventHandler(this.btnPlotDerivative_Click);

		// btnClose
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Location = new System.Drawing.Point(440, 114);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(90, 30);
		this.btnClose.TabIndex = 8;
		this.btnClose.Text = "Đóng";
		this.btnClose.UseVisualStyleBackColor = true;
		this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

		// txtResults
		this.txtResults.BackColor = System.Drawing.Color.White;
		this.txtResults.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtResults.Location = new System.Drawing.Point(16, 154);
		this.txtResults.Multiline = true;
		this.txtResults.Name = "txtResults";
		this.txtResults.ReadOnly = true;
		this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtResults.Size = new System.Drawing.Size(514, 240);
		this.txtResults.TabIndex = 9;

		// PhanTichHamSo
		this.AcceptButton = this.btnAnalyze;
		this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnClose;
		this.ClientSize = new System.Drawing.Size(546, 408);
		this.Controls.Add(this.txtResults);
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.btnPlotDerivative);
		this.Controls.Add(this.btnAnalyze);
		this.Controls.Add(this.chkDegree);
		this.Controls.Add(this.nudX0);
		this.Controls.Add(this.lblPointX0);
		this.Controls.Add(this.nudTo);
		this.Controls.Add(this.lblTo);
		this.Controls.Add(this.nudFrom);
		this.Controls.Add(this.lblFrom);
		this.Controls.Add(this.cbxExpr2);
		this.Controls.Add(this.lblExpr2);
		this.Controls.Add(this.cbxExpr1);
		this.Controls.Add(this.lblExpr1);
		this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "PhanTichHamSo";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Phân tích hàm số";
		this.Load += new System.EventHandler(this.PhanTichHamSo_Load);
		((System.ComponentModel.ISupportInitialize)this.nudFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudTo).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudX0).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private System.Windows.Forms.Label lblExpr1 = null!;
	private System.Windows.Forms.ComboBox cbxExpr1 = null!;
	private System.Windows.Forms.Label lblExpr2 = null!;
	private System.Windows.Forms.ComboBox cbxExpr2 = null!;
	private System.Windows.Forms.Label lblFrom = null!;
	private System.Windows.Forms.NumericUpDown nudFrom = null!;
	private System.Windows.Forms.Label lblTo = null!;
	private System.Windows.Forms.NumericUpDown nudTo = null!;
	private System.Windows.Forms.Label lblPointX0 = null!;
	private System.Windows.Forms.NumericUpDown nudX0 = null!;
	private System.Windows.Forms.CheckBox chkDegree = null!;
	private System.Windows.Forms.Button btnAnalyze = null!;
	private System.Windows.Forms.Button btnPlotDerivative = null!;
	private System.Windows.Forms.Button btnClose = null!;
	private System.Windows.Forms.TextBox txtResults = null!;
}
