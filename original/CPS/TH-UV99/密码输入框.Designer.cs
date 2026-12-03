namespace _8890DTest
{
	// Token: 0x0200000F RID: 15
	public partial class 密码输入框 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600019B RID: 411 RVA: 0x0001E714 File Offset: 0x0001C914
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001E74C File Offset: 0x0001C94C
		private void InitializeComponent()
		{
			this.button2 = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.button2.Location = new global::System.Drawing.Point(63, 80);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 10;
			this.button2.Text = "确定";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 15);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(71, 12);
			this.label1.TabIndex = 11;
			this.label1.Text = "请输入密码:";
			this.textBox1.Location = new global::System.Drawing.Point(63, 40);
			this.textBox1.MaxLength = 8;
			this.textBox1.Name = "textBox1";
			this.textBox1.PasswordChar = '*';
			this.textBox1.Size = new global::System.Drawing.Size(112, 21);
			this.textBox1.TabIndex = 9;
			this.textBox1.Text = "12345678";
			this.textBox1.TextChanged += new global::System.EventHandler(this.textBox1_TextChanged);
			this.textBox1.Leave += new global::System.EventHandler(this.textBox2_Leave);
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(206, 112);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.textBox1);
			base.Name = "密码输入框";
			base.Load += new global::System.EventHandler(this.EnterCode_Load);
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.密码输入框_FormClosed);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001BC RID: 444
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001BD RID: 445
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040001BE RID: 446
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040001BF RID: 447
		private global::System.Windows.Forms.TextBox textBox1;
	}
}
