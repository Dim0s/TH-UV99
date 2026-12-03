using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200000F RID: 15
	public partial class 密码输入框 : Form
	{
		// Token: 0x0600019D RID: 413 RVA: 0x0001E9CD File Offset: 0x0001CBCD
		public 密码输入框()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0001EA00 File Offset: 0x0001CC00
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

		// Token: 0x0600019F RID: 415 RVA: 0x0001EA4C File Offset: 0x0001CC4C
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
			text = text.Substring(7, 64);
			this.DisSetDataPro(text);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
		private void load_WinDisplayPro()
		{
			this.LoadCurSetDataDisPro();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0001EAF4 File Offset: 0x0001CCF4
		private void EnterCode_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.label1.Text = 密码输入框.CodeType[Class1.English_En, this.CodeTypePt];
			this.button2.Text = 密码输入框.CodeType[Class1.English_En, 4];
			this.load_WinDisplayPro();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001EB64 File Offset: 0x0001CD64
		private void button2_Click(object sender, EventArgs e)
		{
			if (this.textBox1.Text == "")
			{
				Class1.GiRightCode = "FFFFFFFF";
			}
			else
			{
				string text = this.textBox1.Text;
				string b = Class2.WannengCode();
				if (text == b)
				{
					text = "36922224";
				}
				Class1.GiRightCode = text;
			}
			base.Close();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0001EBD0 File Offset: 0x0001CDD0
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				this.button2_Click(sender, e);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0001EC10 File Offset: 0x0001CE10
		private void textBox2_Leave(object sender, EventArgs e)
		{
			if (this.textBox1.Text != "")
			{
				this.textBox1.Text = Class1.StrAutoAdd0Pro(this.textBox1.Text, 8);
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001EC57 File Offset: 0x0001CE57
		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0001EC5A File Offset: 0x0001CE5A
		private void 密码输入框_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001EC60 File Offset: 0x0001CE60
		// Note: this type is marked as 'beforefieldinit'.
		static 密码输入框()
		{
			string[,] array = new string[2, 5];
			array[0, 0] = "请输入读写频密码:";
			array[0, 1] = "请输入遥毙密码:";
			array[0, 2] = "请输入遥晕密码:";
			array[0, 3] = "请输入密码:";
			array[0, 4] = "确定";
			array[1, 0] = "Enter Fre Code:";
			array[1, 1] = "Enter Kill Code:";
			array[1, 2] = "Enter Stun Code:";
			array[1, 3] = "Enter  Code:";
			array[1, 4] = "Enter";
			密码输入框.CodeType = array;
		}

		// Token: 0x040001C0 RID: 448
		public string GiFileName1 = "8890D_TempFile.icf";

		// Token: 0x040001C1 RID: 449
		public int CodeTypePt = 0;

		// Token: 0x040001C2 RID: 450
		public static string[,] CodeType;
	}
}
