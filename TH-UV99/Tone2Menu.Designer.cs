namespace _8890DTest
{
	// Token: 0x02000020 RID: 32
	public partial class Tone2Menu : global::System.Windows.Forms.Form
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x0007B0E0 File Offset: 0x000792E0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0007B118 File Offset: 0x00079318
		private void InitializeComponent()
		{
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.groupBox4 = new global::System.Windows.Forms.GroupBox();
			this.CmbPttK = new global::System.Windows.Forms.ComboBox();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.CmbAckK = new global::System.Windows.Forms.ComboBox();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.numericUpDown1 = new global::System.Windows.Forms.NumericUpDown();
			this.label7 = new global::System.Windows.Forms.Label();
			this.CmbFirTm = new global::System.Windows.Forms.ComboBox();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.CmbGroupCode = new global::System.Windows.Forms.ComboBox();
			this.CmbSendTm = new global::System.Windows.Forms.ComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.CmbSepa = new global::System.Windows.Forms.ComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.CmbResTm = new global::System.Windows.Forms.ComboBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			base.SuspendLayout();
			this.textBox1.Location = new global::System.Drawing.Point(224, 276);
			this.textBox1.MaxLength = 24;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(100, 21);
			this.textBox1.TabIndex = 2;
			this.textBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox1.Leave += new global::System.EventHandler(this.textBox1_Leave);
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new global::System.Drawing.Point(3, 17);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new global::System.Drawing.Size(136, 263);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.dataGridView1);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(354, 412);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "2Tone编码";
			this.groupBox1.Enter += new global::System.EventHandler(this.groupBox1_Enter);
			this.groupBox2.Controls.Add(this.groupBox4);
			this.groupBox2.Controls.Add(this.groupBox3);
			this.groupBox2.Location = new global::System.Drawing.Point(372, 12);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(471, 412);
			this.groupBox2.TabIndex = 2;
			this.groupBox2.TabStop = false;
			this.groupBox4.Controls.Add(this.CmbPttK);
			this.groupBox4.Controls.Add(this.textBox6);
			this.groupBox4.Controls.Add(this.CmbAckK);
			this.groupBox4.Controls.Add(this.textBox5);
			this.groupBox4.Controls.Add(this.label9);
			this.groupBox4.Controls.Add(this.label2);
			this.groupBox4.Controls.Add(this.label14);
			this.groupBox4.Controls.Add(this.textBox3);
			this.groupBox4.Controls.Add(this.label15);
			this.groupBox4.Controls.Add(this.label6);
			this.groupBox4.Controls.Add(this.label16);
			this.groupBox4.Controls.Add(this.textBox2);
			this.groupBox4.Location = new global::System.Drawing.Point(17, 20);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new global::System.Drawing.Size(443, 214);
			this.groupBox4.TabIndex = 28;
			this.groupBox4.TabStop = false;
			this.groupBox4.Text = "2Tone解码";
			this.CmbPttK.FormattingEnabled = true;
			this.CmbPttK.Location = new global::System.Drawing.Point(110, 21);
			this.CmbPttK.Name = "CmbPttK";
			this.CmbPttK.Size = new global::System.Drawing.Size(100, 20);
			this.CmbPttK.TabIndex = 27;
			this.CmbPttK.SelectedIndexChanged += new global::System.EventHandler(this.CmbPttK_SelectedIndexChanged);
			this.textBox6.Location = new global::System.Drawing.Point(110, 167);
			this.textBox6.MaxLength = 15;
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(149, 21);
			this.textBox6.TabIndex = 26;
			this.textBox6.Leave += new global::System.EventHandler(this.textBox6_Leave);
			this.CmbAckK.FormattingEnabled = true;
			this.CmbAckK.Location = new global::System.Drawing.Point(110, 47);
			this.CmbAckK.Name = "CmbAckK";
			this.CmbAckK.Size = new global::System.Drawing.Size(100, 20);
			this.CmbAckK.TabIndex = 38;
			this.textBox5.Location = new global::System.Drawing.Point(110, 134);
			this.textBox5.MaxLength = 15;
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(149, 21);
			this.textBox5.TabIndex = 25;
			this.textBox5.Leave += new global::System.EventHandler(this.textBox5_Leave);
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(11, 24);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(83, 12);
			this.label9.TabIndex = 24;
			this.label9.Text = "     解码格式";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(7, 55);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(89, 12);
			this.label2.TabIndex = 29;
			this.label2.Text = "      解码响应";
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(23, 84);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(77, 12);
			this.label14.TabIndex = 21;
			this.label14.Text = "A 音频率(HZ)";
			this.textBox3.Location = new global::System.Drawing.Point(110, 101);
			this.textBox3.MaxLength = 24;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(149, 21);
			this.textBox3.TabIndex = 5;
			this.textBox3.Leave += new global::System.EventHandler(this.textBox3_Leave);
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(23, 113);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(77, 12);
			this.label15.TabIndex = 22;
			this.label15.Text = "B 音频率(HZ)";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(23, 137);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(77, 12);
			this.label6.TabIndex = 20;
			this.label6.Text = "C 音频率(HZ)";
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(23, 170);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(77, 12);
			this.label16.TabIndex = 23;
			this.label16.Text = "D 音频率(HZ)";
			this.textBox2.Location = new global::System.Drawing.Point(110, 72);
			this.textBox2.MaxLength = 24;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(149, 21);
			this.textBox2.TabIndex = 4;
			this.textBox2.Leave += new global::System.EventHandler(this.textBox2_Leave);
			this.groupBox3.Controls.Add(this.numericUpDown1);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.CmbFirTm);
			this.groupBox3.Controls.Add(this.checkBox1);
			this.groupBox3.Controls.Add(this.CmbGroupCode);
			this.groupBox3.Controls.Add(this.CmbSendTm);
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.CmbSepa);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.CmbResTm);
			this.groupBox3.Controls.Add(this.label13);
			this.groupBox3.Controls.Add(this.label3);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Location = new global::System.Drawing.Point(17, 240);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(437, 166);
			this.groupBox3.TabIndex = 20;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "设置";
			this.numericUpDown1.Location = new global::System.Drawing.Point(343, 107);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.numericUpDown1;
			int[] array = new int[4];
			array[0] = 16;
			numericUpDown.Maximum = new decimal(array);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numericUpDown1;
			array = new int[4];
			array[0] = 1;
			numericUpDown2.Minimum = new decimal(array);
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new global::System.Drawing.Size(40, 21);
			this.numericUpDown1.TabIndex = 47;
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numericUpDown1;
			array = new int[4];
			array[0] = 1;
			numericUpDown3.Value = new decimal(array);
			this.numericUpDown1.ValueChanged += new global::System.EventHandler(this.numericUpDown1_ValueChanged);
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(224, 110);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(113, 12);
			this.label7.TabIndex = 46;
			this.label7.Text = "          选定信道";
			this.CmbFirTm.FormattingEnabled = true;
			this.CmbFirTm.Location = new global::System.Drawing.Point(142, 69);
			this.CmbFirTm.Name = "CmbFirTm";
			this.CmbFirTm.Size = new global::System.Drawing.Size(54, 20);
			this.CmbFirTm.TabIndex = 42;
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(289, 134);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(48, 16);
			this.checkBox1.TabIndex = 43;
			this.checkBox1.Text = "侧音";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.CmbGroupCode.FormattingEnabled = true;
			this.CmbGroupCode.Location = new global::System.Drawing.Point(343, 39);
			this.CmbGroupCode.Name = "CmbGroupCode";
			this.CmbGroupCode.Size = new global::System.Drawing.Size(54, 20);
			this.CmbGroupCode.TabIndex = 40;
			this.CmbSendTm.FormattingEnabled = true;
			this.CmbSendTm.Location = new global::System.Drawing.Point(142, 31);
			this.CmbSendTm.Name = "CmbSendTm";
			this.CmbSendTm.Size = new global::System.Drawing.Size(54, 20);
			this.CmbSendTm.TabIndex = 41;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(230, 39);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(107, 12);
			this.label8.TabIndex = 34;
			this.label8.Text = "     间隔时间(MS)";
			this.CmbSepa.FormattingEnabled = true;
			this.CmbSepa.Location = new global::System.Drawing.Point(142, 107);
			this.CmbSepa.Name = "CmbSepa";
			this.CmbSepa.Size = new global::System.Drawing.Size(54, 20);
			this.CmbSepa.TabIndex = 39;
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(17, 77);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(125, 12);
			this.label11.TabIndex = 35;
			this.label11.Text = "第二音频持续时间(MS)";
			this.label11.Click += new global::System.EventHandler(this.label11_Click);
			this.CmbResTm.FormattingEnabled = true;
			this.CmbResTm.Location = new global::System.Drawing.Point(343, 69);
			this.CmbResTm.Name = "CmbResTm";
			this.CmbResTm.Size = new global::System.Drawing.Size(54, 20);
			this.CmbResTm.TabIndex = 30;
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(212, 77);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(125, 12);
			this.label13.TabIndex = 36;
			this.label13.Text = "     自动复位时间(S)";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(17, 39);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(125, 12);
			this.label3.TabIndex = 31;
			this.label3.Text = "第一音频持续时间(MS)";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(29, 115);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(107, 12);
			this.label1.TabIndex = 28;
			this.label1.Text = "长音频持续时间(S)";
			this.button2.Location = new global::System.Drawing.Point(391, 441);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(94, 47);
			this.button2.TabIndex = 5;
			this.button2.Text = "取 消";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Location = new global::System.Drawing.Point(252, 441);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(96, 47);
			this.button1.TabIndex = 4;
			this.button1.Text = "确 定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(861, 509);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Name = "Tone2Menu";
			this.Text = "2Tone Menu";
			base.Load += new global::System.EventHandler(this.Tone2Menu_Load);
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000784 RID: 1924
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000785 RID: 1925
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000786 RID: 1926
		private global::System.Windows.Forms.DataGridView dataGridView1;

		// Token: 0x04000787 RID: 1927
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000788 RID: 1928
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000789 RID: 1929
		private global::System.Windows.Forms.GroupBox groupBox4;

		// Token: 0x0400078A RID: 1930
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x0400078B RID: 1931
		private global::System.Windows.Forms.ComboBox CmbFirTm;

		// Token: 0x0400078C RID: 1932
		private global::System.Windows.Forms.ComboBox CmbSendTm;

		// Token: 0x0400078D RID: 1933
		private global::System.Windows.Forms.ComboBox CmbGroupCode;

		// Token: 0x0400078E RID: 1934
		private global::System.Windows.Forms.ComboBox CmbSepa;

		// Token: 0x0400078F RID: 1935
		private global::System.Windows.Forms.ComboBox CmbAckK;

		// Token: 0x04000790 RID: 1936
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000791 RID: 1937
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000792 RID: 1938
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000793 RID: 1939
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000794 RID: 1940
		private global::System.Windows.Forms.ComboBox CmbResTm;

		// Token: 0x04000795 RID: 1941
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000796 RID: 1942
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000797 RID: 1943
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x04000798 RID: 1944
		private global::System.Windows.Forms.ComboBox CmbPttK;

		// Token: 0x04000799 RID: 1945
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x0400079A RID: 1946
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x0400079B RID: 1947
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400079C RID: 1948
		private global::System.Windows.Forms.Label label16;

		// Token: 0x0400079D RID: 1949
		private global::System.Windows.Forms.Label label15;

		// Token: 0x0400079E RID: 1950
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400079F RID: 1951
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040007A0 RID: 1952
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x040007A1 RID: 1953
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x040007A2 RID: 1954
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040007A3 RID: 1955
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040007A4 RID: 1956
		private global::System.Windows.Forms.NumericUpDown numericUpDown1;

		// Token: 0x040007A5 RID: 1957
		private global::System.Windows.Forms.Label label7;
	}
}
