#nullable enable

namespace GraphDrawing;

partial class ThongTin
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThongTin));
		this.lstExpressions = new System.Windows.Forms.ListBox();
		this.txtExpression = new System.Windows.Forms.RichTextBox();
		this.lblValidation = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.btnClear = new System.Windows.Forms.Button();
		this.btnRemove = new System.Windows.Forms.Button();
		this.btnDraw = new System.Windows.Forms.Button();
		this.label3 = new System.Windows.Forms.Label();
		this.nudStartX = new System.Windows.Forms.NumericUpDown();
		this.nudEndX = new System.Windows.Forms.NumericUpDown();
		this.label4 = new System.Windows.Forms.Label();
		this.nudEndY = new System.Windows.Forms.NumericUpDown();
		this.label5 = new System.Windows.Forms.Label();
		this.nudStartY = new System.Windows.Forms.NumericUpDown();
		this.label6 = new System.Windows.Forms.Label();
		this.axisRatio = new System.Windows.Forms.NumericUpDown();
		this.label8 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.lblAngleMode = new System.Windows.Forms.Label();
		this.cbxAngleMode = new System.Windows.Forms.ComboBox();
		this.nudSensitive = new System.Windows.Forms.NumericUpDown();
		this.cbxMode = new System.Windows.Forms.ComboBox();
		this.nudWidthStroke = new System.Windows.Forms.NumericUpDown();
		this.label12 = new System.Windows.Forms.Label();
		this.mainMenu = new System.Windows.Forms.MenuStrip();
		this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
		this.menuSaveList = new System.Windows.Forms.ToolStripMenuItem();
		this.menuLoadList = new System.Windows.Forms.ToolStripMenuItem();
		this.menuFuncs = new System.Windows.Forms.ToolStripMenuItem();
		this.menuOprs = new System.Windows.Forms.ToolStripMenuItem();
		this.menuSamples = new System.Windows.Forms.ToolStripMenuItem();
		this.menuInfo = new System.Windows.Forms.ToolStripMenuItem();
		this.tácGiảToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		((System.ComponentModel.ISupportInitialize)this.nudStartX).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudEndX).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudEndY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudStartY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.axisRatio).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudSensitive).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nudWidthStroke).BeginInit();
		this.mainMenu.SuspendLayout();
		this.SuspendLayout();
		// 
		// mainMenu
		// 
		this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuFile,
			this.menuFuncs,
			this.menuOprs,
			this.menuSamples,
			this.menuInfo
		});
		this.mainMenu.Location = new System.Drawing.Point(0, 0);
		this.mainMenu.Name = "mainMenu";
		this.mainMenu.Size = new System.Drawing.Size(487, 24);
		this.mainMenu.TabIndex = 0;
		this.mainMenu.Text = "menuStrip1";
		// 
		// menuFile
		// 
		this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuSaveList,
			this.menuLoadList
		});
		this.menuFile.Name = "menuFile";
		this.menuFile.Size = new System.Drawing.Size(45, 20);
		this.menuFile.Text = "Tệp";
		// 
		// menuSaveList
		// 
		this.menuSaveList.Name = "menuSaveList";
		this.menuSaveList.Size = new System.Drawing.Size(210, 22);
		this.menuSaveList.Text = "Lưu danh sách (JSON)...";
		this.menuSaveList.Click += new System.EventHandler(this.MenuSaveList_Click);
		// 
		// menuLoadList
		// 
		this.menuLoadList.Name = "menuLoadList";
		this.menuLoadList.Size = new System.Drawing.Size(210, 22);
		this.menuLoadList.Text = "Mở danh sách (JSON)...";
		this.menuLoadList.Click += new System.EventHandler(this.MenuLoadList_Click);
		// 
		// menuFuncs
		// 
		this.menuFuncs.Name = "menuFuncs";
		this.menuFuncs.Size = new System.Drawing.Size(91, 20);
		this.menuFuncs.Text = "Chèn Hàm số";
		this.menuFuncs.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.MenuFuncs_DropDownItemClicked);
		// 
		// menuOprs
		// 
		this.menuOprs.Name = "menuOprs";
		this.menuOprs.Size = new System.Drawing.Size(89, 20);
		this.menuOprs.Text = "Chèn Toán tử";
		this.menuOprs.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.MenuOprs_DropDownItemClicked);
		// 
		// menuSamples
		// 
		this.menuSamples.Name = "menuSamples";
		this.menuSamples.Size = new System.Drawing.Size(96, 20);
		this.menuSamples.Text = "Biểu thức mẫu";
		this.menuSamples.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.MenuSamples_DropDownItemClicked);
		// 
		// menuInfo
		// 
		this.menuInfo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.tácGiảToolStripMenuItem
		});
		this.menuInfo.Name = "menuInfo";
		this.menuInfo.Size = new System.Drawing.Size(70, 20);
		this.menuInfo.Text = "Thông tin";
		// 
		// tácGiảToolStripMenuItem
		// 
		this.tácGiảToolStripMenuItem.Name = "tácGiảToolStripMenuItem";
		this.tácGiảToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
		this.tácGiảToolStripMenuItem.Text = "Tác giả";
		this.tácGiảToolStripMenuItem.Click += new System.EventHandler(this.MenuInfo_Click);
		// 
		// label1
		// 
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(13, 34);
		this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(149, 16);
		this.label1.TabIndex = 1;
		this.label1.Text = "Nhập biểu thức vào đây";
		// 
		// txtExpression
		// 
		this.txtExpression.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
		this.txtExpression.Location = new System.Drawing.Point(17, 54);
		this.txtExpression.Margin = new System.Windows.Forms.Padding(4);
		this.txtExpression.MaxLength = 1000;
		this.txtExpression.Multiline = false;
		this.txtExpression.Name = "txtExpression";
		this.txtExpression.Size = new System.Drawing.Size(355, 24);
		this.txtExpression.TabIndex = 1;
		this.txtExpression.Text = "";
		this.txtExpression.TextChanged += new System.EventHandler(this.txtExpression_TextChanged);
		this.txtExpression.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtExpression_KeyPress);
		// 
		// lblValidation
		// 
		this.lblValidation.AutoSize = true;
		this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 8.5F);
		this.lblValidation.ForeColor = System.Drawing.Color.DimGray;
		this.lblValidation.Location = new System.Drawing.Point(17, 81);
		this.lblValidation.Name = "lblValidation";
		this.lblValidation.Size = new System.Drawing.Size(260, 15);
		this.lblValidation.TabIndex = 2;
		this.lblValidation.Text = "Hỗ trợ: 2x, sin(x), x^2, pi, e, sqrt(x)...";
		// 
		// btnAdd
		// 
		this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnAdd.Location = new System.Drawing.Point(382, 52);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
		this.btnAdd.Name = "btnAdd";
		this.btnAdd.Size = new System.Drawing.Size(85, 27);
		this.btnAdd.TabIndex = 2;
		this.btnAdd.Text = "Thêm";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
		// 
		// label2
		// 
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(13, 106);
		this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(128, 16);
		this.label2.TabIndex = 3;
		this.label2.Text = "Danh sách biểu thức";
		// 
		// lstExpressions
		// 
		this.lstExpressions.FormattingEnabled = true;
		this.lstExpressions.HorizontalScrollbar = true;
		this.lstExpressions.ItemHeight = 16;
		this.lstExpressions.Location = new System.Drawing.Point(17, 126);
		this.lstExpressions.Margin = new System.Windows.Forms.Padding(4);
		this.lstExpressions.Name = "lstExpressions";
		this.lstExpressions.Size = new System.Drawing.Size(450, 116);
		this.lstExpressions.TabIndex = 3;
		this.lstExpressions.SelectedIndexChanged += new System.EventHandler(this.lstExpressions_SelectedIndexChanged);
		// 
		// btnRemove
		// 
		this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnRemove.Location = new System.Drawing.Point(67, 254);
		this.btnRemove.Margin = new System.Windows.Forms.Padding(4);
		this.btnRemove.Name = "btnRemove";
		this.btnRemove.Size = new System.Drawing.Size(170, 28);
		this.btnRemove.TabIndex = 4;
		this.btnRemove.Text = "Xóa biểu thức đang chọn";
		this.btnRemove.UseVisualStyleBackColor = true;
		this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
		// 
		// btnClear
		// 
		this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnClear.Location = new System.Drawing.Point(252, 254);
		this.btnClear.Margin = new System.Windows.Forms.Padding(4);
		this.btnClear.Name = "btnClear";
		this.btnClear.Size = new System.Drawing.Size(135, 28);
		this.btnClear.TabIndex = 5;
		this.btnClear.Text = "Xóa danh sách";
		this.btnClear.UseVisualStyleBackColor = true;
		this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
		// 
		// label3
		// 
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(13, 302);
		this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(122, 16);
		this.label3.TabIndex = 8;
		this.label3.Text = "Điểm bắt đầu trục X";
		// 
		// nudStartX
		// 
		this.nudStartX.DecimalPlaces = 2;
		this.nudStartX.Location = new System.Drawing.Point(161, 300);
		this.nudStartX.Margin = new System.Windows.Forms.Padding(4);
		this.nudStartX.Maximum = 1000m;
		this.nudStartX.Minimum = -1000m;
		this.nudStartX.Name = "nudStartX";
		this.nudStartX.Size = new System.Drawing.Size(81, 23);
		this.nudStartX.TabIndex = 6;
		this.nudStartX.Value = -8m;
		// 
		// label4
		// 
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(260, 302);
		this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(122, 16);
		this.label4.TabIndex = 11;
		this.label4.Text = "Điểm kết thúc trục X";
		// 
		// nudEndX
		// 
		this.nudEndX.DecimalPlaces = 2;
		this.nudEndX.Location = new System.Drawing.Point(386, 300);
		this.nudEndX.Margin = new System.Windows.Forms.Padding(4);
		this.nudEndX.Maximum = 1000m;
		this.nudEndX.Minimum = -1000m;
		this.nudEndX.Name = "nudEndX";
		this.nudEndX.Size = new System.Drawing.Size(81, 23);
		this.nudEndX.TabIndex = 7;
		this.nudEndX.Value = 8m;
		// 
		// label6
		// 
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(13, 333);
		this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(123, 16);
		this.label6.TabIndex = 13;
		this.label6.Text = "Điểm bắt đầu trục Y";
		// 
		// nudStartY
		// 
		this.nudStartY.DecimalPlaces = 2;
		this.nudStartY.Location = new System.Drawing.Point(161, 331);
		this.nudStartY.Margin = new System.Windows.Forms.Padding(4);
		this.nudStartY.Maximum = 1000m;
		this.nudStartY.Minimum = -1000m;
		this.nudStartY.Name = "nudStartY";
		this.nudStartY.Size = new System.Drawing.Size(81, 23);
		this.nudStartY.TabIndex = 8;
		this.nudStartY.Value = -8m;
		// 
		// label5
		// 
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(260, 333);
		this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(123, 16);
		this.label5.TabIndex = 15;
		this.label5.Text = "Điểm kết thúc trục Y";
		// 
		// nudEndY
		// 
		this.nudEndY.DecimalPlaces = 2;
		this.nudEndY.Location = new System.Drawing.Point(386, 331);
		this.nudEndY.Margin = new System.Windows.Forms.Padding(4);
		this.nudEndY.Maximum = 1000m;
		this.nudEndY.Minimum = -1000m;
		this.nudEndY.Name = "nudEndY";
		this.nudEndY.Size = new System.Drawing.Size(81, 23);
		this.nudEndY.TabIndex = 9;
		this.nudEndY.Value = 8m;
		// 
		// label8
		// 
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(13, 364);
		this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(137, 16);
		this.label8.TabIndex = 17;
		this.label8.Text = "Mức chia tỷ lệ các trục";
		// 
		// axisRatio
		// 
		this.axisRatio.Location = new System.Drawing.Point(161, 362);
		this.axisRatio.Margin = new System.Windows.Forms.Padding(4);
		this.axisRatio.Maximum = 20m;
		this.axisRatio.Minimum = 2m;
		this.axisRatio.Name = "axisRatio";
		this.axisRatio.Size = new System.Drawing.Size(81, 23);
		this.axisRatio.TabIndex = 10;
		this.axisRatio.Value = 8m;
		// 
		// label12
		// 
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(260, 364);
		this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(90, 16);
		this.label12.TabIndex = 27;
		this.label12.Text = "Độ dày nét vẽ";
		// 
		// nudWidthStroke
		// 
		this.nudWidthStroke.Location = new System.Drawing.Point(386, 362);
		this.nudWidthStroke.Margin = new System.Windows.Forms.Padding(4);
		this.nudWidthStroke.Maximum = 5m;
		this.nudWidthStroke.Minimum = 1m;
		this.nudWidthStroke.Name = "nudWidthStroke";
		this.nudWidthStroke.Size = new System.Drawing.Size(81, 23);
		this.nudWidthStroke.TabIndex = 11;
		this.nudWidthStroke.Value = 2m;
		// 
		// label9
		// 
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(14, 396);
		this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(91, 16);
		this.label9.TabIndex = 21;
		this.label9.Text = "Độ nhạy polar";
		// 
		// nudSensitive
		// 
		this.nudSensitive.Enabled = false;
		this.nudSensitive.Increment = 50m;
		this.nudSensitive.Location = new System.Drawing.Point(161, 394);
		this.nudSensitive.Margin = new System.Windows.Forms.Padding(4);
		this.nudSensitive.Maximum = 1000m;
		this.nudSensitive.Minimum = 50m;
		this.nudSensitive.Name = "nudSensitive";
		this.nudSensitive.Size = new System.Drawing.Size(81, 23);
		this.nudSensitive.TabIndex = 12;
		this.nudSensitive.Value = 100m;
		// 
		// lblAngleMode
		// 
		this.lblAngleMode.AutoSize = true;
		this.lblAngleMode.Location = new System.Drawing.Point(260, 396);
		this.lblAngleMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.lblAngleMode.Name = "lblAngleMode";
		this.lblAngleMode.Size = new System.Drawing.Size(72, 16);
		this.lblAngleMode.TabIndex = 28;
		this.lblAngleMode.Text = "Đơn vị góc";
		// 
		// cbxAngleMode
		// 
		this.cbxAngleMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbxAngleMode.FormattingEnabled = true;
		this.cbxAngleMode.Items.AddRange(new object[] {
			"Radian",
			"Độ (°)"
		});
		this.cbxAngleMode.Location = new System.Drawing.Point(386, 393);
		this.cbxAngleMode.Margin = new System.Windows.Forms.Padding(4);
		this.cbxAngleMode.Name = "cbxAngleMode";
		this.cbxAngleMode.Size = new System.Drawing.Size(81, 24);
		this.cbxAngleMode.TabIndex = 13;
		// 
		// label10
		// 
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(13, 429);
		this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(86, 16);
		this.label10.TabIndex = 22;
		this.label10.Text = "Chế độ đồ thị";
		// 
		// cbxMode
		// 
		this.cbxMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbxMode.FormattingEnabled = true;
		this.cbxMode.Items.AddRange(new object[] {
			"Hệ tọa độ Descartes (Cartesian)",
			"Hệ tọa độ cực (Polar)"
		});
		this.cbxMode.Location = new System.Drawing.Point(161, 426);
		this.cbxMode.Margin = new System.Windows.Forms.Padding(4);
		this.cbxMode.Name = "cbxMode";
		this.cbxMode.Size = new System.Drawing.Size(306, 24);
		this.cbxMode.TabIndex = 14;
		this.cbxMode.SelectedIndexChanged += new System.EventHandler(this.cbxMode_SelectedIndexChanged);
		// 
		// btnDraw
		// 
		this.btnDraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnDraw.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
		this.btnDraw.Location = new System.Drawing.Point(181, 470);
		this.btnDraw.Margin = new System.Windows.Forms.Padding(4);
		this.btnDraw.Name = "btnDraw";
		this.btnDraw.Size = new System.Drawing.Size(120, 32);
		this.btnDraw.TabIndex = 15;
		this.btnDraw.Text = "Vẽ đồ thị!";
		this.btnDraw.UseVisualStyleBackColor = true;
		this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
		// 
		// ThongTin
		// 
		this.AcceptButton = this.btnDraw;
		this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.ClientSize = new System.Drawing.Size(487, 518);
		this.Controls.Add(this.cbxAngleMode);
		this.Controls.Add(this.lblAngleMode);
		this.Controls.Add(this.lblValidation);
		this.Controls.Add(this.nudWidthStroke);
		this.Controls.Add(this.label12);
		this.Controls.Add(this.cbxMode);
		this.Controls.Add(this.nudSensitive);
		this.Controls.Add(this.label10);
		this.Controls.Add(this.label9);
		this.Controls.Add(this.axisRatio);
		this.Controls.Add(this.label8);
		this.Controls.Add(this.nudEndY);
		this.Controls.Add(this.label5);
		this.Controls.Add(this.nudStartY);
		this.Controls.Add(this.label6);
		this.Controls.Add(this.nudEndX);
		this.Controls.Add(this.label4);
		this.Controls.Add(this.nudStartX);
		this.Controls.Add(this.label3);
		this.Controls.Add(this.btnDraw);
		this.Controls.Add(this.btnRemove);
		this.Controls.Add(this.btnClear);
		this.Controls.Add(this.label2);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.label1);
		this.Controls.Add(this.txtExpression);
		this.Controls.Add(this.lstExpressions);
		this.Controls.Add(this.mainMenu);
		this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon?)resources.GetObject("$this.Icon");
		this.MainMenuStrip = this.mainMenu;
		this.Margin = new System.Windows.Forms.Padding(4);
		this.MaximizeBox = false;
		this.Name = "ThongTin";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "GraphDrawing - Thông tin đồ thị";
		this.Load += new System.EventHandler(this.ThongTin_Load);
		((System.ComponentModel.ISupportInitialize)this.nudStartX).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudEndX).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudEndY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudStartY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.axisRatio).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudSensitive).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nudWidthStroke).EndInit();
		this.mainMenu.ResumeLayout(false);
		this.mainMenu.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	#endregion

	public System.Windows.Forms.ListBox lstExpressions = null!;
	private System.Windows.Forms.RichTextBox txtExpression = null!;
	private System.Windows.Forms.Label lblValidation = null!;
	private System.Windows.Forms.Label label1 = null!;
	private System.Windows.Forms.Button btnAdd = null!;
	private System.Windows.Forms.Label label2 = null!;
	private System.Windows.Forms.Button btnClear = null!;
	private System.Windows.Forms.Button btnRemove = null!;
	private System.Windows.Forms.Button btnDraw = null!;
	private System.Windows.Forms.Label label3 = null!;
	private System.Windows.Forms.NumericUpDown nudStartX = null!;
	private System.Windows.Forms.NumericUpDown nudEndX = null!;
	private System.Windows.Forms.Label label4 = null!;
	private System.Windows.Forms.NumericUpDown nudEndY = null!;
	private System.Windows.Forms.Label label5 = null!;
	private System.Windows.Forms.NumericUpDown nudStartY = null!;
	private System.Windows.Forms.Label label6 = null!;
	private System.Windows.Forms.NumericUpDown axisRatio = null!;
	private System.Windows.Forms.Label label8 = null!;
	private System.Windows.Forms.Label label9 = null!;
	private System.Windows.Forms.Label label10 = null!;
	private System.Windows.Forms.Label lblAngleMode = null!;
	private System.Windows.Forms.ComboBox cbxAngleMode = null!;
	private System.Windows.Forms.NumericUpDown nudSensitive = null!;
	private System.Windows.Forms.ComboBox cbxMode = null!;
	private System.Windows.Forms.NumericUpDown nudWidthStroke = null!;
	private System.Windows.Forms.Label label12 = null!;
	private System.Windows.Forms.MenuStrip mainMenu = null!;
	private System.Windows.Forms.ToolStripMenuItem menuFile = null!;
	private System.Windows.Forms.ToolStripMenuItem menuSaveList = null!;
	private System.Windows.Forms.ToolStripMenuItem menuLoadList = null!;
	private System.Windows.Forms.ToolStripMenuItem menuFuncs = null!;
	private System.Windows.Forms.ToolStripMenuItem menuOprs = null!;
	private System.Windows.Forms.ToolStripMenuItem menuSamples = null!;
	private System.Windows.Forms.ToolStripMenuItem menuInfo = null!;
	private System.Windows.Forms.ToolStripMenuItem tácGiảToolStripMenuItem = null!;
}
