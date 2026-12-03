namespace _8890DTest
{
	// Token: 0x0200001B RID: 27
	public partial class 批处理调试参数 : global::System.Windows.Forms.Form
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x00072B6C File Offset: 0x00070D6C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00072BA4 File Offset: 0x00070DA4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button3 = new global::System.Windows.Forms.Button();
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.button4 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.progressBar1.Location = new global::System.Drawing.Point(12, 12);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(425, 36);
			this.progressBar1.TabIndex = 4;
			this.button1.Location = new global::System.Drawing.Point(15, 70);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(78, 43);
			this.button1.TabIndex = 5;
			this.button1.Text = "开始";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(99, 70);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(78, 43);
			this.button2.TabIndex = 6;
			this.button2.Text = "退出";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button3.Location = new global::System.Drawing.Point(269, 70);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(78, 43);
			this.button3.TabIndex = 7;
			this.button3.Text = "存为默认值";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new global::System.EventHandler(this.button3_Click);
			this.serialPort1.DataReceived += new global::System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
			this.listBox1.Font = new global::System.Drawing.Font("宋体", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 134);
			this.listBox1.FormattingEnabled = true;
			this.listBox1.HorizontalScrollbar = true;
			this.listBox1.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.listBox1.ItemHeight = 12;
			this.listBox1.Location = new global::System.Drawing.Point(15, 119);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(420, 292);
			this.listBox1.TabIndex = 8;
			this.listBox1.SelectedIndexChanged += new global::System.EventHandler(this.listBox1_SelectedIndexChanged);
			this.button4.Enabled = false;
			this.button4.Location = new global::System.Drawing.Point(353, 70);
			this.button4.Name = "button4";
			this.button4.Size = new global::System.Drawing.Size(78, 43);
			this.button4.TabIndex = 9;
			this.button4.Text = "写入默认值";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new global::System.EventHandler(this.button4_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(443, 117);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.listBox1);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.progressBar1);
			base.Name = "批处理调试参数";
			this.Text = "批处理调试参数";
			base.Load += new global::System.EventHandler(this.批处理调试参数_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x040006E9 RID: 1769
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006EA RID: 1770
		private global::System.Windows.Forms.ProgressBar progressBar1;

		// Token: 0x040006EB RID: 1771
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040006EC RID: 1772
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040006ED RID: 1773
		private global::System.Windows.Forms.Button button3;

		// Token: 0x040006EE RID: 1774
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x040006EF RID: 1775
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x040006F0 RID: 1776
		private global::System.Windows.Forms.Button button4;
	}
}
