namespace _8890DTest
{
	// Token: 0x02000002 RID: 2
	public partial class RfRangWin : global::System.Windows.Forms.Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002088 File Offset: 0x00000288
		private void InitializeComponent()
		{
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button3 = new global::System.Windows.Forms.Button();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.dataGridView1);
			this.groupBox1.Location = new global::System.Drawing.Point(-3, -5);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(450, 113);
			this.groupBox1.TabIndex = 5;
			this.groupBox1.TabStop = false;
			this.textBox1.Location = new global::System.Drawing.Point(210, 44);
			this.textBox1.MaxLength = 24;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(100, 21);
			this.textBox1.TabIndex = 6;
			this.textBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox1.Visible = false;
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.textBox1.Leave += new global::System.EventHandler(this.textBox1_Leave);
			this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new global::System.Drawing.Point(10, 22);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new global::System.Drawing.Size(136, 43);
			this.dataGridView1.TabIndex = 5;
			this.dataGridView1.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			this.textBox2.Location = new global::System.Drawing.Point(144, 143);
			this.textBox2.Name = "textBox2";
			this.textBox2.PasswordChar = '*';
			this.textBox2.Size = new global::System.Drawing.Size(100, 21);
			this.textBox2.TabIndex = 7;
			this.textBox2.Visible = false;
			this.textBox2.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown_1);
			this.textBox2.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.textBox2_KeyUp);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(68, 153);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(71, 12);
			this.label1.TabIndex = 8;
			this.label1.Text = "请输入密码:";
			this.label1.Visible = false;
			this.button1.Location = new global::System.Drawing.Point(260, 142);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 9;
			this.button1.Text = "确定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Visible = false;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(145, 143);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 7;
			this.button2.Text = "确定";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Visible = false;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button3.Location = new global::System.Drawing.Point(260, 142);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(75, 23);
			this.button3.TabIndex = 10;
			this.button3.Text = "取消";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Visible = false;
			this.button3.Click += new global::System.EventHandler(this.button3_Click);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(301, 114);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(145, 20);
			this.comboBox1.TabIndex = 11;
			this.comboBox1.Visible = false;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.comboBox2.Enabled = false;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(145, 114);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(145, 20);
			this.comboBox2.TabIndex = 12;
			this.comboBox2.Visible = false;
			this.comboBox2.SelectedIndexChanged += new global::System.EventHandler(this.comboBox2_SelectedIndexChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(459, 171);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.groupBox1);
			base.KeyPreview = true;
			base.Name = "RfRangWin";
			this.Text = "频段范围";
			base.Load += new global::System.EventHandler(this.i_Load);
			base.DoubleClick += new global::System.EventHandler(this.RfRangWin_DoubleClick);
			base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.RfRangWin_KeyPress);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000001 RID: 1
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000002 RID: 2
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000003 RID: 3
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.DataGridView dataGridView1;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.Button button2;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.Button button3;

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.ComboBox comboBox2;
	}
}
