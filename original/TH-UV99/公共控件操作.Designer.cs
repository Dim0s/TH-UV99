namespace _8890DTest
{
	// Token: 0x0200001C RID: 28
	public partial class 公共控件操作 : global::System.Windows.Forms.Form
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x00073014 File Offset: 0x00071214
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0007304C File Offset: 0x0007124C
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(284, 262);
			base.Name = "公共控件操作";
			this.Text = "PubContrl";
			base.Load += new global::System.EventHandler(this.PubContrl_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x040006F1 RID: 1777
		private global::System.ComponentModel.IContainer components = null;
	}
}
