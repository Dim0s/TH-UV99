namespace _8890DTest
{
	// Token: 0x02000019 RID: 25
	public partial class TongXun : global::System.Windows.Forms.Form
	{
		// Token: 0x060003AE RID: 942 RVA: 0x000702CC File Offset: 0x0006E4CC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00070304 File Offset: 0x0006E504
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.button3 = new global::System.Windows.Forms.Button();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.progressBar1);
			this.groupBox1.Location = new global::System.Drawing.Point(4, 7);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(425, 46);
			this.groupBox1.TabIndex = 5;
			this.groupBox1.TabStop = false;
			this.groupBox1.Enter += new global::System.EventHandler(this.groupBox1_Enter);
			this.progressBar1.Location = new global::System.Drawing.Point(0, 5);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(425, 36);
			this.progressBar1.TabIndex = 3;
			this.serialPort1.DataReceived += new global::System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
			this.groupBox2.Controls.Add(this.checkBox1);
			this.groupBox2.Controls.Add(this.textBox1);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.groupBox3);
			this.groupBox2.Controls.Add(this.radioButton2);
			this.groupBox2.Controls.Add(this.radioButton1);
			this.groupBox2.Controls.Add(this.button3);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Controls.Add(this.button2);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Location = new global::System.Drawing.Point(4, 54);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(425, 65);
			this.groupBox2.TabIndex = 6;
			this.groupBox2.TabStop = false;
			this.textBox1.Location = new global::System.Drawing.Point(294, 11);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(48, 21);
			this.textBox1.TabIndex = 19;
			this.textBox1.Text = "15";
			this.textBox1.Visible = false;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(131, 13);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(65, 12);
			this.label3.TabIndex = 18;
			this.label3.Text = "Delay Time";
			this.label3.Visible = false;
			this.groupBox3.Location = new global::System.Drawing.Point(407, 49);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(10, 10);
			this.groupBox3.TabIndex = 7;
			this.groupBox3.TabStop = false;
			this.groupBox3.MouseCaptureChanged += new global::System.EventHandler(this.groupBox3_MouseCaptureChanged);
			this.groupBox3.Enter += new global::System.EventHandler(this.groupBox3_Enter);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Checked = true;
			this.radioButton2.Location = new global::System.Drawing.Point(348, 11);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton2.TabIndex = 17;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "双线写频";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Location = new global::System.Drawing.Point(354, 27);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton1.TabIndex = 16;
			this.radioButton1.Text = "单线写频";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new global::System.EventHandler(this.radioButton1_CheckedChanged);
			this.button3.Location = new global::System.Drawing.Point(300, 34);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(52, 25);
			this.button3.TabIndex = 15;
			this.button3.Text = "退出";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new global::System.EventHandler(this.button3_Click);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(102, 17);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(23, 12);
			this.label2.TabIndex = 14;
			this.label2.Text = "0/0";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(2, 15);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(89, 12);
			this.label1.TabIndex = 13;
			this.label1.Text = "接收/发射个数:";
			this.button2.Location = new global::System.Drawing.Point(174, 34);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(52, 25);
			this.button2.TabIndex = 12;
			this.button2.Text = "写频";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Location = new global::System.Drawing.Point(48, 34);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(52, 25);
			this.button1.TabIndex = 11;
			this.button1.Text = "读频";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.listBox1.Font = new global::System.Drawing.Font("宋体", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.listBox1.FormattingEnabled = true;
			this.listBox1.HorizontalScrollbar = true;
			this.listBox1.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.listBox1.ItemHeight = 12;
			this.listBox1.Location = new global::System.Drawing.Point(4, 125);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(425, 316);
			this.listBox1.TabIndex = 7;
			this.checkBox1.AutoSize = true;
			this.checkBox1.Checked = true;
			this.checkBox1.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.checkBox1.Enabled = false;
			this.checkBox1.Font = new global::System.Drawing.Font("宋体", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.checkBox1.Location = new global::System.Drawing.Point(4, 14);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(253, 16);
			this.checkBox1.TabIndex = 20;
			this.checkBox1.Text = "注意打勾时，写频前会先写调测数据!!!";
			this.checkBox1.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(433, 125);
			base.Controls.Add(this.listBox1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Name = "TongXun";
			this.Text = "通讯";
			base.Load += new global::System.EventHandler(this.TongXun_Load);
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.TongXun_FormClosed);
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000695 RID: 1685
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000696 RID: 1686
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000697 RID: 1687
		private global::System.Windows.Forms.ProgressBar progressBar1;

		// Token: 0x04000698 RID: 1688
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x04000699 RID: 1689
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x0400069A RID: 1690
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x0400069B RID: 1691
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x0400069C RID: 1692
		private global::System.Windows.Forms.Button button3;

		// Token: 0x0400069D RID: 1693
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400069E RID: 1694
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400069F RID: 1695
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040006A0 RID: 1696
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040006A1 RID: 1697
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x040006A2 RID: 1698
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x040006A3 RID: 1699
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040006A4 RID: 1700
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040006A5 RID: 1701
		private global::System.Windows.Forms.CheckBox checkBox1;
	}
}
