#nullable enable

namespace GraphDrawing;

partial class ThayDoiDoThi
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThayDoiDoThi));
		this.clbExpressions = new System.Windows.Forms.CheckedListBox();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnChangeColor = new System.Windows.Forms.Button();
		this.btnAddDerivative = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.SuspendLayout();
		// 
		// clbExpressions
		// 
		this.clbExpressions.CheckOnClick = true;
		this.clbExpressions.FormattingEnabled = true;
		this.clbExpressions.Location = new System.Drawing.Point(16, 15);
		this.clbExpressions.Margin = new System.Windows.Forms.Padding(4);
		this.clbExpressions.Name = "clbExpressions";
		this.clbExpressions.Size = new System.Drawing.Size(277, 175);
		this.clbExpressions.TabIndex = 0;
		// 
		// btnOK
		// 
		this.btnOK.Location = new System.Drawing.Point(303, 15);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(120, 33);
		this.btnOK.TabIndex = 1;
		this.btnOK.Text = "Đồng ý";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
		// 
		// btnChangeColor
		// 
		this.btnChangeColor.Location = new System.Drawing.Point(303, 56);
		this.btnChangeColor.Margin = new System.Windows.Forms.Padding(4);
		this.btnChangeColor.Name = "btnChangeColor";
		this.btnChangeColor.Size = new System.Drawing.Size(120, 33);
		this.btnChangeColor.TabIndex = 2;
		this.btnChangeColor.Text = "Đổi màu...";
		this.btnChangeColor.UseVisualStyleBackColor = true;
		this.btnChangeColor.Click += new System.EventHandler(this.btnChangeColor_Click);
		// 
		// btnAddDerivative
		// 
		this.btnAddDerivative.Location = new System.Drawing.Point(303, 97);
		this.btnAddDerivative.Margin = new System.Windows.Forms.Padding(4);
		this.btnAddDerivative.Name = "btnAddDerivative";
		this.btnAddDerivative.Size = new System.Drawing.Size(120, 33);
		this.btnAddDerivative.TabIndex = 3;
		this.btnAddDerivative.Text = "Thêm f'(x)";
		this.btnAddDerivative.UseVisualStyleBackColor = true;
		this.btnAddDerivative.Click += new System.EventHandler(this.btnAddDerivative_Click);
		// 
		// btnExit
		// 
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnExit.Location = new System.Drawing.Point(303, 157);
		this.btnExit.Margin = new System.Windows.Forms.Padding(4);
		this.btnExit.Name = "btnExit";
		this.btnExit.Size = new System.Drawing.Size(120, 33);
		this.btnExit.TabIndex = 4;
		this.btnExit.Text = "Đóng";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
		// 
		// ThayDoiDoThi
		// 
		this.AcceptButton = this.btnOK;
		this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnExit;
		this.ClientSize = new System.Drawing.Size(437, 206);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnAddDerivative);
		this.Controls.Add(this.btnChangeColor);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.clbExpressions);
		this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.Icon = (System.Drawing.Icon?)resources.GetObject("$this.Icon");
		this.Margin = new System.Windows.Forms.Padding(4);
		this.Name = "ThayDoiDoThi";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Thay đổi đồ thị";
		this.Load += new System.EventHandler(this.ThayDoiDoThi_Load);
		this.ResumeLayout(false);
	}

	#endregion

	private System.Windows.Forms.CheckedListBox clbExpressions = null!;
	private System.Windows.Forms.Button btnOK = null!;
	private System.Windows.Forms.Button btnChangeColor = null!;
	private System.Windows.Forms.Button btnAddDerivative = null!;
	private System.Windows.Forms.Button btnExit = null!;
}
