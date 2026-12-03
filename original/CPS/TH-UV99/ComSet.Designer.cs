namespace _8890DTest
{
	// Token: 0x02000006 RID: 6
	public partial class ComSet : global::System.Windows.Forms.Form
	{
		// Token: 0x0600009A RID: 154 RVA: 0x0000DD90 File Offset: 0x0000BF90
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000DDC8 File Offset: 0x0000BFC8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::_8890DTest.ComSet));
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.radioButton13 = new global::System.Windows.Forms.RadioButton();
			this.radioButton14 = new global::System.Windows.Forms.RadioButton();
			this.radioButton15 = new global::System.Windows.Forms.RadioButton();
			this.radioButton16 = new global::System.Windows.Forms.RadioButton();
			this.radioButton9 = new global::System.Windows.Forms.RadioButton();
			this.radioButton10 = new global::System.Windows.Forms.RadioButton();
			this.radioButton11 = new global::System.Windows.Forms.RadioButton();
			this.radioButton12 = new global::System.Windows.Forms.RadioButton();
			this.radioButton5 = new global::System.Windows.Forms.RadioButton();
			this.radioButton6 = new global::System.Windows.Forms.RadioButton();
			this.radioButton7 = new global::System.Windows.Forms.RadioButton();
			this.radioButton8 = new global::System.Windows.Forms.RadioButton();
			this.radioButton4 = new global::System.Windows.Forms.RadioButton();
			this.radioButton3 = new global::System.Windows.Forms.RadioButton();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.comboBox2);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Location = new global::System.Drawing.Point(-1, -2);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(241, 87);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.button2.Location = new global::System.Drawing.Point(153, 49);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 33;
			this.button2.Text = "取消";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Location = new global::System.Drawing.Point(24, 49);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 32;
			this.button1.Text = "确定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.radioButton13.AutoSize = true;
			this.radioButton13.Location = new global::System.Drawing.Point(551, 32);
			this.radioButton13.Name = "radioButton13";
			this.radioButton13.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton13.TabIndex = 31;
			this.radioButton13.Text = "COM13";
			this.radioButton13.UseVisualStyleBackColor = true;
			this.radioButton13.Click += new global::System.EventHandler(this.radioButton13_Click);
			this.radioButton13.CheckedChanged += new global::System.EventHandler(this.radioButton13_CheckedChanged);
			this.radioButton14.AutoSize = true;
			this.radioButton14.Location = new global::System.Drawing.Point(556, 69);
			this.radioButton14.Name = "radioButton14";
			this.radioButton14.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton14.TabIndex = 30;
			this.radioButton14.Text = "COM14";
			this.radioButton14.UseVisualStyleBackColor = true;
			this.radioButton14.Click += new global::System.EventHandler(this.radioButton14_Click);
			this.radioButton14.CheckedChanged += new global::System.EventHandler(this.radioButton14_CheckedChanged);
			this.radioButton15.AutoSize = true;
			this.radioButton15.Location = new global::System.Drawing.Point(556, 106);
			this.radioButton15.Name = "radioButton15";
			this.radioButton15.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton15.TabIndex = 29;
			this.radioButton15.Text = "COM15";
			this.radioButton15.UseVisualStyleBackColor = true;
			this.radioButton15.Click += new global::System.EventHandler(this.radioButton15_Click);
			this.radioButton15.CheckedChanged += new global::System.EventHandler(this.radioButton15_CheckedChanged);
			this.radioButton16.AutoSize = true;
			this.radioButton16.Location = new global::System.Drawing.Point(556, 147);
			this.radioButton16.Name = "radioButton16";
			this.radioButton16.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton16.TabIndex = 28;
			this.radioButton16.Text = "COM16";
			this.radioButton16.UseVisualStyleBackColor = true;
			this.radioButton16.Click += new global::System.EventHandler(this.radioButton16_Click);
			this.radioButton16.CheckedChanged += new global::System.EventHandler(this.radioButton16_CheckedChanged);
			this.radioButton9.AutoSize = true;
			this.radioButton9.Location = new global::System.Drawing.Point(488, 32);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton9.TabIndex = 27;
			this.radioButton9.Text = "COM9";
			this.radioButton9.UseVisualStyleBackColor = true;
			this.radioButton9.Click += new global::System.EventHandler(this.radioButton9_Click);
			this.radioButton9.CheckedChanged += new global::System.EventHandler(this.radioButton9_CheckedChanged);
			this.radioButton10.AutoSize = true;
			this.radioButton10.Location = new global::System.Drawing.Point(488, 69);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton10.TabIndex = 26;
			this.radioButton10.Text = "COM10";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton10.Click += new global::System.EventHandler(this.radioButton10_Click);
			this.radioButton10.CheckedChanged += new global::System.EventHandler(this.radioButton10_CheckedChanged);
			this.radioButton11.AutoSize = true;
			this.radioButton11.Location = new global::System.Drawing.Point(488, 106);
			this.radioButton11.Name = "radioButton11";
			this.radioButton11.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton11.TabIndex = 25;
			this.radioButton11.Text = "COM11";
			this.radioButton11.UseVisualStyleBackColor = true;
			this.radioButton11.Click += new global::System.EventHandler(this.radioButton11_Click);
			this.radioButton11.CheckedChanged += new global::System.EventHandler(this.radioButton11_CheckedChanged);
			this.radioButton12.AutoSize = true;
			this.radioButton12.Location = new global::System.Drawing.Point(488, 147);
			this.radioButton12.Name = "radioButton12";
			this.radioButton12.Size = new global::System.Drawing.Size(53, 16);
			this.radioButton12.TabIndex = 24;
			this.radioButton12.Text = "COM12";
			this.radioButton12.UseVisualStyleBackColor = true;
			this.radioButton12.Click += new global::System.EventHandler(this.radioButton12_Click);
			this.radioButton12.CheckedChanged += new global::System.EventHandler(this.radioButton12_CheckedChanged);
			this.radioButton5.AutoSize = true;
			this.radioButton5.Location = new global::System.Drawing.Point(420, 32);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton5.TabIndex = 23;
			this.radioButton5.Text = "COM5";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton5.Click += new global::System.EventHandler(this.radioButton5_Click);
			this.radioButton5.CheckedChanged += new global::System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton6.AutoSize = true;
			this.radioButton6.Location = new global::System.Drawing.Point(420, 69);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton6.TabIndex = 22;
			this.radioButton6.Text = "COM6";
			this.radioButton6.UseVisualStyleBackColor = true;
			this.radioButton6.Click += new global::System.EventHandler(this.radioButton6_Click);
			this.radioButton6.CheckedChanged += new global::System.EventHandler(this.radioButton6_CheckedChanged);
			this.radioButton7.AutoSize = true;
			this.radioButton7.Location = new global::System.Drawing.Point(420, 106);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton7.TabIndex = 21;
			this.radioButton7.Text = "COM7";
			this.radioButton7.UseVisualStyleBackColor = true;
			this.radioButton7.Click += new global::System.EventHandler(this.radioButton7_Click);
			this.radioButton7.CheckedChanged += new global::System.EventHandler(this.radioButton7_CheckedChanged_1);
			this.radioButton8.AutoSize = true;
			this.radioButton8.Location = new global::System.Drawing.Point(420, 147);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton8.TabIndex = 20;
			this.radioButton8.Text = "COM8";
			this.radioButton8.UseVisualStyleBackColor = true;
			this.radioButton8.Click += new global::System.EventHandler(this.radioButton8_Click);
			this.radioButton8.CheckedChanged += new global::System.EventHandler(this.radioButton8_CheckedChanged);
			this.radioButton4.AutoSize = true;
			this.radioButton4.Location = new global::System.Drawing.Point(352, 147);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton4.TabIndex = 19;
			this.radioButton4.Text = "COM4";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton4.Click += new global::System.EventHandler(this.radioButton4_Click);
			this.radioButton4.CheckedChanged += new global::System.EventHandler(this.radioButton4_CheckedChanged);
			this.radioButton3.AutoSize = true;
			this.radioButton3.Location = new global::System.Drawing.Point(352, 106);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton3.TabIndex = 18;
			this.radioButton3.Text = "COM3";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton3.Click += new global::System.EventHandler(this.radioButton3_Click);
			this.radioButton3.CheckedChanged += new global::System.EventHandler(this.radioButton3_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new global::System.Drawing.Point(352, 69);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton2.TabIndex = 17;
			this.radioButton2.Text = "COM2";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.Click += new global::System.EventHandler(this.radioButton2_Click);
			this.radioButton2.CheckedChanged += new global::System.EventHandler(this.radioButton2_CheckedChanged);
			this.radioButton1.AutoSize = true;
			this.radioButton1.Location = new global::System.Drawing.Point(352, 32);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(47, 16);
			this.radioButton1.TabIndex = 16;
			this.radioButton1.Text = "COM1";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.Click += new global::System.EventHandler(this.radioButton1_Click);
			this.radioButton1.CheckedChanged += new global::System.EventHandler(this.radioButton1_CheckedChanged);
			this.comboBox2.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(37, 14);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(148, 20);
			this.comboBox2.TabIndex = 34;
			this.comboBox2.SelectedIndexChanged += new global::System.EventHandler(this.comboBox2_SelectedIndexChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(243, 89);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.radioButton12);
			base.Controls.Add(this.radioButton1);
			base.Controls.Add(this.radioButton13);
			base.Controls.Add(this.radioButton2);
			base.Controls.Add(this.radioButton14);
			base.Controls.Add(this.radioButton3);
			base.Controls.Add(this.radioButton15);
			base.Controls.Add(this.radioButton4);
			base.Controls.Add(this.radioButton16);
			base.Controls.Add(this.radioButton8);
			base.Controls.Add(this.radioButton9);
			base.Controls.Add(this.radioButton7);
			base.Controls.Add(this.radioButton10);
			base.Controls.Add(this.radioButton6);
			base.Controls.Add(this.radioButton11);
			base.Controls.Add(this.radioButton5);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "ComSet";
			this.Text = "端口选择";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.groupBox1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400009A RID: 154
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400009B RID: 155
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x0400009C RID: 156
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400009D RID: 157
		private global::System.Windows.Forms.Button button2;

		// Token: 0x0400009E RID: 158
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400009F RID: 159
		private global::System.Windows.Forms.RadioButton radioButton13;

		// Token: 0x040000A0 RID: 160
		private global::System.Windows.Forms.RadioButton radioButton14;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.RadioButton radioButton15;

		// Token: 0x040000A2 RID: 162
		private global::System.Windows.Forms.RadioButton radioButton16;

		// Token: 0x040000A3 RID: 163
		private global::System.Windows.Forms.RadioButton radioButton9;

		// Token: 0x040000A4 RID: 164
		private global::System.Windows.Forms.RadioButton radioButton10;

		// Token: 0x040000A5 RID: 165
		private global::System.Windows.Forms.RadioButton radioButton11;

		// Token: 0x040000A6 RID: 166
		private global::System.Windows.Forms.RadioButton radioButton12;

		// Token: 0x040000A7 RID: 167
		private global::System.Windows.Forms.RadioButton radioButton5;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.RadioButton radioButton6;

		// Token: 0x040000A9 RID: 169
		private global::System.Windows.Forms.RadioButton radioButton7;

		// Token: 0x040000AA RID: 170
		private global::System.Windows.Forms.RadioButton radioButton8;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.RadioButton radioButton4;

		// Token: 0x040000AC RID: 172
		private global::System.Windows.Forms.RadioButton radioButton3;

		// Token: 0x040000AD RID: 173
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x040000AE RID: 174
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x040000AF RID: 175
		private global::System.Windows.Forms.ComboBox comboBox2;
	}
}
