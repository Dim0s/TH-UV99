namespace _8890DTest
{
	// Token: 0x0200001D RID: 29
	public partial class RegditWin : global::System.Windows.Forms.Form
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x0007373C File Offset: 0x0007193C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00073774 File Offset: 0x00071974
		private void InitializeComponent()
		{
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.textBox2.Location = new global::System.Drawing.Point(136, 69);
			this.textBox2.Name = "textBox2";
			this.textBox2.PasswordChar = '*';
			this.textBox2.Size = new global::System.Drawing.Size(276, 21);
			this.textBox2.TabIndex = 13;
			this.textBox2.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label4.Location = new global::System.Drawing.Point(8, 69);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(112, 21);
			this.label4.TabIndex = 12;
			this.label4.Text = "  注册码:";
			this.textBox1.Location = new global::System.Drawing.Point(136, 11);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(276, 21);
			this.textBox1.TabIndex = 11;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label3.Location = new global::System.Drawing.Point(32, 11);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(88, 21);
			this.label3.TabIndex = 10;
			this.label3.Text = "机器码:";
			this.button2.Location = new global::System.Drawing.Point(172, 109);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 44);
			this.button2.TabIndex = 9;
			this.button2.Text = "注 册";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Location = new global::System.Drawing.Point(303, 109);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 44);
			this.button1.TabIndex = 8;
			this.button1.Text = "本机机器码";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Visible = false;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(432, 164);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Name = "RegditWin";
			this.Text = "RegditWin";
			base.Load += new global::System.EventHandler(this.RegditWin_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040006F3 RID: 1779
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006F4 RID: 1780
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x040006F5 RID: 1781
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040006F6 RID: 1782
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040006F7 RID: 1783
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040006F8 RID: 1784
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040006F9 RID: 1785
		private global::System.Windows.Forms.Button button1;
	}
}
