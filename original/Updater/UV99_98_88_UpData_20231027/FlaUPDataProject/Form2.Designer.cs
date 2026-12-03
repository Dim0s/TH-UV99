namespace FlaUPDataProject
{
	// Token: 0x02000003 RID: 3
	public partial class Form2 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000024FC File Offset: 0x000006FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002534 File Offset: 0x00000734
		private void InitializeComponent()
		{
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.textBox2.Location = new global::System.Drawing.Point(100, 70);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(276, 21);
			this.textBox2.TabIndex = 19;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label4.Location = new global::System.Drawing.Point(6, 70);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(88, 21);
			this.label4.TabIndex = 18;
			this.label4.Text = "注册码:";
			this.textBox1.Location = new global::System.Drawing.Point(100, 12);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(276, 21);
			this.textBox1.TabIndex = 17;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label3.Location = new global::System.Drawing.Point(6, 12);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(88, 21);
			this.label3.TabIndex = 16;
			this.label3.Text = "机器码:";
			this.button2.Location = new global::System.Drawing.Point(170, 110);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 44);
			this.button2.TabIndex = 15;
			this.button2.Text = "注 册";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Location = new global::System.Drawing.Point(301, 110);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 44);
			this.button1.TabIndex = 14;
			this.button1.Text = "本机机器码";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Visible = false;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(388, 167);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Name = "Form2";
			this.Text = "Form2";
			base.Load += new global::System.EventHandler(this.Form2_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000006 RID: 6
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.Button button2;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.Button button1;
	}
}
