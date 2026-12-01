namespace _8890DTest
{
	// Token: 0x0200000D RID: 13
	public partial class 车台调试使用说明 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000198 RID: 408 RVA: 0x0001E520 File Offset: 0x0001C720
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0001E558 File Offset: 0x0001C758
		private void InitializeComponent()
		{
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			base.SuspendLayout();
			this.listBox1.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.listBox1.FormattingEnabled = true;
			this.listBox1.ItemHeight = 21;
			this.listBox1.Items.AddRange(new object[]
			{
				"                            使用说明",
				" 1 点击读取当前值，进入调试模式。",
				" 2 点击开始发射调节，进放发射相关参数的调节，",
				"   将光标切换到指定选项内按上下键，或滚动滚轮，调节相应选项。   ",
				" 3 点击开如接收调节，进放接收相关参数的调节，",
				"   将光标切换到指定选项内按上下键，或滚动滚轮，调节相应选项。     \t",
				" 4 注:13.8V参考电压为自动较准选项。较准方法:将电源电压调到13.8V，",
				"   调节选项按钮，当前值将自动获取。",
				" 5 注:可在进入调试模式后，直接输入指定值后，直接点写入当前值。",
				"   可完成批写。"
			});
			this.listBox1.Location = new global::System.Drawing.Point(12, 12);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(721, 256);
			this.listBox1.TabIndex = 1;
			this.listBox1.SelectedIndexChanged += new global::System.EventHandler(this.listBox1_SelectedIndexChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(736, 354);
			base.Controls.Add(this.listBox1);
			base.Name = "车台调试使用说明";
			this.Text = "车音调试使用说明";
			base.Load += new global::System.EventHandler(this.车音调试使用说明_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x040001BA RID: 442
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001BB RID: 443
		private global::System.Windows.Forms.ListBox listBox1;
	}
}
