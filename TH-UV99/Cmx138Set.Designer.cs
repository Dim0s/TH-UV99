namespace _8890DTest
{
	// Token: 0x02000009 RID: 9
	public partial class Cmx138Set : global::System.Windows.Forms.Form
	{
		// Token: 0x0600013E RID: 318 RVA: 0x0001795C File Offset: 0x00015B5C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00017994 File Offset: 0x00015B94
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.groupBox6 = new global::System.Windows.Forms.GroupBox();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.button9 = new global::System.Windows.Forms.Button();
			this.button8 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.groupBox4 = new global::System.Windows.Forms.GroupBox();
			this.comboBox4 = new global::System.Windows.Forms.ComboBox();
			this.button3 = new global::System.Windows.Forms.Button();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.groupBox7 = new global::System.Windows.Forms.GroupBox();
			this.textBox7 = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.textBox9 = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.textBox8 = new global::System.Windows.Forms.TextBox();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.groupBox9 = new global::System.Windows.Forms.GroupBox();
			this.groupBox10 = new global::System.Windows.Forms.GroupBox();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.groupBox11 = new global::System.Windows.Forms.GroupBox();
			this.comboBox5 = new global::System.Windows.Forms.ComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.comboBox3 = new global::System.Windows.Forms.ComboBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.comboBox6 = new global::System.Windows.Forms.ComboBox();
			this.comboBox7 = new global::System.Windows.Forms.ComboBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.textBox10 = new global::System.Windows.Forms.TextBox();
			this.textBox11 = new global::System.Windows.Forms.TextBox();
			this.comboBox8 = new global::System.Windows.Forms.ComboBox();
			this.comboBox9 = new global::System.Windows.Forms.ComboBox();
			this.comboBox10 = new global::System.Windows.Forms.ComboBox();
			this.comboBox11 = new global::System.Windows.Forms.ComboBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.groupBox6.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox7.SuspendLayout();
			this.groupBox9.SuspendLayout();
			this.groupBox10.SuspendLayout();
			this.groupBox11.SuspendLayout();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox6.Controls.Add(this.groupBox3);
			this.groupBox6.Controls.Add(this.button9);
			this.groupBox6.Controls.Add(this.button8);
			this.groupBox6.Controls.Add(this.button1);
			this.groupBox6.Controls.Add(this.button2);
			this.groupBox6.Location = new global::System.Drawing.Point(12, 231);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.Size = new global::System.Drawing.Size(420, 78);
			this.groupBox6.TabIndex = 3;
			this.groupBox6.TabStop = false;
			this.groupBox6.Text = "groupBox6";
			this.groupBox3.Location = new global::System.Drawing.Point(398, 62);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(10, 10);
			this.groupBox3.TabIndex = 22;
			this.groupBox3.TabStop = false;
			this.groupBox3.MouseCaptureChanged += new global::System.EventHandler(this.groupBox3_MouseCaptureChanged);
			this.button9.Location = new global::System.Drawing.Point(212, 22);
			this.button9.Name = "button9";
			this.button9.Size = new global::System.Drawing.Size(96, 38);
			this.button9.TabIndex = 21;
			this.button9.Text = "写入当前值";
			this.button9.UseVisualStyleBackColor = true;
			this.button9.Click += new global::System.EventHandler(this.button9_Click);
			this.button8.Location = new global::System.Drawing.Point(319, 22);
			this.button8.Name = "button8";
			this.button8.Size = new global::System.Drawing.Size(96, 38);
			this.button8.TabIndex = 20;
			this.button8.Text = "button8";
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new global::System.EventHandler(this.button8_Click);
			this.button1.Location = new global::System.Drawing.Point(3, 22);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(96, 38);
			this.button1.TabIndex = 0;
			this.button1.Text = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(105, 22);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(96, 38);
			this.button2.TabIndex = 1;
			this.button2.Text = "button2";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.listBox1.Font = new global::System.Drawing.Font("宋体", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.listBox1.FormattingEnabled = true;
			this.listBox1.HorizontalScrollbar = true;
			this.listBox1.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.listBox1.ItemHeight = 12;
			this.listBox1.Location = new global::System.Drawing.Point(12, 315);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(420, 100);
			this.listBox1.TabIndex = 0;
			this.groupBox4.Controls.Add(this.comboBox4);
			this.groupBox4.Controls.Add(this.button3);
			this.groupBox4.Controls.Add(this.comboBox1);
			this.groupBox4.Controls.Add(this.label1);
			this.groupBox4.Location = new global::System.Drawing.Point(12, 12);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new global::System.Drawing.Size(420, 61);
			this.groupBox4.TabIndex = 1;
			this.groupBox4.TabStop = false;
			this.groupBox4.Text = "groupBox4";
			this.comboBox4.Enabled = false;
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Items.AddRange(new object[]
			{
				"收发同线",
				"收发异线"
			});
			this.comboBox4.Location = new global::System.Drawing.Point(324, 35);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new global::System.Drawing.Size(76, 20);
			this.comboBox4.TabIndex = 9;
			this.comboBox4.Text = "收发同线";
			this.comboBox4.SelectedIndexChanged += new global::System.EventHandler(this.comboBox4_SelectedIndexChanged);
			this.button3.Location = new global::System.Drawing.Point(213, 17);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(88, 38);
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
			this.serialPort1.DataReceived += new global::System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
			this.groupBox7.Controls.Add(this.textBox7);
			this.groupBox7.Controls.Add(this.label8);
			this.groupBox7.Controls.Add(this.label9);
			this.groupBox7.Controls.Add(this.textBox9);
			this.groupBox7.Controls.Add(this.label10);
			this.groupBox7.Controls.Add(this.label11);
			this.groupBox7.Controls.Add(this.textBox8);
			this.groupBox7.Controls.Add(this.textBox6);
			this.groupBox7.Location = new global::System.Drawing.Point(458, 12);
			this.groupBox7.Name = "groupBox7";
			this.groupBox7.Size = new global::System.Drawing.Size(420, 77);
			this.groupBox7.TabIndex = 39;
			this.groupBox7.TabStop = false;
			this.groupBox7.Text = "groupBox7";
			this.textBox7.Location = new global::System.Drawing.Point(352, 20);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new global::System.Drawing.Size(62, 21);
			this.textBox7.TabIndex = 24;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(19, 29);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(125, 12);
			this.label8.TabIndex = 19;
			this.label8.Text = "发射频偏: 0X59[15:6]";
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(227, 29);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(119, 12);
			this.label9.TabIndex = 20;
			this.label9.Text = "亚音频偏: 0X59[5:0]";
			this.textBox9.Location = new global::System.Drawing.Point(352, 47);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new global::System.Drawing.Size(62, 21);
			this.textBox9.TabIndex = 26;
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(6, 56);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(137, 12);
			this.label10.TabIndex = 21;
			this.label10.Text = "静噪开启值: 0X49[13:7]";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(217, 56);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(131, 12);
			this.label11.TabIndex = 22;
			this.label11.Text = "静噪开启值: 0X49[6:0]";
			this.textBox8.Location = new global::System.Drawing.Point(149, 47);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new global::System.Drawing.Size(62, 21);
			this.textBox8.TabIndex = 25;
			this.textBox6.Location = new global::System.Drawing.Point(152, 20);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(62, 21);
			this.textBox6.TabIndex = 23;
			this.groupBox9.Controls.Add(this.groupBox10);
			this.groupBox9.Controls.Add(this.groupBox11);
			this.groupBox9.Location = new global::System.Drawing.Point(458, 101);
			this.groupBox9.Name = "groupBox9";
			this.groupBox9.Size = new global::System.Drawing.Size(420, 146);
			this.groupBox9.TabIndex = 37;
			this.groupBox9.TabStop = false;
			this.groupBox9.Text = "声音参数";
			this.groupBox10.Controls.Add(this.textBox4);
			this.groupBox10.Controls.Add(this.textBox5);
			this.groupBox10.Controls.Add(this.label2);
			this.groupBox10.Controls.Add(this.label3);
			this.groupBox10.Controls.Add(this.textBox3);
			this.groupBox10.Controls.Add(this.label4);
			this.groupBox10.Location = new global::System.Drawing.Point(243, 20);
			this.groupBox10.Name = "groupBox10";
			this.groupBox10.Size = new global::System.Drawing.Size(157, 119);
			this.groupBox10.TabIndex = 20;
			this.groupBox10.TabStop = false;
			this.groupBox10.Text = "其它音量参数";
			this.textBox4.Location = new global::System.Drawing.Point(81, 46);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(62, 21);
			this.textBox4.TabIndex = 13;
			this.textBox4.Text = "6";
			this.textBox5.Location = new global::System.Drawing.Point(81, 73);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(62, 21);
			this.textBox5.TabIndex = 14;
			this.textBox5.Text = "0";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(10, 23);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(65, 12);
			this.label2.TabIndex = 0;
			this.label2.Text = "0X0A[10:6]";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(16, 50);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(59, 12);
			this.label3.TabIndex = 1;
			this.label3.Text = "0X41[6:0]";
			this.textBox3.Location = new global::System.Drawing.Point(81, 14);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(62, 21);
			this.textBox3.TabIndex = 12;
			this.textBox3.Text = "16";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(10, 82);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 12);
			this.label4.TabIndex = 2;
			this.label4.Text = "0X44[11:8]";
			this.groupBox11.Controls.Add(this.comboBox5);
			this.groupBox11.Controls.Add(this.label5);
			this.groupBox11.Controls.Add(this.label6);
			this.groupBox11.Controls.Add(this.comboBox2);
			this.groupBox11.Controls.Add(this.label7);
			this.groupBox11.Controls.Add(this.comboBox3);
			this.groupBox11.Location = new global::System.Drawing.Point(17, 20);
			this.groupBox11.Name = "groupBox11";
			this.groupBox11.Size = new global::System.Drawing.Size(211, 119);
			this.groupBox11.TabIndex = 19;
			this.groupBox11.TabStop = false;
			this.groupBox11.Text = "音量大小";
			this.comboBox5.FormattingEnabled = true;
			this.comboBox5.Items.AddRange(new object[]
			{
				"FF",
				"EE",
				"FC",
				"DD",
				"F8",
				"BB",
				"88",
				"80",
				"00"
			});
			this.comboBox5.Location = new global::System.Drawing.Point(71, 74);
			this.comboBox5.Name = "comboBox5";
			this.comboBox5.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox5.TabIndex = 11;
			this.comboBox5.Text = "FF";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(69, 15);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(29, 12);
			this.label5.TabIndex = 3;
			this.label5.Text = "0X42";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(137, 15);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(29, 12);
			this.label6.TabIndex = 4;
			this.label6.Text = "0X43";
			this.comboBox2.Enabled = false;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Items.AddRange(new object[]
			{
				"0X0100",
				"0X00A9",
				"0X0045"
			});
			this.comboBox2.Location = new global::System.Drawing.Point(139, 34);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox2.TabIndex = 8;
			this.comboBox2.Text = "0X0100";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(73, 57);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(65, 12);
			this.label7.TabIndex = 5;
			this.label7.Text = "0X44[7:00]";
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Items.AddRange(new object[]
			{
				"0X1052",
				"0X1036",
				"0X1016"
			});
			this.comboBox3.Location = new global::System.Drawing.Point(71, 34);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox3.TabIndex = 7;
			this.comboBox3.Text = "0X1052";
			this.comboBox3.SelectedIndexChanged += new global::System.EventHandler(this.comboBox3_SelectedIndexChanged);
			this.groupBox1.Controls.Add(this.comboBox6);
			this.groupBox1.Controls.Add(this.comboBox7);
			this.groupBox1.Controls.Add(this.label12);
			this.groupBox1.Controls.Add(this.label13);
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.textBox2);
			this.groupBox1.Controls.Add(this.textBox10);
			this.groupBox1.Controls.Add(this.textBox11);
			this.groupBox1.Controls.Add(this.comboBox8);
			this.groupBox1.Controls.Add(this.comboBox9);
			this.groupBox1.Controls.Add(this.comboBox10);
			this.groupBox1.Controls.Add(this.comboBox11);
			this.groupBox1.Controls.Add(this.label14);
			this.groupBox1.Controls.Add(this.label15);
			this.groupBox1.Controls.Add(this.label16);
			this.groupBox1.Controls.Add(this.label17);
			this.groupBox1.Controls.Add(this.label18);
			this.groupBox1.Controls.Add(this.label19);
			this.groupBox1.Controls.Add(this.label20);
			this.groupBox1.Controls.Add(this.label21);
			this.groupBox1.Location = new global::System.Drawing.Point(16, 75);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(416, 172);
			this.groupBox1.TabIndex = 40;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "groupBox1";
			this.comboBox6.FormattingEnabled = true;
			this.comboBox6.Items.AddRange(new object[]
			{
				"Mute",
				"-22.4dB",
				"-19.2dB",
				"-16.0dB",
				"-12.8dB",
				"-9.6dB",
				"-6.4dB",
				"-3.2dB",
				"0dB",
				"3.2dB",
				"6.4dB",
				"9.6dB",
				"12.8dB",
				"16.0dB",
				"19.2 dB",
				"22.4 dB"
			});
			this.comboBox6.Location = new global::System.Drawing.Point(319, 138);
			this.comboBox6.Name = "comboBox6";
			this.comboBox6.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox6.TabIndex = 41;
			this.comboBox6.Text = "6.4dB";
			this.comboBox7.FormattingEnabled = true;
			this.comboBox7.Items.AddRange(new object[]
			{
				"Mute",
				"-22.4dB",
				"-19.2dB",
				"-16.0dB",
				"-12.8dB",
				"-9.6dB",
				"-6.4dB",
				"-3.2dB",
				"0dB",
				"3.2dB",
				"6.4dB",
				"9.6dB",
				"12.8dB",
				"16.0dB",
				"19.2 dB",
				"22.4 dB"
			});
			this.comboBox7.Location = new global::System.Drawing.Point(125, 138);
			this.comboBox7.Name = "comboBox7";
			this.comboBox7.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox7.TabIndex = 40;
			this.comboBox7.Text = "12.8dB";
			this.label12.AutoSize = true;
			this.label12.Location = new global::System.Drawing.Point(206, 146);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(107, 12);
			this.label12.TabIndex = 39;
			this.label12.Text = "Disc_Au By 增益db";
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(17, 146);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(107, 12);
			this.label13.TabIndex = 38;
			this.label13.Text = "Mic_Mod By 增益db";
			this.textBox1.Location = new global::System.Drawing.Point(319, 109);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(62, 21);
			this.textBox1.TabIndex = 37;
			this.textBox1.Text = "0";
			this.textBox2.Location = new global::System.Drawing.Point(319, 52);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(62, 21);
			this.textBox2.TabIndex = 36;
			this.textBox2.Text = "0";
			this.textBox10.Location = new global::System.Drawing.Point(125, 108);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new global::System.Drawing.Size(62, 21);
			this.textBox10.TabIndex = 35;
			this.textBox10.Text = "0";
			this.textBox11.Location = new global::System.Drawing.Point(125, 49);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new global::System.Drawing.Size(62, 21);
			this.textBox11.TabIndex = 34;
			this.textBox11.Text = "0";
			this.textBox11.TextChanged += new global::System.EventHandler(this.textBox11_TextChanged);
			this.comboBox8.FormattingEnabled = true;
			this.comboBox8.Items.AddRange(new object[]
			{
				"Mute",
				"-19.2dB",
				"-16.0dB",
				"-12.8dB",
				"-9.6dB",
				"-6.4dB",
				"-3.2dB",
				"0dB"
			});
			this.comboBox8.Location = new global::System.Drawing.Point(319, 81);
			this.comboBox8.Name = "comboBox8";
			this.comboBox8.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox8.TabIndex = 33;
			this.comboBox8.Text = "0dB";
			this.comboBox9.FormattingEnabled = true;
			this.comboBox9.Items.AddRange(new object[]
			{
				"0dB",
				"3.2dB",
				"6.4dB",
				"9.6dB",
				"12.8dB",
				"16.0dB",
				"19.2dB",
				"22.4dB"
			});
			this.comboBox9.Location = new global::System.Drawing.Point(319, 17);
			this.comboBox9.Name = "comboBox9";
			this.comboBox9.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox9.TabIndex = 32;
			this.comboBox9.Text = "6.4dB";
			this.comboBox10.FormattingEnabled = true;
			this.comboBox10.Items.AddRange(new object[]
			{
				"Mute",
				"-19.2dB",
				"-16.0dB",
				"-12.8dB",
				"-9.6dB",
				"-6.4dB",
				"-3.2dB",
				"0dB"
			});
			this.comboBox10.Location = new global::System.Drawing.Point(125, 79);
			this.comboBox10.Name = "comboBox10";
			this.comboBox10.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox10.TabIndex = 31;
			this.comboBox10.Text = "0dB";
			this.comboBox11.FormattingEnabled = true;
			this.comboBox11.Items.AddRange(new object[]
			{
				"0dB",
				"3.2dB",
				"6.4dB",
				"9.6dB",
				"12.8dB",
				"16.0dB",
				"19.2dB",
				"22.4dB"
			});
			this.comboBox11.Location = new global::System.Drawing.Point(125, 20);
			this.comboBox11.Name = "comboBox11";
			this.comboBox11.Size = new global::System.Drawing.Size(62, 20);
			this.comboBox11.TabIndex = 30;
			this.comboBox11.Text = "12.8dB";
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(206, 112);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(113, 12);
			this.label14.TabIndex = 29;
			this.label14.Text = "Audio微调(0～2A73)";
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(206, 59);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(107, 12);
			this.label15.TabIndex = 28;
			this.label15.Text = "Disc微调(0～2A73)";
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(206, 89);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(101, 12);
			this.label16.TabIndex = 27;
			this.label16.Text = "AUDIO Out 增益db";
			this.label17.AutoSize = true;
			this.label17.Location = new global::System.Drawing.Point(206, 25);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(107, 12);
			this.label17.TabIndex = 26;
			this.label17.Text = "Disc Input 增益db";
			this.label18.AutoSize = true;
			this.label18.Location = new global::System.Drawing.Point(17, 112);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(95, 12);
			this.label18.TabIndex = 25;
			this.label18.Text = "MOD微调(0-2A73)";
			this.label19.AutoSize = true;
			this.label19.Location = new global::System.Drawing.Point(17, 54);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(101, 12);
			this.label19.TabIndex = 24;
			this.label19.Text = "MIC微调(0～2A73)";
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(17, 83);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(89, 12);
			this.label20.TabIndex = 23;
			this.label20.Text = "Mod Out 增益db";
			this.label21.AutoSize = true;
			this.label21.Location = new global::System.Drawing.Point(17, 25);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(101, 12);
			this.label21.TabIndex = 22;
			this.label21.Text = "Mic Input 增益db";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(444, 421);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.listBox1);
			base.Controls.Add(this.groupBox6);
			base.Controls.Add(this.groupBox7);
			base.Controls.Add(this.groupBox4);
			base.Controls.Add(this.groupBox9);
			base.Name = "Cmx138Set";
			this.Text = "Cmx138Set";
			base.Load += new global::System.EventHandler(this.TestModWin_Load);
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.TestModWin_FormClosed);
			this.groupBox6.ResumeLayout(false);
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			this.groupBox7.ResumeLayout(false);
			this.groupBox7.PerformLayout();
			this.groupBox9.ResumeLayout(false);
			this.groupBox10.ResumeLayout(false);
			this.groupBox10.PerformLayout();
			this.groupBox11.ResumeLayout(false);
			this.groupBox11.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400012F RID: 303
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000130 RID: 304
		private global::System.Windows.Forms.Button button2;

		// Token: 0x04000131 RID: 305
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000132 RID: 306
		private global::System.Windows.Forms.GroupBox groupBox6;

		// Token: 0x04000133 RID: 307
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x04000134 RID: 308
		private global::System.Windows.Forms.GroupBox groupBox4;

		// Token: 0x04000135 RID: 309
		private global::System.Windows.Forms.Button button3;

		// Token: 0x04000136 RID: 310
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000137 RID: 311
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000138 RID: 312
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x04000139 RID: 313
		private global::System.Windows.Forms.Button button8;

		// Token: 0x0400013A RID: 314
		private global::System.Windows.Forms.ComboBox comboBox4;

		// Token: 0x0400013B RID: 315
		private global::System.Windows.Forms.GroupBox groupBox7;

		// Token: 0x0400013C RID: 316
		private global::System.Windows.Forms.TextBox textBox7;

		// Token: 0x0400013D RID: 317
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400013E RID: 318
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400013F RID: 319
		private global::System.Windows.Forms.TextBox textBox9;

		// Token: 0x04000140 RID: 320
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000141 RID: 321
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000142 RID: 322
		private global::System.Windows.Forms.TextBox textBox8;

		// Token: 0x04000143 RID: 323
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x04000144 RID: 324
		private global::System.Windows.Forms.GroupBox groupBox9;

		// Token: 0x04000145 RID: 325
		private global::System.Windows.Forms.GroupBox groupBox10;

		// Token: 0x04000146 RID: 326
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x04000147 RID: 327
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x04000148 RID: 328
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000149 RID: 329
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400014A RID: 330
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x0400014B RID: 331
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400014C RID: 332
		private global::System.Windows.Forms.GroupBox groupBox11;

		// Token: 0x0400014D RID: 333
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400014E RID: 334
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400014F RID: 335
		private global::System.Windows.Forms.ComboBox comboBox2;

		// Token: 0x04000150 RID: 336
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000151 RID: 337
		private global::System.Windows.Forms.ComboBox comboBox3;

		// Token: 0x04000152 RID: 338
		private global::System.Windows.Forms.Button button9;

		// Token: 0x04000153 RID: 339
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x04000154 RID: 340
		private global::System.Windows.Forms.ComboBox comboBox5;

		// Token: 0x04000155 RID: 341
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000156 RID: 342
		private global::System.Windows.Forms.ComboBox comboBox6;

		// Token: 0x04000157 RID: 343
		private global::System.Windows.Forms.ComboBox comboBox7;

		// Token: 0x04000158 RID: 344
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000159 RID: 345
		private global::System.Windows.Forms.Label label13;

		// Token: 0x0400015A RID: 346
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x0400015C RID: 348
		private global::System.Windows.Forms.TextBox textBox10;

		// Token: 0x0400015D RID: 349
		private global::System.Windows.Forms.TextBox textBox11;

		// Token: 0x0400015E RID: 350
		private global::System.Windows.Forms.ComboBox comboBox8;

		// Token: 0x0400015F RID: 351
		private global::System.Windows.Forms.ComboBox comboBox9;

		// Token: 0x04000160 RID: 352
		private global::System.Windows.Forms.ComboBox comboBox10;

		// Token: 0x04000161 RID: 353
		private global::System.Windows.Forms.ComboBox comboBox11;

		// Token: 0x04000162 RID: 354
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04000163 RID: 355
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04000164 RID: 356
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04000165 RID: 357
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04000166 RID: 358
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04000167 RID: 359
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04000168 RID: 360
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04000169 RID: 361
		private global::System.Windows.Forms.Label label21;
	}
}
