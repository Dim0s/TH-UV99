namespace _8890DTest
{
	// Token: 0x02000004 RID: 4
	public partial class DtmfMenu : global::System.Windows.Forms.Form
	{
		// Token: 0x0600005B RID: 91 RVA: 0x000072FC File Offset: 0x000054FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00007334 File Offset: 0x00005534
		private void InitializeComponent()
		{
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.groupBox4 = new global::System.Windows.Forms.GroupBox();
			this.checkBox2 = new global::System.Windows.Forms.CheckBox();
			this.numericUpDown1 = new global::System.Windows.Forms.NumericUpDown();
			this.label7 = new global::System.Windows.Forms.Label();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.CmbFirTm = new global::System.Windows.Forms.ComboBox();
			this.CmbSendTm = new global::System.Windows.Forms.ComboBox();
			this.CmbGroupCode = new global::System.Windows.Forms.ComboBox();
			this.CmbSepa = new global::System.Windows.Forms.ComboBox();
			this.CmbAckK = new global::System.Windows.Forms.ComboBox();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.CmbResTm = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.CmbPttK = new global::System.Windows.Forms.ComboBox();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.groupBox2.SuspendLayout();
			this.groupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			this.groupBox3.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.comboBox1);
			this.groupBox1.Controls.Add(this.dataGridView1);
			this.groupBox1.Location = new global::System.Drawing.Point(-1, 1);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(382, 436);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "DTMF 编码";
			this.textBox1.Location = new global::System.Drawing.Point(224, 276);
			this.textBox1.MaxLength = 24;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(100, 21);
			this.textBox1.TabIndex = 2;
			this.textBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox1.Leave += new global::System.EventHandler(this.textBox1_Leave);
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.comboBox1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(224, 229);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(121, 20);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.Leave += new global::System.EventHandler(this.comboBox1_Leave);
			this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new global::System.Drawing.Point(3, 17);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new global::System.Drawing.Size(136, 263);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			this.groupBox2.Controls.Add(this.groupBox4);
			this.groupBox2.Controls.Add(this.groupBox3);
			this.groupBox2.Location = new global::System.Drawing.Point(387, 1);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(490, 436);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Dtmf 设置";
			this.groupBox2.Enter += new global::System.EventHandler(this.groupBox2_Enter);
			this.groupBox4.Controls.Add(this.checkBox2);
			this.groupBox4.Controls.Add(this.numericUpDown1);
			this.groupBox4.Controls.Add(this.label7);
			this.groupBox4.Controls.Add(this.checkBox1);
			this.groupBox4.Controls.Add(this.CmbFirTm);
			this.groupBox4.Controls.Add(this.CmbSendTm);
			this.groupBox4.Controls.Add(this.CmbGroupCode);
			this.groupBox4.Controls.Add(this.CmbSepa);
			this.groupBox4.Controls.Add(this.CmbAckK);
			this.groupBox4.Controls.Add(this.textBox4);
			this.groupBox4.Controls.Add(this.label13);
			this.groupBox4.Controls.Add(this.label11);
			this.groupBox4.Controls.Add(this.label8);
			this.groupBox4.Controls.Add(this.label4);
			this.groupBox4.Controls.Add(this.label3);
			this.groupBox4.Controls.Add(this.CmbResTm);
			this.groupBox4.Controls.Add(this.label2);
			this.groupBox4.Controls.Add(this.label1);
			this.groupBox4.Location = new global::System.Drawing.Point(17, 20);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new global::System.Drawing.Size(462, 214);
			this.groupBox4.TabIndex = 28;
			this.groupBox4.TabStop = false;
			this.checkBox2.AutoSize = true;
			this.checkBox2.Location = new global::System.Drawing.Point(253, 164);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new global::System.Drawing.Size(72, 16);
			this.checkBox2.TabIndex = 4;
			this.checkBox2.Text = "DTMF ANI";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.numericUpDown1.Location = new global::System.Drawing.Point(408, 179);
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
			this.numericUpDown1.TabIndex = 45;
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numericUpDown1;
			array = new int[4];
			array[0] = 1;
			numericUpDown3.Value = new decimal(array);
			this.numericUpDown1.ValueChanged += new global::System.EventHandler(this.numericUpDown1_ValueChanged);
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(343, 188);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(59, 12);
			this.label7.TabIndex = 44;
			this.label7.Text = " 选定信道";
			this.label7.Click += new global::System.EventHandler(this.label7_Click);
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(253, 186);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(78, 16);
			this.checkBox1.TabIndex = 43;
			this.checkBox1.Text = "侧音     ";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.CmbFirTm.FormattingEnabled = true;
			this.CmbFirTm.Location = new global::System.Drawing.Point(348, 87);
			this.CmbFirTm.Name = "CmbFirTm";
			this.CmbFirTm.Size = new global::System.Drawing.Size(100, 20);
			this.CmbFirTm.TabIndex = 42;
			this.CmbSendTm.FormattingEnabled = true;
			this.CmbSendTm.Location = new global::System.Drawing.Point(348, 49);
			this.CmbSendTm.Name = "CmbSendTm";
			this.CmbSendTm.Size = new global::System.Drawing.Size(100, 20);
			this.CmbSendTm.TabIndex = 41;
			this.CmbGroupCode.FormattingEnabled = true;
			this.CmbGroupCode.Location = new global::System.Drawing.Point(103, 116);
			this.CmbGroupCode.Name = "CmbGroupCode";
			this.CmbGroupCode.Size = new global::System.Drawing.Size(100, 20);
			this.CmbGroupCode.TabIndex = 40;
			this.CmbGroupCode.SelectedIndexChanged += new global::System.EventHandler(this.CmbGroupCode_SelectedIndexChanged);
			this.CmbSepa.FormattingEnabled = true;
			this.CmbSepa.Location = new global::System.Drawing.Point(103, 83);
			this.CmbSepa.Name = "CmbSepa";
			this.CmbSepa.Size = new global::System.Drawing.Size(100, 20);
			this.CmbSepa.TabIndex = 39;
			this.CmbSepa.SelectedIndexChanged += new global::System.EventHandler(this.CmbSepa_SelectedIndexChanged);
			this.CmbAckK.FormattingEnabled = true;
			this.CmbAckK.Location = new global::System.Drawing.Point(103, 151);
			this.CmbAckK.Name = "CmbAckK";
			this.CmbAckK.Size = new global::System.Drawing.Size(100, 20);
			this.CmbAckK.TabIndex = 38;
			this.textBox4.Location = new global::System.Drawing.Point(103, 51);
			this.textBox4.MaxLength = 5;
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(100, 21);
			this.textBox4.TabIndex = 37;
			this.textBox4.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox4_KeyPress);
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(231, 133);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(113, 12);
			this.label13.TabIndex = 36;
			this.label13.Text = "   自动复位时间(S)";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(243, 90);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(101, 12);
			this.label11.TabIndex = 35;
			this.label11.Text = "首位数码时间(MS)";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(38, 124);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(59, 12);
			this.label8.TabIndex = 34;
			this.label8.Text = "   组呼码";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(38, 88);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(59, 12);
			this.label4.TabIndex = 32;
			this.label4.Text = "   分隔符";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(241, 57);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(101, 12);
			this.label3.TabIndex = 31;
			this.label3.Text = "DTMF发送时间(MS)";
			this.CmbResTm.FormattingEnabled = true;
			this.CmbResTm.Location = new global::System.Drawing.Point(348, 125);
			this.CmbResTm.Name = "CmbResTm";
			this.CmbResTm.Size = new global::System.Drawing.Size(100, 20);
			this.CmbResTm.TabIndex = 30;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(8, 159);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(89, 12);
			this.label2.TabIndex = 29;
			this.label2.Text = "      解码响应";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(44, 60);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(53, 12);
			this.label1.TabIndex = 28;
			this.label1.Text = "本机ID码";
			this.label1.Click += new global::System.EventHandler(this.label1_Click);
			this.groupBox3.Controls.Add(this.CmbPttK);
			this.groupBox3.Controls.Add(this.textBox6);
			this.groupBox3.Controls.Add(this.textBox5);
			this.groupBox3.Controls.Add(this.label9);
			this.groupBox3.Controls.Add(this.label16);
			this.groupBox3.Controls.Add(this.label15);
			this.groupBox3.Controls.Add(this.label14);
			this.groupBox3.Controls.Add(this.label6);
			this.groupBox3.Controls.Add(this.textBox2);
			this.groupBox3.Controls.Add(this.textBox3);
			this.groupBox3.Location = new global::System.Drawing.Point(17, 256);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(462, 174);
			this.groupBox3.TabIndex = 20;
			this.groupBox3.TabStop = false;
			this.CmbPttK.FormattingEnabled = true;
			this.CmbPttK.Location = new global::System.Drawing.Point(159, 21);
			this.CmbPttK.Name = "CmbPttK";
			this.CmbPttK.Size = new global::System.Drawing.Size(100, 20);
			this.CmbPttK.TabIndex = 27;
			this.CmbPttK.SelectedIndexChanged += new global::System.EventHandler(this.CmbPttK_SelectedIndexChanged);
			this.textBox6.Location = new global::System.Drawing.Point(159, 137);
			this.textBox6.MaxLength = 15;
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(211, 21);
			this.textBox6.TabIndex = 26;
			this.textBox6.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox6_KeyPress);
			this.textBox5.Location = new global::System.Drawing.Point(159, 107);
			this.textBox5.MaxLength = 15;
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(211, 21);
			this.textBox5.TabIndex = 25;
			this.textBox5.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox5_KeyPress);
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(82, 28);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(71, 12);
			this.label9.TabIndex = 24;
			this.label9.Text = "PTT ID 类型";
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(94, 140);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(59, 12);
			this.label16.TabIndex = 23;
			this.label16.Text = "   遥毙码";
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(82, 83);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(71, 12);
			this.label15.TabIndex = 22;
			this.label15.Text = "PTT ID 结束";
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(76, 54);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(77, 12);
			this.label14.TabIndex = 21;
			this.label14.Text = " PTT ID 开始";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(94, 110);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(59, 12);
			this.label6.TabIndex = 20;
			this.label6.Text = "   遥晕码";
			this.textBox2.Location = new global::System.Drawing.Point(159, 45);
			this.textBox2.MaxLength = 24;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(211, 21);
			this.textBox2.TabIndex = 4;
			this.textBox2.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			this.textBox3.Location = new global::System.Drawing.Point(159, 74);
			this.textBox3.MaxLength = 24;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(211, 21);
			this.textBox3.TabIndex = 5;
			this.textBox3.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox3_KeyPress);
			this.button1.Location = new global::System.Drawing.Point(291, 443);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(96, 47);
			this.button1.TabIndex = 2;
			this.button1.Text = "确 定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(430, 443);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(94, 47);
			this.button2.TabIndex = 3;
			this.button2.Text = "取 消";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(884, 538);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Name = "DtmfMenu";
			this.Text = "DTMF MENU ";
			base.Load += new global::System.EventHandler(this.DtmfMenu_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400002D RID: 45
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.DataGridView dataGridView1;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.ComboBox CmbPttK;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.Label label16;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.Label label15;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.Button button2;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.GroupBox groupBox4;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.ComboBox CmbFirTm;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.ComboBox CmbSendTm;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.ComboBox CmbGroupCode;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.ComboBox CmbSepa;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.ComboBox CmbAckK;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400004C RID: 76
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.ComboBox CmbResTm;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.NumericUpDown numericUpDown1;

		// Token: 0x04000051 RID: 81
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000052 RID: 82
		private global::System.Windows.Forms.CheckBox checkBox2;
	}
}
