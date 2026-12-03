namespace _8890DTest
{
	// Token: 0x02000003 RID: 3
	public partial class 汉字与GBK转换 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00004DE0 File Offset: 0x00002FE0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004E18 File Offset: 0x00003018
		private void InitializeComponent()
		{
			this.button1 = new global::System.Windows.Forms.Button();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.button2 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.button1.Location = new global::System.Drawing.Point(38, 210);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 0;
			this.button1.Text = "汉字转GBK";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.textBox1.Location = new global::System.Drawing.Point(38, 27);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(140, 21);
			this.textBox1.TabIndex = 1;
			this.textBox1.Text = "董小灿是我爸爸啊";
			this.textBox2.Location = new global::System.Drawing.Point(38, 80);
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(211, 82);
			this.textBox2.TabIndex = 2;
			this.button2.Location = new global::System.Drawing.Point(174, 210);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 3;
			this.button2.Text = "GBK转汉字";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(284, 261);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.button1);
			base.Name = "Form1";
			this.Text = "Form1";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400001A RID: 26
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400001B RID: 27
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400001C RID: 28
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x0400001E RID: 30
		private global::System.Windows.Forms.Button button2;
	}
}
