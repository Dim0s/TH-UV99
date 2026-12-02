using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000006 RID: 6
	public partial class ComSet : Form
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000ED4C File Offset: 0x0000CF4C
		public ComSet()
		{
			bool[] comUseAble = new bool[256];
			this.ComUseAble = comUseAble;
			this.ChNumBer = 0;
			this.StrPath = "E:\\1.icf";
			//base..ctor();
			base.StartPosition = FormStartPosition.CenterScreen;
			this.InitializeComponent();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000ED9C File Offset: 0x0000CF9C
		public void ComUseFulChkPro()
		{
			for (int i = 1; i <= 256; i++)
			{
				try
				{
					this.serialPort1.PortName = "COM" + i;
					this.serialPort1.Open();
					this.serialPort1.Close();
					this.ComUseAble[i - 1] = true;
				}
				catch
				{
					this.ComUseAble[i - 1] = false;
				}
			}
			int num = 0;
			for (int i = 0; i <= 255; i++)
			{
				if (this.ComUseAble[i])
				{
					this.comboBox2.Items.Add("COM" + (i + 1));
					if (this.ChNumBer == i + 1)
					{
						this.comboBox2.SelectedIndex = num;
					}
					num++;
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000EE9C File Offset: 0x0000D09C
		private void radioButton_ArrPro()
		{
			this.radioButton_Arr = new RadioButton[16];
			this.radioButton_Arr[0] = this.radioButton1;
			this.radioButton_Arr[1] = this.radioButton2;
			this.radioButton_Arr[2] = this.radioButton3;
			this.radioButton_Arr[3] = this.radioButton4;
			this.radioButton_Arr[4] = this.radioButton5;
			this.radioButton_Arr[5] = this.radioButton6;
			this.radioButton_Arr[6] = this.radioButton7;
			this.radioButton_Arr[7] = this.radioButton8;
			this.radioButton_Arr[8] = this.radioButton9;
			this.radioButton_Arr[9] = this.radioButton10;
			this.radioButton_Arr[10] = this.radioButton11;
			this.radioButton_Arr[11] = this.radioButton12;
			this.radioButton_Arr[12] = this.radioButton13;
			this.radioButton_Arr[13] = this.radioButton14;
			this.radioButton_Arr[14] = this.radioButton15;
			this.radioButton_Arr[15] = this.radioButton16;
			for (int i = 0; i <= 15; i++)
			{
				this.radioButton_Arr[i].Visible = false;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
		private void Form1_Load(object sender, EventArgs e)
		{
			string text = Class1.ReadFileDataPro(this.StrPath);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			int i = Class1.LookStringPt(array[9], "=");
			string b = array[9].Substring(i + 1, array[9].Length - i - 1);
			this.radioButton_ArrPro();
			this.ComUseFulChkPro();
			this.button1.Text = ComSet.Button_EngCh[Class1.English_En, 0];
			this.button2.Text = ComSet.Button_EngCh[Class1.English_En, 1];
			this.Text = ComSet.Button_EngCh[Class1.English_En, 2];
			for (i = 0; i < this.comboBox2.Items.Count; i++)
			{
				string itemText = this.comboBox2.GetItemText(this.comboBox2.Items[i]);
				if (itemText == b)
				{
					this.ChNumBer = i + 1;
					this.comboBox2.SelectedIndex = i;
					break;
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000F101 File Offset: 0x0000D301
		private void radioButton7_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000F104 File Offset: 0x0000D304
		private void button2_Click(object sender, EventArgs e)
		{
			string text = Class1.ReadFileDataPro(this.StrPath);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.LookStringPt(array[9], "=");
			string text2 = array[9].Substring(num + 1, array[9].Length - num - 1);
			text2 = text2.Substring(3, text2.Length - 3);
			this.ChNumBer = (int)Convert.ToInt16(text2, 10);
			base.Close();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000F184 File Offset: 0x0000D384
		private void button1_Click(object sender, EventArgs e)
		{
			string text = this.comboBox2.Text;
			string giFileNameTemp = Class1.MainFilePath + "setting.ini";
			string text2 = Class1.ReadFileDataPro(giFileNameTemp);
			string[] array = text2.Split(new char[]
			{
				'\r'
			});
			array[9] = "COMSelect=" + text;
			Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
			base.Close();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000F1FC File Offset: 0x0000D3FC
		private void radioButton1_Click(object sender, EventArgs e)
		{
			if (this.radioButton1.Checked)
			{
				this.ChNumBer = 1;
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000F224 File Offset: 0x0000D424
		private void radioButton2_Click(object sender, EventArgs e)
		{
			if (this.radioButton2.Checked)
			{
				this.ChNumBer = 2;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000F24C File Offset: 0x0000D44C
		private void radioButton3_Click(object sender, EventArgs e)
		{
			if (this.radioButton3.Checked)
			{
				this.ChNumBer = 3;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000F274 File Offset: 0x0000D474
		private void radioButton4_Click(object sender, EventArgs e)
		{
			if (this.radioButton4.Checked)
			{
				this.ChNumBer = 4;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000F29C File Offset: 0x0000D49C
		private void radioButton5_Click(object sender, EventArgs e)
		{
			if (this.radioButton5.Checked)
			{
				this.ChNumBer = 5;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000F2C4 File Offset: 0x0000D4C4
		private void radioButton6_Click(object sender, EventArgs e)
		{
			if (this.radioButton6.Checked)
			{
				this.ChNumBer = 6;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000F2EC File Offset: 0x0000D4EC
		private void radioButton7_Click(object sender, EventArgs e)
		{
			if (this.radioButton7.Checked)
			{
				this.ChNumBer = 7;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000F314 File Offset: 0x0000D514
		private void radioButton8_Click(object sender, EventArgs e)
		{
			if (this.radioButton8.Checked)
			{
				this.ChNumBer = 8;
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000F33C File Offset: 0x0000D53C
		private void radioButton9_Click(object sender, EventArgs e)
		{
			if (this.radioButton9.Checked)
			{
				this.ChNumBer = 9;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000F364 File Offset: 0x0000D564
		private void radioButton10_Click(object sender, EventArgs e)
		{
			if (this.radioButton10.Checked)
			{
				this.ChNumBer = 10;
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000F38C File Offset: 0x0000D58C
		private void radioButton11_Click(object sender, EventArgs e)
		{
			if (this.radioButton11.Checked)
			{
				this.ChNumBer = 1;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
		private void radioButton12_Click(object sender, EventArgs e)
		{
			if (this.radioButton12.Checked)
			{
				this.ChNumBer = 12;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000F3DC File Offset: 0x0000D5DC
		private void radioButton13_Click(object sender, EventArgs e)
		{
			if (this.radioButton13.Checked)
			{
				this.ChNumBer = 13;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000F404 File Offset: 0x0000D604
		private void radioButton14_Click(object sender, EventArgs e)
		{
			if (this.radioButton14.Checked)
			{
				this.ChNumBer = 14;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000F42C File Offset: 0x0000D62C
		private void radioButton15_Click(object sender, EventArgs e)
		{
			if (this.radioButton15.Checked)
			{
				this.ChNumBer = 15;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000F454 File Offset: 0x0000D654
		private void radioButton16_Click(object sender, EventArgs e)
		{
			if (this.radioButton16.Checked)
			{
				this.ChNumBer = 16;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000F47C File Offset: 0x0000D67C
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			string text = this.comboBox2.Text;
			text = text.Substring(3, text.Length - 3);
			int num = Convert.ToInt32(text, 10);
			this.ChNumBer = Convert.ToInt32(text, 10);
			for (int i = 0; i <= 15; i++)
			{
				this.radioButton_Arr[i].Checked = false;
			}
			if (num <= 16)
			{
				this.radioButton_Arr[num - 1].Checked = true;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000F503 File Offset: 0x0000D703
		private void radioButton9_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000F506 File Offset: 0x0000D706
		private void radioButton16_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000F509 File Offset: 0x0000D709
		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000F50C File Offset: 0x0000D70C
		private void radioButton13_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000F50F File Offset: 0x0000D70F
		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000F512 File Offset: 0x0000D712
		private void radioButton6_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000F515 File Offset: 0x0000D715
		private void radioButton10_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000F518 File Offset: 0x0000D718
		private void radioButton14_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000F51B File Offset: 0x0000D71B
		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000F51E File Offset: 0x0000D71E
		private void radioButton7_CheckedChanged_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000F521 File Offset: 0x0000D721
		private void radioButton11_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000F524 File Offset: 0x0000D724
		private void radioButton15_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000F527 File Offset: 0x0000D727
		private void radioButton4_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000F52A File Offset: 0x0000D72A
		private void radioButton8_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000F52D File Offset: 0x0000D72D
		private void radioButton12_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000F530 File Offset: 0x0000D730
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000F534 File Offset: 0x0000D734
		// Note: this type is marked as 'beforefieldinit'.
		static ComSet()
		{
			string[,] array = new string[2, 3];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[0, 2] = "端口选择";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			array[1, 2] = "Comm Select";
			ComSet.Button_EngCh = array;
		}

		// Token: 0x040000B0 RID: 176
		private RadioButton[] radioButton_Arr;

		// Token: 0x040000B1 RID: 177
		public bool[] ComUseAble;

		// Token: 0x040000B2 RID: 178
		public int ChNumBer;

		// Token: 0x040000B3 RID: 179
		public string StrPath;

		// Token: 0x040000B4 RID: 180
		public static string[,] Button_EngCh;
	}
}
