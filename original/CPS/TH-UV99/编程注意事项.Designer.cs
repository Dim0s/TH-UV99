namespace _8890DTest
{
	// Token: 0x0200001E RID: 30
	public partial class 编程注意事项 : global::System.Windows.Forms.Form
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x000740F4 File Offset: 0x000722F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0007412C File Offset: 0x0007232C
		private void InitializeComponent()
		{
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.textBox1.Location = new global::System.Drawing.Point(12, 12);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.textBox1.Size = new global::System.Drawing.Size(1101, 112);
			this.textBox1.TabIndex = 0;
			this.textBox1.TextChanged += new global::System.EventHandler(this.textBox1_TextChanged);
			this.textBox2.Location = new global::System.Drawing.Point(12, 130);
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.textBox2.Size = new global::System.Drawing.Size(1101, 162);
			this.textBox2.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1133, 568);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.textBox1);
			base.Name = "编程注意事项";
			this.Text = "编程注意事项";
			base.Load += new global::System.EventHandler(this.编程注意事项_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040006FE RID: 1790
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006FF RID: 1791
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000700 RID: 1792
		private global::System.Windows.Forms.TextBox textBox2;
	}
}
