namespace _8890DTest
{
	// Token: 0x0200000B RID: 11
	public partial class 万能密码公式 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00019E54 File Offset: 0x00018054
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00019E8C File Offset: 0x0001808C
		private void InitializeComponent()
		{
			this.label2 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.label3 = new global::System.Windows.Forms.Label();
			this.button2 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(44, 94);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(59, 12);
			this.label2.TabIndex = 1;
			this.label2.Text = "输出密码:";
			this.textBox1.Location = new global::System.Drawing.Point(130, 85);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(75, 21);
			this.textBox1.TabIndex = 2;
			this.textBox2.Location = new global::System.Drawing.Point(130, 46);
			this.textBox2.MaxLength = 8;
			this.textBox2.Name = "textBox2";
			this.textBox2.PasswordChar = '*';
			this.textBox2.Size = new global::System.Drawing.Size(75, 21);
			this.textBox2.TabIndex = 4;
			this.textBox2.Leave += new global::System.EventHandler(this.textBox2_Leave);
			this.textBox2.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(44, 55);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 12);
			this.label1.TabIndex = 3;
			this.label1.Text = "输入密匙:";
			this.button1.Location = new global::System.Drawing.Point(16, 125);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(114, 32);
			this.button1.TabIndex = 5;
			this.button1.Text = "获 取 密 码";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("宋体", 15f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label3.ForeColor = global::System.Drawing.Color.Crimson;
			this.label3.Location = new global::System.Drawing.Point(12, 9);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(251, 20);
			this.label3.TabIndex = 6;
			this.label3.Text = "注:此万能密码当小时有效";
			this.button2.Location = new global::System.Drawing.Point(140, 125);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(114, 32);
			this.button2.TabIndex = 7;
			this.button2.Text = "获 取 默 认 值";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(266, 169);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label2);
			base.Name = "万能密码公式";
			this.Text = "万能密码公式";
			base.Load += new global::System.EventHandler(this.万能密码公式_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400016C RID: 364
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400016D RID: 365
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400016E RID: 366
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400016F RID: 367
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000170 RID: 368
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000171 RID: 369
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000172 RID: 370
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000173 RID: 371
		private global::System.Windows.Forms.Button button2;
	}
}
