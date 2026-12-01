namespace _8890DTest
{
	// Token: 0x0200001A RID: 26
	public partial class 字库IC提取数据 : global::System.Windows.Forms.Form
	{
		// Token: 0x060003B1 RID: 945 RVA: 0x00070E44 File Offset: 0x0006F044
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00070E7C File Offset: 0x0006F07C
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.numericUpDown1 = new global::System.Windows.Forms.NumericUpDown();
			this.numericUpDown2 = new global::System.Windows.Forms.NumericUpDown();
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.button4 = new global::System.Windows.Forms.Button();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(13, 21);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(83, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "每组字节个数:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(171, 21);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(65, 12);
			this.label2.TabIndex = 1;
			this.label2.Text = "共计几组：";
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(15, 50);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(102, 16);
			this.checkBox1.TabIndex = 2;
			this.checkBox1.Text = "每组用{}分开:";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.numericUpDown1.Location = new global::System.Drawing.Point(102, 12);
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new global::System.Drawing.Size(50, 21);
			this.numericUpDown1.TabIndex = 3;
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.numericUpDown1;
			int[] array = new int[4];
			array[0] = 16;
			numericUpDown.Value = new decimal(array);
			this.numericUpDown2.Location = new global::System.Drawing.Point(242, 12);
			this.numericUpDown2.Name = "numericUpDown2";
			this.numericUpDown2.Size = new global::System.Drawing.Size(50, 21);
			this.numericUpDown2.TabIndex = 4;
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numericUpDown2;
			array = new int[4];
			array[0] = 59;
			numericUpDown2.Value = new decimal(array);
			this.openFileDialog1.FileName = "openFileDialog1";
			this.openFileDialog1.FileOk += new global::System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
			this.button4.Location = new global::System.Drawing.Point(217, 79);
			this.button4.Name = "button4";
			this.button4.Size = new global::System.Drawing.Size(75, 23);
			this.button4.TabIndex = 19;
			this.button4.Text = "选择....";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new global::System.EventHandler(this.button4_Click);
			this.textBox2.Enabled = false;
			this.textBox2.Location = new global::System.Drawing.Point(3, 81);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(208, 21);
			this.textBox2.TabIndex = 18;
			this.button1.Location = new global::System.Drawing.Point(102, 131);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(85, 47);
			this.button1.TabIndex = 20;
			this.button1.Text = "开始转换";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.textBox1.Location = new global::System.Drawing.Point(242, 48);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(44, 21);
			this.textBox1.TabIndex = 21;
			this.textBox1.Text = "aa";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(147, 57);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(89, 12);
			this.label3.TabIndex = 22;
			this.label3.Text = "每组开始头字符";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(299, 208);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.numericUpDown2);
			base.Controls.Add(this.numericUpDown1);
			base.Controls.Add(this.checkBox1);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Name = "字库IC提取数据";
			this.Text = "字库IC提取数据";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040006A6 RID: 1702
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006A7 RID: 1703
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040006A8 RID: 1704
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040006A9 RID: 1705
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x040006AA RID: 1706
		private global::System.Windows.Forms.NumericUpDown numericUpDown1;

		// Token: 0x040006AB RID: 1707
		private global::System.Windows.Forms.NumericUpDown numericUpDown2;

		// Token: 0x040006AC RID: 1708
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x040006AD RID: 1709
		private global::System.Windows.Forms.Button button4;

		// Token: 0x040006AE RID: 1710
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x040006AF RID: 1711
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040006B0 RID: 1712
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040006B1 RID: 1713
		private global::System.Windows.Forms.Label label3;
	}
}
