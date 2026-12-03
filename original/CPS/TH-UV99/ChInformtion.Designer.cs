namespace _8890DTest
{
	// Token: 0x02000026 RID: 38
	public partial class ChInformtion : global::System.Windows.Forms.Form
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x000962E0 File Offset: 0x000944E0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00096318 File Offset: 0x00094518
		private void InitializeComponent()
		{
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.comboBox3 = new global::System.Windows.Forms.ComboBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.treeView1 = new global::System.Windows.Forms.TreeView();
			this.groupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.groupBox3.Controls.Add(this.comboBox2);
			this.groupBox3.Controls.Add(this.comboBox1);
			this.groupBox3.Controls.Add(this.comboBox3);
			this.groupBox3.Controls.Add(this.textBox1);
			this.groupBox3.Controls.Add(this.dataGridView1);
			this.groupBox3.Location = new global::System.Drawing.Point(118, 0);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(959, 529);
			this.groupBox3.TabIndex = 1;
			this.groupBox3.TabStop = false;
			this.groupBox3.Enter += new global::System.EventHandler(this.groupBox3_Enter);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(709, 138);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(121, 20);
			this.comboBox2.TabIndex = 5;
			this.comboBox2.Text = "Dcs";
			this.comboBox2.Leave += new global::System.EventHandler(this.comboBox2_Leave);
			this.comboBox2.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.comboBox2_KeyPress);
			this.comboBox2.Click += new global::System.EventHandler(this.comboBox2_Click);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(709, 112);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(121, 20);
			this.comboBox1.TabIndex = 4;
			this.comboBox1.Text = "Ctcss";
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.comboBox1.Leave += new global::System.EventHandler(this.comboBox1_Leave);
			this.comboBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.comboBox1_KeyPress);
			this.comboBox1.Click += new global::System.EventHandler(this.comboBox1_Click);
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Location = new global::System.Drawing.Point(709, 164);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new global::System.Drawing.Size(121, 20);
			this.comboBox3.TabIndex = 3;
			this.comboBox3.Text = "其它";
			this.comboBox3.SelectedIndexChanged += new global::System.EventHandler(this.comboBox3_SelectedIndexChanged);
			this.comboBox3.Leave += new global::System.EventHandler(this.comboBox3_Leave);
			this.comboBox3.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.comboBox3_KeyPress);
			this.textBox1.Location = new global::System.Drawing.Point(709, 59);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(100, 21);
			this.textBox1.TabIndex = 2;
			this.textBox1.Text = "频率输入\\名称";
			this.textBox1.TextChanged += new global::System.EventHandler(this.textBox1_TextChanged);
			this.textBox1.Leave += new global::System.EventHandler(this.textBox1_Leave);
			this.textBox1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dataGridView1.Location = new global::System.Drawing.Point(3, 17);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new global::System.Drawing.Size(953, 509);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.Scroll += new global::System.Windows.Forms.ScrollEventHandler(this.dataGridView1_Scroll);
			this.dataGridView1.CellClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			this.dataGridView1.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.dataGridView1.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.dataGridView1_KeyPress);
			this.groupBox2.Controls.Add(this.treeView1);
			this.groupBox2.Location = new global::System.Drawing.Point(3, 0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(112, 529);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.treeView1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.treeView1.Location = new global::System.Drawing.Point(3, 17);
			this.treeView1.Name = "treeView1";
			this.treeView1.Size = new global::System.Drawing.Size(106, 509);
			this.treeView1.TabIndex = 0;
			this.treeView1.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.treeView1_MouseClick);
			this.treeView1.AfterSelect += new global::System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
			this.treeView1.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.treeView1_MouseDown);
			this.treeView1.NodeMouseClick += new global::System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
			this.treeView1.Click += new global::System.EventHandler(this.treeView1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1169, 541);
			base.ControlBox = false;
			base.Controls.Add(this.groupBox3);
			base.Controls.Add(this.groupBox2);
			base.Name = "ChInformtion";
			base.ShowIcon = false;
			base.Load += new global::System.EventHandler(this.ChInformtion_Load);
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.ChInformtion_FormClosing);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.groupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040009B0 RID: 2480
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040009B1 RID: 2481
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x040009B2 RID: 2482
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x040009B3 RID: 2483
		private global::System.Windows.Forms.TreeView treeView1;

		// Token: 0x040009B4 RID: 2484
		public global::System.Windows.Forms.DataGridView dataGridView1;

		// Token: 0x040009B5 RID: 2485
		public global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040009B6 RID: 2486
		public global::System.Windows.Forms.ComboBox comboBox2;

		// Token: 0x040009B7 RID: 2487
		public global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x040009B8 RID: 2488
		public global::System.Windows.Forms.ComboBox comboBox3;
	}
}
