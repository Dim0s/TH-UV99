namespace _8890DTest
{
	// Token: 0x02000008 RID: 8
	public partial class 生成指定频率文件 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000109 RID: 265 RVA: 0x000142C4 File Offset: 0x000124C4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000142FC File Offset: 0x000124FC
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(15, 34);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(77, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "输入起启频率";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(39, 112);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(53, 12);
			this.label2.TabIndex = 1;
			this.label2.Text = "步进频率";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(15, 76);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(77, 12);
			this.label3.TabIndex = 2;
			this.label3.Text = "输入结束频率";
			this.textBox1.Location = new global::System.Drawing.Point(107, 25);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(100, 21);
			this.textBox1.TabIndex = 3;
			this.textBox1.Text = "400.00000";
			this.textBox1.Leave += new global::System.EventHandler(this.textBox1_Leave);
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.textBox2.Location = new global::System.Drawing.Point(107, 67);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(100, 21);
			this.textBox2.TabIndex = 4;
			this.textBox2.Text = "480.00000";
			this.textBox2.Leave += new global::System.EventHandler(this.textBox2_Leave);
			this.textBox2.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			this.button1.Location = new global::System.Drawing.Point(41, 156);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 6;
			this.button1.Text = "开始创";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(137, 156);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 7;
			this.button2.Text = "取消";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(107, 104);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(100, 20);
			this.comboBox1.TabIndex = 8;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(248, 192);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Name = "生成指定频率文件";
			this.Text = "生成指定频率文件";
			base.Load += new global::System.EventHandler(this.生成指定频率文件_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000FA RID: 250
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000FB RID: 251
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000FC RID: 252
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000FD RID: 253
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000FE RID: 254
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040000FF RID: 255
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000100 RID: 256
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000101 RID: 257
		private global::System.Windows.Forms.Button button2;

		// Token: 0x04000102 RID: 258
		private global::System.Windows.Forms.ComboBox comboBox1;
	}
}
