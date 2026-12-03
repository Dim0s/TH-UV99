using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Management;
using System.Text;
using System.Windows.Forms;

namespace FlaUPDataProject
{
	// Token: 0x02000003 RID: 3
	public partial class Form2 : Form
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000020C8 File Offset: 0x000002C8
		public Form2()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002115 File Offset: 0x00000315
		private void Form2_Load(object sender, EventArgs e)
		{
			this.button1_Click(sender, e);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002124 File Offset: 0x00000324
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
				result = "15497802";
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002184 File Offset: 0x00000384
		public static string DataToHexStr(int Data)
		{
			return Convert.ToString(Data, 16);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021A0 File Offset: 0x000003A0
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

		// Token: 0x0600000A RID: 10 RVA: 0x000021EC File Offset: 0x000003EC
		public static string Chga_z_ToA_Z(string strTest)
		{
			strTest = strTest.ToUpper();
			return strTest;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002208 File Offset: 0x00000408
		public static string CodeAdj(string strTest, int Code)
		{
			string text = "";
			for (int i = 0; i <= 3; i++)
			{
				string text2 = strTest.Substring(8 * i, 8);
				int num = Convert.ToInt32(text2, 16);
				num ^= 1108691062;
				text2 = Form2.DataToHexStr(num);
				text2 = Form2.StrAutoAdd0Pro(text2, 8);
				text += text2;
			}
			strTest = Form2.Chga_z_ToA_Z(text);
			return strTest;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000227C File Offset: 0x0000047C
		private void button1_Click(object sender, EventArgs e)
		{
			string strtemp = "";
			string text = "";
			for (int i = 0; i <= 3; i++)
			{
				switch (i)
				{
				case 0:
					strtemp = "win32_logicaldisk.deviceid=\"c:\"";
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
				text += Form2.GetHardDiskID(strtemp);
			}
			text = Form2.CodeAdj(text, 1108691062);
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

		// Token: 0x0600000D RID: 13 RVA: 0x00002378 File Offset: 0x00000578
		private void button2_Click(object sender, EventArgs e)
		{
			string radio_Code = this.Radio_Code;
			if (radio_Code.Length >= 32)
			{
				string text = Form2.CodeAdj(radio_Code, 1108691062);
				text = Form2.CodeAdj(radio_Code, 1410618502);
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
				if (text == text2)
				{
					string text3 = Class1.MessBoxName[Class1.English_En, 17];
					MessageBox.Show(text3, "UpDAta Soft");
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
					string text3 = Class1.MessBoxName[Class1.English_En, 18];
					MessageBox.Show(text3, "UpDAta Soft");
					base.Close();
				}
			}
		}

		// Token: 0x04000003 RID: 3
		private string Radio_Code = "";

		// Token: 0x04000004 RID: 4
		private string Regdit_Code = "";

		// Token: 0x04000005 RID: 5
		public string FileNameTemp = "C:/Program Files/Set.dll";
	}
}
