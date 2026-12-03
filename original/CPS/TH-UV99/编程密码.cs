using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000022 RID: 34
	public partial class 编程密码 : Form
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x0007EEF0 File Offset: 0x0007D0F0
		public 编程密码()
		{
			string[,] array = new string[2, 1];
			array[0, 0] = "    编程密码:";
			array[1, 0] = "Program Code:";
			this.lableArrName = array;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0007EF50 File Offset: 0x0007D150
		private void SetContrlAs_arrPro()
		{
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0007EF7C File Offset: 0x0007D17C
		private void load_GroBox1_ButtonPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = 编程密码.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
		private void DisSetDataPro(string Datastr)
		{
			string text = Datastr.Substring(0, 8);
			if (text == "FFFFFFFF")
			{
				this.textBox1.Text = "";
			}
			else
			{
				this.textBox1.Text = text;
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0007F00C File Offset: 0x0007D20C
		private void LoadCurSetDataDisPro()
		{
			string text;
			try
			{
				text = Class1.ReadFileDataPro(this.GiFileName1);
				string[] array = text.Split(new char[]
				{
					'\r'
				});
				int num = Class1.ConFreCodeBegAddr / Class1.ConOneRowDatCt;
				text = array[Class1.FielBegRow + num];
				text = Class2.AutoAdd_n_Pro(text);
			}
			catch
			{
				text = "\n010020A02C8102A02C8102FF0FFF2F0000202020186CDC02186CDC0275031300000006";
			}
			if (text == "")
			{
				text = "\n010020A02C8102A02C8102FF0FFF2F0000202020186CDC02186CDC0275031300000006";
			}
			string a = text.Substring(0, 1);
			if (a == "\n" || a == "n")
			{
				text = text.Substring(7, 64);
			}
			else
			{
				text = text.Substring(6, 64);
			}
			this.DisSetDataPro(text);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0007F0E4 File Offset: 0x0007D2E4
		private void load_WinDisplayPro()
		{
			this.LoadCurSetDataDisPro();
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0007F0F0 File Offset: 0x0007D2F0
		private void ProgramCode_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.label1.Text = this.lableArrName[Class1.English_En, 0];
			this.load_GroBox1_ButtonPro();
			this.load_WinDisplayPro();
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0007F14B File Offset: 0x0007D34B
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0007F158 File Offset: 0x0007D358
		private void SavCodeDataPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConFreCodeBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			string a = text.Substring(0, 1);
			if (a == "\n" || a == "n")
			{
				text = text.Substring(0, 7) + CurrStr + text.Substring(15, text.Length - 15);
			}
			else
			{
				text = text.Substring(0, 6) + CurrStr + text.Substring(14, text.Length - 14);
			}
			array[Class1.FielBegRow + num] = text;
			Class1.SaveFileDataPro(this.GiFileName1, array);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0007F22C File Offset: 0x0007D42C
		private string StrAutoAddEndFPro(string StrTemp, byte Length)
		{
			if (StrTemp.Length < (int)Length)
			{
				int num = (int)Length - StrTemp.Length;
				for (int i = 0; i < num; i++)
				{
					StrTemp += "F";
				}
			}
			return StrTemp;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0007F278 File Offset: 0x0007D478
		private void button1_Click(object sender, EventArgs e)
		{
			string text = this.textBox1.Text;
			if (text == "")
			{
				text = "FFFFFFFF";
			}
			text = Class1.StrAutoAdd0Pro(text, 8);
			this.SavCodeDataPro(text);
			base.Close();
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0007F2C4 File Offset: 0x0007D4C4
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				this.button1_Click(sender, e);
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0007F304 File Offset: 0x0007D504
		private void textBox1_Leave(object sender, EventArgs e)
		{
			if (this.textBox1.Text != "")
			{
				this.textBox1.Text = Class1.StrAutoAdd0Pro(this.textBox1.Text, 8);
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0007F34C File Offset: 0x0007D54C
		// Note: this type is marked as 'beforefieldinit'.
		static 编程密码()
		{
			string[,] array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Canel";
			编程密码.Button_EngCh = array;
		}

		// Token: 0x040007BB RID: 1979
		public string GiFileName1 = "8890D_TempFile.icf";

		// Token: 0x040007BC RID: 1980
		public static string[,] Button_EngCh;

		// Token: 0x040007BD RID: 1981
		private string[,] lableArrName;

		// Token: 0x040007BE RID: 1982
		private Button[] Button_Arr;
	}
}
