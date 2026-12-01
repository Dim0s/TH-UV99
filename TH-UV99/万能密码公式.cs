using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200000B RID: 11
	public partial class 万能密码公式 : Form
	{
		// Token: 0x06000145 RID: 325 RVA: 0x0001A322 File Offset: 0x00018522
		public 万能密码公式()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0001A344 File Offset: 0x00018544
		private void 万能密码公式_Load(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.textBox2.Text = string.Format("{0:yyMMddHH}", now);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0001A374 File Offset: 0x00018574
		private void button1_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			string text = this.textBox2.Text;
			int num = Convert.ToInt32(text.Substring(0, 2), 16);
			int num2 = Convert.ToInt32(text.Substring(2, 2), 16);
			int num3 = Convert.ToInt32(text.Substring(4, 2), 16);
			int num4 = Convert.ToInt32(text.Substring(6, 2), 16);
			num = (num4 ^ num2 ^ 53);
			num2 = (num3 ^ num ^ 53);
			num3 = (num2 ^ num ^ 53);
			num4 = (num3 ^ num2 ^ 53);
			string str = Class1.DataToHexStr((long)num);
			string str2 = Class1.DataToHexStr((long)num2);
			string str3 = Class1.DataToHexStr((long)num3);
			string str4 = Class1.DataToHexStr((long)num4);
			text = str + str2 + str3 + str4;
			this.textBox1.Text = text;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0001A438 File Offset: 0x00018638
		private void textBox2_Leave(object sender, EventArgs e)
		{
			if (this.textBox2.Text != "")
			{
				this.textBox2.Text = Class1.StrAutoAdd0Pro(this.textBox2.Text, 8);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0001A480 File Offset: 0x00018680
		private void button2_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.textBox2.Text = string.Format("{0:yyMMddHH}", now);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0001A4B0 File Offset: 0x000186B0
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
		}

		// Token: 0x0400016B RID: 363
		public const int ConData = 53;
	}
}
