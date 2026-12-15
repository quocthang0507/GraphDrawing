#nullable enable

namespace GraphDrawing;

partial class BangGiaTri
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

	#region Windows Form Designer generated code

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BangGiaTri));
		this.cbxExpressions = new System.Windows.Forms.ComboBox();
		this.btnView = new System.Windows.Forms.Button();
		this.lstValues = new System.Windows.Forms.ListView();
		this.chX = new System.Windows.Forms.ColumnHeader();
		this.chFX = new System.Windows.Forms.ColumnHeader();
		this.btnExit = new System.Windows.Forms.Button();
		this.rdbDegree = new System.Windows.Forms.RadioButton();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.rdbRadian = new System.Windows.Forms.RadioButton();
		this.lblStart = new System.Windows.Forms.Label();
		this.nudStart = new System.Windows.Forms.NumericUpDown();
		this.lblEnd = new System.Windows.Forms.Label();
		this.nudEnd = new System.Windows.Forms.NumericUpDown();
		this.lblStep = new System.Windows.Forms.Label();
		this.nudStep = new System.Windows.Forms.NumericUpDown();
		this.btnExportCsv = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.nudStart).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudEnd).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudStep).BeginInit();
		this.SuspendLayout();
		// 
		// cbxExpressions
		// 
		this.cbxExpressions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbxExpressions.FormattingEnabled = true;
		this.cbxExpressions.Location = new System.Drawing.Point(16, 14);
		this.cbxExpressions.Margin = new System.Windows.Forms.Padding(4);
		this.cbxExpressions.Name = "cbxExpressions";
		this.cbxExpressions.Size = new System.Drawing.Size(340, 24);
		this.cbxExpressions.TabIndex = 0;
		// 
		// lblStart
		// 
		this.lblStart.AutoSize = true;
		this.lblStart.Location = new System.Drawing.Point(16, 48);
		this.lblStart.Name = "lblStart";
		this.lblStart.Size = new System.Drawing.Size(38, 16);
		this.lblStart.Text = "Từ X:";
		// 
		// nudStart
		// 
		this.nudStart.DecimalPlaces = 2;
		this.nudStart.Location = new System.Drawing.Point(56, 45);
		this.nudStart.Maximum = 10000m;
		this.nudStart.Minimum = -10000m;
		this.nudStart.Name = "nudStart";
		this.nudStart.Size = new System.Drawing.Size(70, 23);
		this.nudStart.TabIndex = 1;
		this.nudStart.Value = -8m;
		// 
		// lblEnd
		// 
		this.lblEnd.AutoSize = true;
		this.lblEnd.Location = new System.Drawing.Point(132, 48);
		this.lblEnd.Name = "lblEnd";
		this.lblEnd.Size = new System.Drawing.Size(45, 16);
		this.lblEnd.Text = "Đến X:";
		// 
		// nudEnd
		// 
		this.nudEnd.DecimalPlaces = 2;
		this.nudEnd.Location = new System.Drawing.Point(180, 45);
		this.nudEnd.Maximum = 10000m;
		this.nudEnd.Minimum = -10000m;
		this.nudEnd.Name = "nudEnd";
		this.nudEnd.Size = new System.Drawing.Size(70, 23);
		this.nudEnd.TabIndex = 2;
		this.nudEnd.Value = 8m;
		// 
		// lblStep
		// 
		this.lblStep.AutoSize = true;
		this.lblStep.Location = new System.Drawing.Point(256, 48);
		this.lblStep.Name = "lblStep";
		this.lblStep.Size = new System.Drawing.Size(40, 16);
		this.lblStep.Text = "Bước:";
		// 
		// nudStep
		// 
		this.nudStep.DecimalPlaces = 3;
		this.nudStep.Increment = 0.25m;
		this.nudStep.Location = new System.Drawing.Point(298, 45);
		this.nudStep.Maximum = 1000m;
		this.nudStep.Minimum = 0.001m;
		this.nudStep.Name = "nudStep";
		this.nudStep.Size = new System.Drawing.Size(58, 23);
		this.nudStep.TabIndex = 3;
		this.nudStep.Value = 1m;
		// 
		// btnView
		// 
		this.btnView.Location = new System.Drawing.Point(368, 13);
		this.btnView.Margin = new System.Windows.Forms.Padding(4);
		this.btnView.Name = "btnView";
		this.btnView.Size = new System.Drawing.Size(96, 28);
		this.btnView.TabIndex = 4;
		this.btnView.Text = "Xem";
		this.btnView.UseVisualStyleBackColor = true;
		this.btnView.Click += new System.EventHandler(this.btnXem_Click);
		// 
		// btnExportCsv
		// 
		this.btnExportCsv.Location = new System.Drawing.Point(368, 46);
		this.btnExportCsv.Margin = new System.Windows.Forms.Padding(4);
		this.btnExportCsv.Name = "btnExportCsv";
		this.btnExportCsv.Size = new System.Drawing.Size(96, 28);
		this.btnExportCsv.TabIndex = 5;
		this.btnExportCsv.Text = "Xuất CSV...";
		this.btnExportCsv.UseVisualStyleBackColor = true;
		this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
		// 
		// lstValues
		// 
		this.lstValues.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
			this.chX,
			this.chFX
		});
		this.lstValues.FullRowSelect = true;
		this.lstValues.GridLines = true;
		this.lstValues.HideSelection = false;
		this.lstValues.Location = new System.Drawing.Point(16, 78);
		this.lstValues.Margin = new System.Windows.Forms.Padding(4);
		this.lstValues.Name = "lstValues";
		this.lstValues.Size = new System.Drawing.Size(340, 210);
		this.lstValues.TabIndex = 6;
		this.lstValues.UseCompatibleStateImageBehavior = false;
		this.lstValues.View = System.Windows.Forms.View.Details;
		// 
		// chX
		// 
		this.chX.Text = "x";
		this.chX.Width = 110;
		// 
		// chFX
		// 
		this.chFX.Text = "f(x)";
		this.chFX.Width = 220;
		// 
		// btnExit
		// 
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnExit.Location = new System.Drawing.Point(368, 258);
		this.btnExit.Margin = new System.Windows.Forms.Padding(4);
		this.btnExit.Name = "btnExit";
		this.btnExit.Size = new System.Drawing.Size(96, 28);
		this.btnExit.TabIndex = 8;
		this.btnExit.Text = "Thoát";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnExit.Click += new System.EventHandler(this.btnDong_Click);
		// 
		// groupBox1
		// 
		this.groupBox1.Controls.Add(this.rdbRadian);
		this.groupBox1.Controls.Add(this.rdbDegree);
		this.groupBox1.Location = new System.Drawing.Point(368, 82);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.groupBox1.Size = new System.Drawing.Size(96, 86);
		this.groupBox1.TabIndex = 7;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Đơn vị góc";
		// 
		// rdbDegree
		// 
		this.rdbDegree.AutoSize = true;
		this.rdbDegree.Location = new System.Drawing.Point(8, 24);
		this.rdbDegree.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.rdbDegree.Name = "rdbDegree";
		this.rdbDegree.Size = new System.Drawing.Size(55, 20);
		this.rdbDegree.TabIndex = 0;
		this.rdbDegree.TabStop = true;
		this.rdbDegree.Text = "Độ";
		this.rdbDegree.UseVisualStyleBackColor = true;
		// 
		// rdbRadian
		// 
		this.rdbRadian.AutoSize = true;
		this.rdbRadian.Location = new System.Drawing.Point(8, 50);
		this.rdbRadian.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.rdbRadian.Name = "rdbRadian";
		this.rdbRadian.Size = new System.Drawing.Size(70, 20);
		this.rdbRadian.TabIndex = 1;
		this.rdbRadian.TabStop = true;
		this.rdbRadian.Text = "Radian";
		this.rdbRadian.UseVisualStyleBackColor = true;
		// 
		// BangGiaTri
		// 
		this.AcceptButton = this.btnView;
		this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnExit;
		this.ClientSize = new System.Drawing.Size(480, 304);
		this.Controls.Add(this.btnExportCsv);
		this.Controls.Add(this.nudStep);
		this.Controls.Add(this.lblStep);
		this.Controls.Add(this.nudEnd);
		this.Controls.Add(this.lblEnd);
		this.Controls.Add(this.nudStart);
		this.Controls.Add(this.lblStart);
		this.Controls.Add(this.groupBox1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.lstValues);
		this.Controls.Add(this.btnView);
		this.Controls.Add(this.cbxExpressions);
		this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.Icon = (System.Drawing.Icon?)resources.GetObject("$this.Icon");
		this.Margin = new System.Windows.Forms.Padding(4);
		this.MaximizeBox = false;
		this.Name = "BangGiaTri";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Bảng giá trị";
		this.Load += new System.EventHandler(this.BangGiaTri_Load);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.nudStart).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudEnd).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudStep).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	#endregion

	private System.Windows.Forms.ComboBox cbxExpressions = null!;
	private System.Windows.Forms.Button btnView = null!;
	private System.Windows.Forms.Button btnExportCsv = null!;
	private System.Windows.Forms.ListView lstValues = null!;
	private System.Windows.Forms.Button btnExit = null!;
	private System.Windows.Forms.ColumnHeader chX = null!;
	private System.Windows.Forms.ColumnHeader chFX = null!;
	private System.Windows.Forms.RadioButton rdbDegree = null!;
	private System.Windows.Forms.GroupBox groupBox1 = null!;
	private System.Windows.Forms.RadioButton rdbRadian = null!;
	private System.Windows.Forms.Label lblStart = null!;
	private System.Windows.Forms.NumericUpDown nudStart = null!;
	private System.Windows.Forms.Label lblEnd = null!;
	private System.Windows.Forms.NumericUpDown nudEnd = null!;
	private System.Windows.Forms.Label lblStep = null!;
	private System.Windows.Forms.NumericUpDown nudStep = null!;
}
