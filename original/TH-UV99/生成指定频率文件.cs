using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000008 RID: 8
	public partial class 生成指定频率文件 : Form
	{
		// Token: 0x060000FD RID: 253 RVA: 0x00013EE8 File Offset: 0x000120E8
		public 生成指定频率文件()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00013F0C File Offset: 0x0001210C
		private int GetFreData(string StrTemp)
		{
			StrTemp = Class2.DoubleDataChgPro(StrTemp);
			double num = Convert.ToDouble(StrTemp);
			return (int)num * 100000;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00013F37 File Offset: 0x00012137
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00013F54 File Offset: 0x00012154
		private void load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00013F8D File Offset: 0x0001218D
		private void 生成指定频率文件_Load(object sender, EventArgs e)
		{
			this.load_CmbBoxNPro(this.comboBox1, Class1.ConStep, Class1.ConStep.Length - 1);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00013FAC File Offset: 0x000121AC
		private string FrechtoDataPro(int DataTemp)
		{
			string text = DataTemp.ToString();
			text = Class1.ConvertString(text, 10, 16);
			if (text.Length < 8)
			{
				DataTemp = 8 - text.Length;
				for (int i = 0; i < DataTemp; i++)
				{
					text = "0" + text;
				}
			}
			return Class2.StringChgPro(text, 4);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00014014 File Offset: 0x00012214
		private void button1_Click(object sender, EventArgs e)
		{
			if (!(this.textBox1.Text == "") && !(this.textBox2.Text == ""))
			{
				this.GiFreLow = this.GetFreData(this.textBox1.Text);
				this.GiFreHig = this.GetFreData(this.textBox2.Text);
				int num;
				switch (this.comboBox1.SelectedIndex)
				{
				case 0:
					num = 250;
					break;
				case 1:
					num = 500;
					break;
				case 2:
					num = 625;
					break;
				case 3:
					num = 1000;
					break;
				case 4:
					num = 1250;
					break;
				case 5:
					num = 2500;
					break;
				case 6:
					num = 5000;
					break;
				case 7:
					num = 10000;
					break;
				default:
					num = 250;
					break;
				}
				for (int i = 0; i <= 199; i++)
				{
					int num2 = this.GiFreLow + num * i;
					if (num2 > this.GiFreHig)
					{
						break;
					}
					string text = this.FrechtoDataPro(num2);
					string str = text;
					text += str;
					text += "FF0FFF0F00000620202020202020202020202020202020";
					Class1.SavOneChgDatPro(text, i, this.GiFileName1);
					Class1.SavOneChgSkipSttPro(0, i, this.GiFileName1);
				}
				base.Close();
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0001419A File Offset: 0x0001239A
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000141A4 File Offset: 0x000123A4
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000141C8 File Offset: 0x000123C8
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000141EC File Offset: 0x000123EC
		private void textBox1_Leave(object sender, EventArgs e)
		{
			string text = this.textBox1.Text;
			text = Class2.DataUseFulFreChk(text, 0);
			if (text == "BandOver")
			{
				this.textBox1.Text = "";
			}
			else
			{
				text = text.Replace(",", ".");
				this.textBox1.Text = text;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00014258 File Offset: 0x00012458
		private void textBox2_Leave(object sender, EventArgs e)
		{
			string text = this.textBox2.Text;
			text = Class2.DataUseFulFreChk(text, 0);
			if (text == "BandOver")
			{
				this.textBox2.Text = "";
			}
			else
			{
				text = text.Replace(",", ".");
				this.textBox2.Text = text;
			}
		}

		// Token: 0x040000F7 RID: 247
		private int GiFreLow;

		// Token: 0x040000F8 RID: 248
		private int GiFreHig;

		// Token: 0x040000F9 RID: 249
		public string GiFileName1 = "TempFile.icf";
	}
}
