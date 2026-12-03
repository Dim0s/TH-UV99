namespace _8890DTest
{
	// Token: 0x02000015 RID: 21
	public partial class 特叫类型 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00048D14 File Offset: 0x00046F14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00048D4C File Offset: 0x00046F4C
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(67, 43);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(35, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "序号:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(43, 79);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(59, 12);
			this.label2.TabIndex = 1;
			this.label2.Text = "呼叫类型:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(55, 115);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(47, 12);
			this.label3.TabIndex = 2;
			this.label3.Text = "呼号ID:";
			this.comboBox1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(121, 35);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(74, 20);
			this.comboBox1.TabIndex = 3;
			this.comboBox2.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(121, 71);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(74, 20);
			this.comboBox2.TabIndex = 4;
			this.textBox1.Location = new global::System.Drawing.Point(121, 142);
			this.textBox1.MaxLength = 13;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(119, 21);
			this.textBox1.TabIndex = 5;
			this.textBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.textBox2.Location = new global::System.Drawing.Point(121, 106);
			this.textBox2.MaxLength = 8;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(74, 21);
			this.textBox2.TabIndex = 7;
			this.textBox2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(43, 151);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(59, 12);
			this.label4.TabIndex = 6;
			this.label4.Text = "数传信息:";
			this.button1.Location = new global::System.Drawing.Point(45, 187);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 8;
			this.button1.Text = "确定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(165, 187);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 9;
			this.button2.Text = "取消";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(284, 224);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Name = "特叫类型";
			this.Text = "DTMF特殊呼叫";
			base.Load += new global::System.EventHandler(this.特叫类型_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000322 RID: 802
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000323 RID: 803
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000324 RID: 804
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000325 RID: 805
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000326 RID: 806
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000327 RID: 807
		private global::System.Windows.Forms.ComboBox comboBox2;

		// Token: 0x04000328 RID: 808
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000329 RID: 809
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x0400032A RID: 810
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400032B RID: 811
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400032C RID: 812
		private global::System.Windows.Forms.Button button2;
	}
}
