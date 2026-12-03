namespace _8890DTest
{
	// Token: 0x02000010 RID: 16
	public partial class company_Information : global::System.Windows.Forms.Form
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0001EEDC File Offset: 0x0001D0DC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001EF14 File Offset: 0x0001D114
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::_8890DTest.company_Information));
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.label5 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.pictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox1.Image");
			this.pictureBox1.Location = new global::System.Drawing.Point(12, 24);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(59, 142);
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("宋体", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label1.Location = new global::System.Drawing.Point(87, 16);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(63, 14);
			this.label1.TabIndex = 1;
			this.label1.Text = "TH-9200";
			this.label1.Click += new global::System.EventHandler(this.label1_Click);
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("宋体", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label2.Location = new global::System.Drawing.Point(87, 43);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(69, 14);
			this.label2.TabIndex = 2;
			this.label2.Text = "版本V1.0";
			this.label2.Click += new global::System.EventHandler(this.label2_Click);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("宋体", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label3.Location = new global::System.Drawing.Point(87, 70);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(183, 14);
			this.label3.TabIndex = 3;
			this.label3.Text = "TH-9200写频软件用于车台";
			this.label3.Click += new global::System.EventHandler(this.label3_Click);
			this.button1.Font = new global::System.Drawing.Font("宋体", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.button1.Location = new global::System.Drawing.Point(117, 122);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(88, 44);
			this.button1.TabIndex = 5;
			this.button1.Text = "确定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("宋体", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label5.Location = new global::System.Drawing.Point(87, 97);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(131, 14);
			this.label5.TabIndex = 6;
			this.label5.Text = "完成时间2014.4.1";
			this.label5.Click += new global::System.EventHandler(this.label5_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(354, 173);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.pictureBox1);
			base.Name = "company_Information";
			this.Text = "关于";
			base.Load += new global::System.EventHandler(this.company_Information_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001C6 RID: 454
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040001C7 RID: 455
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x040001C8 RID: 456
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040001C9 RID: 457
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040001CA RID: 458
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040001CB RID: 459
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040001CC RID: 460
		private global::System.Windows.Forms.Label label5;
	}
}
