using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200001A RID: 26
	public partial class 字库IC提取数据 : Form
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x000714B9 File Offset: 0x0006F6B9
		public 字库IC提取数据()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000714F0 File Offset: 0x0006F6F0
		private static int FastIndexOf(string source, string pattern)
		{
			int num = source.Length - pattern.Length + 1;
			int result;
			if (num < 1)
			{
				result = -1;
			}
			else
			{
				char value = pattern[0];
				char c = (pattern.Length > 1) ? pattern[1] : ' ';
				int num2 = source.IndexOf(value, 0, num);
				while (num2 != -1)
				{
					if (pattern.Length > 1 && source[num2 + 1] != c)
					{
						num2 = source.IndexOf(value, ++num2, num - num2);
					}
					else
					{
						bool flag = true;
						for (int i = 2; i < pattern.Length; i++)
						{
							if (source[num2 + i] != pattern[i])
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							return num2;
						}
						num2 = source.IndexOf(value, ++num2, num - num2);
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00071601 File Offset: 0x0006F801
		private void Form1_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00071604 File Offset: 0x0006F804
		private void button4_Click(object sender, EventArgs e)
		{
			this.openFileDialog1.CheckFileExists = true;
			this.openFileDialog1.CheckPathExists = true;
			this.openFileDialog1.Multiselect = true;
			this.openFileDialog1.ReadOnlyChecked = true;
			this.openFileDialog1.ShowHelp = true;
			this.openFileDialog1.Filter = "（*.c）|*.c|（*.*）|*.*";
			this.openFileDialog1.FileName = "*.c";
			this.openFileDialog1.ShowDialog();
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00071684 File Offset: 0x0006F884
		private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
			this.FileName = this.openFileDialog1.FileName;
			this.textBox2.Text = this.FileName;
			this.ConTempFilePath2 = Path.GetDirectoryName(this.openFileDialog1.FileName);
			this.FileNameOut = this.ConTempFilePath2 + "/FileOut.c";
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000716E4 File Offset: 0x0006F8E4
		private void button1_Click(object sender, EventArgs e)
		{
			string text = "";
			if (this.textBox2.Text == "")
			{
				MessageBox.Show("请选择待转换数据！", Class1.RadioName);
			}
			else
			{
				string text2 = Class1.ReadFileDataPro(this.FileName);
				string[] array = text2.Split(new char[]
				{
					'\n'
				});
				int num = (int)this.numericUpDown1.Value;
				int num2 = num * 5;
				int num3 = (int)this.numericUpDown2.Value;
				int num4 = (num + 1) * num3;
				string text3 = this.textBox1.Text;
				for (int i = 0; i < num4; i++)
				{
					string text4 = array[i];
					string a = text4.Substring(text4.Length - 1, 1);
					if (a == "\r")
					{
						text4 = text4.Substring(0, text4.Length - 1);
					}
					int num5 = 字库IC提取数据.FastIndexOf(text4, "Data_OX");
					text4 = text4.Substring(num5 + 8, text4.Length - (num5 + 8));
					text4 = Class1.StrAutoAdd0Pro(text4, 2);
					if (text4 != text3)
					{
						text4 = "0X" + text4 + ",";
						text += text4;
					}
				}
				text = Class1.Chga_z_ToA_Z(text);
				for (int i = 0; i < num3; i++)
				{
					if (!this.checkBox1.Checked)
					{
						array[i] = text.Substring(i * num2, num2);
					}
					else
					{
						array[i] = "{" + text.Substring(i * num2, num2) + "},";
					}
				}
				string[] array2 = new string[num3];
				for (int i = 0; i < num3; i++)
				{
					array2[i] = array[i];
				}
				Class1.SaveFileDataPro(this.FileNameOut, array2);
				MessageBox.Show("数据提取成功！", Class1.RadioName);
			}
		}

		// Token: 0x040006B2 RID: 1714
		private string FileName = "字库IC_out.c";

		// Token: 0x040006B3 RID: 1715
		private string FileNameOut = "字库IC.c";

		// Token: 0x040006B4 RID: 1716
		private string ConTempFilePath2;
	}
}
