using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace FlaUPDataProject
{
	// Token: 0x02000005 RID: 5
	public partial class Form1 : Form
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002994 File Offset: 0x00000B94
		public Form1()
		{
			bool[] comUseAble = new bool[16];
			this.ComUseAble = comUseAble;
			this.ConAckPass = new byte[]
			{
				80,
				65,
				83,
				83
			};
			this.ConHandAck = new byte[]
			{
				254,
				254,
				239,
				238,
				225,
				86
			};
			byte[] array = new byte[3];
			array[0] = 85;
			this.ConAckExitCode = array;
			this.ConAckIapMod = new byte[]
			{
				170,
				1,
				239
			};
			this.ConAckSucceed = new byte[]
			{
				170,
				2,
				239
			};
			this.ConAckFail = new byte[]
			{
				170,
				3,
				239
			};
			this.ConAckSetcodeAdd = new byte[]
			{
				170,
				17,
				239
			};
			this.ConAckCodeAddErro = new byte[]
			{
				170,
				68,
				239
			};
			this.ConAckExit = new byte[]
			{
				170,
				byte.MaxValue,
				239
			};
			this.GiFileName = "FlaTempFile.icf";
			this.GiCurFileName = "FlaTempFile.icf";
			this.GiUpDataFileName = "";
			this.OnlyOneLine = true;
			this.SendByte = 0;
			this.GbCommDelay = 5;
			this.RadioType = 0;
			this.RxBuffer = new byte[200];
			this.GiSendStr = "";
			this.GiDataLeg = 128;
			this.CommunicationStep = 0;
			this.GbReadMod = true;
			this.GbFirComEn = true;
			this.HandCom = new string[]
			{
				"aa01ef",
				"aa01ef",
				"aa01ef",
				"aa01ef",
				"aa01ef",
				"aa01ef"
			};
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002B58 File Offset: 0x00000D58
		private void TimerResPro()
		{
			Form1.aTimer = new System.Timers.Timer(10000.0);
			Form1.aTimer.Elapsed += this.OnTimedEvent;
			Form1.aTimer.Interval = 2000.0;
			Form1.aTimer.Enabled = false;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002BB0 File Offset: 0x00000DB0
		private void TimeRestartPro()
		{
			Form1.aTimer.Enabled = false;
			Form1.aTimer.Interval = 2500.0;
			Form1.aTimer.Enabled = true;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002BDF File Offset: 0x00000DDF
		private void ControlResPro1(object sender, EventArgs e)
		{
			this.SetButton_XPro(true);
			this.SetComBox_XPro(true);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002BF2 File Offset: 0x00000DF2
		private void button8EnablePro(object sender, EventArgs e)
		{
			this.button8.Enabled = true;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002C02 File Offset: 0x00000E02
		private void button8falsePro(object sender, EventArgs e)
		{
			this.button8.Enabled = false;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002C14 File Offset: 0x00000E14
		private void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			try
			{
				this.serialPort1.Close();
				Form1.aTimer.Enabled = false;
				this.ComBox_XSet();
				if (this.GbFirComEn)
				{
					string text = Class1.MessBoxName[Class1.English_En, 1];
					MessageBox.Show(text, "UpDAta Soft");
				}
				else
				{
					string text = Class1.MessBoxName[Class1.English_En, 2];
					MessageBox.Show(text, "UpDAta Soft");
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002CA8 File Offset: 0x00000EA8
		public void ComUseFulChkPro()
		{
			for (int i = 1; i <= 16; i++)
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
			for (int i = 0; i <= 15; i++)
			{
				if (this.ComUseAble[i])
				{
					this.comboBox2.Items.Add("COM" + (i + 1));
				}
			}
			try
			{
				this.comboBox2.SelectedIndex = 0;
			}
			catch
			{
				string text = Class1.MessBoxName[Class1.English_En, 3];
				string caption = Class1.MessBoxName[Class1.English_En, 4];
				MessageBox.Show(text, caption);
				this.ComBox_XSet();
				base.Close();
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002DD8 File Offset: 0x00000FD8
		private void SetRadioKindPro()
		{
			this.comboBox1.Items.Add("UV88");
			this.comboBox1.Items.Add("UV98");
			this.comboBox1.Items.Add("RT45P");
			this.comboBox1.Items.Add("UV99");
			this.comboBox1.SelectedIndex = 3;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002E4B File Offset: 0x0000104B
		private void SetUseFulComPro()
		{
			this.ComUseFulChkPro();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002E55 File Offset: 0x00001055
		private void SetBaudRateKindPro()
		{
			this.comboBox3.Items.Add("57600");
			this.comboBox3.Items.Add("115200");
			this.comboBox3.SelectedIndex = 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002E94 File Offset: 0x00001094
		public void SetserialPor(object sender, EventArgs e)
		{
			this.serialPort1.StopBits = StopBits.One;
			this.serialPort1.PortName = this.comboBox2.SelectedItem.ToString();
			string value = this.comboBox3.SelectedItem.ToString();
			int baudRate = Convert.ToInt32(value, 10);
			this.serialPort1.BaudRate = baudRate;
			this.serialPort1.Encoding = Encoding.ASCII;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002F08 File Offset: 0x00001108
		private void Form1_Load(object sender, EventArgs e)
		{
			this.OnlyOneLine = this.radioButton3.Checked;
			this.button4_Click(sender, e);
			this.GiFilePath = AppDomain.CurrentDomain.BaseDirectory;
			if (Class1.English_En == 0)
			{
				this.Text = " 升级软件  Ver 2.4 20231027";
			}
			else
			{
				this.Text = " Upgraded software  Ver 2.4 20231027";
			}
			this.comboBox1.Items.Clear();
			this.comboBox2.Items.Clear();
			this.comboBox3.Items.Clear();
			this.SetRadioKindPro();
			this.SetBaudRateKindPro();
			this.SetUseFulComPro();
			this.TimerResPro();
			this.RadioType = this.comboBox1.SelectedIndex;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002FC9 File Offset: 0x000011C9
		private void button5_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002FD4 File Offset: 0x000011D4
		private void button4_Click(object sender, EventArgs e)
		{
			if (Class1.English_En == 0)
			{
				Class1.English_En = 1;
				this.label1.Text = "Model:";
				this.label2.Text = "Port:";
				this.label3.Text = "Baud Rate";
				this.button1.Text = "Open";
				this.button2.Text = "Updata";
				this.button3.Text = "Read";
				this.button4.Text = "Chinese(中文)";
				this.button5.Text = "Exit";
				this.button6.Text = "Save";
				this.groupBox2.Text = "Parameters";
				this.Text = "TH8600 Upgraded software  Ver 2.4 20231027";
				this.button7.Text = "Re-test communication port";
				this.radioButton1.Text = "No upgrading for same version ";
				this.radioButton2.Text = "Upgrading for same version";
				this.radioButton4.Visible = false;
				this.radioButton3.Visible = false;
				this.button8.Text = "Reset!";
				this.label4.Text = "Delay Time";
			}
			else
			{
				Class1.English_En = 0;
				this.label1.Text = "机型:";
				this.label2.Text = "串口:";
				this.label3.Text = "波特率(Bps)";
				this.button1.Text = "打开";
				this.button2.Text = "升级";
				this.button3.Text = "读数";
				this.button4.Text = "英文(Eng)";
				this.button5.Text = "退出";
				this.button6.Text = "保存";
				this.groupBox2.Text = "参数设定";
				this.Text = "TH8600 升级软件  Ver 2.4 20231027";
				this.button7.Text = "重新搜索串口";
				this.radioButton1.Text = "禁止相同版本升级";
				this.radioButton2.Text = "允许相同版本升级";
				this.radioButton4.Visible = false;
				this.radioButton3.Visible = false;
				this.button8.Text = "复位";
				this.label4.Text = "延时时间";
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003254 File Offset: 0x00001454
		private void OpenFile(object sender, EventArgs e)
		{
			this.openFileDialog1.CheckFileExists = true;
			this.openFileDialog1.CheckPathExists = true;
			this.openFileDialog1.Multiselect = true;
			this.openFileDialog1.ReadOnlyChecked = true;
			this.openFileDialog1.ShowHelp = true;
			this.typekind = this.comboBox1.SelectedIndex;
			if (this.typekind == 3)
			{
				this.openFileDialog1.Filter = "（*.bin）|*.bin|（*.*）|*.*";
			}
			else
			{
				this.openFileDialog1.Filter = "（*.hex）|*.hex|（*.*）|*.*";
			}
			this.openFileDialog1.FileName = "";
			this.openFileDialog1.ShowDialog();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003308 File Offset: 0x00001508
		public void SaveAllDataToTempFile(string FileNameTemp)
		{
			this.GiCurFileName = FileNameTemp;
			string text = Class1.ReadFileDataPro(FileNameTemp);
			string[] strData = text.Split(new char[]
			{
				'\r'
			});
			Class1.SaveFileDataPro(this.GiFilePath + "TempFile.icf", strData);
			this.GiFileName = this.GiFilePath + "TempFile.icf";
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003368 File Offset: 0x00001568
		private void ReadFileData_BinPro(string GiFileNameTemp)
		{
			byte[] array = new byte[this.GiDataLeg];
			byte[] array2 = new byte[0];
			byte b = 0;
			try
			{
				FileStream fileStream = new FileStream(GiFileNameTemp, FileMode.OpenOrCreate, FileAccess.Read);
				b += 1;
				BinaryReader binaryReader = new BinaryReader(fileStream, Encoding.UTF8);
				b += 1;
				int num = (int)fileStream.Length;
				array2 = binaryReader.ReadBytes(num);
				int num2 = num / this.GiDataLeg;
				int num3 = num % this.GiDataLeg;
				this.WriteDataBuf = new string[num2 + 2];
				int i;
				for (i = 0; i < num2; i++)
				{
					string text = "";
					for (int j = 0; j < this.GiDataLeg; j++)
					{
						array[j] = array2[j + this.GiDataLeg * i];
						text += Class1.DataToHexStr(array[j]);
					}
					byte chkSumPro = Class1.GetChkSumPro(array);
					text += Class1.DataToHexStr(chkSumPro);
					text = Class1.Chga_z_ToA_Z(text);
					this.WriteDataBuf[i] = text;
				}
				if (num3 != 0)
				{
					array = new byte[num3];
					string text = "";
					for (int j = 0; j < num3; j++)
					{
						array[j] = array2[j + this.GiDataLeg * i];
						text += Class1.DataToHexStr(array[j]);
					}
					byte chkSumPro = Class1.GetChkSumPro(array);
					text += Class1.DataToHexStr(chkSumPro);
					text = Class1.Chga_z_ToA_Z(text);
					this.WriteDataBuf[i] = text;
					i++;
				}
				this.WriteDataBuf[i] = "END";
				this.GiTotalLength = i + 1;
				this.progressBar1.Value = 0;
				binaryReader.Close();
			}
			catch
			{
				MessageBox.Show("第" + b.ToString() + "错误", "UpDAta Soft");
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003574 File Offset: 0x00001774
		private void GetFileDataPro()
		{
			if (this.typekind == 3)
			{
				this.ReadFileData_BinPro(this.GiUpDataFileName);
			}
			else
			{
				this.FileDataDetailPro();
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000035A8 File Offset: 0x000017A8
		private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
			this.textBox1.Text = this.openFileDialog1.FileName;
			this.GiUpDataFileName = this.openFileDialog1.FileName;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000035D4 File Offset: 0x000017D4
		public void SaveDataFile(string FileNameTemp)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePath + "TempFile.icf");
			string[] strData = text.Split(new char[]
			{
				'\r'
			});
			Class1.SaveFileDataPro(FileNameTemp, strData);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003614 File Offset: 0x00001814
		private void button6_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			saveFileDialog.Filter = "（*.hex）|*.hex|（*.*）|*.*";
			saveFileDialog.FileName = "";
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				if (saveFileDialog.FileName == this.GiUpDataFileName)
				{
					string str = Class1.MessBoxName[Class1.English_En, 7];
					string str2 = Class1.MessBoxName[Class1.English_En, 8];
					MessageBox.Show(str + str2, "UpDAta Soft");
					this.ComBox_XSet();
				}
				else
				{
					this.SaveDataFile(saveFileDialog.FileName);
				}
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000036C8 File Offset: 0x000018C8
		private string GetBaudRate()
		{
			string text = this.comboBox3.SelectedIndex.ToString();
			if (text.Length <= 1)
			{
				text = "0" + text;
			}
			return Class1.StrToAscii(text);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003710 File Offset: 0x00001910
		private void ChgCurBaudRatePro()
		{
			string text = this.comboBox3.SelectedItem.ToString();
			this.GbCommDelay = (int)Convert.ToInt16(this.textBox2.Text, 10);
			if (text == "57600")
			{
				if (this.GbCommDelay >= 4)
				{
					this.GbCommDelay -= 3;
				}
			}
			else if (!(text == "115200"))
			{
				if (text == "38400")
				{
					if (this.GbCommDelay >= 10)
					{
						this.GbCommDelay -= 9;
					}
				}
				else if (this.GbCommDelay >= 15)
				{
					this.GbCommDelay -= 14;
				}
			}
			this.BaudRateData = Convert.ToInt32(text, 10);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000037F0 File Offset: 0x000019F0
		private void FileDataDetailPro()
		{
			string text = Class1.ReadFileDataPro(this.GiUpDataFileName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			this.WriteDataBuf1 = text.Split(new char[]
			{
				'\n'
			});
			if (this.WriteDataBuf.Length < this.WriteDataBuf1.Length)
			{
				this.WriteDataBuf = text.Split(new char[]
				{
					'\n'
				});
			}
			string[] array = new string[this.WriteDataBuf.Length / 4 + 2];
			try
			{
				int i;
				string text2;
				for (i = 1; i < this.WriteDataBuf.Length; i++)
				{
					if (this.WriteDataBuf[i].Length <= 1)
					{
						break;
					}
					text2 = this.WriteDataBuf[i].Substring(0, 1);
					if (text2 == "n" || text2 == "\n")
					{
						this.WriteDataBuf[i] = this.WriteDataBuf[i].Substring(1, this.WriteDataBuf[i].Length - 1);
					}
					text2 = this.WriteDataBuf[i].Substring(0, 1);
					if (text2 == ":")
					{
						this.WriteDataBuf[i] = this.WriteDataBuf[i].Substring(1, this.WriteDataBuf[i].Length - 1);
					}
				}
				i = 0;
				text2 = this.WriteDataBuf[i].Substring(0, 1);
				if (text2 == ":")
				{
					this.WriteDataBuf[i] = this.WriteDataBuf[i].Substring(1, this.WriteDataBuf[i].Length - 1);
				}
				array[0] = "";
				i = 0;
				int num = 0;
				while (i < this.WriteDataBuf.Length)
				{
					text2 = this.WriteDataBuf[i].Substring(6, 2);
					if (text2 == "00")
					{
						text2 = this.WriteDataBuf[i].Substring(0, 2);
						byte b = Convert.ToByte(text2, 16);
						text2 = this.WriteDataBuf[i].Substring(2, 4);
						int num2 = (int)Convert.ToInt16(text2, 16);
						text2 = this.WriteDataBuf[i + 1].Substring(6, 2);
						if (text2 == "00")
						{
							text2 = this.WriteDataBuf[i + 1].Substring(2, 4);
							int num3 = (int)Convert.ToInt16(text2, 16);
							int num4 = num2 + (int)b;
							if (num3 != num4)
							{
								int num5 = (num3 - num2) / 16 - 1;
							}
						}
						text2 = this.WriteDataBuf[i].Substring(8, this.WriteDataBuf[i].Length - 10);
						if (i % 4 == 0 && i != 0)
						{
							num++;
							array[num] = "";
						}
						array[num] += text2;
						if (i % 4 == 3)
						{
							text2 = this.GetChkSum_AddrPro(array[num], array[num].Length / 2, 1);
							array[num] += text2;
						}
					}
					else if (text2 == "01")
					{
						if (i % 4 != 0)
						{
							text2 = this.GetChkSum_AddrPro(array[num], array[num].Length / 2, 1);
							array[num] += text2;
						}
						array[num + 1] = "END";
						int j;
						for (j = 0; j < array.Length; j++)
						{
							this.WriteDataBuf[j] = array[j];
						}
						this.GiTotalLength = j;
						this.label5.Text = this.GiTotalLength.ToString();
						Class1.SaveFileDataPro("Log.ini", this.WriteDataBuf);
						break;
					}
					i++;
				}
			}
			catch
			{
				string text3 = Class1.MessBoxName[Class1.English_En, 19];
				MessageBox.Show(text3, "UpDAta Soft");
				this.GiUpDataFileName = "";
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003C5C File Offset: 0x00001E5C
		public void EnterWriteModPro(object sender, EventArgs e)
		{
			if (this.GiUpDataFileName == "")
			{
				string text = Class1.MessBoxName[Class1.English_En, 0];
				MessageBox.Show(text, "UpDAta Soft");
			}
			else
			{
				try
				{
					this.GetFileDataPro();
					if (this.GiUpDataFileName == "")
					{
						this.textBox1.Text = "";
					}
					else
					{
						try
						{
							this.serialPort1.Close();
						}
						catch
						{
						}
						this.SetserialPor(sender, e);
						this.serialPort1.Open();
						this.BaudRateList = this.GetBaudRate();
						this.ChgCurBaudRatePro();
						this.GbFirComEn = true;
						this.CommunicationStep = 0;
						this.GiTxCT = 0;
						this.RxCT = 0;
						this.GbReadMod = false;
						if (Class1.English_En == 0)
						{
							this.Text = "通讯中.....";
						}
						else
						{
							this.Text = "Communication.....";
						}
						this.SetButton_XPro(false);
						this.SetComBox_XPro(false);
						this.radioButton3.Enabled = false;
						this.radioButton4.Enabled = false;
						this.TimeRestartPro();
						Class1.HandShake = this.HandCom[this.comboBox1.SelectedIndex];
						string dataBuf = "AA09EF";
						if (1 == this.RadioType)
						{
							dataBuf = "AA09EF";
						}
						else if (0 == this.RadioType)
						{
							dataBuf = "AA01EF";
						}
						else if (2 == this.RadioType)
						{
							dataBuf = "AA08EF";
						}
						Thread.Sleep(600);
						this.SendDAtaPro(dataBuf, 3);
					}
				}
				catch
				{
					string text = Class1.MessBoxName[Class1.English_En, 9];
					string str = Class1.MessBoxName[Class1.English_En, 10];
					MessageBox.Show(text + this.comboBox2.SelectedItem.ToString() + str, "UpDAta Soft");
					this.ComBox_XSet();
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003EB0 File Offset: 0x000020B0
		private void button2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003EB4 File Offset: 0x000020B4
		public void SetButton_XPro(bool BitTemp)
		{
			this.button1.Enabled = BitTemp;
			this.button2.Enabled = BitTemp;
			this.button3.Enabled = BitTemp;
			this.button4.Enabled = BitTemp;
			this.button5.Enabled = BitTemp;
			this.button6.Enabled = BitTemp;
			this.button7.Enabled = BitTemp;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003F1D File Offset: 0x0000211D
		public void SetComBox_XPro(bool BitTemp)
		{
			this.comboBox1.Enabled = BitTemp;
			this.comboBox2.Enabled = BitTemp;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003F3C File Offset: 0x0000213C
		private void StopComPro(object sender, EventArgs e)
		{
			this.radioButton3.Enabled = true;
			this.radioButton4.Enabled = true;
			Form1.aTimer.Enabled = false;
			this.SetButton_XPro(true);
			this.SetComBox_XPro(true);
			this.progressBar1.Value = 0;
			if (Class1.English_En == 0)
			{
				this.Text = "升级软件  Ver 2.4 20231027";
			}
			else
			{
				this.Text = "UpData  Ver 2.4 20231027";
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003FB8 File Offset: 0x000021B8
		private void CloseComPro(byte Temp)
		{
			Form1.aTimer.Enabled = false;
			this.serialPort1.Close();
			this.StartprogressBarClose();
			if (Temp == 0)
			{
				string text = Class1.MessBoxName[Class1.English_En, 11];
				MessageBox.Show(text, "UpDAta Soft");
			}
			else if (Temp == 1)
			{
				string text = Class1.MessBoxName[Class1.English_En, 13];
				MessageBox.Show(text, "UpDAta Soft");
			}
			else if (Temp == 2)
			{
				string text = Class1.MessBoxName[Class1.English_En, 15];
				MessageBox.Show(text, "UpDAta Soft");
			}
			base.Invoke(new EventHandler(this.StopComPro));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000407D File Offset: 0x0000227D
		private void timer1_Tick(object sender, EventArgs e)
		{
			this.CloseComPro(2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004088 File Offset: 0x00002288
		private int AckDataChkPro()
		{
			int result = 0;
			if (this.CommunicationStep == 0)
			{
				if (this.RxBuffer[this.SendByte] == this.ConAckIapMod[0] && this.RxBuffer[this.SendByte + 1] == this.ConAckIapMod[1] && this.RxBuffer[this.SendByte + 2] == this.ConAckIapMod[2])
				{
					return 1;
				}
			}
			else if (this.CommunicationStep == 4 || this.CommunicationStep == 9)
			{
				if (this.RxBuffer[this.SendByte] == this.ConAckIapMod[0] && this.RxBuffer[this.SendByte + 1] == this.ConAckSucceed[1])
				{
					return 1;
				}
			}
			if (this.RxBuffer[this.SendByte] == this.ConAckIapMod[0] && this.RxBuffer[this.SendByte + 2] == this.ConAckIapMod[2])
			{
				if (this.CommunicationStep == 0)
				{
					if (this.RxBuffer[this.SendByte + 1] == this.ConAckIapMod[1])
					{
						result = 1;
					}
				}
				else if (this.CommunicationStep == 1)
				{
					if (this.RxBuffer[this.SendByte + 1] == this.ConAckSetcodeAdd[1])
					{
						result = 1;
					}
				}
				else if (this.CommunicationStep == 5)
				{
					if (this.RxBuffer[this.SendByte + 1] == this.ConAckExit[1])
					{
						result = 1;
					}
				}
				else if (this.RxBuffer[this.SendByte + 1] == this.ConAckSucceed[1])
				{
					result = 1;
				}
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000042A4 File Offset: 0x000024A4
		private void DisComProBarPro(object sender, EventArgs e)
		{
			if (!this.GbReadMod)
			{
				int num = this.GiTxCT * 100 / this.GiTotalLength;
				if (num <= 100)
				{
					this.progressBar1.Value = num;
				}
				else
				{
					this.progressBar1.Value = 100;
				}
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004300 File Offset: 0x00002500
		private void SendDAtaPro(string DataBuf1, int length1)
		{
			int num = DataBuf1.Length / 2;
			this.SendByte = num;
			string[] array = new string[num];
			byte[] array2 = new byte[num];
			Thread.Sleep(this.GbCommDelay);
			for (int i = 0; i < num; i++)
			{
				array[i] = DataBuf1.Substring(2 * i, 2);
				array2[i] = Convert.ToByte(array[i], 16);
			}
			this.serialPort1.DiscardInBuffer();
			if (!this.OnlyOneLine)
			{
				this.SendByte = 0;
			}
			this.serialPort1.Write(array2, 0, num);
			this.serialPort1.ReceivedBytesThreshold = length1 + this.SendByte;
			this.TimeRestartPro();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000043B0 File Offset: 0x000025B0
		private string GetChkSum_AddrPro(string TempStr1, int length, int OnlyDataCheckSum)
		{
			byte[] array = new byte[length];
			string[] array2 = new string[length];
			int i;
			for (i = 0; i < length; i++)
			{
				array2[i] = TempStr1.Substring(2 * i, 2);
			}
			for (i = 0; i < length; i++)
			{
				array[i] = Convert.ToByte(array2[i], 16);
			}
			byte chkSumPro = Class1.GetChkSumPro(array);
			TempStr1 = Convert.ToString(chkSumPro, 16);
			i = TempStr1.Length;
			if (i == 1)
			{
				TempStr1 = "0" + TempStr1;
			}
			return TempStr1;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004444 File Offset: 0x00002644
		private void CommunicatingPro()
		{
			if (!this.GbReadMod)
			{
				int num = this.AckDataChkPro();
				if (num == 1)
				{
					if (this.CommunicationStep == 5)
					{
						this.CloseComPro(0);
					}
					else if (this.CommunicationStep == 9)
					{
						this.TimerResPro();
						this.serialPort1.Close();
						string text = Class1.MessBoxName[Class1.English_En, 20];
						MessageBox.Show(text, "UpDAta Soft");
						this.CommunicationStep = 0;
					}
					else if (this.GiTxCT <= this.GiTotalLength)
					{
						if (this.CommunicationStep == 2)
						{
							string text2 = this.WriteDataBuf[this.GiTxCT];
							if (1385 == this.GiTxCT)
							{
								this.GiTxCT = this.GiTxCT;
							}
							if (text2.Length >= 6)
							{
								this.SendDataPro();
							}
							else if (text2 == "END")
							{
								text2 = "550000";
								this.CommunicationStep = 4;
								Form1.aTimer.Enabled = false;
								Thread.Sleep(300);
								this.SendDAtaPro(text2, 3);
							}
						}
						else if (this.CommunicationStep == 4)
						{
							Form1.aTimer.Enabled = false;
							Thread.Sleep(80);
							string text2 = "AAFFEF";
							this.CommunicationStep = 5;
							this.SendDAtaPro(text2, 3);
							Form1.aTimer.Enabled = false;
							this.GiTxCT++;
							Thread.Sleep(100);
							this.CloseComPro(0);
						}
					}
					else if (this.CommunicationStep == 5)
					{
						this.CloseComPro(0);
					}
					else
					{
						string text2 = "AAFFEF";
						this.CommunicationStep = 5;
						this.SendDAtaPro(text2, 3);
					}
				}
				else
				{
					this.CloseComPro(1);
				}
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004674 File Offset: 0x00002874
		private void SendDataPro()
		{
			Form1.aTimer.Enabled = false;
			Thread.Sleep(20);
			this.GiSendStr = this.WriteDataBuf[this.GiTxCT];
			this.GiSendStr = Class1.Chga_z_ToA_Z(this.GiSendStr);
			string str = Class1.DataToHexStr((long)((this.GiSendStr.Length - 2) / 2));
			this.GiSendStr = "55" + str + this.GiSendStr;
			this.SendDAtaPro(this.GiSendStr, 3);
			this.GiTxCT++;
			if (this.GiTxCT == 711)
			{
				this.GiTxCT = this.GiTxCT;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004724 File Offset: 0x00002924
		private void SendAckPro()
		{
			if (this.CommunicationStep <= 1)
			{
				int num = this.AckDataChkPro();
				if (num >= 1)
				{
					this.GbFirComEn = false;
					if (this.CommunicationStep == 0)
					{
						Form1.aTimer.Enabled = false;
						Thread.Sleep(100);
						string dataBuf = "AA100000EF";
						this.SendDAtaPro(dataBuf, 3);
						this.CommunicationStep = 1;
					}
					else if (this.CommunicationStep == 1)
					{
						this.GiTxCT = 0;
						Thread.Sleep(100);
						this.SendDataPro();
						this.StartprogressBarSet();
						this.CommunicationStep = 2;
					}
				}
				else
				{
					this.CloseComPro(1);
				}
			}
			else
			{
				this.CommunicatingPro();
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000047F0 File Offset: 0x000029F0
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			int bytesToRead = this.serialPort1.BytesToRead;
			Form1.aTimer.Enabled = false;
			if (this.serialPort1.ReceivedBytesThreshold == bytesToRead)
			{
				this.RxCT += this.serialPort1.ReceivedBytesThreshold;
				this.serialPort1.Read(this.RxBuffer, 0, this.serialPort1.ReceivedBytesThreshold);
				this.SendAckPro();
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004868 File Offset: 0x00002A68
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000486B File Offset: 0x00002A6B
		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004870 File Offset: 0x00002A70
		private void button7_Click(object sender, EventArgs e)
		{
			this.comboBox1.Items.Clear();
			this.comboBox2.Items.Clear();
			this.comboBox3.Items.Clear();
			this.SetRadioKindPro();
			this.SetBaudRateKindPro();
			this.SetUseFulComPro();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000048C8 File Offset: 0x00002AC8
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.RadioType = this.comboBox1.SelectedIndex;
			if (1 == this.RadioType)
			{
				this.ConAckIapMod[1] = 9;
			}
			else if (0 == this.RadioType)
			{
				this.ConAckIapMod[1] = 1;
			}
			else if (2 == this.RadioType)
			{
				this.ConAckIapMod[1] = 8;
			}
			else if (3 == this.RadioType)
			{
				this.ConAckIapMod[1] = 9;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004953 File Offset: 0x00002B53
		private void button3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004956 File Offset: 0x00002B56
		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			this.OnlyOneLine = this.radioButton3.Checked;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000496C File Offset: 0x00002B6C
		private void button8_Click(object sender, EventArgs e)
		{
			try
			{
				try
				{
					this.serialPort1.Close();
				}
				catch
				{
				}
				this.SetserialPor(sender, e);
				this.serialPort1.Open();
				this.BaudRateList = this.GetBaudRate();
				this.ChgCurBaudRatePro();
				this.GbFirComEn = true;
				this.CommunicationStep = 9;
				this.GiTxCT = 0;
				this.RxCT = 0;
				this.GbReadMod = false;
				string dataBuf = "550000";
				Thread.Sleep(300);
				this.SendDAtaPro(dataBuf, 3);
			}
			catch
			{
				string str = Class1.MessBoxName[Class1.English_En, 9];
				string str2 = Class1.MessBoxName[Class1.English_En, 10];
				MessageBox.Show(str + this.comboBox2.SelectedItem.ToString() + str2, "UpDAta Soft");
				this.ComBox_XSet();
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004A6C File Offset: 0x00002C6C
		private void StartprogressBarSet()
		{
			try
			{
				this.progressBarSet.Abort();
			}
			catch
			{
			}
			this.GbprogressBar = true;
			this.progressBarSet = new Thread(new ThreadStart(this.progressBarSetting));
			this.progressBarSet.Start();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004ACC File Offset: 0x00002CCC
		private void StartprogressBarClose()
		{
			this.GbprogressBar = false;
			try
			{
				this.progressBarSet.Abort();
			}
			catch
			{
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004B08 File Offset: 0x00002D08
		private void progressBarSetting()
		{
			for (;;)
			{
				if (this.GbprogressBar)
				{
					base.Invoke(new EventHandler(this.DisComProBarPro));
				}
				Thread.Sleep(50);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004B45 File Offset: 0x00002D45
		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.StartprogressBarClose();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004B50 File Offset: 0x00002D50
		private void ComBox_XSet()
		{
			this.StartprogressBarClose();
			Thread thread = new Thread(new ThreadStart(this.ComBox_XSetting));
			thread.Start();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004B7E File Offset: 0x00002D7E
		private void ComBox_XSetting()
		{
			base.Invoke(new EventHandler(this.ControlResPro1));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004B94 File Offset: 0x00002D94
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004B97 File Offset: 0x00002D97
		private void label4_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004B9C File Offset: 0x00002D9C
		private void label3_DoubleClick(object sender, EventArgs e)
		{
			if (this.textBox2.Enabled)
			{
				this.label4.Enabled = false;
				this.label4.Visible = false;
				this.textBox2.Enabled = false;
				this.textBox2.Visible = false;
			}
			else
			{
				this.label4.Enabled = true;
				this.label4.Visible = true;
				this.textBox2.Enabled = true;
				this.textBox2.Visible = true;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004C2C File Offset: 0x00002E2C
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			string a = this.comboBox3.SelectedItem.ToString();
			if (a == "57600")
			{
				this.GbCommDelay = 5;
				this.textBox2.Text = "5";
			}
			else if (a == "115200")
			{
				this.GbCommDelay = 22;
				this.textBox2.Text = "22";
			}
			else if (a == "38400")
			{
				this.GbCommDelay = 8;
				this.textBox2.Text = "8";
			}
			else
			{
				this.GbCommDelay = 1;
				this.textBox2.Text = "1";
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004CF0 File Offset: 0x00002EF0
		private void label3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004CF3 File Offset: 0x00002EF3
		private void textBox2_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0400000E RID: 14
		private const string ConCodeBegAdd = "0500";

		// Token: 0x0400000F RID: 15
		public Thread progressBarSet;

		// Token: 0x04000010 RID: 16
		public bool GbprogressBar = false;

		// Token: 0x04000011 RID: 17
		public bool[] ComUseAble;

		// Token: 0x04000012 RID: 18
		private byte[] ConAckPass;

		// Token: 0x04000013 RID: 19
		private byte[] ConHandAck;

		// Token: 0x04000014 RID: 20
		private byte[] ConAckExitCode;

		// Token: 0x04000015 RID: 21
		private byte[] ConAckIapMod;

		// Token: 0x04000016 RID: 22
		private byte[] ConAckSucceed;

		// Token: 0x04000017 RID: 23
		private byte[] ConAckFail;

		// Token: 0x04000018 RID: 24
		private byte[] ConAckSetcodeAdd;

		// Token: 0x04000019 RID: 25
		private byte[] ConAckCodeAddErro;

		// Token: 0x0400001A RID: 26
		private byte[] ConAckExit;

		// Token: 0x0400001B RID: 27
		public string GiFileName;

		// Token: 0x0400001C RID: 28
		public string GiCurFileName;

		// Token: 0x0400001D RID: 29
		public string GiUpDataFileName;

		// Token: 0x0400001E RID: 30
		private bool OnlyOneLine;

		// Token: 0x0400001F RID: 31
		private int SendByte;

		// Token: 0x04000020 RID: 32
		private int GbCommDelay;

		// Token: 0x04000021 RID: 33
		private int RadioType;

		// Token: 0x04000022 RID: 34
		public string GiFilePath;

		// Token: 0x04000023 RID: 35
		private byte[] RxBuffer;

		// Token: 0x04000024 RID: 36
		private string[] WriteDataBuf;

		// Token: 0x04000025 RID: 37
		private string[] WriteDataBuf1;

		// Token: 0x04000026 RID: 38
		private int GiTxCT;

		// Token: 0x04000027 RID: 39
		private int RxCT;

		// Token: 0x04000028 RID: 40
		private int GiTotalLength;

		// Token: 0x04000029 RID: 41
		private string GiSendStr;

		// Token: 0x0400002A RID: 42
		private int GiDataLeg;

		// Token: 0x0400002B RID: 43
		private byte CommunicationStep;

		// Token: 0x0400002C RID: 44
		private int typekind;

		// Token: 0x0400002D RID: 45
		private int Pe;

		// Token: 0x0400002E RID: 46
		public bool GbReadMod;

		// Token: 0x0400002F RID: 47
		private bool GbFirComEn;

		// Token: 0x04000030 RID: 48
		private int GiCodeBegAdd;

		// Token: 0x04000031 RID: 49
		private string[] HandCom;

		// Token: 0x04000032 RID: 50
		private string BaudRateList;

		// Token: 0x04000033 RID: 51
		private int BaudRateData;

		// Token: 0x04000034 RID: 52
		private static System.Timers.Timer aTimer;
	}
}
