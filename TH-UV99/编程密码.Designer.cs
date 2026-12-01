namespace _8890DTest
{
	// Token: 0x02000022 RID: 34
	public partial class 编程密码 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x0007EBC4 File Offset: 0x0007CDC4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0007EBFC File Offset: 0x0007CDFC
		private void InitializeComponent()
		{
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.button1.Location = new global::System.Drawing.Point(32, 68);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(73, 28);
			this.button1.TabIndex = 0;
			this.button1.Text = "确定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(137, 68);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(73, 28);
			this.button2.TabIndex = 1;
			this.button2.Text = "取消";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("宋体", 10.5f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label1.Location = new global::System.Drawing.Point(7, 39);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(98, 14);
			this.label1.TabIndex = 2;
			this.label1.Text = "    编程密码:";
			this.textBox1.Location = new global::System.Drawing.Point(111, 32);
			this.textBox1.MaxLength = 8;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(122, 21);
			this.textBox1.TabIndex = 3;
			this.textBox1.Leave += new global::System.EventHandler(this.textBox1_Leave);
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(244, 108);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Name = "编程密码";
			base.Load += new global::System.EventHandler(this.ProgramCode_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040007B6 RID: 1974
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040007B7 RID: 1975
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040007B8 RID: 1976
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040007B9 RID: 1977
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040007BA RID: 1978
		private global::System.Windows.Forms.TextBox textBox1;
	}
}
