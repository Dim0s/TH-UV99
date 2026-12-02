namespace _8890DTest
{
	// Token: 0x02000012 RID: 18
	public partial class TestModWin : global::System.Windows.Forms.Form
	{
		// Token: 0x0600022E RID: 558 RVA: 0x0003D74C File Offset: 0x0003B94C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0003D784 File Offset: 0x0003B984
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.groupBox6 = new global::System.Windows.Forms.GroupBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label32 = new global::System.Windows.Forms.Label();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.button11 = new global::System.Windows.Forms.Button();
			this.button10 = new global::System.Windows.Forms.Button();
			this.comboBox4 = new global::System.Windows.Forms.ComboBox();
			this.button9 = new global::System.Windows.Forms.Button();
			this.button8 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.groupBox5 = new global::System.Windows.Forms.GroupBox();
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.groupBox4 = new global::System.Windows.Forms.GroupBox();
			this.button3 = new global::System.Windows.Forms.Button();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.button5 = new global::System.Windows.Forms.Button();
			this.button7 = new global::System.Windows.Forms.Button();
			this.button4 = new global::System.Windows.Forms.Button();
			this.trackBar1 = new global::System.Windows.Forms.TrackBar();
			this.button6 = new global::System.Windows.Forms.Button();
			this.numericUpDown1 = new global::System.Windows.Forms.NumericUpDown();
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.numericUpDown2 = new global::System.Windows.Forms.NumericUpDown();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.numericUpDown4 = new global::System.Windows.Forms.NumericUpDown();
			this.dataGridView2 = new global::System.Windows.Forms.DataGridView();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.numericUpDown3 = new global::System.Windows.Forms.NumericUpDown();
			this.dataGridView3 = new global::System.Windows.Forms.DataGridView();
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.groupBox2.SuspendLayout();
			this.groupBox6.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.trackBar1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
			this.tabPage2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown4).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView2).BeginInit();
			this.tabPage3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView3).BeginInit();
			base.SuspendLayout();
			this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new global::System.Drawing.Point(116, 142);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new global::System.Drawing.Size(62, 31);
			this.dataGridView1.TabIndex = 2;
			this.dataGridView1.CellDoubleClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
			this.dataGridView1.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			this.dataGridView1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.dataGridView1_KeyPress);
			this.groupBox2.Controls.Add(this.groupBox6);
			this.groupBox2.Controls.Add(this.groupBox5);
			this.groupBox2.Controls.Add(this.groupBox4);
			this.groupBox2.Controls.Add(this.groupBox3);
			this.groupBox2.Location = new global::System.Drawing.Point(404, 0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(335, 523);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "groupBox2";
			this.groupBox6.Controls.Add(this.textBox1);
			this.groupBox6.Controls.Add(this.label32);
			this.groupBox6.Controls.Add(this.radioButton2);
			this.groupBox6.Controls.Add(this.radioButton1);
			this.groupBox6.Controls.Add(this.button11);
			this.groupBox6.Controls.Add(this.button10);
			this.groupBox6.Controls.Add(this.comboBox4);
			this.groupBox6.Controls.Add(this.button9);
			this.groupBox6.Controls.Add(this.button8);
			this.groupBox6.Controls.Add(this.button1);
			this.groupBox6.Controls.Add(this.button2);
			this.groupBox6.Location = new global::System.Drawing.Point(3, 367);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.Size = new global::System.Drawing.Size(318, 149);
			this.groupBox6.TabIndex = 3;
			this.groupBox6.TabStop = false;
			this.groupBox6.Text = "groupBox6";
			this.textBox1.Location = new global::System.Drawing.Point(262, 106);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(48, 21);
			this.textBox1.TabIndex = 61;
			this.textBox1.Text = "15";
			this.textBox1.Visible = false;
			this.label32.AutoSize = true;
			this.label32.Location = new global::System.Drawing.Point(211, 87);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(65, 12);
			this.label32.TabIndex = 60;
			this.label32.Text = "Delay Time";
			this.label32.Visible = false;
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new global::System.Drawing.Point(124, 123);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton2.TabIndex = 23;
			this.radioButton2.Text = "自动赋值";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.CheckedChanged += new global::System.EventHandler(this.radioButton2_CheckedChanged);
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new global::System.Drawing.Point(12, 123);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(95, 16);
			this.radioButton1.TabIndex = 6;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "取消自动赋值";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new global::System.EventHandler(this.radioButton1_CheckedChanged);
			this.button11.Location = new global::System.Drawing.Point(226, 20);
			this.button11.Name = "button11";
			this.button11.Size = new global::System.Drawing.Size(75, 23);
			this.button11.TabIndex = 3;
			this.button11.Text = "打开测试文件";
			this.button11.UseVisualStyleBackColor = true;
			this.button11.Click += new global::System.EventHandler(this.button11_Click);
			this.button10.Location = new global::System.Drawing.Point(134, 75);
			this.button10.Name = "button10";
			this.button10.Size = new global::System.Drawing.Size(75, 36);
			this.button10.TabIndex = 22;
			this.button10.Text = "写入当前值";
			this.button10.UseVisualStyleBackColor = true;
			this.button10.Click += new global::System.EventHandler(this.button10_Click);
			this.comboBox4.Enabled = false;
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Items.AddRange(new object[]
			{
				"收发同线",
				"收发异线"
			});
			this.comboBox4.Location = new global::System.Drawing.Point(201, 122);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new global::System.Drawing.Size(76, 20);
			this.comboBox4.TabIndex = 21;
			this.comboBox4.Text = "收发同线";
			this.comboBox4.SelectedIndexChanged += new global::System.EventHandler(this.comboBox4_SelectedIndexChanged);
			this.button9.Location = new global::System.Drawing.Point(134, 20);
			this.button9.Name = "button9";
			this.button9.Size = new global::System.Drawing.Size(75, 36);
			this.button9.TabIndex = 21;
			this.button9.Text = "button9";
			this.button9.UseVisualStyleBackColor = true;
			this.button9.Click += new global::System.EventHandler(this.button9_Click);
			this.button8.Location = new global::System.Drawing.Point(226, 49);
			this.button8.Name = "button8";
			this.button8.Size = new global::System.Drawing.Size(75, 36);
			this.button8.TabIndex = 20;
			this.button8.Text = "button8";
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new global::System.EventHandler(this.button8_Click);
			this.button1.Location = new global::System.Drawing.Point(32, 22);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 36);
			this.button1.TabIndex = 0;
			this.button1.Text = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(32, 75);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 36);
			this.button2.TabIndex = 1;
			this.button2.Text = "button2";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.groupBox5.Controls.Add(this.listBox1);
			this.groupBox5.Location = new global::System.Drawing.Point(3, 84);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new global::System.Drawing.Size(325, 123);
			this.groupBox5.TabIndex = 2;
			this.groupBox5.TabStop = false;
			this.groupBox5.Text = "groupBox5";
			this.listBox1.Font = new global::System.Drawing.Font("宋体", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.listBox1.FormattingEnabled = true;
			this.listBox1.HorizontalScrollbar = true;
			this.listBox1.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.listBox1.ItemHeight = 12;
			this.listBox1.Location = new global::System.Drawing.Point(3, 17);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(316, 100);
			this.listBox1.TabIndex = 0;
			this.groupBox4.Controls.Add(this.button3);
			this.groupBox4.Controls.Add(this.comboBox1);
			this.groupBox4.Controls.Add(this.label1);
			this.groupBox4.Location = new global::System.Drawing.Point(3, 17);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new global::System.Drawing.Size(325, 61);
			this.groupBox4.TabIndex = 1;
			this.groupBox4.TabStop = false;
			this.groupBox4.Text = "groupBox4";
			this.button3.Location = new global::System.Drawing.Point(213, 17);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(83, 38);
			this.button3.TabIndex = 2;
			this.button3.Text = "button3";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new global::System.EventHandler(this.button3_Click);
			this.comboBox1.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(92, 26);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(99, 29);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(26, 37);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "串口选择:";
			this.label1.DoubleClick += new global::System.EventHandler(this.label1_DoubleClick);
			this.groupBox3.Controls.Add(this.button5);
			this.groupBox3.Controls.Add(this.button7);
			this.groupBox3.Controls.Add(this.button4);
			this.groupBox3.Controls.Add(this.trackBar1);
			this.groupBox3.Controls.Add(this.button6);
			this.groupBox3.Controls.Add(this.numericUpDown1);
			this.groupBox3.Location = new global::System.Drawing.Point(3, 213);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(318, 148);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "groupBox3";
			this.button5.Location = new global::System.Drawing.Point(235, 58);
			this.button5.Name = "button5";
			this.button5.Size = new global::System.Drawing.Size(59, 38);
			this.button5.TabIndex = 1;
			this.button5.Text = "button5";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new global::System.EventHandler(this.button5_Click);
			this.button7.Location = new global::System.Drawing.Point(172, 99);
			this.button7.Name = "button7";
			this.button7.Size = new global::System.Drawing.Size(124, 38);
			this.button7.TabIndex = 3;
			this.button7.Text = "button7";
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new global::System.EventHandler(this.button7_Click);
			this.button4.Location = new global::System.Drawing.Point(170, 58);
			this.button4.Name = "button4";
			this.button4.Size = new global::System.Drawing.Size(59, 38);
			this.button4.TabIndex = 0;
			this.button4.Text = "button4";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new global::System.EventHandler(this.button4_Click);
			this.trackBar1.Location = new global::System.Drawing.Point(6, 14);
			this.trackBar1.Name = "trackBar1";
			this.trackBar1.Size = new global::System.Drawing.Size(308, 45);
			this.trackBar1.TabIndex = 3;
			this.trackBar1.ValueChanged += new global::System.EventHandler(this.trackBar1_ValueChanged);
			this.trackBar1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.trackBar1_KeyPress);
			this.button6.Location = new global::System.Drawing.Point(42, 99);
			this.button6.Name = "button6";
			this.button6.Size = new global::System.Drawing.Size(124, 38);
			this.button6.TabIndex = 2;
			this.button6.Text = "button6";
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new global::System.EventHandler(this.button6_Click);
			this.numericUpDown1.Font = new global::System.Drawing.Font("宋体", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.numericUpDown1.Location = new global::System.Drawing.Point(42, 65);
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new global::System.Drawing.Size(102, 31);
			this.numericUpDown1.TabIndex = 2;
			this.numericUpDown1.ValueChanged += new global::System.EventHandler(this.numericUpDown1_ValueChanged);
			this.serialPort1.DataReceived += new global::System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Location = new global::System.Drawing.Point(1, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(397, 523);
			this.tabControl1.TabIndex = 3;
			this.tabControl1.SelectedIndexChanged += new global::System.EventHandler(this.tabControl1_SelectedIndexChanged);
			this.tabPage1.Controls.Add(this.numericUpDown2);
			this.tabPage1.Controls.Add(this.dataGridView1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(389, 497);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "tabPage1";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.numericUpDown2.Location = new global::System.Drawing.Point(134, 266);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.numericUpDown2;
			int[] array = new int[4];
			array[0] = 255;
			numericUpDown.Maximum = new decimal(array);
			this.numericUpDown2.Name = "numericUpDown2";
			this.numericUpDown2.Size = new global::System.Drawing.Size(50, 21);
			this.numericUpDown2.TabIndex = 4;
			this.numericUpDown2.Visible = false;
			this.numericUpDown2.Leave += new global::System.EventHandler(this.numericUpDown2_Leave);
			this.tabPage2.Controls.Add(this.numericUpDown4);
			this.tabPage2.Controls.Add(this.dataGridView2);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(389, 497);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "tabPage2";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.numericUpDown4.Location = new global::System.Drawing.Point(169, 238);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numericUpDown4;
			array = new int[4];
			array[0] = 255;
			numericUpDown2.Maximum = new decimal(array);
			this.numericUpDown4.Name = "numericUpDown4";
			this.numericUpDown4.Size = new global::System.Drawing.Size(50, 21);
			this.numericUpDown4.TabIndex = 5;
			this.numericUpDown4.Visible = false;
			this.numericUpDown4.Leave += new global::System.EventHandler(this.numericUpDown4_Leave);
			this.dataGridView2.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Location = new global::System.Drawing.Point(163, 301);
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.RowTemplate.Height = 23;
			this.dataGridView2.Size = new global::System.Drawing.Size(62, 31);
			this.dataGridView2.TabIndex = 3;
			this.dataGridView2.CellDoubleClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellDoubleClick);
			this.dataGridView2.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
			this.dataGridView2.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.dataGridView2_KeyPress);
			this.tabPage3.Controls.Add(this.numericUpDown3);
			this.tabPage3.Controls.Add(this.dataGridView3);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(389, 497);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "tabPage3";
			this.tabPage3.UseVisualStyleBackColor = true;
			this.numericUpDown3.Location = new global::System.Drawing.Point(169, 238);
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numericUpDown3;
			array = new int[4];
			array[0] = 255;
			numericUpDown3.Maximum = new decimal(array);
			this.numericUpDown3.Name = "numericUpDown3";
			this.numericUpDown3.Size = new global::System.Drawing.Size(50, 21);
			this.numericUpDown3.TabIndex = 5;
			this.numericUpDown3.Visible = false;
			this.numericUpDown3.Leave += new global::System.EventHandler(this.numericUpDown3_Leave);
			this.dataGridView3.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView3.Location = new global::System.Drawing.Point(163, 301);
			this.dataGridView3.Name = "dataGridView3";
			this.dataGridView3.RowTemplate.Height = 23;
			this.dataGridView3.Size = new global::System.Drawing.Size(62, 31);
			this.dataGridView3.TabIndex = 3;
			this.dataGridView3.CellDoubleClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView3_CellDoubleClick);
			this.dataGridView3.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView3_CellClick);
			this.dataGridView3.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.dataGridView3_KeyPress);
			this.openFileDialog1.FileName = "openFileDialog1";
			this.openFileDialog1.FileOk += new global::System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(745, 531);
			base.Controls.Add(this.tabControl1);
			base.Controls.Add(this.groupBox2);
			base.Name = "TestModWin";
			this.Text = "TestModWin";
			base.Load += new global::System.EventHandler(this.TestModWin_Load);
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.TestModWin_FormClosed);
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox6.ResumeLayout(false);
			this.groupBox6.PerformLayout();
			this.groupBox5.ResumeLayout(false);
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.trackBar1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
			this.tabPage2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown4).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView2).EndInit();
			this.tabPage3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numericUpDown3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView3).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000207 RID: 519
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000208 RID: 520
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000209 RID: 521
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x0400020A RID: 522
		private global::System.Windows.Forms.NumericUpDown numericUpDown1;

		// Token: 0x0400020B RID: 523
		private global::System.Windows.Forms.Button button2;

		// Token: 0x0400020C RID: 524
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400020D RID: 525
		private global::System.Windows.Forms.GroupBox groupBox6;

		// Token: 0x0400020E RID: 526
		private global::System.Windows.Forms.Button button7;

		// Token: 0x0400020F RID: 527
		private global::System.Windows.Forms.Button button5;

		// Token: 0x04000210 RID: 528
		private global::System.Windows.Forms.Button button4;

		// Token: 0x04000211 RID: 529
		private global::System.Windows.Forms.GroupBox groupBox5;

		// Token: 0x04000212 RID: 530
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x04000213 RID: 531
		private global::System.Windows.Forms.GroupBox groupBox4;

		// Token: 0x04000214 RID: 532
		private global::System.Windows.Forms.Button button3;

		// Token: 0x04000215 RID: 533
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000216 RID: 534
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000217 RID: 535
		private global::System.Windows.Forms.TrackBar trackBar1;

		// Token: 0x04000218 RID: 536
		private global::System.Windows.Forms.Button button6;

		// Token: 0x04000219 RID: 537
		private global::System.Windows.Forms.DataGridView dataGridView1;

		// Token: 0x0400021A RID: 538
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x0400021B RID: 539
		private global::System.Windows.Forms.Button button8;

		// Token: 0x0400021C RID: 540
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x0400021D RID: 541
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x0400021E RID: 542
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x0400021F RID: 543
		private global::System.Windows.Forms.DataGridView dataGridView2;

		// Token: 0x04000220 RID: 544
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x04000221 RID: 545
		private global::System.Windows.Forms.DataGridView dataGridView3;

		// Token: 0x04000222 RID: 546
		private global::System.Windows.Forms.ComboBox comboBox4;

		// Token: 0x04000223 RID: 547
		private global::System.Windows.Forms.Button button9;

		// Token: 0x04000224 RID: 548
		private global::System.Windows.Forms.NumericUpDown numericUpDown2;

		// Token: 0x04000225 RID: 549
		private global::System.Windows.Forms.NumericUpDown numericUpDown3;

		// Token: 0x04000226 RID: 550
		private global::System.Windows.Forms.Button button10;

		// Token: 0x04000227 RID: 551
		private global::System.Windows.Forms.Button button11;

		// Token: 0x04000228 RID: 552
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x04000229 RID: 553
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x0400022A RID: 554
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x0400022B RID: 555
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400022C RID: 556
		private global::System.Windows.Forms.Label label32;

		// Token: 0x0400022D RID: 557
		private global::System.Windows.Forms.NumericUpDown numericUpDown4;
	}
}
