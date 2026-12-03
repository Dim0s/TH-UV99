namespace FlaUPDataProject
{
	// Token: 0x02000005 RID: 5
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00004CF8 File Offset: 0x00002EF8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00004D30 File Offset: 0x00002F30
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::FlaUPDataProject.Form1));
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.button8 = new global::System.Windows.Forms.Button();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.radioButton4 = new global::System.Windows.Forms.RadioButton();
			this.radioButton3 = new global::System.Windows.Forms.RadioButton();
			this.button6 = new global::System.Windows.Forms.Button();
			this.button5 = new global::System.Windows.Forms.Button();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.button4 = new global::System.Windows.Forms.Button();
			this.button3 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.button7 = new global::System.Windows.Forms.Button();
			this.comboBox3 = new global::System.Windows.Forms.ComboBox();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.label6 = new global::System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.serialPort1.DataReceived += new global::System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.textBox2);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.button8);
			this.groupBox1.Controls.Add(this.checkBox1);
			this.groupBox1.Controls.Add(this.radioButton4);
			this.groupBox1.Controls.Add(this.radioButton3);
			this.groupBox1.Controls.Add(this.button6);
			this.groupBox1.Controls.Add(this.button5);
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.button4);
			this.groupBox1.Controls.Add(this.button3);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.progressBar1);
			this.groupBox1.Location = new global::System.Drawing.Point(7, 103);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(598, 234);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(259, 95);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(0, 12);
			this.label5.TabIndex = 13;
			this.textBox2.Enabled = false;
			this.textBox2.Location = new global::System.Drawing.Point(540, 95);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(36, 21);
			this.textBox2.TabIndex = 12;
			this.textBox2.Text = "20";
			this.textBox2.Visible = false;
			this.textBox2.TextChanged += new global::System.EventHandler(this.textBox2_TextChanged);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(463, 98);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 12);
			this.label4.TabIndex = 11;
			this.label4.Text = "Delay Time";
			this.label4.Visible = false;
			this.label4.DoubleClick += new global::System.EventHandler(this.label4_DoubleClick);
			this.label4.Click += new global::System.EventHandler(this.label4_Click);
			this.button8.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button8.Location = new global::System.Drawing.Point(363, 158);
			this.button8.Name = "button8";
			this.button8.Size = new global::System.Drawing.Size(98, 27);
			this.button8.TabIndex = 10;
			this.button8.Text = "复 位";
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new global::System.EventHandler(this.button8_Click);
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(101, 158);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(96, 16);
			this.checkBox1.TabIndex = 9;
			this.checkBox1.Text = "保留数据地址";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.checkBox1.Visible = false;
			this.radioButton4.AutoSize = true;
			this.radioButton4.Checked = true;
			this.radioButton4.Enabled = false;
			this.radioButton4.Location = new global::System.Drawing.Point(505, 202);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton4.TabIndex = 8;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "双线写频";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton3.AutoSize = true;
			this.radioButton3.Enabled = false;
			this.radioButton3.Location = new global::System.Drawing.Point(505, 180);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton3.TabIndex = 2;
			this.radioButton3.Text = "单线写频";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton3.CheckedChanged += new global::System.EventHandler(this.radioButton3_CheckedChanged);
			this.button6.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button6.Location = new global::System.Drawing.Point(20, 141);
			this.button6.Name = "button6";
			this.button6.Size = new global::System.Drawing.Size(75, 27);
			this.button6.TabIndex = 7;
			this.button6.Text = "保存";
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new global::System.EventHandler(this.button6_Click);
			this.button5.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button5.Location = new global::System.Drawing.Point(363, 191);
			this.button5.Name = "button5";
			this.button5.Size = new global::System.Drawing.Size(98, 27);
			this.button5.TabIndex = 6;
			this.button5.Text = "退出";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new global::System.EventHandler(this.button5_Click);
			this.textBox1.Location = new global::System.Drawing.Point(101, 122);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(475, 21);
			this.textBox1.TabIndex = 5;
			this.button4.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button4.Location = new global::System.Drawing.Point(8, 191);
			this.button4.Name = "button4";
			this.button4.Size = new global::System.Drawing.Size(164, 27);
			this.button4.TabIndex = 4;
			this.button4.Text = "Chinese(中文)";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new global::System.EventHandler(this.button4_Click);
			this.button3.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button3.Location = new global::System.Drawing.Point(363, 158);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(98, 27);
			this.button3.TabIndex = 3;
			this.button3.Text = "读数";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Visible = false;
			this.button3.Click += new global::System.EventHandler(this.button3_Click);
			this.button2.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button2.Location = new global::System.Drawing.Point(178, 191);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(98, 27);
			this.button2.TabIndex = 2;
			this.button2.Text = "写数";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.EnterWriteModPro);
			this.button1.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button1.Location = new global::System.Drawing.Point(20, 99);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 27);
			this.button1.TabIndex = 1;
			this.button1.Text = "打开(&O)...";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.OpenFile);
			this.progressBar1.Location = new global::System.Drawing.Point(6, 20);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(592, 62);
			this.progressBar1.TabIndex = 0;
			this.groupBox2.Controls.Add(this.radioButton2);
			this.groupBox2.Controls.Add(this.radioButton1);
			this.groupBox2.Controls.Add(this.button7);
			this.groupBox2.Controls.Add(this.comboBox3);
			this.groupBox2.Controls.Add(this.comboBox2);
			this.groupBox2.Controls.Add(this.comboBox1);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Location = new global::System.Drawing.Point(8, 12);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(597, 85);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "参数设置";
			this.groupBox2.Enter += new global::System.EventHandler(this.groupBox2_Enter);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Enabled = false;
			this.radioButton2.Location = new global::System.Drawing.Point(403, 63);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(119, 16);
			this.radioButton2.TabIndex = 8;
			this.radioButton2.Text = "允许相同版本升级";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.Visible = false;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new global::System.Drawing.Point(253, 63);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(119, 16);
			this.radioButton1.TabIndex = 7;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "禁止相同版本升级";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.Visible = false;
			this.button7.Location = new global::System.Drawing.Point(481, 20);
			this.button7.Name = "button7";
			this.button7.Size = new global::System.Drawing.Size(75, 23);
			this.button7.TabIndex = 6;
			this.button7.Text = "重新搜索串口";
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new global::System.EventHandler(this.button7_Click);
			this.comboBox3.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Location = new global::System.Drawing.Point(151, 59);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new global::System.Drawing.Size(96, 20);
			this.comboBox3.TabIndex = 5;
			this.comboBox3.SelectedIndexChanged += new global::System.EventHandler(this.comboBox3_SelectedIndexChanged);
			this.comboBox2.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(349, 28);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(73, 20);
			this.comboBox2.TabIndex = 4;
			this.comboBox1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(151, 27);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(93, 20);
			this.comboBox1.TabIndex = 3;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label3.Location = new global::System.Drawing.Point(15, 59);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(80, 19);
			this.label3.TabIndex = 2;
			this.label3.Text = "波特率:";
			this.label3.DoubleClick += new global::System.EventHandler(this.label3_DoubleClick);
			this.label3.Click += new global::System.EventHandler(this.label3_Click);
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label2.Location = new global::System.Drawing.Point(263, 28);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(60, 19);
			this.label2.TabIndex = 1;
			this.label2.Text = "串口:";
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("宋体", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label1.Location = new global::System.Drawing.Point(15, 28);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(100, 19);
			this.label1.TabIndex = 0;
			this.label1.Text = "芯片型号:";
			this.openFileDialog1.FileName = "openFileDialog1";
			this.openFileDialog1.FileOk += new global::System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
			this.label6.AutoSize = true;
			this.label6.Enabled = false;
			this.label6.Location = new global::System.Drawing.Point(235, 159);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(95, 12);
			this.label6.TabIndex = 14;
			this.label6.Text = "每串长度128Byte";
			this.label6.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(615, 347);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "Form1";
			this.Text = "串口升级";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000035 RID: 53
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000036 RID: 54
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.Button button4;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.Button button3;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.Button button2;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.ProgressBar progressBar1;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.ComboBox comboBox3;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.ComboBox comboBox2;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.Button button5;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.Button button6;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.Button button7;

		// Token: 0x04000048 RID: 72
		public global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.RadioButton radioButton4;

		// Token: 0x0400004C RID: 76
		private global::System.Windows.Forms.RadioButton radioButton3;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.Button button8;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000051 RID: 81
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000052 RID: 82
		private global::System.Windows.Forms.Label label6;
	}
}
