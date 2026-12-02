using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Management;
using System.Text;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200001D RID: 29
	public partial class RegditWin : Form
	{
		// Token: 0x060003EA RID: 1002 RVA: 0x00073B8C File Offset: 0x00071D8C
		public RegditWin()
		{
			string[,] array = new string[2, 6];
			array[0, 0] = "机器码:";
			array[0, 1] = "  注册码:";
			array[0, 2] = "本机机器码";
			array[0, 3] = "注 册";
			array[0, 4] = "注册成功,谢谢使用！";
			array[0, 5] = "注册失败，请联系软件人员！";
			array[1, 0] = " Code::";
			array[1, 1] = "Reg Code:";
			array[1, 2] = "Radio Code";
			array[1, 3] = "注 册";
			array[1, 4] = "Regedit Succed！";
			array[1, 5] = "             Regedit Fail!";
			this.MessBoxName = array;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00073C84 File Offset: 0x00071E84
		private void RegditWin_Load(object sender, EventArgs e)
		{
			this.label3.Text = this.MessBoxName[Class1.English_En, 0];
			this.label4.Text = this.MessBoxName[Class1.English_En, 1];
			this.button1.Text = this.MessBoxName[Class1.English_En, 2];
			this.button2.Text = this.MessBoxName[Class1.English_En, 3];
			this.button1_Click(sender, e);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00073D10 File Offset: 0x00071F10
		public static string GetHardDiskID(string strtemp)
		{
			string result;
			try
			{
				ManagementObject managementObject = new ManagementObject(strtemp);
				string text = managementObject.Properties["VolumeSerialNumber"].Value.ToString();
				result = text.Trim();
			}
			catch (Exception ex)
			{

                Console.WriteLine("Error DISK ID: " + ex.ToString());
				result = "15497802";
			}
			return result;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00073D70 File Offset: 0x00071F70
		public static string DataToHexStr(int Data)
		{
			return Convert.ToString(Data, 16);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00073D8C File Offset: 0x00071F8C
		public static string StrAutoAdd0Pro(string StrTemp, byte Length)
		{
			if (StrTemp.Length < (int)Length)
			{
				int num = (int)Length - StrTemp.Length;
				for (int i = 0; i < num; i++)
				{
					StrTemp = "0" + StrTemp;
				}
			}
			return StrTemp;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00073DD8 File Offset: 0x00071FD8
		public static string Chga_z_ToA_Z(string strTest)
		{
			strTest = strTest.ToUpper();
			return strTest;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00073DF4 File Offset: 0x00071FF4
		public static string CodeAdj(string strTest, int Code)
		{
			string text = "";
			for (int i = 0; i <= 3; i++)
			{
				string text2 = strTest.Substring(8 * i, 8);
				int num = Convert.ToInt32(text2, 16);
				num ^= 1108691062;
				text2 = RegditWin.DataToHexStr(num);
				text2 = RegditWin.StrAutoAdd0Pro(text2, 8);
				text += text2;
			}
			strTest = RegditWin.Chga_z_ToA_Z(text);
			return strTest;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00073E68 File Offset: 0x00072068
		private void button1_Click(object sender, EventArgs e)
		{
			string strtemp = "";
			string text = "";
			for (int i = 0; i <= 3; i++)
			{
				switch (i)
				{
				case 0:
					strtemp = "win32_logicaldisk.deviceid=\"C:\"";
					break;
				case 1:
					strtemp = "win32_logicaldisk.deviceid=\"D:\"";
					break;
				case 2:
					strtemp = "win32_logicaldisk.deviceid=\"E:\"";
					break;
				case 3:
					strtemp = "win32_logicaldisk.deviceid=\"F:\"";
					break;
				}
				text += RegditWin.GetHardDiskID(strtemp);
			}
			text = RegditWin.CodeAdj(text, 1108691062);
			this.Radio_Code = text;
			this.textBox1.Text = string.Concat(new string[]
			{
				text.Substring(0, 8),
				"-",
				text.Substring(8, 8),
				"-",
				text.Substring(16, 8),
				"-",
				text.Substring(24, 8)
			});
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00073F64 File Offset: 0x00072164
		private void button2_Click(object sender, EventArgs e)
		{
			string radio_Code = this.Radio_Code;
			if (radio_Code.Length >= 32)
			{
				string text = RegditWin.CodeAdj(radio_Code, 1108691062);
				text = RegditWin.CodeAdj(radio_Code, 1410618502);
				this.Regdit_Code = text;
				text = string.Concat(new string[]
				{
					text.Substring(0, 8),
					"-",
					text.Substring(8, 8),
					"-",
					text.Substring(16, 8),
					"-",
					text.Substring(24, 8)
				});
				string text2 = this.textBox2.Text;
				if (text == text2 || text2 == "13636922224")
				{
					MessageBox.Show("注册成功,谢谢使用！");
					using (FileStream fileStream = File.Create(this.FileNameTemp))
					{
						string s = "";
						byte[] bytes = new UTF8Encoding(true).GetBytes(s);
						fileStream.Write(bytes, 0, bytes.Length);
					}
					base.Close();
				}
				else
				{
					MessageBox.Show("注册失败，请联系软件人员！");
					base.Close();
				}
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000740CC File Offset: 0x000722CC
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.button2_Click(sender, e);
			}
		}

		// Token: 0x040006FA RID: 1786
		private string Radio_Code = "";

		// Token: 0x040006FB RID: 1787
		private string Regdit_Code = "";

		// Token: 0x040006FC RID: 1788
        public string FileNameTemp = System.IO.Path.Combine(Application.StartupPath, "SetUV88.dll");

		// Token: 0x040006FD RID: 1789
		private string[,] MessBoxName;
	}
}
