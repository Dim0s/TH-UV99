using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000003 RID: 3
	public partial class 汉字与GBK转换 : Form
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00004C5F File Offset: 0x00002E5F
		public 汉字与GBK转换()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004C78 File Offset: 0x00002E78
		private string hanziTOGbk_ChangePro(string StrTemp, int Length)
		{
			byte[] bytes = Encoding.GetEncoding("GBK").GetBytes(StrTemp);
			string text = "";
			foreach (byte b in bytes)
			{
				text += string.Format("{0:X2}", b);
			}
			return Class1.StrAutoAdd0X20Pro(text, 4 * Length);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004CF0 File Offset: 0x00002EF0
		private string GBKTOHanzi_ChangePro(string StrTempData)
		{
			string text = "";
			byte[] array = new byte[2];
			int num = StrTempData.Length / 4;
			for (int i = 0; i < num; i++)
			{
				string value = StrTempData.Substring(4 * i, 2);
				array[0] = Convert.ToByte(value, 16);
				value = StrTempData.Substring(4 * i + 2, 2);
				array[1] = Convert.ToByte(value, 16);
				text += Encoding.GetEncoding("GBK").GetString(array);
			}
			return text;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004D84 File Offset: 0x00002F84
		private void button1_Click(object sender, EventArgs e)
		{
			string strTemp = this.textBox1.Text.ToString();
			this.textBox2.Text = this.hanziTOGbk_ChangePro(strTemp, 8);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004DB7 File Offset: 0x00002FB7
		private void Form1_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004DBA File Offset: 0x00002FBA
		private void button2_Click(object sender, EventArgs e)
		{
			this.textBox1.Text = this.GBKTOHanzi_ChangePro(this.textBox2.Text.ToString());
		}
	}
}
